# Troubleshooting and FAQ

Common issues encountered when developing, building, installing, or publishing mods for HOTELZERO, along with verified diagnostic solutions.

---

## 1. Inspecting the Modding Log

When investigating issues, your primary diagnostic source is:
`user://Mods/logs/modding.log`

- **Windows**: `%APPDATA%\Godot\app_userdata\HOTELZERO\Mods\logs\modding.log`
- **Linux**: `~/.local/share/godot/app_userdata/HOTELZERO/Mods/logs/modding.log`

You can also stream logs live from your terminal using:
```bash
hzmod logs
hzmod logs --level ERROR
```

This file logs:
- Archive discovery and inspection results
- Manifest JSON syntax errors and missing fields
- Security extraction rejections (e.g. Zip Slip or Zip Bomb flags)
- Dependency validation failures
- Unhandled exceptions thrown by mod assemblies

---

## 2. Toolkit (`hzmod`) & Environment Issues

### Issue: `hzmod: command not found` (or not recognized as an operable program)
- **Cause**: The `tools/` folder has not been added to your system's `PATH` environment variable, or you haven't opened a new terminal after updating `PATH`.
- **Solution**:
  - **Windows**: Run `.\tools\hzmod.exe` directly, or add `tools\` to your user `PATH` environment variable via PowerShell:
    ```powershell
    [Environment]::SetEnvironmentVariable("Path", [Environment]::GetEnvironmentVariable("Path", [EnvironmentVariableTarget]::User) + ";D:\path\to\HOTELZERO_Modding\tools", [EnvironmentVariableTarget]::User)
    ```
  - **Linux**: Run `./tools/hzmod` directly, or add `export PATH="$PATH:/path/to/tools"` to `~/.bashrc` and run `source ~/.bashrc`.

### Issue: `bash: ./tools/hzmod: Permission denied` on Linux
- **Cause**: The downloaded binary does not have the executable bit (`+x`) set by default.
- **Solution**: Run:
  ```bash
  chmod +x tools/hzmod tools/hzmod.sh
  ```

---

## 3. Engine & Godot 4.7+ Setup Issues

### Issue: Godot opens but fails to load C# scripts or throws "Mono / .NET not installed"
- **Cause**: You are running the standard GDScript build of Godot instead of the **.NET (C#) build**, or .NET 8.0 SDK is missing.
- **Solution**:
  1. Download the **.NET Edition** of [Godot Engine 4.7+](https://godotengine.org/download).
  2. Install the [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).
  3. Verify with `dotnet --version` in your terminal.

---

## 4. Steam Workshop & Uploader Issues

### Issue: "Failed to get the workshop info for the item or failed to read the preview file" in `SteamWorkshopUploader`
- **Cause A**: The `publishedfileid` inside the `.workshop.json` file points to an ID that does not exist on Steam or was deleted.
  - **Fix**: Open your mod's `.workshop.json` file, set `"publishedfileid": ""` (empty string), save it, and click **Submit** in the tool. Steam will call `CreateItem()` to generate a brand new valid item on your Steam account!
- **Cause B**: The folder specified in `contentfolder` does not match the actual folder name on disk in `WorkshopContent/`.
  - **Fix**: Verify that the folder inside `SteamWorkshopUploader/WorkshopContent/` matches `contentfolder` exactly.
- **Cause C**: The preview thumbnail image is larger than 1 MB.
  - **Fix**: Steam strictly rejects thumbnails over 1,048,576 bytes. Compress the `.png` or `.jpg` to be under 1 MB.

---

## 5. In-Game Mod Loading Issues

### Issue: The "Mods" button is invisible on the Main Menu and Pause Menu.
- **Cause**: By design, the Mods button remains completely hidden if no valid mods are detected in `user://Mods/`.
- **Solution**: Ensure your mod `.zip` archive is placed directly inside `user://Mods/` and that the root of the `.zip` contains a valid `mod.json`. You can run `hzmod install ./my_mod` to automate this.

### Issue: "Manifest 'mod.json' is required but was not found in the archive root."
- **Cause**: Your archive contains an extra nested directory instead of having `mod.json` at the archive root.
- **Solution**: Use `hzmod pack ./my_mod` to create properly structured archives automatically.

### Issue: "Version '1.0' does not conform to SemVer specifications."
- **Cause**: The version string in `mod.json` does not comply with SemVer (e.g. `1.0` instead of `v1.0.0` or `1.0.0`).
- **Solution**: Update the `version` field to `1.0.0` or `v1.0.0`. Run `hzmod validate ./my_mod` to check for compliance.

### Issue: Achievements are disabled even though I set `"achievement_category": "Cosmetic"`.
- **Cause**: The engine's dynamic anti-tamper system discovered gameplay hooks (like jump multipliers, damage overrides, or infinite stamina) inside your mod.
- **Solution**: Check `permissions` and `gameplay_systems`. Remove gameplay-altering hooks if the mod is intended to be purely visual. Use `hzmod check-achievements ./my_mod` to inspect your mod's rating before releasing it.

### Issue: Checkbox cannot be toggled during gameplay in the Pause Menu.
- **Cause**: Mod toggling is locked in the Pause Menu to prevent mid-game state exploitation.
- **Solution**: Return to the Main Menu to toggle or re-order mods.
