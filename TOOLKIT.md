# HOTELZERO Modding Toolkit (`hzmod`) Guide

The **HOTELZERO Modding Toolkit** (`hzmod`) is the official standalone command-line developer suite for authoring, compiling, validating, packaging, diagnosing, and testing C# mods for HOTELZERO without requiring access to the game's internal source code.

---

## 1. System Requirements

- **Runtime**: [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or higher.
- **Operating System**: Windows 10/11 (x64) or Linux (x64).
- **Game Engine**: [Godot Engine 4.7+](https://godotengine.org/download) (.NET / C# Edition).

---

## 2. Installation & Executable Setup

The toolkit is distributed pre-compiled in the `tools/` folder with native single-file binaries:

```text
tools/
├── hzmod.exe       # Standalone native executable for Windows x64
├── hzmod.cmd       # Windows Command Prompt / PowerShell wrapper
├── hzmod           # Standalone native binary for Linux x64
├── hzmod.sh        # Linux / macOS shell script launcher
└── HOTELZERO-Modding-Toolkit/  # Toolkit C# source code
```

---

### Option A: Running from Local Folder

You can invoke `hzmod` directly using its path:

* **Windows**:
  ```powershell
  .\tools\hzmod.exe <command> [options]
  ```
* **Linux**:
  ```bash
  chmod +x tools/hzmod tools/hzmod.sh
  ./tools/hzmod <command> [options]
  ```

---

### Option B: Configuring Environment Variables (`PATH`) — Recommended

Adding the `tools` directory to your system `PATH` allows you to run `hzmod` from any terminal or directory.

#### On Windows:

**Method 1: PowerShell Command (Fastest)**
Open PowerShell as your current user and run:
```powershell
# Set $ToolsPath to the absolute path of your tools folder:
$ToolsPath = "D:\Projetos\Godot\HOTELZERO\HOTELZERO_Modding\tools"
[Environment]::SetEnvironmentVariable(
    "Path",
    [Environment]::GetEnvironmentVariable("Path", [EnvironmentVariableTarget]::User) + ";$ToolsPath",
    [EnvironmentVariableTarget]::User
)
```
*Restart your terminal or IDE for the change to take effect.*

**Method 2: System Properties GUI**
1. Press `Win + R`, type `sysdm.cpl`, and hit **Enter**.
2. Select the **Advanced** tab and click **Environment Variables**.
3. Under **User variables**, select `Path` and click **Edit**.
4. Click **New** and enter the absolute path to your `tools/` folder (e.g. `D:\HOTELZERO_Modding\tools`).
5. Click **OK** on all windows and reopen your terminal.
6. Verify by running `hzmod --help`.

#### On Linux:

1. Ensure the binaries have execute permissions:
   ```bash
   chmod +x /path/to/HOTELZERO_Modding/tools/hzmod
   chmod +x /path/to/HOTELZERO_Modding/tools/hzmod.sh
   ```
2. Open your shell configuration (`~/.bashrc` or `~/.zshrc`):
   ```bash
   nano ~/.bashrc
   ```
3. Add the following line at the end (adjusting the path to your actual directory):
   ```bash
   export PATH="$PATH:/path/to/HOTELZERO_Modding/tools"
   ```
4. Apply the updated configuration:
   ```bash
   source ~/.bashrc
   ```
5. Verify by running `hzmod --help`.

---

### Option C: Running from Source (`dotnet run`)

If you want to run the toolkit directly from source or compile it for non-x64 architectures (such as ARM64):
```bash
dotnet run --project tools/HOTELZERO-Modding-Toolkit/HotelZero.Modding.Toolkit.csproj -- <command> [options]
```

---

## 3. Quick Command Cheat Sheet: Create, Debug & Build

Here is the ready-to-use command flow for authoring, testing, and shipping mods with `hzmod`:

### ⚡ Full Cycle in 4 Commands (Ciclo Rápido)
```bash
# 1. Create / Criar (scaffold a new mod project)
hzmod new MyAwesomeMod --id my_awesome_mod --author "YourName" --template gameplay

# 2. Compile & Install / Instalar (builds, packages, and deploys directly to user://Mods/)
hzmod install ./my_awesome_mod

# 3. Debug & Logs / Debugar (streams real-time in-game engine logs filtered for your mod)
hzmod logs --mod my_awesome_mod --level INFO

# 4. Release Build & Pack / Buildar (creates optimized .zip ready for distribution)
hzmod pack ./my_awesome_mod --output ./dist/MyAwesomeMod_v1.0.0.zip
```

---

### Step-by-Step Developer Workflows

#### 🛠️ 1. Creating a New Mod (`hzmod new`)
```bash
# Gameplay mod (movement, stamina, combat hooks, custom items & synergies)
hzmod new SuperSpeedster --id super_speedster --author "DevName" --template gameplay

# Tools & HUD mod (chat commands with autocomplete, custom input actions, mod settings UI)
hzmod new DevRadarHUD --id dev_radar_hud --author "DevName" --template tools
```

#### 🔍 2. Debugging & Testing (`hzmod build`, `install`, `logs`, `diag`)
```bash
# Compile with debug symbols and line-numbered error reports
hzmod build ./my_awesome_mod --debug

# Fast install into the local game folder (invalidates cache for hot-reloading)
hzmod install ./my_awesome_mod

# Stream live engine logs while playing
hzmod logs --mod my_awesome_mod

# Filter logs by errors only
hzmod logs --level ERROR

# Inspect engine diagnostics (installed archives, active settings, input bindings)
hzmod diag
```
> [!TIP]
> **Live Breakpoints in Visual Studio / VS Code / Rider:**
> After running `hzmod install ./my_awesome_mod`, press **F5** in Godot Engine 4.7+ (.NET edition). In your IDE, use **Attach to Process** and select `HOTELZERO`. Breakpoints inside your `ModEntry.cs` or hooks will pause execution in real time!

#### 📦 3. Building & Packaging for Release (`hzmod validate`, `pack`)
```bash
# 1. Validate manifest schema, HZML v1.0 license compliance, and SemVer
hzmod validate ./my_awesome_mod

# 2. Check if mod keeps achievements enabled or triggers the DangerIcon
hzmod check-achievements ./my_awesome_mod

# 3. Compile optimized release binaries
hzmod build ./my_awesome_mod --release

# 4. Create the final release .zip package for Steam Workshop or GitHub releases
hzmod pack ./my_awesome_mod --output ./dist/MyAwesomeMod_v1.0.0.zip
```

---

## 4. Command Reference

| Command | Syntax | Description |
|---|---|---|
| `detect` | `hzmod detect [--game-path <path>]` | Discovers the game installation, game version, and active mod directory. |
| `new` | `hzmod new <Name> [--id <id>] [--author <name>] [--template <gameplay\|tools>]` | Scaffolds a complete, compilable mod project from official templates. |
| `validate` | `hzmod validate [path]` | Validates `mod.json`, checks required files, SemVer syntax, and anti-tamper classification. |
| `build` | `hzmod build [path] [--release\|--debug]` | Compiles the mod's C# project using `dotnet build` with compiler error line reporting. |
| `pack` | `hzmod pack [path] [--output <archive.zip>]` | Compiles and packages the mod into an official `.zip` ready for distribution. |
| `install` | `hzmod install [path] [--game-path <path>]` | Compiles, packages, and deploys the mod directly into `user://Mods/`, invalidating cache. |
| `check-achievements` | `hzmod check-achievements [path]` | Evaluates manifest permissions and capabilities to predict achievement classification. |
| `diag` | `hzmod diag [--game-path <path>]` | Prints real-time diagnostics: installed mods, session persistence snapshot, input bindings. |
| `logs` | `hzmod logs [--level <INFO\|WARN\|ERROR>] [--mod <id>]` | Tails and filters the official `modding.log` file with severity and mod ID filters. |
| `test` | `hzmod test` | Runs the automated test suite verifying all toolkit subsystems and sample mods. |

---

## 4. In-Depth Command Usage with Examples

### 4.1. Detecting Installation (`detect`)

Probes well-known paths (Steam library, Godot user data) or an explicit folder:
```bash
hzmod detect
```

Output:
```text
HOTELZERO installation detected at: 'D:\Projetos\Godot\HOTELZERO'
  API Version: 1.0.0
  Engine Target: Godot 4.7+ (.NET 8)
  Mods Folder: %APPDATA%\Godot\app_userdata\HOTELZERO\Mods
```

To specify a custom path:
```bash
hzmod detect --game-path "D:\Games\HOTELZERO"
```

---

### 4.2. Scaffolding a New Mod (`new`)

Creates a complete project configured with the official **HZML v1.0** license:

```bash
hzmod new SuperLantern --id super_lantern --author "Alice" --template gameplay
```

Available templates:
- `gameplay`: Includes `IJumpHook`, `ICombatHook`, custom items, and narrative events.
- `tools`: Includes chat commands with autocomplete, custom input actions (`InputMap`), and settings.

Generated folder structure:
```text
super_lantern/
├── mod.json               # Manifest metadata pre-configured with HZML v1.0
├── LICENSE.txt            # Official HOTELZERO Modding License
├── super_lantern.csproj   # C# project referencing HotelZero.ModAPI.dll
├── README.md              # Project documentation
├── icon.png               # Default mod icon
└── src/
    └── ModEntry.cs        # Main C# lifecycle logic (IMod)
```

---

### 4.3. Validating Project Integrity (`validate`)

Performs security, schema, and SemVer checks on your mod:

```bash
hzmod validate ./super_lantern
```

Validation checks include:
1. Manifest syntax and schema compliance (`mod.json`).
2. Inclusion of required `LICENSE.txt` (HZML v1.0).
3. Semantic Versioning format (e.g., `1.0.0` or `v1.0.0`).
4. Verification that `entry_dll` and `entry_class` match project output.
5. Permitted API capabilities and permissions check.

---

### 4.4. Compiling the Assembly (`build`)

Compiles the C# source code against the bundled `HotelZero.ModAPI.dll`:

```bash
# Debug build (default)
hzmod build ./super_lantern

# Release build with optimizations
hzmod build ./super_lantern --release
```

Output is generated into `super_lantern/assemblies/super_lantern.dll`.

---

### 4.5. Packaging for Distribution (`pack`)

Builds the mod and packages it into a release-ready `.zip`:

```bash
hzmod pack ./super_lantern
```

To specify a custom output filename or path:
```bash
hzmod pack ./super_lantern --output ./dist/SuperLantern_v1.0.0.zip
```

---

### 4.6. Fast Installation for Testing (`install`)

Combines validation, compilation, packaging, and deployment into a single command:

```bash
hzmod install ./super_lantern
```

What `install` performs:
1. Validates the project structure.
2. Compiles `super_lantern.csproj`.
3. Packages `super_lantern.zip`.
4. Copies the archive to `user://Mods/SuperLantern.zip`:
   - **Windows**: `%APPDATA%\Godot\app_userdata\HOTELZERO\Mods\SuperLantern.zip`
   - **Linux**: `~/.local/share/godot/app_userdata/HOTELZERO/Mods/SuperLantern.zip`
5. Removes stale cache in `user://Mods/Installed/super_lantern/` ensuring immediate reload upon launching the game.

---

### 4.7. Checking Achievement Compatibility (`check-achievements`)

Predicts how the engine's anti-tamper system will classify your mod:

```bash
hzmod check-achievements ./super_lantern
```

Example output:
```text
Achievement Eligibility Evaluation for: 'Super Lantern'
  - Observed Category: CompatibleContent
  - Achievement Status: ELIGIBLE (No DangerIcon)
  - Details: Mod registers diagnostic commands and input actions without altering core survival physics.
```

If the mod alters player damage or jump heights:
```text
Achievement Eligibility Evaluation for: 'Kinetic Double Jump'
  - Observed Category: GameplayImpact
  - Achievement Status: DISQUALIFIED (DangerIcon visible)
  - Justification: Mod modifies player jump mechanics or survival balance.
```

---

### 4.8. Inspecting Engine Diagnostics (`diag`)

Displays the current state of installed mods, session snapshots, and metadata:

```bash
hzmod diag
```

Output shows:
- Installed mod archives and unpack status.
- Enabled/disabled mod states.
- Active mod settings file.
- Custom input action bindings.
- Active world persistence snapshots.

---

### 4.9. Real-Time Log Streaming (`logs`)

Streams the official engine modding log (`user://Mods/logs/modding.log`):

```bash
# Stream all log entries
hzmod logs

# Filter by error level
hzmod logs --level ERROR

# Filter by specific mod ID
hzmod logs --mod super_lantern
```

---

## 5. In-Game Developer Console (`/dev`)

When launching the game with `--dev-console` or running in a Godot debug build, use the in-game chat (`T` or `Enter`) to run developer commands:

- `/dev mods`: Lists all loaded mods, versions, and assembly types.
- `/dev commands`: Inspects all registered chat commands and autocomplete providers.
- `/dev inputs`: Displays active custom InputMap actions and keybindings.
- `/dev achievements`: Shows current session achievement eligibility and exact disqualification reasons.
- `/dev snapshot`: Inspects active world snapshot metadata and world-altering mod flags.
- `/dev autocomplete <query>`: Tests autocomplete suggestion providers for the given query.

---

## 6. IDE Debugging Workflow (Godot 4.7+ & C#)

To attach a debugger to your mod while running inside Godot:

1. Open your mod folder in **Visual Studio**, **VS Code** (with C# Dev Kit extension), or **JetBrains Rider**.
2. Build your mod using `hzmod build ./my_mod --debug` and install it with `hzmod install ./my_mod`.
3. Launch the game from **Godot Engine 4.7+ (.NET Edition)** (press `F5`).
4. In your IDE, select **Attach to Process** and choose `HOTELZERO` (or `Godot_v4.7...`).
5. Set breakpoints inside your `ModEntry.cs` or hook methods. When triggered in-game, execution will pause at your breakpoint.

## v1.3.1 run compatibility

The validator rejects reserved save mutation and admission permissions. Build against the included `lib/HotelZero.ModAPI.dll`; use `context.Runs` for read-only status. The source project at `sdk/HotelZero.ModAPI/` also builds outside the game checkout. See [Run Sessions](RUN_SESSIONS.md).
