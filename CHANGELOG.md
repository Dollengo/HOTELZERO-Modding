# Modding API Changelog

All notable changes to the HOTELZERO Modding API, architecture, and documentation are documented here.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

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
