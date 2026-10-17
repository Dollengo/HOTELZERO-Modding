# Modding API Changelog

All notable changes to the HOTELZERO Modding API, architecture, and documentation are documented here.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [v1.2.0] - 2026-10-17

### Added
- **Interactable Scenes, Text Panels & Dialogue Systems (`IModNpcService`)**:
  - Clarified architectural model: In HOTELZERO, NPCs are lightweight interactable scenes (a Godot scene containing a character, prop, or terminal visual paired with an interactable trigger/icon) that open text panels, dialogue trees, or mission boards upon interaction, rather than heavyweight autonomous AI classes.
  - Added `RegisterSimpleTextNpc` for rapid one-line registration of interactable scenes with text dialog panels.
  - Full branching dialogue trees (`ModDialogueTree`) with interactive choice buttons (`ModDialogueChoice`) that execute real C# actions (accept quests, give items, open panels).
  - Mission and Quest Board panels (`ModMissionPanelDefinition`) with objective tracking and interactive accept/turn-in buttons.
- **Interactive World & Trigger System (`IModInteractionService`)**:
  - Dynamic registration of 3D interactable objects, prompt texts, interaction radii, hold duration, and callbacks.
  - Utility factory to create and attach interactive `Area3D` nodes with collision shapes to any 3D node.
- **Scene Management, Transitions & Secret Rooms (`IModSceneService`)**:
  - Registration of custom Godot `.tscn` packed scenes exported from the Godot Editor.
  - Secret room system (`RegisterSecretRoom`) with procedural hidden wall triggers and chance modifiers.
  - Procedural room variation injection (`RegisterRoomVariation`) with weight-based procedural selection.
  - Scene transition manager with fade effects and scene history (`TransitionToScene`, `ReturnToPreviousScene`).
- **Godot 3D Node Factory (`IModEntityService`)**:
  - Safe programmatic instantiation of `Area3D`, `CollisionShape3D`, `Sprite3D`, `AnimatedSprite3D`, and packed scenes.
- **Custom Weapon & Firearm System (`IModWeaponService`)**:
  - Full weapon definitions (`ModWeaponDefinition`) with custom models, firing sounds, reload triggers, fire rates, base damage, and shop prices.
- **Multiplayer Modding Architecture (`IModMultiplayerService`)**:
  - Cross-peer network RPCs and custom packet channels (`RegisterPacketHandler`, `SendPacketToAll`).
  - Network state synchronization for custom NPCs and mission progress across clients and host.
- **High-Precision Achievement Integrity & Anti-Cheat Auditor**:
  - High-precision balance analysis: automatically detects and flags gameplay-breaking cheats (speedhacks, noclip/flight, infinite money, free shop items, free weapons, enemy slowdowns, one-hit kills, anti-tamper spoofing).
  - Preserves 100% achievement eligibility (`CompatibleContent` / `Cosmetic`) for custom 3D decor, narrative NPCs, interactive dialogues, quest boards, and decorative secret scenes.
- **Engine & UI Polish**:
  - Main Menu Mods Panel: Transparent glassmorphism background (`Mods/Panel`) preserves the live 3D hotel scene background.
  - Configurable sample mod auto-deployment in Godot debug/editor mode (`ModLoader.AutoDeployEditorSampleMods`, `HOTELZERO_ENABLE_SAMPLE_MODS`), disabled by default for clean Steam Workshop testing.

## [v1.1.1] - 2026-10-17

### Added
- **Precompiled Cross-Platform Modding Toolkit CLI (`hzmod`)**:
  - `tools/hzmod.exe`: Standalone precompiled 64-bit Windows CLI binary for scaffolding (`hzmod new`), building (`hzmod build`), validating (`hzmod validate`), and packaging (`hzmod pack`).
  - `tools/hzmod`: Standalone precompiled 64-bit Linux native executable.
  - `tools/hzmod.cmd` & `tools/hzmod.sh`: Universal cross-platform script launchers for Windows, Linux, and macOS.
- **Steam Workshop Integration**:
  - Pre-configured workshop upload package and metadata for `ModdingDeveloperToolsDemo`.

## [v1.1.0] - 2026-10-16

### Added
- **Programmable C# Execution Architecture**:
  - `HotelZero.ModAPI` standalone SDK and shared contract assembly (`HOTELZERO_Modding/lib/HotelZero.ModAPI.dll`).
  - Isolated dynamic assembly loading via `ModCollectibleLoadContext` (`AssemblyLoadContext`) with host contract sharing.
  - Lifecycle interface `IMod` with full `OnLoad(IModContext)` and `OnUnload()` execution.
- **Custom Chat Commands & Contextual Autocomplete (`IModCommandService`)**:
  - Programmable registration of chat commands with `/` and `-` prefixes.
  - Quote-aware argument tokenizer handling parameters with spaces.
  - Multi-parameter contextual autocomplete (`IModCommandAutocompleteProvider`).
  - Dynamic parameter suggestions dependent on prior arguments.
  - Server authority enforcement and automatic achievement disqualification for cheat commands.
- **Custom Input Actions & Rebinding (`IModInputService`)**:
  - Programmatic registration of custom actions into Godot's native `InputMap`.
  - Default keyboard (`Key`) and gamepad (`JoyButton`) bindings with runtime query methods (`GetBoundKey`, `GetBoundJoyButton`).
  - Protected action safeguards preventing overriding critical system controls (`ui_cancel`, `escape_menu`, etc.).
  - Persistence of player remappings in `user://Mods/metadata/input_bindings.json`.
- **World & Procedural Persistence (`IModSaveService` & `IModScenarioService`)**:
  - Run session snapshots (`session_world_snapshot.json`) tracking active mods on run start.
  - Identification and tracking of world-altering and procedural-modifying mods (`alters_world`, `alters_procedural_gen`).
  - Procedural 3D prop and decoration injection into room generation (`InjectIntoRoom`).
  - Preparation for future floor/checkpoint save state restore.
- **Functional C# Sample Mod (`SuperStaminaMod`)**:
  - Real C# compiled project (`SuperStaminaMod.csproj`) outputting `assemblies/SuperStaminaMod.dll`.
  - Implements `IStaminaHook`, custom chat command `/stamina <mode> [target] [duration]`, custom keybinding (Key.H), custom usable consumable item, and 3D room decoration.

## [v1.0.0] - 2026-10-16

### Added
- **Core Mod Loader**:
  - Full discovery of `.zip` packages in `user://Mods/`.
  - Atomic safe extraction preventing Zip Slip, path traversal, and Zip Bombs.
  - Manifest validation conforming to `vMAJOR.MINOR.PATCH` SemVer rules.
  - Extraction caching via `installed_cache.json`.
  - Preference persistence via `enabled_mods.json`.
- **Public Modding API**:
  - `IModEntry` lifecycle interface.
  - `IGameplayHook` base interface with numeric `Priority`.
  - `IStaminaHook` for infinite sprint and consumption rate adjustments.
  - `IJumpHook` for air-jumping and vertical force multipliers.
  - `IMovementHook` for walk, sprint, crouch, and custom velocity modification.
  - `ICombatHook` for damage intake, weapon damage, and invulnerability toggling.
  - `IEnemyHook` for enemy stat scaling, spawn interception, and death triggers.
  - `ILevelGenHook` for procedural floor and room generation manipulation.
  - `IGameEventHook` for global session, floor transition, and player lifecycle events.
- **Runtime Asset Loader (`ModAssetLoader`)**:
  - Safe runtime image loading (PNG/JPG/WEBP) via Godot `Image` and `ImageTexture`.
  - Safe runtime audio stream loading (OGG, MP3, WAV).
  - Safe runtime 3D model parsing (GLTF/GLB) via `GltfDocument`.
- **Achievement & Session Integrity**:
  - Automated 5-tier classification (`Cosmetic`, `CompatibleContent`, `GameplayImpact`, `CheatOrTamper`, `Unverifiable`).
  - Dynamic anti-tamper inspection independent of author self-declarations.
  - Session-level disqualification persistence via `session_integrity.json`.
  - Internal GUID authentication token guarding `AchievementManager`.
- **UI & Menus**:
  - Direct integration into `main_menu.tscn` (`Menu/VBoxContainer/ModsButton`) and `pause_menu.tscn` (`Main/VBoxContainer/Mods`).
  - Automatic button hiding when zero valid mods are detected.
  - Contextual toggle gating: interactive on Main Menu, locked on Pause Menu.
  - Gamepad navigation protection: checkboxes exempt from focus trapping.
  - Dynamic input glyph mapping for `EscKey` (Esc, Xbox B, PS Circle, Switch B).
  - 2.0-second hover delay with smooth fade-in for mod descriptions and `DangerIcon` tooltips using `ElmsSans-Bold.ttf`.
- **Samples**:
  - `RetroHotel_Cosmetic.zip` (cosmetic sample mod preserving achievements).
  - `SuperStamina_Cheat.zip` (cheat test mod demonstrating DangerIcon and achievement disqualification).
