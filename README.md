# SDK 1.5.0

See the [release notes](RELEASE_NOTES_1.5.0.md) and the [Confetti Lobby Example](examples/confetti_lobby_example/README.md).

# SDK 1.4.0: Physical Shops

See [Shop API](SHOP_API.md) and [Release notes](RELEASE_NOTES_1.4.0.md). The compiled PhysicalShopExample is included.

# HOTELZERO Modding Documentation & API Reference

Welcome to the official **HOTELZERO Modding Guide and API Documentation**.

HOTELZERO features a modular, secure, and extensible modding architecture designed for [Godot Engine 4.7+](https://godotengine.org/download) (.NET 8 C#). This framework empowers creators to build everything from subtle visual overhauls to deep gameplay mechanics, custom enemies, procedural generation hooks, and unique weapons—all without requiring access to the game's internal source code or proprietary cryptographic assets.

---

## Key Features of the Modding System

1. **Zero-Configuration `.zip` Packages**: Players install mods simply by placing `.zip` archives into the mods folder. The engine handles inspection, validation, extraction, and loading automatically.
2. **Deep Extensibility**: Extend or replace mechanics through typed hook interfaces (`IStaminaHook`, `IJumpHook`, `IMovementHook`, `ICombatHook`, `IEnemyHook`, `ILevelGenHook`, `IGameEventHook`).
3. **Asset & Resource Loading**: Load textures, audio (OGG/MP3/WAV), and 3D models (GLTF/GLB/FBX) at runtime into game scenes safely.
4. **Achievement Integrity Protection**: Protects game accomplishments using an automated 5-tier classification algorithm (`Cosmetic`, `CompatibleContent`, `GameplayImpact`, `CheatOrTamper`, `Unverifiable`). Cosmetic mods keep achievements enabled, while gameplay-altering mods trigger a visual indicator (`DangerIcon`) with clear explanatory tooltips.
5. **Session-Level Integrity**: Prevents mid-game exploits and saves state per-run, ensuring clean sessions remain fully eligible for achievements.
6. **Native Menu Integration**: Full controller, keyboard, and mouse support in both Main Menu and Pause Menu, with gamepad focus protection on checkboxes, live settings dropdowns, and 1-second hover tooltips.
7. **Scene Customization & Procedural World Generator (v1.2.2)**: Controlled scene overrides (Lobby, Corridors, Base Room, Outside Environment, Main Menu Background), procedural room registration with selection weights and floor constraints, and elevator reuse/variations.
8. **Official Mod Credits & Anti-Tamper Enforcement (v1.2.2)**: Seamless mod attribution registration displayed in the official Credits screen, accompanied by strict engine protections ensuring credits (`Menu/DollengoLogo`) and achievement indicators (`DangerIcon`) remain tamper-proof.

---

## Quick Start: Create, Debug & Build (`hzmod`)

The **HOTELZERO Modding Toolkit** (`tools/hzmod.exe` on Windows or `tools/hzmod` on Linux) provides a single-command developer workflow:

```bash
# 1. CRIAR: Crie um novo projeto a partir dos templates oficiais
hzmod new MeuMod --id meu_mod --author "SeuNome" --template gameplay

# 2. DEBUGAR & TESTAR: Compile, empacote e instale diretamente no jogo (user://Mods/)
hzmod install ./meu_mod

# 3. VER LOGS: Acompanhe os logs da engine filtrados pelo seu mod em tempo real
hzmod logs --mod meu_mod --level INFO

# 4. BUILDAR & LANÇAR: Valide regras, licença e gere o .zip final de distribuição
hzmod validate ./meu_mod
hzmod build ./meu_mod --release
hzmod pack ./meu_mod --output ./dist/MeuMod_v1.0.0.zip
```

---

## Directory Layout & Mod Paths

### Local Development & Testing Directory
When developing, testing from the Godot Editor, or running standalone debug builds, mods are loaded from the engine's user data directory (`user://Mods/`):
- **Windows (Development)**: `%APPDATA%\Godot\app_userdata\HOTELZERO\Mods\`
- **Linux (Development)**: `~/.local/share/godot/app_userdata/HOTELZERO/Mods/`

### Steam Release Game Directories
For the official Steam release of HOTELZERO ([Steam Community](https://steamcommunity.com/id/dollengo/)), mods are managed in the game installation and workshop cache folders:
- **Manual Game Mods**: `<SteamLibrary>/steamapps/common/HOTELZERO/Mods/`
- **Steam Workshop Content**: `<SteamLibrary>/steamapps/workshop/content/<AppId>/`

```text
Mods/
├── ModdingShowcase.zip
├── ModdingDeveloperToolsDemo.zip
├── Installed/
│   ├── modding_showcase/
│   └── modding_devtools_demo/
├── metadata/
│   ├── installed_cache.json
│   ├── enabled_mods.json
│   ├── mod_settings.json
│   ├── input_bindings.json
│   └── session_world_snapshot.json
└── logs/
    └── modding.log
```

---

## Documentation Roadmap

| Guide | Description |
|---|---|
| [Modding Toolkit CLI](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/TOOLKIT.md) | Official developer CLI tool (`hzmod`): creation, validation, build, pack, and in-game diagnostics |
| [Getting Started](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/GETTING_STARTED.md) | Step-by-step tutorial to create and package your first mod |
| [Mod Structure](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/MOD_STRUCTURE.md) | `.zip` archive layout, `mod.json` schema, and SemVer specifications |
| [API Reference](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/API_REFERENCE.md) | Full C# public API specifications, namespaces, and types |
| [Mod Settings System](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/MOD_SETTINGS.md) | Extensible per-mod configuration, typed settings (bool, text, numeric, choice), and dynamic UI |
| [Graphics Modding API](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/GRAPHICS_MODDING.md) | Lighting profiles, bloom, ACES tonemapper, volumetric fog, and shader/material overrides |
| [Steam Workshop UGC](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/STEAM_WORKSHOP.md) | Subscriptions, download tracking, auto-staging, and publishing via `hzmod` |
| [Gameplay Modding](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/GAMEPLAY_MODDING.md) | Player locomotion, jumping, stamina modifiers, and combat logic |
| [Enemies & AI](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/ENEMIES_AND_AI.md) | Custom enemy behavior, boss attacks, and stat multipliers |
| [Items & Abilities](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/ITEMS_AND_ABILITIES.md) | Custom weapons, equipment stats, and item drops |
| [Maps & Procedural Gen](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/MAPS_AND_PROCEDURAL_GENERATION.md) | Room generation interception, floor themes, and corridor layouts |
| [Story & Events](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/STORY_AND_EVENTS.md) | Game lifecycle events, triggers, and quest narratives |
| [Assets & Resources](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/ASSETS_AND_RESOURCES.md) | Importing textures, 3D models, sound effects, and shaders safely |
| [UI & Input](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/UI_AND_INPUT.md) | HUD elements, controller device glyphs, and menu transitions |
| [Chat Commands](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/CHAT_COMMANDS.md) | Custom chat commands, standard `/` syntax, quote parsing, and contextual autocomplete |
| [Input Actions & Rebinding](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/INPUT_ACTIONS_AND_REBINDING.md) | Custom Godot InputMap actions, keyboard/joypad rebinding, and persistence |
| [Hooks & Overrides](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/HOOKS_AND_OVERRIDES.md) | Interception points, priority ordering, and replacing vanilla mechanics |
| [Load Order & Dependencies](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/LOAD_ORDER_AND_DEPENDENCIES.md) | Declaring dependencies, version constraints, and conflict resolution |
| [Security Model](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/SECURITY.md) | Path traversal protection, Zip Bomb safeguards, and sandboxing rules |
| [Achievements & Eligibility](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/ACHIEVEMENTS_AND_ELIGIBILITY.md) | Anti-tamper inspection, per-session integrity, and justification tooltips |
| [Save Data & Mod Persistence](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/SAVE_DATA_AND_MOD_PERSISTENCE.md) | World snapshots, room alterations, and future floor restore compatibility |
| [Compatibility](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/COMPATIBILITY.md) | Engine API versioning, deprecation policies, and migration notes |
| [Troubleshooting](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/TROUBLESHOOTING.md) | Common errors, log inspections, and debugging workflows |
| [Changelog](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/CHANGELOG.md) | Historical version tracking of the Modding API |
| [Official Modding License (HZML)](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/LICENSE_HZML.txt) | Official HOTELZERO Modding License terms required for all mods |

---

## Official Remote Repository
This documentation and sample code is maintained independently at:
`https://github.com/Dollengo/HOTELZERO-Modding.git`

## v1.3.1: protected runs

[Run Sessions](RUN_SESSIONS.md) covers checkpoint saves, six local slots, permanent multiplayer squads and the read-only mod API. Download `downloads/HOTELZERO_Modding_SDK_v1.3.1.zip` for the rebuilt toolkit and contracts.
