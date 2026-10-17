# Getting Started: Creating Your First HOTELZERO Mod

Welcome to the beginner's guide for creating, building, and installing mods for **HOTELZERO**.

This tutorial walks you through everything you need to know to scaffold a simple, working mod template, customize its behavior, and test it immediately by running the game directly from the **Godot Engine Editor**.

---

## 1. Prerequisites

Before you start, make sure you have:
1. **.NET 8.0 SDK** installed ([Download .NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)).
2. **Godot Engine 4.x** with .NET (C#) support.
3. The **HOTELZERO** project repository open on your computer.

---

## 2. Recommended Method: Using the HOTELZERO Modding Toolkit (`hzmod`)

The fastest and most reliable way to start modding is with the official **HOTELZERO Modding Toolkit CLI**. It automatically configures dependencies, generates compliant manifests with the official **HZML** license, and compiles and deploys your mod directly to Godot's mod directory in a single command.

### How to Run the Toolkit CLI

From a terminal in the root directory of the HOTELZERO repository, you can invoke the toolkit directly with:

```powershell
# Windows PowerShell
dotnet run --project HOTELZERO_Modding/tools/HOTELZERO-Modding-Toolkit/HotelZero.Modding.Toolkit.csproj -- <command> [options]
```

*(Optional Tip: You can alias this command to `hzmod` in your terminal for faster typing)*:
```powershell
Set-Alias hzmod "dotnet run --project D:\Projetos\Godot\HOTELZERO\HOTELZERO_Modding\tools\HOTELZERO-Modding-Toolkit\HotelZero.Modding.Toolkit.csproj --"
```

---

### Step 1: Scaffold a New Mod Template

To create a brand-new, ready-to-compile mod project:

```powershell
dotnet run --project HOTELZERO_Modding/tools/HOTELZERO-Modding-Toolkit/HotelZero.Modding.Toolkit.csproj -- new MyFirstMod --id my_first_mod --author "YourName" --template gameplay
```

This immediately creates a `my_first_mod/` directory with the following structure:

```text
my_first_mod/
├── mod.json               # Manifest metadata pre-configured with HZML v1.0
├── LICENSE.txt            # Official HOTELZERO Modding License (required)
├── my_first_mod.csproj    # C# project referencing HotelZero.ModAPI.dll
├── README.md              # Project documentation
├── icon.png               # Default mod icon
└── src/
    └── ModEntry.cs        # Main C# lifecycle logic (IMod)
```

---

### Step 2: Understanding the Template Files

1. **`mod.json`**:
   The manifest file identifies your mod to the engine:
   ```json
   {
     "id": "my_first_mod",
     "name": "MyFirstMod",
     "version": "1.0.0",
     "min_api_version": "1.0.0",
     "game_version": "0.1.*",
     "description": "Custom mod created with the HOTELZERO Modding Toolkit.",
     "author": "YourName",
     "icon": "icon.png",
     "entry_dll": "assemblies/my_first_mod.dll",
     "entry_class": "my_first_mod.ModEntry",
     "license_id": "HZML",
     "license_version": "1.0",
     "achievement_category": "GameplayImpact"
   }
   ```
   > **Important**: All HOTELZERO mods must specify `"license_id": "HZML"` and `"license_version": "1.0"`.

2. **`LICENSE.txt`**:
   Contains the full terms of the official HOTELZERO Modding License (HZML v1.0). The toolkit automatically copies this file into your mod folder.

3. **`src/ModEntry.cs`**:
   The entry point implementing `IMod`. The generated file looks like this:
   ```csharp
   using HotelZero.Modding;

   namespace my_first_mod
   {
       public class ModEntry : IMod
       {
           private IModContext _context;

           public void OnLoad(IModContext context)
           {
               _context = context;
               _context.Logger.Info("MyFirstMod initialized successfully!");

               // Register a chat command: /hello
               var cmd = new ModCommand
               {
                   Name = "hello",
                   Description = "Greeting command from MyFirstMod.",
                   Category = "General",
                   ModId = context.Manifest.Id,
                   Handler = (ctx) =>
                   {
                       string caller = ctx.GetArg(0, "Survivor");
                       ctx.SendReply($"[MyFirstMod] Welcome to HOTELZERO, {caller}!");
                       return true;
                   }
               };
               context.Commands.RegisterCommand(cmd);
           }

           public void OnUnload()
           {
               _context?.Commands.UnregisterCommandsForMod(_context.Manifest.Id);
           }
       }
   }
   ```

---

### Step 3: Install the Mod Directly into the Game

The toolkit has a built-in `install` command that performs all compilation, packaging, and staging automatically:

```powershell
dotnet run --project HOTELZERO_Modding/tools/HOTELZERO-Modding-Toolkit/HotelZero.Modding.Toolkit.csproj -- install ./my_first_mod
```

This single command:
1. **Validates** `mod.json` syntax and HZML license presence.
2. **Compiles** your C# code into `assemblies/my_first_mod.dll`.
3. **Packages** everything into `my_first_mod.zip`.
4. **Installs** the `.zip` directly into Godot's user mods directory:
   - **Windows**: `%APPDATA%\Godot\app_userdata\HOTELZERO\Mods\MyFirstMod.zip`
   - **Linux**: `~/.local/share/godot/app_userdata/HOTELZERO/Mods/MyFirstMod.zip`
5. Clears any stale cache so the game recognizes your changes immediately.

---

### Step 4: Testing Your Mod Inside Godot

1. Open the project in the **Godot Editor**.
2. Press **F5** (or click the **Play** button in the top-right corner) to run the game.
3. In the Main Menu, click **MODS**:
   - You will see **MyFirstMod** listed with its checkmark enabled.
   - Hovering over the item or selecting it reveals the description and author details.
4. Start a game match.
5. Press **`T`** or **`Enter`** to open the in-game chat, type:
   ```text
   /hello Explorer
   ```
6. Press Enter. The chat will immediately reply:
   ```text
   [MyFirstMod] Welcome to HOTELZERO, Explorer!
   ```

You have now created, compiled, and verified your first C# gameplay mod!

---

## 3. Alternative: Manual Creation (Asset / Pure Cosmetic Mods)

If you are only creating a texture replacement, audio mod, or cosmetic overhaul that doesn't need C# code:

1. Create a workspace folder: `MyCosmeticMod/`.
2. Add your custom textures or audio under an `assets/` subfolder.
3. Copy `HOTELZERO_Modding/LICENSE_HZML.txt` into your folder and name it `LICENSE.txt`.
4. Create `mod.json`:
   ```json
   {
     "id": "my_cosmetic_mod",
     "name": "My Cosmetic Overhaul",
     "version": "1.0.0",
     "license_id": "HZML",
     "license_version": "1.0",
     "author": "YourName",
     "description": "Custom visual corridor overhaul.",
     "achievement_category": "Cosmetic"
   }
   ```
5. Compress the contents of `MyCosmeticMod/` into `MyCosmeticMod.zip`.
6. Copy `MyCosmeticMod.zip` to:
   - `%APPDATA%\Godot\app_userdata\HOTELZERO\Mods\`
7. Launch the game in Godot (F5) to test. Pure cosmetic mods leave Steam achievements **fully enabled**.

---

## 4. Next Steps & Advanced Topics

Now that you know how to create and install mods, explore the advanced features of the HOTELZERO Modding API:

- [Custom Mod Settings UI](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/MOD_SETTINGS.md): Add interactive checkboxes, sliders (with min/max clamps), and text boxes to the in-game mod menu.
- [Graphics Modding API](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/GRAPHICS_MODDING.md): Customize ACES tone mapping, bloom, exposure, and atmospheric volumetric fog.
- [Chat Commands & Autocomplete](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/CHAT_COMMANDS.md): Build multi-parameter contextual chat commands with argument suggestions.
- [Gameplay Modding](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/GAMEPLAY_MODDING.md): Hook into player jumping, stamina depletion, locomotion, and enemy AI.
- [Steam Workshop](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/STEAM_WORKSHOP.md): Publish your creation to the Steam Workshop using the toolkit.
