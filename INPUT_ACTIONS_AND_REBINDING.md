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

        var burstAction = new ModInputAction
        {
            ActionName = "stamina_burst",
            DisplayName = "Stamina Burst Recharge",
            Category = "Gameplay",
            Description = "Instantly recharges stamina to maximum.",
            DefaultKey = Key.H,
            DefaultJoyButton = JoyButton.Y,
            IsRebindable = true,
            ModId = context.Manifest.Id,
            DisablesAchievements = true,
            DisqualificationReason = "custom input action triggers instant stamina recharge."
        };

        burstAction.OnTriggered += HandleStaminaBurst;
        context.Input.RegisterAction(burstAction);
    }

    private void HandleStaminaBurst()
    {
        _context.Logger.Info("Stamina burst activated via custom input action!");
        // Execute gameplay effect...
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
Key boundKey = context.Input.GetBoundKey("stamina_burst");
JoyButton boundJoy = context.Input.GetBoundJoyButton("stamina_burst");

// 2. Rebind key to another button (e.g., from player settings menu)
bool success = context.Input.RebindKey("stamina_burst", Key.K);

// 3. Rebind controller button
context.Input.RebindJoyButton("stamina_burst", JoyButton.X);

// 4. Reset to mod default
context.Input.ResetToDefault("stamina_burst");
```

---

## 4. Input Persistence

When a player rebinds a mod's custom input action, the configuration is saved to:

`user://Mods/metadata/input_bindings.json`

Format:
```json
{
  "stamina_burst": {
    "key": 75,
    "joy_button": 2,
    "mod_id": "superstamina_cheat"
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
    if (Input.IsActionJustPressed("stamina_burst"))
    {
        // Custom input event triggered
    }
}
```
