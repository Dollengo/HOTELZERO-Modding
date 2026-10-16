# Getting Started: Creating Your First Mod

This tutorial walks you through creating, configuring, packaging, and installing your first mod for **HOTELZERO**.

---

## 1. Prerequisites

- A text editor (VS Code, Notepad++, Rider, etc.)
- A standard `.zip` compression tool (7-Zip, WinRAR, or Windows built-in zip)
- An installed copy of HOTELZERO
- (Optional, for DLL/code mods) .NET 8 SDK and C# compiler

---

## 2. Choosing Your Mod Type

There are two primary categories of mods in HOTELZERO:

1. **Content & Asset Mods** (`Cosmetic` / `CompatibleContent`):
   - Replace textures, sounds, models, or UI themes.
   - Requires no compiled code.
   - Leaves Achievements **fully enabled**.

2. **Gameplay Hook Mods** (`GameplayImpact` / `CheatOrTamper`):
   - Alter player mechanics, enemy behavior, or level generation.
   - Uses C# class libraries (`.dll`) implementing public hook interfaces (`IGameplayHook`).
   - May trigger the `DangerIcon` and disable achievements if competitive or survival balance is altered.

---

## 3. Step-by-Step: Creating a Cosmetic Mod

### Step 3.1: Create a Workspace Folder
Create a temporary working folder on your desktop, e.g., `MyFirstMod/`.

### Step 3.2: Create the Manifest (`mod.json`)
Inside `MyFirstMod/`, create a file named `mod.json` with UTF-8 encoding:

```json
{
  "id": "my_first_mod",
  "name": "My First Custom Mod",
  "version": "v1.0.0",
  "min_api_version": "v1.0.0",
  "game_version": "*",
  "description": "My first cosmetic visual overhaul for HOTELZERO corridors.",
  "author": "YourName",
  "icon": "icon.png",
  "achievement_category": "Cosmetic",
  "permissions": [
    "asset_override",
    "ui"
  ],
  "gameplay_systems": [
    "textures"
  ],
  "extension_points": [
    "assets.texture"
  ]
}
```

### Step 3.3: Add an Icon
Place a PNG image (e.g. 64x64 or 128x128 pixels) named `icon.png` in the folder. If you do not provide an icon, the game will automatically use the built-in default icon without errors.

### Step 3.4: Package as `.zip`
Select all items *inside* `MyFirstMod/` (including `mod.json` and `icon.png`) and compress them into a `.zip` archive named `MyFirstMod.zip`.

> **Important**: Do not zip the parent folder itself. The root of the `.zip` archive must directly contain `mod.json`.

---

## 4. Installing the Mod

1. Open your HOTELZERO user mods folder:
   - **Windows**: Press `Win + R`, paste `%APPDATA%\Godot\app_userdata\HOTELZERO\Mods`, and press Enter.
2. Drag and drop `MyFirstMod.zip` into the `Mods` folder.
3. Launch HOTELZERO.

---

## 5. Activating and Verifying in the UI

1. On the Main Menu, navigate to **Mods**.
2. Notice your mod appears in the list with its name, version `v1.0.0`, and custom icon.
3. The checkbox starts active by default.
4. Hover over the item with your mouse (or select it with gamepad) and wait 2 seconds: your custom description will smoothly fade in below the item!
5. Because your mod is purely cosmetic, the `DangerIcon` is not displayed, and achievements remain fully active.

---

## 6. Next Steps
- Learn how to structure complex packages in [MOD_STRUCTURE.md](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/MOD_STRUCTURE.md).
- Explore gameplay hook programming in [GAMEPLAY_MODDING.md](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/GAMEPLAY_MODDING.md).
