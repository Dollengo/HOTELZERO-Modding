# ModdingDeveloperToolsDemo — Official Commands & Inputs Demonstration Mod

This is the official demonstration mod for HOTELZERO illustrating:
1. **Dynamic Chat Commands**: Registers `/devtools` (aliases: `devdemo`, `diag`) via `IModCommandService`.
2. **Contextual Multi-Parameter Autocomplete**: Demonstrates dynamic parameter suggestions where parameter 1 (`target`) options dynamically depend on the chosen value of parameter 0 (`action`).
3. **Quote-Aware Tokenizer**: Supports arguments with spaces, e.g. `/devtools inspect "entities" "verbose"`.
4. **Custom Godot InputMap Actions**: Registers `dev_inspect_trigger` with default bindings on keyboard `Key.F9` and controller `JoyButton.Back`. The overlay hint follows the current keyboard binding.
5. **Rebinding & Persistence**: Fully supports player remapping and automatic persistence to `input_bindings.json`.
6. **Achievement Eligibility**: Preserves achievements as a clean `CompatibleContent` diagnostic utility.

The HUD can be toggled while paused. Shortcuts are suppressed while typing in text fields or transitioning between scenes. F8 is reserved for stopping the project in the Godot editor; the runtime migrates legacy F8 bindings to F9.

---

## Building the Mod

To compile the C# assembly:
```bash
dotnet build ModdingDeveloperToolsDemo.csproj -c Release
```
This produces `assemblies/ModdingDeveloperToolsDemo.dll`.

## Packaging into `.zip`

Pack the following files into `ModdingDeveloperToolsDemo.zip`:
- `mod.json`
- `icon.png`
- `README.md`
- `assemblies/ModdingDeveloperToolsDemo.dll`

Place `ModdingDeveloperToolsDemo.zip` into `user://Mods/` (`%APPDATA%\Godot\app_userdata\HOTELZERO\Mods\`).
