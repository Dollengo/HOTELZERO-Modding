using System;
using System.Collections.Generic;
using Godot;

namespace HotelZero.Modding
{
    public enum ModSceneCategory
    {
        Standard,
        SecretRoom,
        DungeonFloor,
        CustomMap,
        Minigame
    }

    public class SceneTransitionParameters
    {
        public bool FadeOut { get; set; } = true;
        public float FadeDuration { get; set; } = 0.5f;
        public Vector3? TargetSpawnPoint { get; set; }
        public Dictionary<string, object> CustomData { get; set; } = new();
    }

    public class SecretRoomTrigger
    {
        public string TriggerId { get; set; } = Guid.NewGuid().ToString();
        public string TargetRoomType { get; set; } = "Corridor";
        public float SpawnChance { get; set; } = 0.25f;
        public string SecretDoorPrompt { get; set; } = "Examine Hidden Wall Panel";
        public string TargetSecretRoomId { get; set; }
    }

    public class RoomVariationDefinition
    {
        public string VariationId { get; set; } = string.Empty;
        public string ModId { get; set; } = string.Empty;
        public string TargetBaseRoomType { get; set; } = "GuestRoom";
        public float Weight { get; set; } = 1.0f;
        public PackedScene VariationScene { get; set; }
        public string RelativeScenePath { get; set; }
        public bool ModifiesGameplayBalance { get; set; } = false;
        public Action<Node3D> OnRoomGenerated { get; set; }
    }

    /// <summary>
    /// Explicitly authorized base game scenes permitted for controlled replacement or post-instantiation customization.
    /// </summary>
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

    /// <summary>
    /// Rule defining post-instantiation decoration and customization on game scenes.
    /// </summary>
    public class SceneCustomizationRule
    {
        public string TargetScenePath { get; set; } = string.Empty;
        public string ModId { get; set; } = string.Empty;
        public Action<Node> OnInstantiated { get; set; }
    }

    /// <summary>
    /// Service for registering custom scenes, secret rooms, procedural room variations, authorized scene overrides, and executing scene transitions.
    /// </summary>
    public interface IModSceneService
    {
        void RegisterScene(string sceneId, PackedScene scene, ModSceneCategory category = ModSceneCategory.Standard);
        void RegisterScene(string sceneId, string relativeTscnPath, ModSceneCategory category = ModSceneCategory.Standard);
        void RegisterSecretRoom(string secretRoomId, PackedScene roomScene, SecretRoomTrigger trigger = null);
        void RegisterRoomVariation(RoomVariationDefinition variation);

        // --- Controlled Scene Overrides & Customization ---
        void RegisterSceneOverride(ModAuthorizedScene sceneType, PackedScene customScene, string modId = "");
        void RegisterSceneOverride(string targetScenePath, PackedScene customScene, string modId = "");
        PackedScene GetSceneOverride(string targetScenePath);
        PackedScene GetSceneOverride(ModAuthorizedScene sceneType);
        bool HasSceneOverride(string targetScenePath);
        bool HasSceneOverride(ModAuthorizedScene sceneType);

        void RegisterSceneCustomizer(ModAuthorizedScene sceneType, Action<Node> onSceneInstantiated, string modId = "");
        void RegisterSceneCustomizer(string targetScenePath, Action<Node> onSceneInstantiated, string modId = "");
        void ApplySceneCustomizers(string scenePath, Node rootNode);
        void ApplySceneCustomizers(ModAuthorizedScene sceneType, Node rootNode);

        string GetAuthorizedScenePath(ModAuthorizedScene sceneType);

        bool TransitionToScene(string sceneId, SceneTransitionParameters parameters = null);
        bool ReturnToPreviousScene();
        string GetCurrentSceneId();
        Node3D InstantiateModScene(string sceneId);

        /// <summary>
        /// Loads a Godot PackedScene from a project or mod-relative path.
        /// </summary>
        PackedScene LoadScene(string scenePath);

        /// <summary>
        /// Instantiates a custom UI scene (Control) registered or loaded from path.
        /// </summary>
        Control InstantiateUiScene(string sceneIdOrPath);

        /// <summary>
        /// Instantiates a custom 3D scene (Node3D) registered or loaded from path.
        /// </summary>
        Node3D Instantiate3DScene(string sceneIdOrPath);

        /// <summary>
        /// Instantiates a scene as a strongly typed Node.
        /// </summary>
        T InstantiateScene<T>(string sceneIdOrPath) where T : Node;

        event Action<string> OnSceneLoading;
        event Action<string> OnSceneLoaded;

        void UnregisterAllForMod(string modId);
    }
}
