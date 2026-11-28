# Changelog

## [1.5.0]

Registered shop items now support host-only item commands and synchronized cosmetic use effects. Includes the Confetti Lobby Example.

## [1.4.0]

Physical shop registration, finite shared orders, custom item pickups and public visual templates. See SHOP_API.md and RELEASE_NOTES_1.4.0.md.

# Modding API Changelog

All notable changes to the HOTELZERO Modding API, architecture, and documentation are documented here.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [v1.3.1] - 2026-10-22

### Updated package (same version)
- Fixed runtime delivery of registered mod input callbacks, including the Developer Tools F9 overlay toggle. Base-control resets restore registered mod bindings; text entry and scene transitions suppress mod shortcuts.
- Developer Tools keeps its diagnostics active while paused and displays the current keyboard binding in its overlay hint.
- Removed the Showcase cinematic post-processing profile. Its gameplay features no longer change exposure, tonemapping, bloom, brightness or contrast.
- Unloading mods without a graphics profile no longer refreshes or resets the game's environment.
- Rebuilt both sample mod ZIPs and the SDK archive without changing version 1.3.1.

### Added
- Offline, Host and Join sessions with checkpoint admission, six device-bound encrypted run slots, permanent three-player squads and per-player inventory/progression snapshots.
- Read-only `IModContext.Runs` / `IModRunService` / immutable `ModRunStatus`, with checkpoint notifications. Core save and network admission mutation are not mod APIs.
- Reserved-permission validation in both runtime manifests and the toolkit.
- `RUN_SESSIONS.md` documents checkpoints, achievement permanence, the mod observer API and the limits of local tamper resistance.
- Standalone ModAPI source included in the SDK, with a portable build project.

### Updated
- Main menu save browser and pause lobby-code interaction support mouse, keyboard and controller focus, feedback and localized captions.
- Steam Rich Presence uses the real state, session grouping/count and checkpoint joinability. Custom enhanced descriptions require a production App ID and published Steamworks tokens; App ID 480 cannot publish HOTELZERO tokens.
- Rebuilt ModAPI, toolkit, examples and standalone SDK package v1.3.1.

## [v1.3.0] - 2026-10-22

### Updated package (same version)
- Skill frames now expose the live `ProgressStep` rank indicator (0..2, hidden at zero), with documented texture, tint, material and layout customization through equipment menu hooks.
- Added `IModSkillsService.GetSkillRank`, `GetSkillPhase` and `GetSkillValue` for two-phase progression. Owned bonuses survive phase rollover; second purchases double the base magnitude.
- Updated ModAPI binaries and the UIAndElevatorExpansionKit example, and rebuilt the standalone SDK archive without changing the 1.3.0 version.

### Added
- **Equipment Menu & Skills Tab Architecture (`EquipmentMenu` & `SkillsTabUI`)**:
  - **Unified Dual-Tab Interface**: The equipment overlay features a clean two-tab structure separating Weapon & Item Management (`EquipmentTab`) from the Roguelike Perk Progression Tree (`SkillsTab`).
  - **Interactive TopBar Navigation**: Added full mouse-click and gamepad controller support to `EquipmentButton` and `SkillsButton` with hover feedback, active tab highlight indicators, smooth slide transition animations, and non-blocking input layers (`ZIndex = 30`).
  - **Comprehensive Multi-Input Support & Dynamic Glyphs**:
    - Tab switching via gamepad bumpers (`previous_tab` and `next_tab`) and direct mouse clicks.
    - Hold-to-confirm skill unlocking mapped to Mouse Left Click and Space bar (with real-time circular hold fill and sound feedback), cleanly canceling on button release, window focus loss, or tab switching.
    - Dynamic prompt icons automatically updating glyphs between keyboard/mouse (`T_Mouse_Left_Key_White.png`) and gamepad (`ui_accept`).
  - **Dynamic 28-Language Category Localization**: All category headers and category mottos are dynamically translated across all 28 supported game languages:
    - *Mobility*: "MOBILITY" / "SPEED. CONTROL. FLOW."
    - *Combat*: "COMBAT" / "DAMAGE. AIM. TACTICS."
    - *Survival*: "SURVIVAL" / "HEALTH. STAMINA. UTILITY."
  - **Run-Based Progression Persistence Rules**: Skills, player levels, and allocated perks automatically reset when launching fresh runs from the Lobby (`hotel.tscn`) or test maps (`TestScene.tscn`), while cleanly persisting across floor-to-floor elevator transitions throughout an active run in `hotel_corridors.tscn`.
  - **Full Point Refund Guarantee**: Skill tree resets and new tree rolls dynamically calculate refunded points using `Mathf.Max(SkillPointsSpent, (CurrentLevel - 1) - SkillPoints)`, guaranteeing that players always receive their full entitled points for their current level.
- **Multiplayer Synchronized Skills & Perks Replication**:
  - Full network replication of unlocked perks and player attributes across all peers in multiplayer sessions.
  - Remote player perk tracking (`RemoteUnlockedPerks`, `HasPlayerPerk`), allowing correct speed multipliers, maximum health pools, and animation blend states to be evaluated accurately on every client without desync.
  - Multiplayer level-up announcement: In multiplayer matches, when any player levels up, a server broadcast chat message is sent to all peers notifying everyone of their milestone (`[SERVER] <Player> reached Level <Y>!`).
- **Network Weapon & Tactic Pickup Replication**:
  - Added multi-peer pickup spawning RPCs (`RpcSpawnPickupEverywhere`) for dropped weapons and tactical equipment.
  - Dropping weapons or tactic items now guarantees physical instantiation and synchronization on all connected clients with preserved ammo counts and launch velocities.
  - Replicated weapon slot swapping (`RpcSwapWeaponSlots`) ensuring remote players always see the correct weapon in hands after inventory reordering.
  - Replicated tactical item equipping (`RpcEquipTacticItem`) so peers immediately see active tactical gear in hand.
- **Skills Management Chat Commands**:
  - `/skills` and `/skill` commands with subcommands:
    - `/skills reset` (and `/skills [player] reset`): refunds all spent points based on current player level.
    - `/skills new_tree` (and `/skills [player] new_tree`): generates a new randomized progression tree.
- **Spectator Camera Smoothing**:
  - Replaced snappy physics camera snapping with frame-rate visual interpolation (Lerp / Slerp) in `_Process`, absorbing network packet bursts and jitter on connections with ping > 20 ms.
- **VOIP Audio Quality & Jitter Buffer Fix**:
  - Unified VOIP mix rate with engine WASAPI default (`AudioServer.GetMixRate()` - 48kHz), eliminating sample rate conversion clicks, pops, and distortion.
  - Added buffer consumption management (`ConsumeBuffer()`) in `VoipManager` to prevent duplicate packet transmissions per frame.

### Fixed
- **Chromatic Aberration & Limb Shader Conflict**:
  - Eliminated the pink/magenta tinting on first-person limbs caused by restrictive green channel color clamping in the screen post-process shader.
  - Anchored the green channel directly to screen center UV, preserved native luminance ratios, and balanced peripheral color fringe dispersion.
- **Equipment & Skills Menu Navigation**:
  - Fixed click and focus detection on TopBar tab buttons (`EquipmentButton` and `SkillsButton`).
  - Added keyboard/mouse icon mapping (`T_Mouse_Left_Key_White.png`) for skill confirmation prompts.

---

## [v1.2.2] - 2026-10-19

### Added
- **Official Skills & Progression API (`IModSkillsService`)**:
  - `ModSkillDefinition` and `ModSkillCategoryDefinition` models to register new skills, custom skill categories, and custom icons.
  - Runtime override capabilities: `OverrideSkillIcon`, `OverrideSkillText`, `OverrideSkill`, `RegisterSkillUnlockHook`, and `RegisterSkillCondition`.
  - Skill point and tree control methods: `GetSkillPoints`, `AddSkillPoints`, `SetSkillPoints`, `UnlockSkill`, and `ResetSkills`.
  - Full two-way integration with base game trees, PerkDatabase, and progression without distributing proprietary game code.
- **Direct Godot Scene Importing (`IModAssetLoader` & `IModSceneService`)**:
  - Direct runtime importation of Godot-designed UI (`.tscn`) and 3D scenes (`.tscn`) with all nodes, scripts, animations, and styles active.
  - Safe asset loader methods: `LoadScene`, `LoadUiScene`, `Load3DScene`, and `LoadScene<T>`.
  - Scene service helpers: `InstantiateUiScene`, `Instantiate3DScene`, and `InstantiateScene<T>`.
- **Official Mod Credits API (`IModCreditsService`)**:
  - `ModCreditEntry` data model capturing `ModId`, `ModName`, `Author`, `RoleOrDescription`, and `Contributors`.
  - Registration methods `RegisterModCredit(ModCreditEntry)`, convenience overload, and `UnregisterModCredit`.
  - Seamless automatic integration into the official HOTELZERO credits screen, appending a dedicated community contributors section.
- **Elevator Customization & Instance System (`IModElevatorService`)**:
  - Reusable official base elevator scene (`res://Scenes/elevator.tscn`) made available in the SDK (`sdk/scenes/elevator.tscn`) as a public reusable asset (matching the `InteractableIcon` model).
  - Instantiation via `CreateElevatorInstance(ElevatorVisualConfig)` and real-time styling with `CustomizeElevator`.
  - `ElevatorVisualConfig` allows fine-grained customization of wall, floor, door, and roof materials/colors, lighting colors and energy, music, and door sliding/arrival sound effects.
  - `RegisterElevatorVariation` for registering complete custom elevator variations.
  - `ConnectElevatorTrigger` allows binding custom map completion and transition callbacks without exposing private game loop scripts.
- **Controlled Scene Overrides & Customization Architecture (`IModSceneService`)**:
  - `ModAuthorizedScene` enum defining authorized base game scenes: `Lobby`, `Corridors`, `BaseRoom`, `OutsideEnvironment`, `MainMenuBackground`, `MainMenu`, `PauseMenu`, and `Elevator`.
  - Controlled scene overrides via `RegisterSceneOverride` and `GetSceneOverride`.
  - Post-instantiation scene customizer pipeline via `RegisterSceneCustomizer` and `ApplySceneCustomizers`, enabling mods to modify visual and spatial decoration while base game logic remains protected.
- **Procedural Room Generation API (`IModRoomService`)**:
  - `CustomProceduralRoom` model supporting unique `RoomId`, `RoomScene`, `SelectionWeight`, `MinFloor`, `MaxFloor`, `CompatibleCorridorContexts`, and `OnRoomSpawned` lifecycle hooks.
  - Full procedural integration in `HotelCorridors.cs` procedural room spawner (`SpawnRoomCustom`), allowing community rooms to generate seamlessly across singleplayer and multiplayer.
- **Menu Customizers & Safe Player Telemetry (`IModUiService`)**:
  - Read-only player telemetry snapshot `PlayerHudState` providing `CurrentHealth`, `MaxHealth`, `CurrentMoney`, `CurrentFloor`, `IsAlive`, `CurrentAmmo`, `CurrentReserveAmmo`, etc., enabling rich custom HUD widgets without requiring base game internal player scripts.
  - Dedicated menu customizer hooks: `RegisterMainMenuCustomizer`, `RegisterPauseMenuCustomizer`, and `RegisterEquipmentMenuCustomizer`.
- **Anti-Tamper Protections**:
  - Main Menu: The credits button `Menu/DollengoLogo` is actively monitored and protected; mods cannot remove, hide, disable, or unhook it even when replacing the main menu layout.
  - Pause Menu: `Main/DangerIcon` (`TextureRect`) and `Main/DangerIcon/ModName` (`Label`) are actively protected and enforced whenever active mods disable achievements or alter game balance.
- **New Official Example Suites (`examples/`)**:
  - `HotelExpansionKit`: Functional reference mod demonstrating Lobby customization, Corridor customization, Procedural room registration, Outside environment replacement, and Main menu background override.
  - `UIAndElevatorExpansionKit`: Functional reference mod demonstrating Main menu customization (preserving DollengoLogo), Mod credits registration, HUD widgets with telemetry, Equipment/Pause menu styling, and Elevator reuse/variations.

### Changed & Protected
- Separated public modding interfaces from base game internal scripts: SDK now distributes clean public interfaces, reusable scene templates (`interactable_icon.tscn`, `elevator.tscn`), and pre-compiled `HotelZero.ModAPI.dll`.
- Outside environment in `Room.cs` now natively resolves mod overrides and applies registered customizers.
- Re-architected elevator handling in corridors and lobby to support custom visual variations while preserving core interaction safety.

---

## [v1.2.1] - 2026-10-18

### Added
- **Priority 1: Items & Equipment System (`IModItemService`)**:
  - Expanded `CustomModItem` with `Category` (`Weapon`, `TacticalEquipment`, `Armor`, `Consumable`, `PassiveRelic`, `Material`), `Rarity` (`Common` to `Cursed`), and `ArmorRating`.
  - Added combat triggers and side-effects: `OnHitEnemy`, `OnTakeDamage`, `OnKillEnemy`, `OnSideEffectTick`, and `SideEffectDescription` for risk/reward and cursed items.
  - Secret item combinations & synergies (`ItemSynergyDefinition`): dynamically detect equipped item sets and trigger powerful combo perks.
- **Priority 2: Enemies & Bosses System (`IModEnemyService`)**:
  - Full enemy & milestone boss definitions (`CustomEnemyDefinition`, `CustomBossDefinition`).
  - Milestone 10-floor encounter alternatives (`RegisterFloorBossAlternative` for floor 10, 20, 30, etc.).
  - Stalker / Hunter archetype (`HunterBossArchetype`) specifically tracking and ambushing isolated players separated from allies.
  - Mimic enemy archetype (`MimicPropDefinition`) disguising as hotel props (plants, chairs, luggage, crates).
  - Open AI Hook Architecture (`IEnemyAiHook`): allows modders to optimize, modernize, or completely rewrite enemy decision making, pathfinding adjustments, and attack aggression.
- **Priority 3: Rooms, Floors & Room Packs (`IModRoomService`)**:
  - Themed floor packs (`CustomFloorPack`): Hospital, Abandoned Hotel, Laboratory, Luxury Hotel, Underground Vault.
  - Trap & Puzzle room templates (`TrapRoomDefinition`): toxic gas, laser grids, floor spikes, sequence puzzles, and rare vault rewards.
  - Random floor match events (`CustomFloorEventDefinition`): blackouts, toxic gas leaks, and security lockdowns altering match pacing.
- **Priority 4: Custom Builds & Abilities (`IModAbilityService`)**:
  - Active abilities (`CustomAbilityDefinition`) with stamina costs and cooldowns.
  - Passive builds (`CustomPassiveEffect`) supporting Speedster (dash cooldown resets, sprint scaling), Immortal Tank (damage absorption, posture resistance, thorns), and Demolitionist (on-kill chain reaction explosions).
  - Upgrade Cards & Progression (`UpgradeCardDefinition`): roguelike perk draft selection on floor completion.
- **Priority 5: Chaos & Challenge Mods / Match Rules (`IModRuleService`)**:
  - Match mutators (`CustomMatchRule`) modifying global floor rules.
  - Built-in challenge mutators: escalating floor hazards (+X% damage/speed per floor), cyclic chaos effects, party size boss scaling, time trial countdown mode, and hardcore scarcity.
- **Priority 6: UI, HUD & Customization (`IModUiService` & `IModAssetLoader`)**:
  - Dynamic Font Loading (`IModAssetLoader.LoadFont`): load TTF, OTF, WOFF, and WOFF2 font files directly from mod directories.
  - Full Typography & Text Styling: direct font overrides, font size control, horizontal/vertical alignment customization, and text string replacement via `SetControlFont`, `SetControlFontSize`, `SetControlAlignment`, and `SetControlText`.
  - Global & Recursive Typography Overrides: `SetGlobalFont`, `RegisterTypographyOverride` (`TypographyOverrideRule`), `RegisterTextOverride`, and `ApplyTypographyOverrides` for automated menu-wide and HUD restyling.
  - Custom HUD elements (`CustomHudElement`) rendered on customizable CanvasLayers.
  - Camera modifiers (`CameraModifierConfig`): FOV offsets, camera bobbing adjustments, screen shake scaling.
  - Dynamic crosshair customization and accessibility flash reduction.
- **Priority 7: Audio & Interaction Events (`IModAudioService`)**:
  - Spatial 3D sound emitters (`PlaySpatialSound`), ambient sound cues (`PlayAmbientCue`), and jumpscare/terror event triggers (`TriggerTerrorEvent`).
  - First-class native `InteractableIcon` integration (`IModInteractionService.AttachInteractableIcon`) for attaching interactive prompt icons to any 3D node or character model without requiring an NPC API.
- **Priority 8: Synchronized Multiplayer API (`IModMultiplayerService`)**:
  - Custom packet channels, peer-to-peer RPCs, and state synchronization across network peers.
- **Optimization & Performance API (`IModOptimizationService`)**:
  - Programmable render culling distance, dynamic shadows, entity LOD thresholds, decal lifespans, and distant enemy AI tick rate throttling.
- **Base Game Asset Overrides & Texture Filtering (`IModGraphicsService`)**:
  - `RegisterTextureOverride` and `ApplyTextureOverrides` supporting `Sprite2D`, `Sprite3D`, `TextureRect`, and `MeshInstance3D` standard materials to replace any base game textures and sprites.
  - Global and recursive texture filtering (`SetGlobalCanvasTextureFilter`, `SetGlobalSprite3DTextureFilter`, `ApplyTextureFilters`) for 2D CanvasItems (UI, sprites) and 3D sprites / mesh materials (e.g. `Nearest` for retro pixel-art or `Linear` for modern smooth textures).

### Changed & Fixed
- **In-Game Modding UI**:
  - Hover delay to display mod descriptions and danger disqualification tooltips reduced from 2.0s to 1.0s.
  - Portuguese localization key `MODS` updated to `"Mods"` instead of all-caps.
  - Dynamic smooth vertical repositioning of tooltips when mod card settings are expanded or collapsed.
- **Example Mods**:
  - `RetroHotel_Cosmetic`: Updated full-screen post-processing shader with `hint_screen_texture`, subtle CRT barrel curvature, chromatic aberration, scanlines, vignette, and live analog grain.
  - `ModdingDeveloperToolsDemo`: Implemented real-time floating Developer Tools HUD overlay (`CanvasLayer` 95) with live FPS, frametime, memory MB, and node metrics, togglable with F8 or `/devtools toggle_hud`.
- **API Cleanup**:
  - Deprecated `IModNpcService` with guidance to use `IModInteractionService.AttachInteractableIcon` on custom 3D scenes.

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
