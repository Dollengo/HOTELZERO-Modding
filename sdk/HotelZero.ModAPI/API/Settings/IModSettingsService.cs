using System.Collections.Generic;

namespace HotelZero.Modding
{
    /// <summary>
    /// Public service interface for declaring, accessing, saving, and persisting mod configurations.
    /// Mod developers declare settings during OnLoad, and the game automatically manages persistence and UI.
    /// </summary>
    public interface IModSettingsService
    {
        /// <summary>
        /// Registers a set of configuration options for a given mod.
        /// </summary>
        void RegisterSettings(string modId, IEnumerable<ModSettingDefinition> settings);

        /// <summary>
        /// Registers a single configuration option for a given mod.
        /// </summary>
        void RegisterSetting(string modId, ModSettingDefinition setting);

        /// <summary>
        /// Gets all registered settings for a specific mod.
        /// </summary>
        IReadOnlyList<ModSettingDefinition> GetSettingsForMod(string modId);

        /// <summary>
        /// Checks if a mod has any registered settings.
        /// </summary>
        bool HasSettings(string modId);

        /// <summary>
        /// Gets a specific setting definition by ID.
        /// </summary>
        ModSettingDefinition GetSetting(string modId, string settingId);

        /// <summary>
        /// Gets the current value of a setting with automatic type conversion and fallback.
        /// </summary>
        T GetSettingValue<T>(string modId, string settingId, T fallback = default);

        /// <summary>
        /// Sets a setting value after validating constraints, and saves automatically.
        /// </summary>
        bool SetSettingValue(string modId, string settingId, object value);

        /// <summary>
        /// Unregisters all settings for a specific mod upon unload.
        /// </summary>
        void UnregisterAllForMod(string modId);

        /// <summary>
        /// Persists all current mod settings to user storage.
        /// </summary>
        void SaveSettings();

        /// <summary>
        /// Loads saved mod settings from user storage.
        /// </summary>
        void LoadSettings();

        /// <summary>
        /// Returns true if settings can currently be edited (only in Main Menu, not during match).
        /// </summary>
        bool IsEditable { get; set; }
    }
}
