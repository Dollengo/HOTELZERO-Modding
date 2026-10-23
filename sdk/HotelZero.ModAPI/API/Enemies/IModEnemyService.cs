using System;
using System.Collections.Generic;
using Godot;

namespace HotelZero.Modding
{
    // ═════════════════════════════════════════════════════════════════════
    //  PRIORITY 2: CUSTOM ENEMIES & BOSSES API
    // ═════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Archetype for enemy behavior.
    /// </summary>
    public enum EnemyBehaviorArchetype
    {
        StandardZombie,
        HunterStalker,    // Hunts isolated players
        MimicDisguise,    // Disguises as furniture/prop
        Ambusher,         // Hides in dark corners
        RangedSniper,     // Keeps distance and shoots
        SwarmMinion,      // Small, fast, aggressive in groups
        JuggernautTank,   // Heavy armored, unstoppable
        Custom
    }

    /// <summary>
    /// Definition for custom standard and mini-boss enemies.
    /// </summary>
    public class CustomEnemyDefinition
    {
        public string EnemyId { get; set; } = string.Empty;
        public string DisplayName { get; set; } = "Custom Enemy";
        public string ModId { get; set; } = string.Empty;
        public EnemyBehaviorArchetype Archetype { get; set; } = EnemyBehaviorArchetype.StandardZombie;

        public float MaxHealth { get; set; } = 100f;
        public float BaseSpeed { get; set; } = 5.0f;
        public float RunSpeedMultiplier { get; set; } = 1.8f;
        public float AttackDamage { get; set; } = 20.0f;
        public float AttackCooldown { get; set; } = 1.0f;
        public float PreferredRange { get; set; } = 3.0f;

        public int MoneyReward { get; set; } = 50;
        public int FloorSpawnMin { get; set; } = 1;
        public int FloorSpawnMax { get; set; } = 999;
        public float SpawnWeight { get; set; } = 1.0f;

        public bool IsBoss { get; set; } = false;
        public bool IsMiniBoss { get; set; } = false;

        public PackedScene VisualScene { get; set; }
        public AudioStream AlertSound { get; set; }
        public AudioStream AttackSound { get; set; }
        public AudioStream DeathSound { get; set; }

        public Action<CharacterBody3D> OnSpawned { get; set; }
        public Action<CharacterBody3D, Node3D, float> OnAttack { get; set; }
        public Action<CharacterBody3D, Node3D> OnKilled { get; set; }

        public CustomEnemyDefinition() { }

        public CustomEnemyDefinition(string enemyId, string displayName, string modId = "")
        {
            EnemyId = enemyId;
            DisplayName = displayName;
            ModId = modId;
        }
    }

    /// <summary>
    /// Specialized Boss definition for milestone and 10-floor encounter alternatives.
    /// </summary>
    public class CustomBossDefinition : CustomEnemyDefinition
    {
        public string BossTitle { get; set; } = "Hotel Nightmare";
        public string BossSubtitle { get; set; } = "Floor Guardian";
        public AudioStream BossMusicTrack { get; set; }
        public int PhasesCount { get; set; } = 2;

        /// <summary>
        /// Floors where this boss can spawn as an alternative encounter (e.g. 10, 20, 30).
        /// </summary>
        public List<int> TargetFloors { get; set; } = new() { 10, 20, 30 };

        public Action<CharacterBody3D, int> OnPhaseChanged { get; set; }

        public CustomBossDefinition()
        {
            IsBoss = true;
            MaxHealth = 1500f;
            AttackDamage = 45f;
            MoneyReward = 500;
        }

        public CustomBossDefinition(string bossId, string displayName, string modId = "") : base(bossId, displayName, modId)
        {
            IsBoss = true;
            MaxHealth = 1500f;
            AttackDamage = 45f;
            MoneyReward = 500;
        }
    }

    /// <summary>
    /// Special archetype for a stalker/hunter boss that hunts isolated players.
    /// </summary>
    public class HunterBossArchetype
    {
        public string BossId { get; set; } = string.Empty;
        public float IsolationDistanceThreshold { get; set; } = 15.0f;
        public float EnrageSpeedMultiplier { get; set; } = 1.6f;
        public bool StealthWhenStalking { get; set; } = true;
        public Action<CharacterBody3D, CharacterBody3D> OnTargetIsolatedPlayer { get; set; }
    }

    /// <summary>
    /// Definition for mimic enemies that disguise themselves as hotel props (plants, chairs, luggage, crates).
    /// </summary>
    public class MimicPropDefinition
    {
        public string MimicId { get; set; } = string.Empty;
        public string ModId { get; set; } = string.Empty;
        public string DisguisePropType { get; set; } = "plant"; // "plant", "chair", "chest", "luggage", "ammo_crate"
        public PackedScene DisguiseScene { get; set; }
        public string AmbushEnemyId { get; set; } = string.Empty;
        public float TriggerRadius { get; set; } = 2.2f;
        public float SurpriseAttackDamage { get; set; } = 35.0f;
        public AudioStream RevealSound { get; set; }
        public Action<Node3D, CharacterBody3D> OnAmbushTriggered { get; set; }
    }

    /// <summary>
    /// Hook interface for modders to enhance, modernize, or rewrite enemy AI decisions.
    /// </summary>
    public interface IEnemyAiHook
    {
        string HookId { get; }
        string ModId { get; }
        int Priority { get; }

        bool ShouldIntercept(CharacterBody3D enemy);
        void OnAiDecision(CharacterBody3D enemy, CharacterBody3D currentTarget, ref Vector3 targetVelocity, ref bool shouldAttack, double delta);
        void OnEnemyDamaged(CharacterBody3D enemy, ref float damage, Node3D attacker);
        void OnEnemyAlerted(CharacterBody3D enemy, CharacterBody3D target);
    }

    /// <summary>
    /// Service for registering and managing custom enemies, bosses, mimics, floor boss alternatives, and AI hooks.
    /// </summary>
    public interface IModEnemyService
    {
        void RegisterEnemy(CustomEnemyDefinition enemy);
        void RegisterBoss(CustomBossDefinition boss);
        void RegisterFloorBossAlternative(int floorNumber, CustomBossDefinition boss, float weight = 1.0f);
        void RegisterMimic(MimicPropDefinition mimic);
        void RegisterAiHook(IEnemyAiHook hook);

        void UnregisterEnemy(string enemyId);
        void UnregisterBoss(string bossId);
        void UnregisterAiHook(string hookId);
        void UnregisterAllForMod(string modId);

        CustomEnemyDefinition GetEnemy(string enemyId);
        CustomBossDefinition GetBoss(string bossId);
        CustomBossDefinition GetAlternativeBossForFloor(int floorNumber);
        IReadOnlyList<CustomEnemyDefinition> GetAllEnemies();
        IReadOnlyList<CustomBossDefinition> GetAllBosses();
        IReadOnlyList<MimicPropDefinition> GetAllMimics();
        IReadOnlyList<IEnemyAiHook> GetActiveAiHooks();

        Node3D SpawnEnemy(string enemyId, Vector3 globalPosition);
        Node3D SpawnBoss(string bossId, Vector3 globalPosition);
    }
}
