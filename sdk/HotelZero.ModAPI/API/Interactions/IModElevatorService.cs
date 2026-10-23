using System;
using System.Collections.Generic;
using Godot;

namespace HotelZero.Modding
{
    /// <summary>
    /// Configuration for customizing the visual appearance, materials, lighting, and audio of elevator instances.
    /// </summary>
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

    /// <summary>
    /// Service for creating, customizing, and registering elevator variations and instances in custom scenes and maps.
    /// Preserves internal game systems while offering full visual and atmospheric freedom to modders.
    /// </summary>
    public interface IModElevatorService
    {
        /// <summary>
        /// Creates a new instance of the official base elevator scene with optional visual styling.
        /// </summary>
        Node3D CreateElevatorInstance(ElevatorVisualConfig visualConfig = null);

        /// <summary>
        /// Customizes the visual materials, lights, and audio of an existing elevator instance in a scene.
        /// </summary>
        void CustomizeElevator(Node3D elevatorNode, ElevatorVisualConfig visualConfig);

        /// <summary>
        /// Registers a full visual variation of the elevator scene for use across custom floors and mods.
        /// </summary>
        void RegisterElevatorVariation(string variationId, PackedScene elevatorScene, string modId = "");

        /// <summary>
        /// Retrieves a registered elevator variation or the official base scene.
        /// </summary>
        PackedScene GetElevatorScene(string variationId = "");

        /// <summary>
        /// Connects custom trigger callbacks to an elevator instance (e.g. for custom map level completion or transitions).
        /// </summary>
        void ConnectElevatorTrigger(Node3D elevatorNode, Action onActivated, Action<CharacterBody3D> onPlayerEntered = null);

        /// <summary>
        /// Returns all registered elevator variation IDs.
        /// </summary>
        IReadOnlyList<string> GetAllVariationIds();

        /// <summary>
        /// Unregisters all elevator variations registered by a specific mod.
        /// </summary>
        void UnregisterAllForMod(string modId);
    }
}
