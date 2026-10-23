using System;
using System.Collections.Generic;
using Godot;

namespace HotelZero.Modding
{
    /// <summary>
    /// Definition of a skill category (e.g. Mobility, Combat, Survival, or custom modded categories).
    /// </summary>
    public class ModSkillCategoryDefinition
    {
        public string Id { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public Texture2D Icon { get; set; }
        public string IconPath { get; set; } = string.Empty;
        public int DisplayOrder { get; set; } = 0;
        public Dictionary<string, object> CustomData { get; set; } = new();
    }

    /// <summary>
    /// Definition of a custom or overridable skill in the progression system.
    /// Allows modders to add skills, customize icons, assign costs, and attach unlock/tick logic.
    /// </summary>
    public class ModSkillDefinition
    {
        public string Id { get; set; } = string.Empty;
        public string CategoryId { get; set; } = "mobility"; // "mobility", "combat", "survival", or custom
        public int Level { get; set; } = 1;                   // 1 to 10
        public int Cost { get; set; } = 1;                    // Skill points required to unlock
        public string DisplayName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Texture2D Icon { get; set; }
        public string IconPath { get; set; } = string.Empty;  // "res://..." or mod-relative path
        public float Value { get; set; } = 0f;
        public float Duration { get; set; } = 0f;
        public float Cooldown { get; set; } = 0f;

        /// <summary>
        /// Callback executed immediately when the skill is redeemed/unlocked.
        /// </summary>
        public Action<CharacterBody3D> OnUnlocked { get; set; }

        /// <summary>
        /// Optional per-frame tick callback executed while this skill is unlocked.
        /// </summary>
        public Action<CharacterBody3D, float> OnTick { get; set; }

        /// <summary>
        /// Optional custom validation callback to determine if the player can unlock this skill.
        /// </summary>
        public Func<CharacterBody3D, bool> UnlockCondition { get; set; }

        public Dictionary<string, object> CustomProperties { get; set; } = new();
    }

    /// <summary>
    /// Official modding service for the Skills and Progression system.
    /// Provides tools to register new skills, override icons/names/descriptions, add custom categories,
    /// hook into skill unlocking, and control skill points without exposing internal source code.
    /// </summary>
    public interface IModSkillsService
    {
        /// <summary>
        /// Registers a new skill in the skill candidate pool or tree.
        /// </summary>
        void RegisterSkill(ModSkillDefinition definition);

        /// <summary>
        /// Registers a custom skill category.
        /// </summary>
        void RegisterCategory(ModSkillCategoryDefinition category);

        /// <summary>
        /// Overrides the visual icon of an existing skill using a Texture2D.
        /// </summary>
        void OverrideSkillIcon(string skillId, Texture2D icon);

        /// <summary>
        /// Overrides the visual icon of an existing skill using a resource or mod-relative path.
        /// </summary>
        void OverrideSkillIcon(string skillId, string iconPath);

        /// <summary>
        /// Overrides the display name and description of an existing skill.
        /// </summary>
        void OverrideSkillText(string skillId, string displayName, string description);

        /// <summary>
        /// Mutates an existing skill definition dynamically.
        /// </summary>
        void OverrideSkill(string skillId, Action<ModSkillDefinition> mutator);

        /// <summary>
        /// Registers a callback to be triggered when a specific skill is redeemed by the player.
        /// </summary>
        void RegisterSkillUnlockHook(string skillId, Action<CharacterBody3D> onUnlocked);

        /// <summary>
        /// Registers a custom condition determining whether a skill can currently be unlocked.
        /// </summary>
        void RegisterSkillCondition(string skillId, Func<CharacterBody3D, bool> condition);

        /// <summary>
        /// Returns all registered skills (both base game representations and modded skills).
        /// </summary>
        IReadOnlyList<ModSkillDefinition> GetAllSkills();

        /// <summary>
        /// Gets a registered skill by ID.
        /// </summary>
        ModSkillDefinition GetSkill(string skillId);

        /// <summary>
        /// Returns all registered categories.
        /// </summary>
        IReadOnlyList<ModSkillCategoryDefinition> GetCategories();

        /// <summary>
        /// Gets a category by ID.
        /// </summary>
        ModSkillCategoryDefinition GetCategory(string categoryId);

        /// <summary>
        /// Returns true if the skill is currently unlocked for the active player.
        /// </summary>
        bool IsSkillUnlocked(string skillId);

        /// <summary>Owned rank, from 0 to 2. Retained when the tree opens its second phase.</summary>
        int GetSkillRank(string skillId);

        /// <summary>Current purchase phase (1 or 2), shared by the three base-game trees.</summary>
        int GetSkillPhase();

        /// <summary>Base skill value multiplied by its owned rank.</summary>
        float GetSkillValue(string skillId);

        /// <summary>
        /// Force unlocks a skill for the active player.
        /// </summary>
        bool UnlockSkill(string skillId);

        /// <summary>
        /// Returns the player's currently available skill points.
        /// </summary>
        int GetSkillPoints();

        /// <summary>
        /// Adds skill points to the player.
        /// </summary>
        void AddSkillPoints(int points);

        /// <summary>
        /// Sets the player's available skill points directly.
        /// </summary>
        void SetSkillPoints(int points);

        /// <summary>
        /// Resets the player's skill progression, optionally refunding all spent skill points.
        /// </summary>
        void ResetSkills(bool refundPoints = true);

        /// <summary>
        /// Event fired whenever any skill is unlocked.
        /// </summary>
        event Action<string, CharacterBody3D> OnSkillUnlocked;

        /// <summary>
        /// Unregisters all skills, overrides, and hooks registered by a specific mod.
        /// </summary>
        void UnregisterAllForMod(string modId);
    }
}
