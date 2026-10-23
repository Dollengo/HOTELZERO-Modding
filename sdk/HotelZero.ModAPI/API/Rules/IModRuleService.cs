using System;
using System.Collections.Generic;
using Godot;

namespace HotelZero.Modding
{
    // ═════════════════════════════════════════════════════════════════════
    //  PRIORITY 5: CHAOS & CHALLENGE MODS / MATCH RULES API
    // ═════════════════════════════════════════════════════════════════════

    public class CustomMatchRule
    {
        public string RuleId { get; set; } = string.Empty;
        public string DisplayName { get; set; } = "Match Mutator";
        public string Description { get; set; } = string.Empty;
        public string ModId { get; set; } = string.Empty;
        public bool DisablesAchievements { get; set; } = true;

        public Action<int> OnFloorStarted { get; set; }
        public Action<CharacterBody3D> OnPlayerSpawned { get; set; }
        public Action<CharacterBody3D, float> OnPlayerTakeDamage { get; set; }
        public Action<CharacterBody3D, float> OnEnemyTakeDamage { get; set; }
        public Action<double> OnProcess { get; set; }

        public CustomMatchRule() { }

        public CustomMatchRule(string ruleId, string displayName, string description = "")
        {
            RuleId = ruleId;
            DisplayName = displayName;
            Description = description;
        }
    }

    public interface IModRuleService
    {
        void RegisterRule(CustomMatchRule rule);
        void UnregisterRule(string ruleId);
        void UnregisterAllForMod(string modId);

        void EnableRule(string ruleId);
        void DisableRule(string ruleId);
        bool IsRuleActive(string ruleId);
        IReadOnlyList<CustomMatchRule> GetActiveRules();

        // Built-in community challenge mutators
        void EnableEscalatingFloorHazard(float damageScalePerFloor = 0.10f, float speedScalePerFloor = 0.05f);
        void EnableChaosMutator(float intervalSeconds = 30f);
        void EnablePartyBossScaling(float healthScalePerPlayer = 0.50f);
        void EnableTimeTrial(float startingSeconds = 120f, float bonusSecondsPerKill = 5f);
        void EnableHardcoreScarcity(float ammoScarcityMultiplier = 0.5f);
    }
}
