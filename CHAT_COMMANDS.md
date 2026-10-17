# Custom Chat Commands & Contextual Autocomplete Guide

HOTELZERO features a programmable chat command system that allows C# mods to register custom commands with full multi-parameter, contextual autocomplete, quote-aware parsing, server authority checks, and achievement integrity validation.

Commands can be invoked in the game chat using either the `/` or `-` prefix (for example, `/stamina` or `-stamina`).

---

## 1. Registering a Chat Command

Mods register commands during their `IMod.OnLoad(IModContext context)` lifecycle hook using `context.Commands.RegisterCommand(...)`:

```csharp
using HotelZero.Modding;

public class MyMod : IMod
{
    private IModContext _context;

    public void OnLoad(IModContext context)
    {
        _context = context;

        var cmd = new ModCommand
        {
            Name = "stamina",
            Aliases = new List<string> { "infstam", "burst" },
            Description = "Configure stamina boost or perform instant recharge.",
            Category = "Gameplay",
            ModId = context.Manifest.Id,
            RequiresServerAuthority = false,
            DisablesAchievements = true,
            DisqualificationReason = "the '/stamina' command grants stamina manipulation.",
            Parameters = new List<ModCommandParameter>
            {
                new ModCommandParameter
                {
                    Name = "mode",
                    Type = ModCommandParameterType.Choice,
                    IsOptional = false,
                    Choices = new List<string> { "infinite", "burst", "reset" },
                    AutocompleteProvider = new ChoiceAutocompleteProvider(new[] { "infinite", "burst", "reset" })
                },
                new ModCommandParameter
                {
                    Name = "target",
                    Type = ModCommandParameterType.PlayerName,
                    IsOptional = true,
                    AutocompleteProvider = new TargetPlayerAutocompleteProvider()
                },
                new ModCommandParameter
                {
                    Name = "duration",
                    Type = ModCommandParameterType.String,
                    IsOptional = true,
                    AutocompleteProvider = new ContextualDurationAutocompleteProvider()
                }
            },
            Handler = ExecuteStaminaCommand
        };

        context.Commands.RegisterCommand(cmd);
    }

    public void OnUnload()
    {
        _context?.Commands.UnregisterCommandsForMod(_context.Manifest.Id);
    }
}
```

---

## 2. Parameter Specifications & Types

Each parameter in `ModCommand.Parameters` defines its behavior, type, and autocomplete capabilities:

| Property | Type | Description |
|---|---|---|
| `Name` | `string` | Display name of the parameter in the chat syntax hint (e.g. `<mode>`). |
| `Type` | `ModCommandParameterType` | Data type (`String`, `Number`, `Boolean`, `Choice`, `PlayerName`, `ItemId`, `EntityId`, `Custom`). |
| `IsOptional` | `bool` | Whether the parameter is optional (`[param]`) or required (`<param>`). |
| `DefaultValue` | `string` | Default value applied if the argument is omitted. |
| `Choices` | `List<string>` | Static list of valid choices if `Type == Choice`. |
| `AutocompleteProvider` | `IModCommandAutocompleteProvider` | Provider returning contextual suggestions for this specific parameter. |

---

## 3. Contextual Multi-Parameter Autocomplete

The autocomplete engine does not stop at command names—every parameter can provide dynamic suggestions based on cursor position and previous arguments.

Implement the `IModCommandAutocompleteProvider` interface:

```csharp
public interface IModCommandAutocompleteProvider
{
    List<string> GetSuggestions(ModCommandAutocompleteContext context);
}
```

The `ModCommandAutocompleteContext` provides:
- `CommandName`: The active command.
- `ParameterIndex`: The 0-based index of the parameter being edited.
- `ParameterName`: The parameter definition name.
- `CurrentToken`: The text currently typed for this parameter.
- `PreviousArguments`: List of all tokens typed prior to this parameter.
- `RawInput`: The complete raw chat line.
- `CursorPosition`: Character index of the cursor in the input field.

### Example: Static Choice Provider
```csharp
public class ChoiceAutocompleteProvider : IModCommandAutocompleteProvider
{
    private readonly string[] _choices;
    public ChoiceAutocompleteProvider(string[] choices) => _choices = choices;

    public List<string> GetSuggestions(ModCommandAutocompleteContext context)
    {
        if (string.IsNullOrWhiteSpace(context.CurrentToken))
            return _choices.ToList();

        return _choices
            .Where(c => c.StartsWith(context.CurrentToken, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}
```

### Example: Contextual Dynamic Provider (Dependent on Prior Arguments)
```csharp
public class ContextualDurationAutocompleteProvider : IModCommandAutocompleteProvider
{
    public List<string> GetSuggestions(ModCommandAutocompleteContext context)
    {
        // Parameter 2 suggestions depend on the value chosen for Parameter 0 (mode)!
        string selectedMode = context.PreviousArguments.Count > 0 
            ? context.PreviousArguments[0].ToLowerInvariant() 
            : "";

        if (selectedMode == "burst")
            return new List<string> { "instant", "1s", "3s" };

        if (selectedMode == "infinite")
            return new List<string> { "permanent", "30s", "60s", "300s" };

        return new List<string> { "default" };
    }
}
```

---

## 4. Quote-Aware Argument Parsing

The command parser supports quoted arguments containing spaces:

```text
/stamina burst "Player 1" "instant"
```

The arguments will correctly parse into:
- Argument 0: `burst`
- Argument 1: `Player 1`
- Argument 2: `instant`

---

## 5. Execution Handler & Authority

```csharp
private bool ExecuteStaminaCommand(ModCommandExecutionContext ctx)
{
    string mode = ctx.GetArg(0, "burst").ToLowerInvariant();
    string target = ctx.GetArg(1, "self");
    string duration = ctx.GetArg(2, "30s");

    ctx.Logger.Info($"Executing stamina command: mode={mode}, target={target}, duration={duration}");

    // Inform the player in chat
    ctx.SendReply($"[StaminaMod] Mode '{mode}' activated for '{target}'.");
    return true;
}
```

### Multiplayer & Authority Rules
- If `RequiresServerAuthority = true`, the command is rejected on multiplayer clients and can only be executed by the host or server.
- If `DisablesAchievements = true`, executing the command immediately flags the current game run in `SessionIntegrity` as modified by cheats.
