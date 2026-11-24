using System;

namespace HotelZero.Modding
{
    /// <summary>
    /// Context provided to a mod upon activation. Gives access to manifest,
    /// directories, registration points, logger, and safe asset loader.
    /// </summary>
    public interface IModContext
    {
        /// <summary>Read-only run status and checkpoint notifications (SDK 1.3.1).</summary>
        IModRunService Runs => null;
        /// <summary>Physical finite-stock shops and item presentation (SDK 1.4).</summary>
        IModShopService Shops => null;
        /// <summary>
        /// Validated manifest of the mod.
        /// </summary>
        ModManifest Manifest { get; }

        /// <summary>
        /// Absolute directory on disk where this mod is installed.
        /// </summary>
        string ModDirectory { get; }

        /// <summary>
        /// Official registry for registering gameplay hooks, asset overrides, and custom content.
        /// </summary>
        IModRegistry Registry { get; }

        /// <summary>
        /// Scoped logger for outputting messages to the official modding log.
        /// </summary>
        IModLogger Logger { get; }

        /// <summary>
        /// Safe asset loader for importing textures, audio, and meshes from the mod package.
        /// </summary>
        IModAssetLoader AssetLoader { get; }

        /// <summary>
        /// Command service for registering and managing custom in-game chat commands with autocomplete.
        /// </summary>
        IModCommandService Commands { get; }

        /// <summary>
        /// Input service for registering custom input actions, keybindings, and callbacks.
        /// </summary>
        IModInputService Input { get; }

        /// <summary>
        /// Content service for registering custom items with real C# behavior.
        /// </summary>
        IModItemService Items { get; }

        /// <summary>
        /// Enemy & Boss service for registering custom enemies, mini-bosses, mimics, floor boss alternatives, and AI hooks.
        /// </summary>
        IModEnemyService Enemies { get; }

        /// <summary>
        /// Room & Floor service for registering themed floor packs, room packs, puzzle/trap rooms, and floor events.
        /// </summary>
        IModRoomService Rooms { get; }

        /// <summary>
        /// Ability service for registering active skills, passive effects, synergies, and upgrade card perks.
        /// </summary>
        IModAbilityService Abilities { get; }

        /// <summary>
        /// Skills & Progression service for registering custom skills, overriding skill icons/text, adding custom categories, and managing skill points.
        /// </summary>
        IModSkillsService Skills { get; }

        /// <summary>
        /// Rule service for creating game mutators, progressive floor danger, chaos modes, party scaling, and challenges.
        /// </summary>
        IModRuleService Rules { get; }

        /// <summary>
        /// UI service for custom HUD elements, indicators, statistics, camera modifications, and crosshairs.
        /// </summary>
        IModUiService UI { get; }

        /// <summary>
        /// Audio service for spatial sounds, ambient triggers, and horror/terror events.
        /// </summary>
        IModAudioService Audio { get; }

        /// <summary>
        /// Optimization service for view distances, dynamic shadows, entity LOD, and AI tick rate throttling.
        /// </summary>
        IModOptimizationService Optimization { get; }

        /// <summary>
        /// Scenario service for injecting 3D props, rooms, and corridor variations into procedural generation.
        /// </summary>
        IModScenarioService Scenario { get; }

        /// <summary>
        /// Narrative service for registering custom quests, storylines, and objectives.
        /// </summary>
        IModNarrativeService Stories { get; }

        /// <summary>
        /// Save service for managing per-run world persistence snapshots.
        /// </summary>
        IModSaveService Save { get; }

        /// <summary>
        /// Settings service for declaring, querying, and updating mod user configurations.
        /// </summary>
        IModSettingsService Settings { get; }

        /// <summary>
        /// Graphics service for customizing shaders, materials, tone mapping, bloom, and post-processing.
        /// </summary>
        IModGraphicsService Graphics { get; }

        /// <summary>
        /// Interaction service for creating interactive 3D triggers, prompts, and terminals.
        /// </summary>
        IModInteractionService Interactions { get; }

        /// <summary>
        /// Legacy NPC service. The base game does not use NPCs; use Interactions.AttachInteractableIcon instead.
        /// </summary>
        [Obsolete("The base game does not use NPCs. Use Interactions.AttachInteractableIcon with custom 3D character scenes instead.")]
        IModNpcService Npcs { get; }

        /// <summary>
        /// Scene service for registering custom scenes, secret rooms, and triggering scene transitions.
        /// </summary>
        IModSceneService Scenes { get; }

        /// <summary>
        /// Entity service for creating 3D Godot nodes (Area3D, Sprite3D, CollisionShape3D, Skeleton3D).
        /// </summary>
        IModEntityService Entities { get; }

        /// <summary>
        /// Weapon service for registering custom weapons, firearms, and melee combat mechanics.
        /// </summary>
        IModWeaponService Weapons { get; }

        /// <summary>
        /// Multiplayer service for synchronizing mod packets, NPC states, and mission progress across network peers.
        /// </summary>
        IModMultiplayerService Multiplayer { get; }

        /// <summary>
        /// Credits service for registering community mod credits, authors, and contributors to the official game credits screen.
        /// </summary>
        IModCreditsService Credits { get; }

        /// <summary>
        /// Elevator service for instantiating, customizing, and registering elevator variations and integration triggers.
        /// </summary>
        IModElevatorService Elevators { get; }
    }

    /// <summary>
    /// Logging interface provided to mods.
    /// </summary>
    public interface IModLogger
    {
        void Info(string message);
        void Warn(string message);
        void Error(string message, Exception ex = null);
        void Debug(string message);
    }
}
