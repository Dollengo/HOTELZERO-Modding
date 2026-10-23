# Custom Input Actions & Rebinding API Guide

Register custom actions through `context.Input`. The runtime dispatches their press and release callbacks through `ModManager`'s native Godot input stage. You do not need a polling node for callbacks.

## Registering an action

```csharp
using Godot;
using HotelZero.Modding;

public class MyMod : IMod
{
    private IModContext _context;

    public void OnLoad(IModContext context)
    {
        _context = context;
        context.Input.RegisterAction(new ModInputAction
        {
            ActionName = "my_mod_overlay",
            DisplayName = "Toggle Overlay",
            Category = "Diagnostics",
            DefaultKey = Key.F9,
            DefaultJoyButton = JoyButton.Back,
            AllowRebinding = true,
            ModId = context.Manifest.Id,
            DisablesAchievementsOnUse = false,
            OnPressed = input => context.Logger.Info("Overlay shortcut pressed"),
            OnReleased = input => context.Logger.Info("Overlay shortcut released")
        });
    }

    public void OnUnload()
    {
        _context?.Input.UnregisterAllForMod(_context.Manifest.Id);
        _context = null;
    }
}
```

Use a unique action name. Keyboard echo events do not repeatedly trigger `OnPressed`. Callback failures are logged without stopping other actions. A callback may unregister its action safely.

F8 stops the project in the Godot editor. The runtime maps default and legacy saved F8 bindings to F9. Existing player rebindings to other keys remain respected.

## Input scope

Callbacks can run during gameplay, in menus and while paused. They are suppressed while a `LineEdit` or `TextEdit` has focus, during scene transitions, or when an earlier handler has consumed the event. Remapping screens consume input before mod shortcuts.

Use `ProcessModeEnum.Always` on a diagnostics overlay if its timer should keep updating while paused.

The runtime rejects these protected action names:

`ui_cancel`, `ui_accept`, `ui_select`, `ui_up`, `ui_down`, `ui_left`, `ui_right`, `back`, `escape`, `pause`, `open_chat`, `send_message`.

## Querying and remapping

```csharp
Key key = context.Input.GetBoundKey("my_mod_overlay");
JoyButton button = context.Input.GetBoundJoyButton("my_mod_overlay");

context.Input.RebindKey("my_mod_overlay", Key.F10);
context.Input.RebindJoypadButton("my_mod_overlay", JoyButton.RightStick);
context.Input.ResetActionToDefault("my_mod_overlay");
```

Remapping methods return `void`. `AllowRebinding = false` prevents rebinding through the service. Base-game control resets restore registered mod actions and retain their separate saved bindings.

## Persistence

Bindings are stored in `user://Mods/metadata/input_bindings.json`:

```json
[
  {
    "ActionName": "my_mod_overlay",
    "KeyCode": 4194341,
    "JoyButtonIndex": 4
  }
]
```

Numbers are Godot enum values; let the service write this file. Unloading a mod removes runtime actions without deleting its saved rebinding preferences.

## Optional polling

Use `context.Input.IsActionPressed`, `IsActionJustPressed`, `IsActionJustReleased` or `GetActionStrength` when polling is more suitable. Standard Godot `Input` queries also work for registered actions. Do not combine polling and `OnPressed` to toggle the same overlay, or one press may toggle it twice.
