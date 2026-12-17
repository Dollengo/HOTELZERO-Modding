# Getting Started: Creating Your First HOTELZERO Mod

Welcome to the official beginner's guide for creating, building, installing, and testing mods for **HOTELZERO**.

This tutorial walks you through everything you need to know to scaffold a simple, working mod template, customize its behavior, and test it immediately by running the game directly with **Godot Engine 4.7+**.

---

## 1. Prerequisites

Before you start, make sure you have the following installed on your system:

1. **.NET 10 SDK** or higher:
   - [Download .NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
   - Verify installation in your terminal: `dotnet --version` (should report `10.0.xxx` with the .NET 10 SDK).
2. **Godot Engine 4.7+** (.NET / C# Edition):
   - [Download Godot Engine](https://godotengine.org/download)
   - *Important*: Be sure to download the **.NET (C#) build** of Godot Engine (not the standard GDScript-only build).
3. The **HOTELZERO Modding SDK** or project repository extracted on your computer.

---

## 2. Setting Up the Modding Toolkit CLI (`hzmod`)

The **HOTELZERO Modding Toolkit** (`hzmod`) comes pre-compiled with standalone native executables for both **Windows** and **Linux** in the `tools/` folder.

```text
tools/
├── hzmod.exe       # Native standalone Windows x64 executable
├── hzmod.cmd       # Windows Command / PowerShell wrapper
├── hzmod           # Native standalone Linux x64 binary
├── hzmod.sh        # Linux / macOS shell launcher script
└── HOTELZERO-Modding-Toolkit/  # C# source code (optional / extensible)
```

### Option A: Run Directly from the Tools Folder

You can run the executable directly using its relative path:

* **Windows (Command Prompt / PowerShell)**:
  ```powershell
  .\tools\hzmod.exe --help
  ```
* **Linux / macOS**:
  ```bash
  # Ensure execution permission is granted
  chmod +x tools/hzmod tools/hzmod.sh
  ./tools/hzmod --help
  ```

---

### Option B: Add to Environment Variables (`PATH`) — Recommended

Adding the `tools` directory to your system's `PATH` environment variable allows you to run `hzmod` from any terminal or folder on your system.

#### On Windows:

**Method 1: PowerShell (Fastest)**
Open PowerShell as your current user and run:
```powershell
# Replace D:\HOTELZERO_Modding\tools with your actual absolute path
$ToolsPath = "D:\Projetos\Godot\HOTELZERO\HOTELZERO_Modding\tools"
[Environment]::SetEnvironmentVariable("Path", [Environment]::GetEnvironmentVariable("Path", [EnvironmentVariableTarget]::User) + ";$ToolsPath", [EnvironmentVariableTarget]::User)
```
*Note: Restart your terminal or VS Code window for the new PATH to take effect.*

**Method 2: Windows Graphical Interface (GUI)**
1. Press `Win + R`, type `sysdm.cpl`, and press **Enter** (opens System Properties).
2. Select the **Advanced** tab and click **Environment Variables...**.
3. Under **User variables for <YourUsername>**, select `Path` and click **Edit...**.
4. Click **New** and paste the full directory path to your `tools/` folder (e.g. `D:\HOTELZERO_Modding\tools`).
5. Click **OK** on all dialogs, then restart your terminal.
6. Verify by running:
   ```cmd
   hzmod --help
   ```

#### On Linux:

1. Grant execute permissions to the binaries:
   ```bash
   chmod +x /path/to/HOTELZERO_Modding/tools/hzmod
   chmod +x /path/to/HOTELZERO_Modding/tools/hzmod.sh
   ```
2. Open your shell configuration file (`~/.bashrc` or `~/.zshrc`):
   ```bash
   nano ~/.bashrc
   ```
3. Append this line at the bottom (replace with your actual folder path):
   ```bash
   export PATH="$PATH:/path/to/HOTELZERO_Modding/tools"
   ```
4. Reload your shell configuration:
   ```bash
   source ~/.bashrc
   ```
5. Verify by running:
   ```bash
   hzmod --help
   ```

---

## 3. Quick Commands Cheat Sheet: Create, Debug & Build

If you want the ready-to-run terminal commands right away, use this 4-step workflow:

```bash
# 1. CRIAR (Scaffold a new mod from an official template)
hzmod new MyMod --id my_mod --author "YourName" --template gameplay

# 2. DEBUGAR & TESTAR (Compile, package and auto-install into user://Mods/)
hzmod install ./my_mod

# 3. VER LOGS EM TEMPO REAL (Stream live logs filtered for your mod)
hzmod logs --mod my_mod --level INFO

# 4. BUILDAR & LANÇAR (Validate and package a release-ready .zip)
hzmod validate ./my_mod
hzmod build ./my_mod --release
hzmod pack ./my_mod --output ./dist/MyMod_v1.0.0.zip
```

---

## 4. Step-by-Step Tutorial: Creating Your First Mod

Follow these steps to create, build, install, and test your first C# gameplay mod.

### Step 1: Detect Your Installation

Run the detect command to verify that the toolkit recognizes your HOTELZERO setup:

```bash
hzmod detect
```

Output:
```text
HOTELZERO installation detected:
  API Version: 1.0.0
  Engine Target: Godot 4.7+ (.NET 8)
  Mods Folder: %APPDATA%\Godot\app_userdata\HOTELZERO\Mods
```

---

### Step 2: Scaffold a New Mod Template

Use the `new` command to create a brand-new, ready-to-compile project:

```bash
hzmod new MyFirstMod --id my_first_mod --author "YourName" --template gameplay
```

This creates a new folder named `my_first_mod/` with the official layout:

```text
my_first_mod/
├── mod.json               # Manifest metadata pre-configured with HZML v1.0
├── LICENSE.txt            # Official HOTELZERO Modding License (HZML)
├── my_first_mod.csproj    # .NET 8 C# project referencing HotelZero.ModAPI.dll
├── README.md              # Project documentation
├── icon.png               # Default 256x256 mod icon
└── src/
    └── ModEntry.cs        # Main C# lifecycle logic (IMod)
```

---

### Step 3: Inspect the Mod Code

Open `my_first_mod/src/ModEntry.cs`. The generated entrypoint implements `IMod`:

```csharp
using Godot;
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

            // Register a custom in-game chat command: /hello <name>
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
            _context?.Logger.Info("MyFirstMod unloaded.");
            _context?.Commands.UnregisterCommandsForMod(_context.Manifest.Id);
            _context = null;
        }
    }
}
```

---

### Step 4: Validate the Project

Before compiling, validate that your `mod.json` manifest satisfies all security and semantic versioning rules:

```bash
hzmod validate ./my_first_mod
```

Output:
```text
[OK] mod.json syntax valid.
[OK] License: HZML v1.0 compliant.
[OK] Version '1.0.0' conforms to SemVer.
[OK] Entry assembly configured correctly.
```

---

### Step 5: Build the C# Assembly

Compile your mod using the toolkit's build engine:

```bash
hzmod build ./my_first_mod
```

This invokes `dotnet build` using the bundled references, producing `assemblies/my_first_mod.dll`.

---

### Step 6: Package the Mod Archive

Package your mod into an official `.zip` ready for release or distribution:

```bash
hzmod pack ./my_first_mod
```

This produces `my_first_mod.zip` in the project root.

---

### Step 7: Fast Install for Testing

The `install` command automates validation, compilation, packaging, and staging into Godot's mod directory in a single step:

```bash
hzmod install ./my_first_mod
```

This automatically:
1. Validates the manifest and required license files.
2. Compiles `src/*.cs` into `assemblies/my_first_mod.dll`.
3. Creates `my_first_mod.zip`.
4. Copies the `.zip` directly into the engine's mods directory:
   - **Windows**: `%APPDATA%\Godot\app_userdata\HOTELZERO\Mods\MyFirstMod.zip`
   - **Linux**: `~/.local/share/godot/app_userdata/HOTELZERO/Mods/MyFirstMod.zip`
5. Clears any cached extraction in `Installed/my_first_mod/` so the game reloads fresh assemblies.

---

### Step 8: Testing and Debugging Inside Godot 4.7+

1. Open your project in the **Godot Engine 4.7+ (.NET build)**.
2. Press **F5** (or click the **Play** button in the top-right corner) to run the game.
3. In the Main Menu, click **MODS**:
   - You will see **MyFirstMod** listed with its checkbox enabled.
   - Hovering over the item reveals its description, author, and achievement status.
4. Start or join a game match.
5. Press **`T`** or **`Enter`** to open the chat window, type:
   ```text
   /hello Explorer
   ```
6. Press Enter. The chat will immediately reply:
   ```text
   [MyFirstMod] Welcome to HOTELZERO, Explorer!
   ```

---

## 4. Debugging & Log Inspection

If your mod encounters any runtime issue or error:

### Live Log Streaming (`hzmod logs`)
View real-time engine modding logs directly in your terminal:

```bash
# View all recent logs
hzmod logs

# Filter by error level
hzmod logs --level ERROR

# Filter by specific mod ID
hzmod logs --mod my_first_mod
```

### Diagnostic Command (`hzmod diag`)
Inspect the active mod staging folder, detected metadata, and persistence snapshots:

```bash
hzmod diag
```

### In-Game Diagnostic Console (`/dev`)
While running a debug build of the game, press Enter in chat to use privileged developer commands:
- `/dev mods`: Lists all loaded assemblies and their current lifecycle status.
- `/dev commands`: Inspects registered chat commands and autocomplete providers.
- `/dev inputs`: Displays active custom InputMap actions and keybindings.
- `/dev achievements`: Displays current achievement eligibility and reason codes.

---

## 5. Next Steps & Advanced Topics

Now that you have built and verified your first mod, explore the full capabilities of the HOTELZERO API:

- [Modding Toolkit Guide](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/TOOLKIT.md): In-depth reference for all `hzmod` commands, options, and workflows.
- [Chat Commands & Autocomplete](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/CHAT_COMMANDS.md): Build multi-parameter contextual chat commands with real-time argument suggestions.
- [Input Actions & Rebinding](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/INPUT_ACTIONS_AND_REBINDING.md): Register custom keyboard and gamepad actions in Godot's InputMap.
- [Custom Mod Settings UI](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/MOD_SETTINGS.md): Add interactive checkboxes, sliders, and color choices to the in-game mod options menu.
- [Gameplay Modding](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/GAMEPLAY_MODDING.md): Hook into double-jump physics, combat damage absorption, stamina depletion, and custom inventory items.
- [Maps & Procedural Generation](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/MAPS_AND_PROCEDURAL_GENERATION.md): Register custom rooms into procedural generation, style corridors, and theme elevators.
- [UI & Menu Customization](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/UI_AND_INPUT.md): Learn about menu customizers, anti-tamper protected nodes, and mod credits registration.
- [Steam Workshop Guide](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/STEAM_WORKSHOP.md): Learn how to upload and maintain your creations on the Steam Workshop.

---

## 6. Official Reference Example Mods

The SDK includes 5 fully-functional reference mods located in the `examples/` directory:

1. **`examples/HotelExpansionKit/`** — Complete demonstration of:
   - Example 1: Lobby Customization (`res://Scenes/hotel.tscn`).
   - Example 2: Corridors Customization (`res://Scenes/hotel_corridors.tscn`).
   - Example 3: Procedural Room Creation & Registration (`res://Scenes/room.tscn`).
   - Example 4: Outside Environment Customization (`res://Scenes/outside_enviroment.tscn`).
   - Example 5: Main Menu 3D Background Override (`res://Scenes/main_menu_bg.tscn`).
2. **`examples/UIAndElevatorExpansionKit/`** — Complete demonstration of:
   - Example 6: Main Menu Customization respecting the protected `Menu/DollengoLogo` button.
   - Example 7: Official Mod Credits Registration appended to the game's credits roll.
   - Example 8: HUD & Equipment / Pause Menu customizers with safe player telemetry (`PlayerHudState`).
   - Example 9: Official base elevator scene reuse and interaction triggers.
   - Example 10: Elevator visual variation and theming without distributing internal scripts.
3. **`examples/ModdingShowcase/`** — Gameplay hooks, double jump, shield absorption, custom consumable items, and narrative questlines.
4. **`examples/RetroHotel_Cosmetic/`** — CRT curvature, scanlines, live grain, and post-processing shaders.
5. **`examples/ModdingDeveloperToolsDemo/`** — Floating metrics HUD overlay (FPS, memory, frametime).

