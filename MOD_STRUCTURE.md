# Mod Structure and Manifest Schema

All HOTELZERO mods are distributed as standard `.zip` archives. The game inspects, validates, and extracts them safely at runtime.

---

## 1. Archive Directory Layout

A typical mod `.zip` archive must follow this layout:

```text
MyMod.zip
├── mod.json                     (REQUIRED: manifest metadata)
├── LICENSE.txt                  (REQUIRED: full text of HZML v1.0 license)
├── icon.png                     (OPTIONAL: 64x64 to 256x256 PNG display icon)
├── README.md                    (OPTIONAL: release notes or instructions)
├── bin/                         (OPTIONAL: for compiled .NET 8 assemblies)
│   └── MyMod.dll
└── assets/                      (OPTIONAL: runtime textures, audio, 3D models)
    ├── textures/
    │   └── custom_wallpaper.png
    ├── audio/
    │   └── ambient_drone.ogg
    └── models/
        └── custom_prop.glb
```

---

## 2. Complete Manifest Schema (`mod.json`)

The `mod.json` file must be encoded in UTF-8 without BOM.

```json
{
  "$schema": "https://raw.githubusercontent.com/Dollengo/HOTELZERO-Modding/main/schemas/mod.schema.json",
  "id": "my_unique_mod_id",
  "name": "My Mod Display Name",
  "version": "v1.2.1",
  "license_id": "HZML",
  "license_version": "1.0",
  "min_api_version": "v1.0.0",
  "max_api_version": "",
  "game_version": "*",
  "description": "A detailed description of the mod displayed on hover.",
  "author": "ModderName",
  "icon": "icon.png",
  "dependencies": {
    "core_lib_mod": "v1.0.0"
  },
  "incompatibilities": [
    "conflicting_mod_id"
  ],
  "extension_points": [
    "gameplay.stamina",
    "assets.texture"
  ],
  "permissions": [
    "asset_override"
  ],
  "achievement_category": "Cosmetic",
  "achievement_restriction_reason": "",
  "gameplay_systems": [
    "textures"
  ],
  "entry_dll": "bin/MyMod.dll",
  "entry_class": "MyNamespace.MyModEntry"
}
```

### Field Definitions

| Field | Type | Required | Description |
|---|---|:---:|---|
| `id` | `string` | **Yes** | Unique identifier using alphanumeric characters, underscores, hyphens, and dots (`^[a-zA-Z0-9_\-\.]+$`). |
| `name` | `string` | **Yes** | Human-readable title displayed in the Mods menu. |
| `version` | `string` | **Yes** | Semantic version matching `vMAJOR.MINOR.PATCH` (e.g. `v1.0.0`). The engine automatically normalizes non-prefixed versions. |
| `license_id` | `string` | **Yes** | Official license identifier. Must be `"HZML"` (HOTELZERO Modding License). |
| `license_version` | `string` | **Yes** | Official license version string (e.g. `"1.0"`). |
| `min_api_version` | `string` | No | Minimum supported HOTELZERO Modding API version (default: `v1.0.0`). |
| `max_api_version` | `string` | No | Maximum supported API version. Leave empty for forward-compatibility. |
| `game_version` | `string` | No | Target game version string or `*` for all versions. |
| `description` | `string` | No | Explanation shown in the 2-second hover tooltip. Displays default localized empty text if omitted. |
| `author` | `string` | No | Author or studio attribution. |
| `icon` | `string` | No | Relative path inside the zip to a PNG image file. |
| `dependencies` | `object` | No | Key-value pairs of required mod IDs and their minimum SemVer versions. |
| `incompatibilities`| `array` | No | List of mod IDs that cannot be active concurrently. |
| `extension_points` | `array` | No | Extension points touched (e.g. `gameplay.stamina`, `gameplay.jump`, `levelgen.rooms`). |
| `permissions` | `array` | No | Required system capabilities (e.g. `asset_override`, `gameplay_hook`, `stamina.infinite`). |
| `achievement_category`| `string`| No | Author self-declaration (`Cosmetic`, `CompatibleContent`, `GameplayImpact`, `CheatOrTamper`). |
| `achievement_restriction_reason`| `string`| No | Explanatory note displayed when achievements are disqualified. |
| `gameplay_systems` | `array` | No | Specific game mechanics modified (e.g. `stamina`, `movement`, `combat`, `weapons`). |
| `entry_dll` | `string` | No | Relative path to compiled C# `.dll` entry point. |
| `entry_class` | `string` | No | Fully-qualified C# class name implementing `IModEntry` or hook interfaces. |

---

## 3. Versioning Specifications (SemVer)

HOTELZERO strictly enforces Semantic Versioning (SemVer 2.0.0):
- **Format**: `vMAJOR.MINOR.PATCH` (e.g. `v1.0.0`, `v2.4.12`).
- **Major**: Incremented for breaking changes or incompatible API overhauls.
- **Minor**: Incremented for backward-compatible new features.
- **Patch**: Incremented for backward-compatible bug fixes.

---

## 4. Archive Safety Rules

The HOTELZERO Mod Loader enforces strict security constraints during zip extraction:
- **Zip Slip Prevention**: Archives with paths containing `..` or absolute prefixes (e.g., `C:\` or `/etc/`) are rejected immediately.
- **Zip Bomb Safeguards**: Maximum file count is capped at 2,000 files; individual file size cannot exceed 100 MB; total uncompressed size cannot exceed 500 MB; compression ratios over 100:1 are aborted.
- **Atomic Extraction**: Mod archives are extracted into isolated directories under `user://Mods/Installed/<mod_id>/`.
