# Troubleshooting and FAQ

Common issues encountered when installing, running, or creating mods for HOTELZERO, along with diagnostic solutions.

---

## 1. Inspecting the Modding Log

When investigating issues, your primary diagnostic source is:
`user://Mods/logs/modding.log`

On Windows: `%APPDATA%\Godot\app_userdata\HOTELZERO\Mods\logs\modding.log`

This file logs:
- Archive discovery and inspection results
- Manifest JSON syntax errors and missing fields
- Security extraction rejections (e.g. Zip Slip or Zip Bomb flags)
- Dependency validation failures
- Unhandled exceptions thrown by mod assemblies

---

## 2. Common Issues and Solutions

### Issue: The "Mods" button is invisible on the Main Menu and Pause Menu.
- **Cause**: By design (Section 15), the Mods button remains completely hidden if no valid mods are detected in `user://Mods/`.
- **Solution**: Ensure your mod `.zip` archive is placed directly inside `user://Mods/` and that the root of the `.zip` contains a valid `mod.json`.

### Issue: "Manifest 'mod.json' is required but was not found in the archive root."
- **Cause**: Your archive contains an extra nested directory instead of having `mod.json` at the archive root.
- **Solution**: Open your `.zip` tool, select the files inside the folder, and archive them directly.

### Issue: "Version '1.0' does not conform to SemVer specifications."
- **Cause**: The version string in `mod.json` does not comply with SemVer (e.g. `1.0` instead of `v1.0.0` or `1.0.0`).
- **Solution**: Update the `version` field to `v1.0.0`.

### Issue: Achievements are disabled even though I set `"achievement_category": "Cosmetic"`.
- **Cause**: The engine's dynamic anti-tamper system discovered gameplay hooks, infinite stamina requests, or unrestricted DLL code inside your mod.
- **Solution**: Check `permissions` and `gameplay_systems`. Remove gameplay-altering hooks if the mod is intended to be purely visual.

### Issue: Checkbox cannot be toggled during gameplay in the Pause Menu.
- **Cause**: By design (Section 11), mod toggling is locked in the Pause Menu to prevent mid-game state exploitation.
- **Solution**: Return to the Main Menu to toggle mods.
