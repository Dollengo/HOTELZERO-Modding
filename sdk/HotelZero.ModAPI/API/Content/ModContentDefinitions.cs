using System;
using System.Collections.Generic;
using Godot;

namespace HotelZero.Modding
{
    // ═════════════════════════════════════════════════════════════════════
    //  1. CUSTOM ITEMS & EQUIPMENT
    // ═════════════════════════════════════════════════════════════════════

    public enum ModItemCategory
    {
        Weapon,
        TacticalEquipment,
        Armor,
        Consumable,
        PassiveRelic,
        Material,
        Custom
    }

    public enum ModItemRarity
    {
        Common,
        Uncommon,
        Rare,
        Epic,
        Legendary,
        Cursed
    }

    public class ItemSynergyDefinition
    {
        public string SynergyId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ModId { get; set; } = string.Empty;
        public List<string> RequiredItemIds { get; set; } = new();
        public Action<CharacterBody3D> OnActivated { get; set; }
        public Action<CharacterBody3D> OnDeactivated { get; set; }

        public ItemSynergyDefinition() { }

        public ItemSynergyDefinition(string synergyId, string name, string description = "")
        {
            SynergyId = synergyId;
            Name = name;
            Description = description;
        }
    }

    public class CustomModItem
    {
        public string ItemId { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ModId { get; set; } = string.Empty;

        public ModItemCategory Category { get; set; } = ModItemCategory.Consumable;
        public ModItemRarity Rarity { get; set; } = ModItemRarity.Common;

        public Texture2D Icon { get; set; }
        public int MaxStack { get; set; } = 1;
        public bool IsConsumable { get; set; } = true;
        public bool IsEquippable { get; set; } = false;

        public float ArmorRating { get; set; } = 0f;
        public string SideEffectDescription { get; set; } = string.Empty;

        public bool DisablesAchievements { get; set; } = false;
        public string DisqualificationReason { get; set; } = string.Empty;

        public List<string> SynergyWithItemIds { get; set; } = new();

        public Func<CharacterBody3D, bool> OnUse { get; set; }
        public Action<CharacterBody3D, bool> OnEquipStateChanged { get; set; }
        public Func<float, float> ModifyStaminaDrain { get; set; }
        public Func<float, float> ModifyMoveSpeed { get; set; }
        public Func<float, float> ModifyDamageDealt { get; set; }
        public Func<float, float> ModifyDamageTaken { get; set; }

        public Action<CharacterBody3D, Node3D, float> OnHitEnemy { get; set; }
        public Action<CharacterBody3D, float> OnTakeDamage { get; set; }
        public Action<CharacterBody3D, Node3D> OnKillEnemy { get; set; }
        public Action<CharacterBody3D, double> OnSideEffectTick { get; set; }
        public Action<CharacterBody3D, string> OnSynergyActivated { get; set; }

        public CustomModItem() { }

        public CustomModItem(string itemId, string displayName, string description = "")
        {
            ItemId = itemId;
            DisplayName = displayName;
            Description = description;
        }
    }

    public interface IModItemService
    {
        void RegisterItem(CustomModItem item);
        void UnregisterItem(string itemId);
        void UnregisterAllForMod(string modId);
        bool HasItem(string itemId);
        CustomModItem GetItem(string itemId);
        IReadOnlyList<CustomModItem> GetAllItems();
        bool UseItem(string itemId, CharacterBody3D player);

        void RegisterSynergy(ItemSynergyDefinition synergy);
        void UnregisterSynergy(string synergyId);
        IReadOnlyList<ItemSynergyDefinition> GetAllSynergies();
        void CheckAndApplySynergies(CharacterBody3D player, IEnumerable<string> equippedItemIds);
        IReadOnlyList<ItemSynergyDefinition> GetActiveSynergies(CharacterBody3D player);
    }

    // ═════════════════════════════════════════════════════════════════════
    //  2. CUSTOM 3D SCENARIO & PROPS
    // ═════════════════════════════════════════════════════════════════════

    public class RoomPropInjection
    {
        public string Id { get; set; } = string.Empty;
        public string ModId { get; set; } = string.Empty;
        public string TargetRoomType { get; set; } = "Corridor"; // "Corridor", "GuestRoom", "Lobby", "All"
        public float SpawnChance { get; set; } = 0.5f;
        public Vector3 RelativeOffset { get; set; } = Vector3.Zero;
        public Vector3 RelativeRotationDegrees { get; set; } = Vector3.Zero;
        public bool ModifiesWorldSave { get; set; } = true;

        public Func<Node3D> NodeFactory { get; set; }

        public RoomPropInjection() { }

        public RoomPropInjection(string id, string targetRoomType, Func<Node3D> nodeFactory, float spawnChance = 0.5f)
        {
            Id = id;
            TargetRoomType = targetRoomType;
            NodeFactory = nodeFactory;
            SpawnChance = spawnChance;
        }
    }

    public class CustomRoomDefinition
    {
        public string RoomId { get; set; } = string.Empty;
        public string RoomType { get; set; } = "Corridor";
        public string ModId { get; set; } = string.Empty;
        public PackedScene RoomScene { get; set; }
        public Vector3 Dimensions { get; set; } = new Vector3(4, 3, 4);

        public CustomRoomDefinition() { }

        public CustomRoomDefinition(string roomId, string roomType, PackedScene roomScene)
        {
            RoomId = roomId;
            RoomType = roomType;
            RoomScene = roomScene;
        }
    }

    public interface IModScenarioService
    {
        void RegisterProp(RoomPropInjection prop);
        void RegisterPropInjection(RoomPropInjection prop) => RegisterProp(prop);
        void UnregisterProp(string propId);
        void RegisterCustomRoom(CustomRoomDefinition room);
        void UnregisterCustomRoom(string roomId);
        void UnregisterAllForMod(string modId);
        void InjectIntoRoom(Node3D roomNode, string roomType, int floorNumber);
        IReadOnlyList<RoomPropInjection> GetAllProps();
        IReadOnlyList<CustomRoomDefinition> GetAllRooms();
    }

    // ═════════════════════════════════════════════════════════════════════
    //  3. CUSTOM NARRATIVE & STORY MISSIONS
    // ═════════════════════════════════════════════════════════════════════

    public class CustomStoryDefinition
    {
        public string StoryId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ModId { get; set; } = string.Empty;
        public List<string> ObjectiveIds { get; set; } = new();

        public Action<CharacterBody3D> OnStoryStarted { get; set; }
        public Action<CharacterBody3D, string> OnObjectiveCompleted { get; set; }
        public Action<CharacterBody3D, bool> OnStoryFinished { get; set; }

        public CustomStoryDefinition(string storyId, string title, string description = "")
        {
            StoryId = storyId;
            Title = title;
            Description = description;
        }
    }

    public interface IModNarrativeService
    {
        void RegisterStory(CustomStoryDefinition story);
        void UnregisterStory(string storyId);
        void UnregisterAllForMod(string modId);
        bool StartStory(string storyId, CharacterBody3D player);
        bool CompleteObjective(string storyId, string objectiveId, CharacterBody3D player);
        bool FinishStory(string storyId, CharacterBody3D player, bool success);
        IReadOnlyList<CustomStoryDefinition> GetAllStories();
    }

    // ═════════════════════════════════════════════════════════════════════
    //  4. WORLD & SAVE PERSISTENCE
    // ═════════════════════════════════════════════════════════════════════

    public class ModSaveRecord
    {
        public string ModId { get; set; } = string.Empty;
        public string Version { get; set; } = string.Empty;
        public bool ModifiesWorld { get; set; } = false;
        public bool ModifiesGameplay { get; set; } = false;
        public bool AltersAchievements { get; set; } = false;
        public string DisqualificationReason { get; set; } = string.Empty;
        public bool RequiredForLoading { get; set; } = false;
    }

    public class ModSaveSnapshot
    {
        public string SessionId { get; set; } = string.Empty;
        public long CreatedAtUtcTicks { get; set; }
        public string ApiVersion { get; set; } = "v1.0.0";
        public List<ModSaveRecord> ActiveMods { get; set; } = new();
        public bool IsEligibleForAchievements { get; set; } = true;
        public List<string> DisqualificationReasons { get; set; } = new();
    }

    public interface IModSaveService
    {
        ModSaveSnapshot CurrentSessionSnapshot { get; }
        ModSaveSnapshot CaptureSessionSnapshot(string sessionId, IEnumerable<ModInfo> activeMods);
        ModSaveSnapshot CaptureSessionSnapshot(IEnumerable<ModInfo> activeMods);
        void PersistCurrentSnapshot();
        ModSaveSnapshot LoadSessionSnapshot(string sessionId);
    }
}
