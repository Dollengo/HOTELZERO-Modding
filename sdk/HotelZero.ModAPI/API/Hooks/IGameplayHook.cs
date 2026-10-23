using System;
using Godot;

namespace HotelZero.Modding
{
    /// <summary>
    /// Base interface for all official HOTELZERO gameplay extension hooks.
    /// Hooks define execution priority and identifier.
    /// </summary>
    public interface IGameplayHook
    {
        /// <summary>
        /// Unique identifier for this hook instance.
        /// </summary>
        string HookId { get; }

        /// <summary>
        /// Priority for ordering multiple hooks. Lower numbers execute earlier. Default is 100.
        /// </summary>
        int Priority => 100;
    }

    /// <summary>
    /// Extension hook for modifying player stamina regeneration, costs, and unlimited stamina.
    /// </summary>
    public interface IStaminaHook : IGameplayHook
    {
        /// <summary>
        /// If true, the player is granted infinite stamina.
        /// NOTE: This classifies the mod as CheatOrTamper and disables achievements for the session!
        /// </summary>
        bool IsInfiniteStaminaRequested => false;

        /// <summary>
        /// Modifies the stamina regeneration rate. Base rate is passed in.
        /// </summary>
        float ModifyStaminaRegen(float baseRegen) => baseRegen;

        /// <summary>
        /// Modifies the stamina cost for specific actions ("dash", "kick", "slide", "wall_jump").
        /// </summary>
        float ModifyStaminaCost(float baseCost, string actionType) => baseCost;
    }

    /// <summary>
    /// Extension hook for modifying player jump behavior, forces, and air jumps.
    /// </summary>
    public interface IJumpHook : IGameplayHook
    {
        /// <summary>
        /// If true, player can jump while airborne without touching ground or wall.
        /// NOTE: Alters fundamental challenge rules and disables affected achievements!
        /// </summary>
        bool CanAirJump => false;

        /// <summary>
        /// Modifies ground jump velocity / force.
        /// </summary>
        float ModifyJumpForce(float baseForce) => baseForce;

        /// <summary>
        /// Callback triggered whenever the player initiates a jump.
        /// </summary>
        void OnJump(CharacterBody3D player) { }
    }

    /// <summary>
    /// Extension hook for modifying player movement speed, noclip, and traversal mechanics.
    /// </summary>
    public interface IMovementHook : IGameplayHook
    {
        /// <summary>
        /// Modifies horizontal movement speed multiplier.
        /// </summary>
        float ModifyMoveSpeed(float baseSpeed) => baseSpeed;

        /// <summary>
        /// Modifies slide speed multiplier.
        /// </summary>
        float ModifySlideSpeed(float baseSpeed) => baseSpeed;

        /// <summary>
        /// Modifies dash speed multiplier.
        /// </summary>
        float ModifyDashSpeed(float baseSpeed) => baseSpeed;

        /// <summary>
        /// If true, disables collision geometry traversal limitations (ghost mode / noclip).
        /// NOTE: Disables all achievements for the session!
        /// </summary>
        bool IsNoclipRequested => false;
    }

    /// <summary>
    /// Extension hook for modifying weapon mechanics, combat damage, and player vulnerability.
    /// </summary>
    public interface ICombatHook : IGameplayHook
    {
        /// <summary>
        /// If true, the player takes zero damage from any source (God Mode / Invulnerability).
        /// NOTE: Disables all achievements for the session!
        /// </summary>
        bool IsInvulnerabilityRequested => false;

        /// <summary>
        /// Modifies damage dealt to enemies by weapons.
        /// </summary>
        float ModifyDamageDealt(float baseDamage, string weaponType) => baseDamage;

        /// <summary>
        /// Modifies damage received by player from enemy attacks or environment.
        /// </summary>
        float ModifyDamageReceived(float baseDamage, Node source) => baseDamage;
    }

    /// <summary>
    /// Extension hook for modifying enemy AI, health, speed, and spawn behaviors.
    /// </summary>
    public interface IEnemyHook : IGameplayHook
    {
        /// <summary>
        /// Called when an enemy is spawned in the level.
        /// </summary>
        void OnEnemySpawned(CharacterBody3D enemy) { }

        /// <summary>
        /// Modifies enemy attributes (health, speed, attack cooldown) before initialization.
        /// </summary>
        void ModifyEnemyStats(CharacterBody3D enemy, ref float health, ref float speed, ref float attackCooldown) { }
    }

    /// <summary>
    /// Extension hook for modifying procedural level generation, rooms, and corridors.
    /// </summary>
    public interface ILevelGenHook : IGameplayHook
    {
        /// <summary>
        /// Called before generating a floor. Can adjust floor parameters or seed.
        /// </summary>
        void OnBeforeGenerateLevel(int floor) { }

        /// <summary>
        /// Called when a procedural room is instantiated. Allows decorating or altering the room.
        /// </summary>
        void OnRoomSpawned(Node3D roomNode, string roomType) { }
    }

    /// <summary>
    /// Extension hook for global game lifecycle events (player spawn, death, enemy killed, floor change).
    /// </summary>
    public interface IGameEventHook : IGameplayHook
    {
        void OnPlayerSpawned(CharacterBody3D player) { }
        void OnPlayerDied(CharacterBody3D player) { }
        void OnEnemyKilled(CharacterBody3D enemy, Node killer) { }
        void OnFloorChanged(int newFloor) { }
    }
}
