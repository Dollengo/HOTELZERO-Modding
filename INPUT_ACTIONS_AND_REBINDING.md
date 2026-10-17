# Custom Input Actions & Rebinding API Guide

HOTELZERO allows C# mods to register custom input actions into Godot's native `InputMap`, associate them with keyboard keys and controller buttons, support player remapping, and persist user bindings across game sessions.

---

## 1. Registering a Custom Input Action

In your `IMod.OnLoad(IModContext context)` method, use `context.Input.RegisterAction(...)`:

```csharp
using Godot;
using HotelZero.Modding;

public class MyMod : IMod
{
    private IModContext _context;

    public void OnLoad(IModContext context)
    {
        _context = context;

        var inspectAction = new ModInputAction
        {
            ActionName = "dev_inspect_trigger",
            DisplayName = "Developer Inspection Overlay",
            Category = "Diagnostics",
            Description = "Toggles entity inspect overlay and dumps room state.",
            DefaultKey = Key.F8,
            DefaultJoyButton = JoyButton.Back,
            IsRebindable = true,
            ModId = context.Manifest.Id,
            DisablesAchievements = false // Non-altering inspection tool
        };

        inspectAction.OnTriggered += HandleDevInspect;
        context.Input.RegisterAction(inspectAction);
    }

    private void HandleDevInspect()
    {
        _context.Logger.Info("Developer inspect triggered via custom input action!");
        // Execute diagnostic inspect...
    }

    public void OnUnload()
    {
        _context?.Input.UnregisterActionsForMod(_context.Manifest.Id);
    }
}
```

---

## 2. Protected Action Safeguards

To prevent mods from breaking core gameplay or locking players out of menus, the engine enforces strict protection on critical actions:

The following actions cannot be hijacked, replaced, or overridden by mod actions:
- `ui_cancel`, `escape_menu`, `pause`
- `ui_accept`, `ui_select`
- `move_forward`, `move_backward`, `move_left`, `move_right`
- `look_up`, `look_down`, `look_left`, `look_right`

If a mod attempts to register an action using one of these protected names, registration will be rejected with an error logged to `logs/modding.log`.

---

## 3. Querying & Remapping in Gameplay

Mods or UI screens can inspect and modify keybindings dynamically using `IModInputService`:

```csharp
// 1. Query current key or controller button
Key boundKey = context.Input.GetBoundKey("dev_inspect_trigger");
JoyButton boundJoy = context.Input.GetBoundJoyButton("dev_inspect_trigger");

// 2. Rebind key to another button (e.g., from player settings menu)
bool success = context.Input.RebindKey("dev_inspect_trigger", Key.F9);

// 3. Rebind controller button
context.Input.RebindJoyButton("dev_inspect_trigger", JoyButton.Start);

// 4. Reset to mod default
context.Input.ResetToDefault("dev_inspect_trigger");
```

---

## 4. Input Persistence

When a player rebinds a mod's custom input action, the configuration is saved to:

`user://Mods/metadata/input_bindings.json`

Format:
```json
{
  "dev_inspect_trigger": {
    "key": 4194340,
    "joy_button": 5,
    "mod_id": "modding_devtools_demo"
  }
}
```

When the game launches, `ModInputService` automatically restores saved bindings. If a mod is uninstalled or deactivated, its bindings are safely detached from `InputMap` without deleting other player settings.

---

## 5. Polling in Custom Scripts

Because custom actions are registered into Godot's `InputMap`, you can also poll them using standard Godot `Input` methods anywhere in C#:

```csharp
public override void _Process(double delta)
{
    if (Input.IsActionJustPressed("dev_inspect_trigger"))
    {
        // Custom input event triggered
    }
}
```
