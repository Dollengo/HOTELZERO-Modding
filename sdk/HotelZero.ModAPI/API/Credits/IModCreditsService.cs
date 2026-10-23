using System;
using System.Collections.Generic;

namespace HotelZero.Modding
{
    /// <summary>
    /// Metadata for attributing community mod developers, teams, and contributors in the official HOTELZERO credits screen.
    /// </summary>
    public class ModCreditEntry
    {
        public string ModId { get; set; } = string.Empty;
        public string ModName { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string RoleOrDescription { get; set; } = string.Empty;
        public List<string> Contributors { get; set; } = new();

        public ModCreditEntry() { }

        public ModCreditEntry(string modName, string author, string roleOrDescription = "", IEnumerable<string> contributors = null, string modId = "")
        {
            ModName = modName;
            Author = author;
            RoleOrDescription = roleOrDescription;
            ModId = modId;
            if (contributors != null)
            {
                Contributors.AddRange(contributors);
            }
        }
    }

    /// <summary>
    /// Service for registering and managing mod credits seamlessly appended into the game's official credits roll.
    /// </summary>
    public interface IModCreditsService
    {
        /// <summary>
        /// Registers a mod credit entry to be displayed in the official credits roll.
        /// </summary>
        void RegisterModCredit(ModCreditEntry credit);

        /// <summary>
        /// Convenience overload to register a mod credit entry.
        /// </summary>
        void RegisterModCredit(string modName, string author, string roleOrDescription = "", IEnumerable<string> contributors = null);

        /// <summary>
        /// Unregisters all credits associated with a specific mod ID.
        /// </summary>
        void UnregisterModCredit(string modId);

        /// <summary>
        /// Returns all currently registered mod credits.
        /// </summary>
        IReadOnlyList<ModCreditEntry> GetAllModCredits();
    }
}
