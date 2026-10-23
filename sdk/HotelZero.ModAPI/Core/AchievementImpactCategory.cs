using System;

namespace HotelZero.Modding
{
    /// <summary>
    /// Classification of a mod's impact on game balance and achievement eligibility.
    /// Calculated dynamically by the ModManager based on actual features, permissions,
    /// hooks, and systems affected — never relying solely on author self-declaration.
    /// </summary>
    public enum AchievementImpactCategory
    {
        /// <summary>
        /// Purely visual, audio, or cosmetic alterations with no gameplay advantage or challenge bypass.
        /// Achievements remain fully ENABLED.
        /// </summary>
        Cosmetic = 0,

        /// <summary>
        /// New content (skins, vanity items, custom rooms) verified not to invalidate challenge rules.
        /// Achievements remain fully ENABLED.
        /// </summary>
        CompatibleContent = 1,

        /// <summary>
        /// Modifications that alter gameplay rules, progression, enemy stats, or player capabilities
        /// without direct cheat mechanics. Disqualifies affected achievements.
        /// </summary>
        GameplayImpact = 2,

        /// <summary>
        /// Cheats, God Mode, infinite stamina, super jump, wall passing, stat falsification,
        /// or direct attempts to manipulate achievements. Disqualifies ALL achievements in the session.
        /// </summary>
        CheatOrTamper = 3,

        /// <summary>
        /// Mods running custom unrestricted assemblies or scripts whose gameplay impact cannot be
        /// guaranteed safe. Follows conservative policy: achievements are disabled.
        /// </summary>
        Unverifiable = 4
    }
}
