using System;
using System.Collections.Generic;
using Godot;

namespace HotelZero.Modding
{
    // ═════════════════════════════════════════════════════════════════════
    //  PRIORITY 4: CUSTOM BUILDS & ABILITIES API
    // ═════════════════════════════════════════════════════════════════════

    public class CustomAbilityDefinition
    {
        public string AbilityId { get; set; } = string.Empty;
        public string DisplayName { get; set; } = "Active Ability";
        public string Description { get; set; } = string.Empty;
        public string ModId { get; set; } = string.Empty;

        public Texture2D Icon { get; set; }
        public float CooldownSeconds { get; set; } = 10.0f;
        public float StaminaCost { get; set; } = 25.0f;

        public Action<CharacterBody3D> OnActivate { get; set; }
        public Action<CharacterBody3D, double> OnUpdate { get; set; }

        public CustomAbilityDefinition() { }

        public CustomAbilityDefinition(string abilityId, string displayName, string description = "")
        {
            AbilityId = abilityId;
            DisplayName = displayName;
            Description = description;
        }
    }

    public class CustomPassiveEffect
    {
        public string EffectId { get; set; } = string.Empty;
        public string DisplayName { get; set; } = "Passive Perk";
        public string Description { get; set; } = string.Empty;
        public string ModId { get; set; } = string.Empty;
        public int MaxStacks { get; set; } = 1;

        public Func<float, float> ModifyMoveSpeed { get; set; }
        public Func<float, float> ModifyDamageDealt { get; set; }
        public Func<float, float> ModifyDamageTaken { get; set; }
        public Func<float, float> ModifyStaminaDrain { get; set; }

        /// <summary>
        /// Triggered when the player kills an enemy. Perfect for chain reaction explosions, lifesteal, or speed bursts.
        /// </summary>
        public Action<CharacterBody3D, Node3D, float> OnKillEnemy { get; set; }

        /// <summary>
        /// Triggered when the player deals damage to an enemy.
        /// </summary>
        public Action<CharacterBody3D, Node3D, float> OnHitEnemy { get; set; }

        public Action<CharacterBody3D, double> OnTick { get; set; }

        public CustomPassiveEffect() { }

        public CustomPassiveEffect(string effectId, string displayName, string description = "")
        {
            EffectId = effectId;
            DisplayName = displayName;
            Description = description;
        }
    }

    public class UpgradeCardDefinition
    {
        public string CardId { get; set; } = string.Empty;
        public string Title { get; set; } = "Card Perk";
        public string Description { get; set; } = string.Empty;
        public string ModId { get; set; } = string.Empty;
        public ModItemRarity Rarity { get; set; } = ModItemRarity.Common;
        public Texture2D Icon { get; set; }

        public Action<CharacterBody3D> OnSelected { get; set; }

        public UpgradeCardDefinition() { }

        public UpgradeCardDefinition(string cardId, string title, string description = "")
        {
            CardId = cardId;
            Title = title;
            Description = description;
        }
    }

    public interface IModAbilityService
    {
        void RegisterAbility(CustomAbilityDefinition ability);
        void RegisterPassive(CustomPassiveEffect passive);
        void RegisterUpgradeCard(UpgradeCardDefinition card);

        void UnregisterAbility(string abilityId);
        void UnregisterPassive(string effectId);
        void UnregisterUpgradeCard(string cardId);
        void UnregisterAllForMod(string modId);

        bool TriggerAbility(CharacterBody3D player, string abilityId);
        void ApplyPassive(CharacterBody3D player, string effectId, int stacks = 1);
        void RemovePassive(CharacterBody3D player, string effectId);
        IReadOnlyList<CustomPassiveEffect> GetPlayerPassives(CharacterBody3D player);
        IReadOnlyList<CustomAbilityDefinition> GetAllAbilities();
        IReadOnlyList<UpgradeCardDefinition> GetRandomUpgradeCards(int count = 3);
    }
}
