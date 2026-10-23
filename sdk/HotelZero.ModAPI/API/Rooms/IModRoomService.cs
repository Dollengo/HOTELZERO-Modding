using System;
using System.Collections.Generic;
using Godot;

namespace HotelZero.Modding
{
    // ═════════════════════════════════════════════════════════════════════
    //  PRIORITY 3: ROOMS, FLOORS & ROOM PACKS API
    // ═════════════════════════════════════════════════════════════════════

    public enum FloorTheme
    {
        StandardHotel,
        AbandonedHotel,
        Hospital,
        Laboratory,
        LuxuryHotel,
        UndergroundVault,
        HauntedAsylum,
        Custom
    }

    public enum TrapType
    {
        None,
        ToxicGas,
        FloorSpikes,
        LaserGrid,
        FallingDebris,
        MovingWalls,
        DarknessCurse
    }

    public enum PuzzleType
    {
        None,
        KeycardLock,
        SequenceButtons,
        RiddleTerminal,
        PressurePlates,
        WireConnect
    }

    public class CustomFloorPack
    {
        public string PackId { get; set; } = string.Empty;
        public string ThemeName { get; set; } = "Abandoned Hospital";
        public string ModId { get; set; } = string.Empty;
        public FloorTheme Theme { get; set; } = FloorTheme.Hospital;

        public List<PackedScene> RoomScenes { get; set; } = new();
        public List<PackedScene> CorridorScenes { get; set; } = new();
        public PackedScene ElevatorScene { get; set; }

        public Color AmbientLightingColor { get; set; } = new Color(0.2f, 0.25f, 0.3f);
        public float LightEnergy { get; set; } = 0.8f;
        public AudioStream AmbientMusic { get; set; }

        public int AppliesToFloorMin { get; set; } = 1;
        public int AppliesToFloorMax { get; set; } = 999;
        public float AppearanceWeight { get; set; } = 1.0f;

        public CustomFloorPack() { }

        public CustomFloorPack(string packId, string themeName, FloorTheme theme, string modId = "")
        {
            PackId = packId;
            ThemeName = themeName;
            Theme = theme;
            ModId = modId;
        }
    }

    public class CustomRoomPack
    {
        public string PackId { get; set; } = string.Empty;
        public string ModId { get; set; } = string.Empty;
        public string DisplayName { get; set; } = "Specialty Rooms";
        public List<CustomRoomDefinition> Rooms { get; set; } = new();

        public CustomRoomPack() { }

        public CustomRoomPack(string packId, string displayName, string modId = "")
        {
            PackId = packId;
            DisplayName = displayName;
            ModId = modId;
        }
    }

    public class TrapRoomDefinition
    {
        public string RoomId { get; set; } = string.Empty;
        public string ModId { get; set; } = string.Empty;
        public PackedScene RoomScene { get; set; }
        public TrapType Trap { get; set; } = TrapType.ToxicGas;
        public PuzzleType Puzzle { get; set; } = PuzzleType.KeycardLock;
        public string RewardItemId { get; set; } = string.Empty;
        public int MoneyReward { get; set; } = 200;
        public float SpawnWeight { get; set; } = 0.25f;

        public Action<Node3D, CharacterBody3D> OnTrapTriggered { get; set; }
        public Action<Node3D, CharacterBody3D> OnPuzzleSolved { get; set; }
    }

    public class CustomFloorEventDefinition
    {
        public string EventId { get; set; } = string.Empty;
        public string Title { get; set; } = "Blackout Event";
        public string Description { get; set; } = "All lights are extinguished and enemies become hypersensitive.";
        public string ModId { get; set; } = string.Empty;

        public float DurationSeconds { get; set; } = 0; // 0 = entire floor
        public float ChancePerFloor { get; set; } = 0.15f;
        public AudioStream EventSirenOrSound { get; set; }

        public Action<Node3D, int> OnEventStarted { get; set; }
        public Action<Node3D, double> OnEventTick { get; set; }
        public Action<Node3D> OnEventEnded { get; set; }

        public CustomFloorEventDefinition() { }

        public CustomFloorEventDefinition(string eventId, string title, string description = "")
        {
            EventId = eventId;
            Title = title;
            Description = description;
        }
    }

    /// <summary>
    /// Definition for custom room scenes registered directly into procedural generation.
    /// Supports floor constraints, corridor context matching, selection weights, and spawn callbacks.
    /// </summary>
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

        public CustomProceduralRoom() { }

        public CustomProceduralRoom(string roomId, PackedScene roomScene, float weight = 1.0f, int minFloor = 1, int maxFloor = 999, string modId = "")
        {
            RoomId = roomId;
            RoomScene = roomScene;
            SelectionWeight = weight;
            MinFloor = minFloor;
            MaxFloor = maxFloor;
            ModId = modId;
        }
    }

    public interface IModRoomService
    {
        void RegisterFloorPack(CustomFloorPack pack);
        void RegisterRoomPack(CustomRoomPack pack);
        void RegisterTrapRoom(TrapRoomDefinition trapRoom);
        void RegisterFloorEvent(CustomFloorEventDefinition floorEvent);

        // --- Procedural Generation Room Registration ---
        void RegisterProceduralRoom(CustomProceduralRoom room);
        void UnregisterProceduralRoom(string roomId);
        IReadOnlyList<CustomProceduralRoom> GetAllProceduralRooms();
        CustomProceduralRoom SelectProceduralRoom(int floorNumber, string corridorContext = "Standard", RandomNumberGenerator rng = null);

        void UnregisterFloorPack(string packId);
        void UnregisterRoomPack(string packId);
        void UnregisterTrapRoom(string roomId);
        void UnregisterFloorEvent(string eventId);
        void UnregisterAllForMod(string modId);

        CustomFloorPack GetFloorPack(string packId);
        CustomFloorPack GetFloorPackForFloor(int floorNumber);
        IReadOnlyList<CustomFloorPack> GetAllFloorPacks();
        IReadOnlyList<CustomRoomPack> GetAllRoomPacks();
        IReadOnlyList<TrapRoomDefinition> GetAllTrapRooms();
        IReadOnlyList<CustomFloorEventDefinition> GetAllFloorEvents();

        void TriggerFloorEvent(string eventId, Node3D floorRoot, int floorNumber);
    }
}
