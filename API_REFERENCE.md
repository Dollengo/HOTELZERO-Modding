# HOTELZERO Modding API Reference

This document provides technical documentation of the C# interfaces, classes, and namespaces exposed by the HOTELZERO Modding API.

---

## Namespaces Overview

- **`HotelZero.Modding`**: Core engine loader, manifests, registries, and security.
- **`HotelZero.Modding.API`**: Public lifecycle interfaces and mod entry points.
- **`HotelZero.Modding.API.Hooks`**: Gameplay extension hooks for stamina, movement, jumping, combat, enemies, level generation, and events.
- **`HotelZero.Modding.Achievements`**: Integrity verification and session tracking.

---

## 1. Lifecycle Interface: `IMod`

The main entry point for compiled C# mods.

```csharp
namespace HotelZero.Modding
{
    public interface IMod
    {
        /// <summary>
        /// Called when the mod is loaded and activated by the ModManager.
        /// Register all hooks, commands, inputs, items, scenarios, and listeners here.
        /// </summary>
        void OnLoad(IModContext context);

        /// <summary>
        /// Called when the mod is deactivated or unloaded.
        /// Clean up hooks, listeners, and registrations to avoid leaks.
        /// </summary>
        void OnUnload();
    }
}
```

### `IModContext` Services & Properties

- `ModManifest Manifest { get; }`: Full manifest configuration (`mod.json`).
- `string ModDirectory { get; }`: Absolute path to extracted mod folder in `user://Mods/Installed/<id>/`.
- `ModLogger Logger { get; }`: Scoped logger writing to console and `user://Mods/logs/modding.log`.
- `IModRegistry Registry { get; }`: Registry for gameplay hooks and assets.
- `IModItemService Items { get; }`: **[Priority 1]** Custom weapons, tactical gear, armor, consumables, and item synergies.
- `IModEnemyService Enemies { get; }`: **[Priority 2]** Custom enemies, milestone bosses, floor boss alternatives, stalkers, mimics, and AI decision hooks.
- `IModRoomService Rooms { get; }`: **[Priority 3]** Themed floor packs (Hospital, Lab, Abandoned Hotel), puzzle/trap rooms, and floor events.
- `IModAbilityService Abilities { get; }`: **[Priority 4]** Active abilities, passive builds (Speedster, Tank, Chain Explosions), and upgrade cards.
- `IModRuleService Rules { get; }`: **[Priority 5]** Match mutators, escalating floor hazards, chaos modes, time trial, and party scaling.
- `IModUiService UI { get; }`: **[Priority 6]** Custom HUD overlays, indicators, camera configurations, and crosshairs.
- `IModAudioService Audio { get; }`: **[Priority 7]** Spatial 3D audio, ambient sound cues, and horror/terror jumpscare triggers.
- `IModMultiplayerService Multiplayer { get; }`: **[Priority 8]** Synchronized multiplayer packet channels and state replication.
- `IModCreditsService Credits { get; }`: Official community attribution and credits screen registration.
- `IModElevatorService Elevators { get; }`: Base elevator instantiation, visual customization, variations, and trigger integration.
- `IModSceneService Scenes { get; }`: Controlled scene overrides, secret rooms, and post-instantiation scene customizers.
- `IModOptimizationService Optimization { get; }`: Performance culling, entity LOD, dynamic shadows, and AI tick rate throttling.
- `IModGraphicsService Graphics { get; }`: Shaders, post-processing profiles, and base game texture/sprite overrides.
- `IModInteractionService Interactions { get; }`: 3D interactables and first-class native `AttachInteractableIcon` integration.
- `IModCommandService Commands { get; }`: Service for registering custom chat commands and autocomplete.
- `IModInputService Input { get; }`: Service for registering Godot InputMap actions and keybindings.
- `IModScenarioService Scenario { get; }`: Service for injecting 3D props and custom rooms into procedural generation.
- `IModNarrativeService Stories { get; }`: Service for registering custom story quests, dialogues, and narratives.
- `IModSaveService Save { get; }`: Service for recording world persistence and run snapshot metadata.
- `IModSettingsService Settings { get; }`: Service for declaring, reading, and handling configurable mod settings.

---

## 2. Gameplay Hook Interfaces

All gameplay hooks implement `IGameplayHook`:

```csharp
public interface IGameplayHook
{
    string ModId { get; }
    int Priority { get; } // Higher priority hooks execute first
}
```

### 2.1. `IStaminaHook`

Intercepts player stamina consumption and sprint mechanics.

```csharp
public interface IStaminaHook : IGameplayHook
{
    // Return true to enable infinite sprint stamina (disqualifies achievements)
    bool IsInfiniteStaminaRequested();

    // Modify stamina consumption rate (e.g. 0.5f for half drain)
    float ModifyStaminaCost(float baseCost, string actionType);
}
```

### 2.2. `IJumpHook`

Intercepts jumping mechanics and mid-air jumps.

```csharp
public interface IJumpHook : IGameplayHook
{
    // Return true to allow infinite or multi-jumps in mid-air
    bool CanAirJump(int currentAirJumps, bool isGrounded);

    // Modify vertical impulse velocity
    float ModifyJumpForce(float baseForce);

    // Notification fired on jump execution
    void OnJump(Node3D player, bool wasAirJump);
}
```

### 2.3. `IMovementHook`

Alters horizontal velocity, walk speeds, and crouch parameters.

```csharp
public interface IMovementHook : IGameplayHook
{
    float ModifyWalkSpeed(float baseSpeed);
    float ModifySprintSpeed(float baseSpeed);
    float ModifyCrouchSpeed(float baseSpeed);
    Vector3 ModifyVelocity(Vector3 currentVelocity, float delta);
}
```

### 2.4. `ICombatHook`

Modifies incoming and outgoing damage, invulnerability, and weapon stats.

```csharp
public interface ICombatHook : IGameplayHook
{
    // Return true to make player completely invulnerable
    bool IsInvulnerabilityRequested();

    // Modify damage applied to player
    float ModifyDamageReceived(float incomingDamage, Node3D? attacker);

    // Modify weapon damage dealt to enemies
    float ModifyDamageDealt(float baseDamage, Node3D target, string weaponId);

    // Notification on bullet impact
    void OnHitLanded(Node3D victim, float finalDamage, bool isHeadshot);
}
```

### 2.5. `IEnemyHook`

Intercepts enemy spawning, AI behaviors, and death drops.

```csharp
public interface IEnemyHook : IGameplayHook
{
    void OnEnemySpawned(Node3D enemy, string enemyType);
    void ModifyEnemyStats(string enemyType, ref float health, ref float speed, ref float damage);
    void OnEnemyKilled(Node3D enemy, Node3D? killer);
}
```

### 2.6. `ILevelGenHook`

Intercepts procedural floor generation, room placement, and obstacle spawning.

```csharp
public interface ILevelGenHook : IGameplayHook
{
    void BeforeGenerateLevel(int floorNumber, Godot.Collections.Dictionary<string, Variant> parameters);
    void OnRoomSpawned(Node3D roomNode, string roomType, int floorNumber);
    void AfterGenerateLevel(int floorNumber, Node3D levelRoot);
}
```

### 2.7. `IGameEventHook`

Observes global game lifecycle and session transitions.

```csharp
public interface IGameEventHook : IGameplayHook
{
    void OnSessionStarted(string sessionId);
    void OnFloorChanged(int newFloor);
    void OnPlayerSpawned(Node3D player);
    void OnPlayerDied(Node3D player, string cause);
    void OnSessionEnded(string sessionId, bool completed);
}
```

---

## 3. Safe Runtime Asset Loading (`ModAssetLoader`)

The `ModAssetLoader` provides safe methods to load external files into Godot objects without unpacking protected package resources:

```csharp
// Load external PNG/JPG textures safely
Texture2D? tex = ModAssetLoader.LoadTexture(absoluteImagePath);

// Load external OGG Vorbis, MP3, or WAV sound files
AudioStream? audio = ModAssetLoader.LoadAudio(absoluteAudioPath);

// Instantiate external GLTF/GLB or FBX 3D models safely
Node3D? gltfModel = ModAssetLoader.LoadGltfModel(absoluteGltfPath);
Node3D? fbxModel = ModAssetLoader.LoadFbxModel(absoluteFbxPath);
Node3D? anyModel = ModAssetLoader.Load3DModel(absoluteModelPath);
```

---

## 4. ModRegistry API

Mods register their implementations via `ModRegistry`:

```csharp
public class ModRegistry
{
    // Register gameplay hooks
    public void RegisterHook<T>(T hook) where T : class, IGameplayHook;
    public void UnregisterHook<T>(T hook) where T : class, IGameplayHook;

    // Register texture replacements
    public void RegisterAssetOverride(string targetVirtualPath, Texture2D customTexture, string modId);

    // Register custom items and weapons
    public void RegisterCustomItem(string itemId, CustomItemDefinition itemDef);

    // Clean unregistration of all elements by ModId
    public void UnregisterAllForMod(string modId);
}
```

---

## 5. Mod Settings API (`IModSettingsService`)

Declared settings automatically appear in the Mod Manager UI and persist per-mod across sessions:

```csharp
public interface IModSettingsService
{
    bool IsEditable { get; set; } // Guarded: false during active matches

    void RegisterSettings(string modId, IEnumerable<ModSettingDefinition> definitions);
    IReadOnlyList<ModSettingDefinition> GetDefinitions(string modId);
    
    T GetValue<T>(string modId, string key);
    bool SetValue(string modId, string key, object value);
    
    event Action<string, string, object> SettingChanged;
}
```

See [Mod Settings System](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/MOD_SETTINGS.md) for full guide and UI integration.

---

## 6. Graphics Modding API (`IModGraphicsService`)

Allows registering post-processing profiles, environment parameters, and shader/material overrides:

```csharp
public interface IModGraphicsService
{
    void RegisterProfile(ModGraphicsProfile profile);
    ModGraphicsProfile GetProfile(string key);
    void UnregisterProfile(string modId);
    
    void RegisterShaderOverride(string modId, string targetResPath, Shader shader);
    Shader GetShaderOverride(string targetResPath);
    
    void RegisterMaterialOverride(string modId, string targetResPath, Material material);
    Material GetMaterialOverride(string targetResPath);
    
    void ApplyToEnvironment(Godot.Environment environment);
    void RefreshActiveEnvironment(SceneTree tree);
    void UnregisterAllForMod(string modId);
}
```

See [Graphics Modding API](file:///d:/Projetos/Godot/HOTELZERO/HOTELZERO_Modding/GRAPHICS_MODDING.md) for full guide and shader overrides.

---

## 7. Interaction System (`IModInteractionService`)

Allows registering 3D interactable objects, door triggers, investigation terminals, and prompt ranges:

```csharp
public interface IModInteractionService
{
    void RegisterInteractable(IModInteractable interactable);
    void UnregisterInteractable(string interactableId);
    Area3D CreateInteractableArea(Node3D parent, string prompt, Action<Node3D> onInteract, float radius = 2.5f);
    void UnregisterAllForMod(string modId);
}
```

### Example: Interactive Secret Console
```csharp
context.Interactions.CreateInteractableArea(
    consoleNode,
    "Press [E] Access Security Terminal",
    (player) =>
    {
        context.Logger.Info("Player interacted with terminal!");
        context.Scenes.TransitionToScene("secret_surveillance_room");
    },
    radius: 3.0f
);
```

---

## 8. Interactable Scenes, NPCs & Text Panels (`IModNpcService`)

> **Architecture Note:**
> In HOTELZERO, **NPCs are lightweight interactable scenes** (a 3D model/prop or character scene coupled with an interactable trigger/icon) that open text panels, dialogue trees, or mission boards upon player interaction (`E`), rather than heavy autonomous AI classes.

```csharp
public interface IModNpcService
{
    void RegisterNpc(ModNpcDefinition npc);
    ModNpcDefinition RegisterSimpleTextNpc(string npcId, string displayName, string text, PackedScene visualScene = null, string promptText = "Talk");
    Node3D SpawnNpc(string npcId, Vector3 globalPosition, Transform3D? transform = null);
    void OpenDialogue(string npcId, Node3D player);
    void OpenMissionBoard(ModMissionPanelDefinition board, Node3D player);
    void CloseActiveUiPanels();
}
```

### Example: Interactable Scene / Dialogue NPC
```csharp
var dialogue = new ModDialogueTree();
dialogue.AddNode(new ModDialogueNode
{
    NodeId = "start",
    SpeakerName = "Hotel Concierge",
    MessageText = "Welcome to the Obsidian Wing. Are you looking for assignments?",
    Choices = new List<ModDialogueChoice>
    {
        new ModDialogueChoice
        {
            Text = "View Available Missions",
            OnSelected = (player) => context.Npcs.OpenMissionBoard(missionBoard, player)
        },
        new ModDialogueChoice
        {
            Text = "Nothing for now, thanks.",
            ClosesDialogue = true
        }
    }
});

context.Npcs.RegisterNpc(new ModNpcDefinition
{
    NpcId = "obsidian_concierge",
    DisplayName = "Obsidian Concierge",
    DialogueTree = dialogue,
    InteractionRadius = 3.0f
});
```

---

## 9. Scenes, Transitions & Secret Rooms (`IModSceneService`)

Allows mods to load Godot `.tscn` packed scenes, inject procedural room variations, and transition between levels:

```csharp
public interface IModSceneService
{
    void RegisterScene(string sceneId, PackedScene scene, ModSceneCategory category = ModSceneCategory.Standard);
    void RegisterSecretRoom(string secretRoomId, PackedScene roomScene, SecretRoomTrigger trigger = null);
    void RegisterRoomVariation(RoomVariationDefinition variation);
    bool TransitionToScene(string sceneId, SceneTransitionParameters parameters = null);
    bool ReturnToPreviousScene();
}
```

---

## 10. 3D Entity & Node Factory (`IModEntityService`)

Safe utilities to construct Godot 3D nodes (Sprite3D, Area3D, CollisionShape3D, AnimatedSprite3D):

```csharp
public interface IModEntityService
{
    Area3D CreateArea3D(Vector3 boxExtents, Action<Node3D> onBodyEntered = null, Action<Node3D> onBodyExited = null);
    CollisionShape3D CreateBoxCollision(Vector3 size);
    Sprite3D CreateSprite3D(Texture2D texture, float pixelSize = 0.01f, bool billboard = true);
    AnimatedSprite3D CreateAnimatedSprite3D(SpriteFrames frames, bool billboard = true);
    Node3D InstantiateScene(PackedScene packedScene);
}
```

---

## 11. Custom Weapons & Combat Mechanics (`IModWeaponService`)

Enables creating firearms, melee weapons, and custom combat tools with verified shop pricing:

```csharp
public interface IModWeaponService
{
    void RegisterWeapon(ModWeaponDefinition weapon);
    ModWeaponDefinition GetWeapon(string weaponId);
    IEnumerable<ModWeaponDefinition> GetAllWeapons();
}
```

> **Balance Note**: Mod weapons with `ShopPrice == 0` or `IsFree == true` are automatically flagged by the Achievement Integrity Auditor as cheats.

---

## 12. Multiplayer Modding Architecture (`IModMultiplayerService`)

Coordinates custom RPC channels, NPC states, and mission synchronization across multiplayer sessions:

```csharp
public interface IModMultiplayerService
{
    bool IsMultiplayerActive { get; }
    bool IsServer { get; }
    int LocalPeerId { get; }

    void RegisterPacketHandler<T>(string channel, Action<int, T> handler);
    void SendPacketToAll<T>(string channel, T data, bool reliable = true);
    void SendPacketToServer<T>(string channel, T data, bool reliable = true);
    void SyncNpcState(string npcId, Dictionary<string, object> state);
    void SyncMissionProgress(string missionId, int progress, MissionStatus status);
}
```

---

## 13. Official Mod Credits API (`IModCreditsService`)

Allows mod authors to register attribution metadata automatically appended to the game's official Credits roll accessible from the Main Menu.

```csharp
public class ModCreditEntry
{
    public string ModId { get; set; } = string.Empty;
    public string ModName { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string RoleOrDescription { get; set; } = string.Empty;
    public List<string> Contributors { get; set; } = new();
}

public interface IModCreditsService
{
    void RegisterModCredit(ModCreditEntry credit);
    void RegisterModCredit(string modName, string author, string roleOrDescription = "", IEnumerable<string> contributors = null);
    void UnregisterModCredit(string modId);
    IReadOnlyList<ModCreditEntry> GetAllModCredits();
}
```

---

## 14. Elevator System & Themed Variations (`IModElevatorService`)

The official base elevator scene (`res://Scenes/elevator.tscn`, mirrored in `sdk/scenes/elevator.tscn`) is available as a public reusable asset. Mods can instantiate, customize visual styling, and connect triggers without accessing base game internal scripts.

```csharp
public class ElevatorVisualConfig
{
    public Material WallMaterial { get; set; }
    public Color? WallColor { get; set; }
    public Material DoorMaterial { get; set; }
    public Color? DoorColor { get; set; }
    public Material FloorMaterial { get; set; }
    public Color? FloorColor { get; set; }
    public Material RoofMaterial { get; set; }
    public Color? RoofColor { get; set; }
    public Color? LightColor { get; set; }
    public float? LightEnergy { get; set; }
    public AudioStream ElevatorMusic { get; set; }
    public AudioStream DoorSlidingSound { get; set; }
    public AudioStream ArrivalBellSound { get; set; }
    public Action<Node3D> CustomDecorator { get; set; }
}

public interface IModElevatorService
{
    Node3D CreateElevatorInstance(ElevatorVisualConfig visualConfig = null);
    void CustomizeElevator(Node3D elevatorNode, ElevatorVisualConfig visualConfig);
    void RegisterElevatorVariation(string variationId, PackedScene elevatorScene, string modId = "");
    PackedScene GetElevatorScene(string variationId = "");
    void ConnectElevatorTrigger(Node3D elevatorNode, Action onActivated, Action<CharacterBody3D> onPlayerEntered = null);
    IReadOnlyList<string> GetAllVariationIds();
    void UnregisterAllForMod(string modId);
}
```

---

## 15. Controlled Scene Overrides & Customization (`IModSceneService`)

Permits controlled replacement or post-instantiation customization of authorized game scenes while protecting original internal scripts.

```csharp
public enum ModAuthorizedScene
{
    Lobby,              // "res://Scenes/hotel.tscn"
    Corridors,          // "res://Scenes/hotel_corridors.tscn"
    BaseRoom,           // "res://Scenes/room.tscn"
    OutsideEnvironment, // "res://Scenes/outside_enviroment.tscn"
    MainMenuBackground, // "res://Scenes/main_menu_bg.tscn"
    MainMenu,           // "res://Scenes/main_menu.tscn"
    PauseMenu,          // "res://Scenes/pause_menu.tscn"
    Elevator            // "res://Scenes/elevator.tscn"
}

public interface IModSceneService
{
    // Controlled scene overrides
    void RegisterSceneOverride(ModAuthorizedScene sceneType, PackedScene customScene, string modId = "");
    void RegisterSceneOverride(string targetScenePath, PackedScene customScene, string modId = "");
    PackedScene GetSceneOverride(string targetScenePath);
    PackedScene GetSceneOverride(ModAuthorizedScene sceneType);
    bool HasSceneOverride(string targetScenePath);
    bool HasSceneOverride(ModAuthorizedScene sceneType);

    // Post-instantiation visual and spatial customizers
    void RegisterSceneCustomizer(ModAuthorizedScene sceneType, Action<Node> onSceneInstantiated, string modId = "");
    void RegisterSceneCustomizer(string targetScenePath, Action<Node> onSceneInstantiated, string modId = "");
    void ApplySceneCustomizers(string scenePath, Node rootNode);
    void ApplySceneCustomizers(ModAuthorizedScene sceneType, Node rootNode);

    string GetAuthorizedScenePath(ModAuthorizedScene sceneType);
}
```

---

## 16. Procedural Room Generation API (`IModRoomService`)

Allows registering new custom room scenes into the procedural generator with floor ranges, selection weights, and context compatibility.

```csharp
public class CustomProceduralRoom
{
    public string RoomId { get; set; } = string.Empty;
    public string ModId { get; set; } = string.Empty;
    public PackedScene RoomScene { get; set; }
    public string RelativeScenePath { get; set; }
    public float SelectionWeight { get; set; } = 1.0f;
    public int MinFloor { get; set; } = 1;
    public int MaxFloor { get; set; } = 999;
    public List<string> CompatibleCorridorContexts { get; set; } = new() { "Standard", "Corridor", "*" };
    public Action<Node3D, int> OnRoomSpawned { get; set; }
}

public interface IModRoomService
{
    void RegisterProceduralRoom(CustomProceduralRoom room);
    void UnregisterProceduralRoom(string roomId);
    IReadOnlyList<CustomProceduralRoom> GetAllProceduralRooms();
    CustomProceduralRoom SelectProceduralRoom(int floorNumber, string corridorContext = "Standard", RandomNumberGenerator rng = null);
}
```

---

## 17. UI Customizers, Menus & Safe Player Telemetry (`IModUiService`)

Exposes safe read-only player telemetry and official extension hooks for menus while preserving anti-tamper protections.

```csharp
public class PlayerHudState
{
    public int CurrentHealth { get; set; } = 100;
    public int MaxHealth { get; set; } = 100;
    public int CurrentAmmo { get; set; } = 0;
    public int CurrentReserveAmmo { get; set; } = 0;
    public int CurrentPockets { get; set; } = 0;
    public int CurrentMoney { get; set; } = 0;
    public int CurrentFloor { get; set; } = 1;
    public string CurrentWeaponName { get; set; } = string.Empty;
    public bool IsAlive { get; set; } = true;
    public bool IsInElevator { get; set; } = false;
}

public interface IModUiService
{
    PlayerHudState GetPlayerHudState();

    void RegisterMainMenuCustomizer(Action<Control> customizer);
    void RegisterPauseMenuCustomizer(Action<Control> customizer);
    void RegisterEquipmentMenuCustomizer(Action<Control> customizer);

    void ApplyMainMenuCustomizers(Control mainMenuNode);
    void ApplyPauseMenuCustomizers(Control pauseMenuNode);
    void ApplyEquipmentMenuCustomizers(Control equipmentMenuNode);
}
```

---

## 18. Skills & Progression System (`IModSkillsService`)

Provides tools to register custom skills, custom skill categories, override icons and texts, attach unlock callbacks, and manage skill points without exposing internal source code.

```csharp
public class ModSkillCategoryDefinition
{
    public string Id { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public Texture2D Icon { get; set; }
    public string IconPath { get; set; } = string.Empty;
    public int DisplayOrder { get; set; } = 0;
}

public class ModSkillDefinition
{
    public string Id { get; set; } = string.Empty;
    public string CategoryId { get; set; } = "mobility"; // "mobility", "combat", "survival", or custom
    public int Level { get; set; } = 1;                   // 1 to 10
    public int Cost { get; set; } = 1;                    // Skill points required
    public string DisplayName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Texture2D Icon { get; set; }
    public string IconPath { get; set; } = string.Empty;
    public float Value { get; set; } = 0f;
    public float Duration { get; set; } = 0f;
    public float Cooldown { get; set; } = 0f;
    public Action<CharacterBody3D> OnUnlocked { get; set; }
    public Action<CharacterBody3D, float> OnTick { get; set; }
    public Func<CharacterBody3D, bool> UnlockCondition { get; set; }
}

public interface IModSkillsService
{
    void RegisterSkill(ModSkillDefinition definition);
    void RegisterCategory(ModSkillCategoryDefinition category);
    void OverrideSkillIcon(string skillId, Texture2D icon);
    void OverrideSkillIcon(string skillId, string iconPath);
    void OverrideSkillText(string skillId, string displayName, string description);
    void OverrideSkill(string skillId, Action<ModSkillDefinition> mutator);
    void RegisterSkillUnlockHook(string skillId, Action<CharacterBody3D> onUnlocked);
    void RegisterSkillCondition(string skillId, Func<CharacterBody3D, bool> condition);
    IReadOnlyList<ModSkillDefinition> GetAllSkills();
    ModSkillDefinition GetSkill(string skillId);
    IReadOnlyList<ModSkillCategoryDefinition> GetCategories();
    ModSkillCategoryDefinition GetCategory(string categoryId);
    bool IsSkillUnlocked(string skillId);
    int GetSkillRank(string skillId); // 0, 1 or 2; retained across purchase phases
    int GetSkillPhase(); // 1 or 2
    float GetSkillValue(string skillId); // base value * owned rank
    bool UnlockSkill(string skillId);
    int GetSkillPoints();
    void AddSkillPoints(int points);
    void SetSkillPoints(int points);
    void ResetSkills(bool refundPoints = true);
    event Action<string, CharacterBody3D> OnSkillUnlocked;
    void UnregisterAllForMod(string modId);
}
```

---

## 19. Scene Importing: Godot Editor UI & 3D Scenes (`IModAssetLoader` & `IModSceneService`)

In addition to procedural C# layout (e.g. creating `StyleBoxFlat`, `Control`, and containers in code), mods can design full `.tscn` scenes in the Godot Editor (with all nodes, themes, animations, signals, and C# scripts) and import them directly into HOTELZERO at runtime:

```csharp
// 1. Loading UI Scenes (.tscn) designed in Godot:
Control myCustomUi = context.AssetLoader.LoadUiScene("scenes/my_custom_menu.tscn");
GetTree().Root.AddChild(myCustomUi);

// 2. Loading 3D Scenes (.tscn) designed in Godot:
Node3D my3DProp = context.AssetLoader.Load3DScene("scenes/my_3d_prop.tscn");
currentRoom.AddChild(my3DProp);

// 3. Strongly typed node instantiation:
CanvasLayer hudLayer = context.AssetLoader.LoadScene<CanvasLayer>("scenes/custom_hud.tscn");

// 4. Loading packed PCK archives:
PackedScene scene = context.AssetLoader.LoadScene("scenes/exported_package.pck");
```





## Run observation (SDK 1.3.1)

`IModContext.Runs` provides immutable `ModRunStatus Status` and `event Action<ModRunStatus> CheckpointSaved`. No save keys, player identities or save mutation methods are exposed. See [Run Sessions](RUN_SESSIONS.md).
