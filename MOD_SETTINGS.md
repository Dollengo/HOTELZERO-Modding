# HOTELZERO Extensible Mod Settings System

The HOTELZERO Modding Framework provides an extensible, declarative settings system that allows C# mods to define configurable options. The game automatically generates an interactive in-engine UI inside the Mod Manager, validates player inputs, clamps numeric boundaries, and persists configuration per-mod to disk.

---

## 1. Core Principles

1. **Declarative Architecture**: Mods declare their settings during `IMod.OnLoad(IModContext context)`. The engine handles UI generation, layout, and event wiring.
2. **Type Safety & Validation**: All settings are strongly typed (`ModBoolSetting`, `ModTextSetting`, `ModNumericSetting`, `ModChoiceSetting`) with built-in constraints (character filters, regex, min/max ranges, options lists).
3. **Per-Mod Isolation**: Settings are saved in a structured JSON database keyed by mod ID (`mod_settings.json`), ensuring zero namespace collisions.
4. **Match Safety**: Settings editing is guarded by `IModSettingsService.IsEditable`. Modifications are permitted only from the **Main Menu** to prevent mid-game state desynchronization and multiplayer exploits.
5. **Full Accessibility**: The generated settings UI supports mouse, keyboard navigation (`Space`, `Enter`, arrow keys), and gamepad controls without breaking menu focus flow.

---

## 2. Available Setting Types

| Setting Class | UI Control | Description |
|---|---|---|
| `ModBoolSetting` | `CheckBox` | Simple toggle for boolean features (e.g. enabling kinetic effects). |
| `ModTextSetting` | `LineEdit` | Text input supporting live character filtering, regex validation, and max length. |
| `ModNumericSetting` | `SpinBox` | Integer or floating-point number with automatic clamping between `MinValue` and `MaxValue`. |
| `ModChoiceSetting` | `OptionButton` | Dropdown menu allowing selection from a predefined list of valid options. |

---

## 3. Registering Settings in C#

Settings are typically registered in your mod's `OnLoad` lifecycle method:

```csharp
using System.Collections.Generic;
using HotelZero.Modding;

public class MyMod : IMod
{
    private IModContext _context;

    public void OnLoad(IModContext context)
    {
        _context = context;

        var settings = new List<ModSettingDefinition>
        {
            // 1. Boolean Toggle
            new ModBoolSetting(
                key: "enable_hud_overlay",
                displayName: "Enable HUD Overlay",
                defaultValue: true,
                description: "Toggles the custom tactical HUD element."
            ),

            // 2. Text Input with Character & Regex Constraints
            new ModTextSetting(
                key: "player_callsign",
                displayName: "Tactical Callsign",
                defaultValue: "Viper-1",
                description: "Radio callsign (alphanumeric and underscores only, max 16 chars).",
                allowedCharactersRegex: @"^[a-zA-Z0-9_]*$",
                maxLength: 16
            ),

            // 3. Numeric Setting with Clamped Range (e.g. 10 to 20)
            new ModNumericSetting(
                key: "battery_capacity",
                displayName: "Battery Capacity",
                defaultValue: 15.0f,
                minValue: 10.0f,
                maxValue: 20.0f,
                step: 1.0f,
                description: "Overdrive battery storage (clamped between 10.0 and 20.0 units)."
            ),

            // 4. Multiple Choice Dropdown
            new ModChoiceSetting(
                key: "crosshair_style",
                displayName: "Crosshair Style",
                options: new List<string> { "Dot", "Cross", "Circle", "Dynamic" },
                defaultOption: "Dynamic",
                description: "Visual reticle design rendered in first-person mode."
            )
        };

        // Register with the game settings service
        context.Settings.RegisterSettings(context.Manifest.Id, settings);

        // Listen for player changes
        context.Settings.SettingChanged += OnSettingChanged;
    }

    private void OnSettingChanged(string modId, string key, object newValue)
    {
        if (modId != _context.Manifest.Id) return;

        _context.Logger.Info($"Setting '{key}' updated to: {newValue}");
    }

    public void OnUnload()
    {
        if (_context != null)
        {
            _context.Settings.SettingChanged -= OnSettingChanged;
        }
    }
}
```

---

## 4. Reading Settings at Runtime

You can query current values at any time using `context.Settings.GetValue<T>`:

```csharp
// Reading a boolean
bool hudEnabled = _context.Settings.GetValue<bool>(_context.Manifest.Id, "enable_hud_overlay");

// Reading a string
string callsign = _context.Settings.GetValue<string>(_context.Manifest.Id, "player_callsign");

// Reading a float (automatically clamped to [10.0, 20.0])
float capacity = _context.Settings.GetValue<float>(_context.Manifest.Id, "battery_capacity");

// Reading a choice
string reticle = _context.Settings.GetValue<string>(_context.Manifest.Id, "crosshair_style");
```

If the player has not customized a value, `GetValue<T>` returns the `defaultValue` defined in the setting definition.

---

## 5. Input Validation & Clamping Behavior

### Numeric Clamp (`ModNumericSetting`)
- If a player or script attempts to assign a value below `MinValue` or above `MaxValue`, the service automatically clamps the value to the boundary:
  ```text
  Value = 5.0f   --> Clamped to 10.0f
  Value = 25.0f  --> Clamped to 20.0f
  ```
- The in-game `SpinBox` respects these boundaries directly and will not allow the user to increment or scroll outside this range.

### Text Filtering (`ModTextSetting`)
- `AllowedCharactersRegex`: If specified, the text box filters invalid keystrokes in real time.
- `MaxLength`: Input longer than `MaxLength` is automatically truncated.

---

Settings are saved upon modification in the mod metadata directory:

- **Development / Editor Testing**:
  - **Windows**: `%APPDATA%\Godot\app_userdata\HOTELZERO\Mods\metadata\mod_settings.json`
  - **Linux**: `~/.local/share/godot/app_userdata/HOTELZERO/Mods/metadata/mod_settings.json`
- **Release Game (Steam)**:
  - `<SteamLibrary>/steamapps/common/HOTELZERO/Mods/metadata/mod_settings.json`

### JSON Structure Example
```json
{
  "modding_showcase": {
    "enable_kinetic_jump": true,
    "battery_capacity": 15.0,
    "custom_radio_tag": "ECHO_01"
  },
  "tactical_lighting_mod": {
    "flashlight_intensity": 1.8,
    "color_mode": "WarmWhite"
  }
}
```

---

## 7. In-Game UI & Expandable Cards

Inside the **Mod Manager** menu:
1. Each mod card (`sample_mod.tscn`) contains an expandable arrow icon (`Arrow`).
2. Clicking the arrow (or pressing `Enter`/`Right Arrow` when focused) rotates the arrow from **90°** (collapsed) to **-90°** (expanded).
3. The card dynamically animates its height from standard (89.77px) to include all settings controls, smoothly shifting all subsequent mod cards downwards without overlapping.
4. Collapsing the card (clicking again or pressing `Left Arrow`) returns it to standard height and smoothly repositions the list.
5. All UI controls support gamepad stick/d-pad navigation and trigger focus events cleanly.

---

## 8. In-Match Lock Guard

To maintain simulation stability and prevent multiplayer cheating, `ModSettingsService.IsEditable` is set to `false` whenever a match is loaded or running:
- Mod configuration changes are rejected while `IsEditable == false`.
- Any attempt to write settings while in-game logs a warning: `[MODS][WARN] Edição de configurações bloqueada fora do Menu Principal para o mod '{modId}'.`
- Players must adjust mod settings from the **Main Menu** before embarking into an active hotel run.
