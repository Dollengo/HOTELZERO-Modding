# HOTELZERO Modding Toolkit (`hzmod`) Guide

The **HOTELZERO Modding Toolkit** (`hzmod`) is the official standalone command-line developer suite for authoring, compiling, validating, packaging, diagnosing, and testing C# mods for HOTELZERO without requiring access to the game's private source code.

---

## 1. System Requirements & Installation

- **Runtime**: [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or higher.
- **Operating System**: Windows 10/11, Linux (x64), or macOS (Apple Silicon/Intel).
- **Game Engine**: Godot Engine 4.x with .NET (C#) support.

### Running `hzmod` Directly (Recommended)
You can invoke the CLI toolkit directly from anywhere within the repository without building or setting up aliases first:
```bash
dotnet run --project HOTELZERO_Modding/tools/HOTELZERO-Modding-Toolkit/HotelZero.Modding.Toolkit.csproj -- <command> [options]
```

### Or Building a Standalone Executable
Navigate to `HOTELZERO_Modding/tools/HOTELZERO-Modding-Toolkit/` and run:
```bash
dotnet build HotelZero.Modding.Toolkit.csproj -c Release
```
This produces `bin/Release/net8.0/hzmod.dll` (or `hzmod.exe` on Windows).

You can alias `hzmod` in your terminal:
```bash
# Windows PowerShell (alias to toolkit binary)
Set-Alias hzmod "%USERPROFILE%\path\to\HOTELZERO_Modding\tools\HOTELZERO-Modding-Toolkit\bin\Release\net8.0\hzmod.exe"

# Bash / Zsh
alias hzmod="dotnet /path/to/HOTELZERO_Modding/tools/HOTELZERO-Modding-Toolkit/bin/Release/net8.0/hzmod.dll"
```

---

## 2. Command Reference

| Command | Syntax | Description |
|---|---|---|
| `detect` | `hzmod detect [--game-path <path>]` | Locates and validates the local HOTELZERO installation, game version, and mod directory. |
| `new` | `hzmod new <Name> [--id <id>] [--author <name>] [--template <gameplay\|tools>]` | Generates a compilable, ready-to-build mod project from official templates. |
| `validate` | `hzmod validate [path]` | Validates `mod.json`, checks required files, SemVer syntax, and anti-tamper classification. |
| `build` | `hzmod build [path] [--release\|--debug]` | Compiles the mod's C# project using `dotnet build` with compiler error line reporting. |
| `pack` | `hzmod pack [path] [--output <archive.zip>]` | Compiles and packages the mod into an official `.zip` ready for distribution. |
| `install` | `hzmod install [path] [--game-path <path>]` | Compiles, packages, and deploys the mod directly into `user://Mods/`, invalidating cache. |
| `diag` | `hzmod diag [--game-path <path>]` | Prints real-time diagnostics: installed mods, session persistence snapshot, input bindings. |
| `logs` | `hzmod logs [--level <INFO\|WARN\|ERROR>] [--mod <id>]` | Tails and filters the official `modding.log` file with severity and mod ID filters. |
| `check-achievements` | `hzmod check-achievements [path]` | Evaluates manifest permissions and capabilities to predict achievement classification. |
| `test` | `hzmod test` | Runs the automated test suite verifying all toolkit subsystems and sample mods. |

---

## 3. Detecting HOTELZERO Installation

The toolkit automatically discovers the game by probing well-known directories:
```bash
hzmod detect
```
Output:
```text
HOTELZERO installation detected at: 'D:\Games\HOTELZERO'
  Game Version: 0.2.5.0
  API Version: 1.0.0
  Mods Folder: %APPDATA%\Godot\app_userdata\HOTELZERO\Mods
```

If your installation is in a custom folder:
```bash
hzmod detect --game-path "D:\Games\HOTELZERO"
```

---

## 4. Creating a New Mod Project

To scaffold a complete, compilable mod:
```bash
hzmod new SuperLantern --id super_lantern --author "Alice" --template gameplay
```
This generates:
```text
super_lantern/
├── mod.json
├── super_lantern.csproj
├── README.md
├── icon.png
├── src/
│   └── ModEntry.cs
└── assemblies/
```

The generated project is immediately compilable out of the box against `HotelZero.ModAPI.dll`.

---

## 5. Development Workflow: Build, Pack, & Install

### Step 1: Validate Project
```bash
hzmod validate ./super_lantern
```
Verifies required fields, SemVer format, entry DLL configuration, and anti-tamper permissions.

### Step 2: Compile C# Assembly
```bash
hzmod build ./super_lantern
```
Compiles `src/*.cs` and outputs `assemblies/super_lantern.dll`.

### Step 3: Fast Install for Testing
```bash
hzmod install ./super_lantern
```
This single command:
1. Validates the project.
2. Compiles `super_lantern.csproj`.
3. Packages `super_lantern.zip`.
4. Copies the archive to `user://Mods/SuperLantern.zip`.
5. Removes any cached extraction in `user://Mods/Installed/super_lantern/` so the game unpacks the fresh build.

---

## 6. In-Game Developer Console (`/dev`)

HOTELZERO features a privileged in-game diagnostic console activated when launching with `--dev-console` or running in a debug development build:

In chat (press `T` or Enter):
- `/dev mods`: Lists all loaded mods, versions, states, and entrypoint types.
- `/dev commands`: Lists registered mod commands and parameter syntax hints.
- `/dev inputs`: Inspects registered custom input actions, current keybindings, and gamepad buttons.
- `/dev achievements`: Displays current session achievement eligibility and exact disqualification reasons.
- `/dev snapshot`: Inspects active world snapshot metadata and world-altering mod flags.
- `/dev autocomplete <query>`: Tests autocomplete suggestion providers for the given query.

---

## 7. Verifying Achievement Eligibility

Before releasing a mod, evaluate how the engine's integrity system will classify it:
```bash
hzmod check-achievements ./super_lantern
```
Output for a gameplay mod:
```text
Achievement Eligibility Evaluation for: 'Super Lantern'
  - Observed Category: GameplayImpact
  - Achievement Status: DISQUALIFIED (DangerIcon visible)
  - Official Justification: Mod modifies player survival mechanics or balance.
```

---

## 8. Automated Testing

Run the toolkit's test suite at any time to verify system integrity:
```bash
hzmod test
```
Verifies game detection, project templating, compilation, ZIP packaging, official sample validation, and anti-tamper detection.
