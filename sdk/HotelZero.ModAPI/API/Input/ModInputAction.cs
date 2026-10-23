using System;
using System.Collections.Generic;
using Godot;

namespace HotelZero.Modding
{
    /// <summary>
    /// Custom input action registered by a C# mod.
    /// Can be bound to keyboard keys and controller buttons, remapped, and queried in gameplay.
    /// </summary>
    public class ModInputAction
    {
        public string ActionName { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = "Mods";
        public string ModId { get; set; } = string.Empty;

        public Key DefaultKey { get; set; } = Key.None;
        public JoyButton DefaultJoyButton { get; set; } = (JoyButton)(-1);
        public bool AllowRebinding { get; set; } = true;

        public bool DisablesAchievementsOnUse { get; set; } = false;
        public string DisqualificationReason { get; set; } = string.Empty;

        public Action<InputEvent> OnPressed { get; set; }
        public Action<InputEvent> OnReleased { get; set; }

        public ModInputAction() { }

        public ModInputAction(string actionName, string displayName, Key defaultKey = Key.None, JoyButton defaultJoyButton = (JoyButton)(-1))
        {
            ActionName = actionName;
            DisplayName = displayName;
            DefaultKey = defaultKey;
            DefaultJoyButton = defaultJoyButton;
        }
    }

    /// <summary>
    /// Public service interface for registering, querying, and managing custom mod inputs.
    /// </summary>
    public interface IModInputService
    {
        void RegisterAction(ModInputAction action);
        void UnregisterAction(string actionName);
        void UnregisterAllForMod(string modId);
        bool HasAction(string actionName);
        ModInputAction GetAction(string actionName);
        IReadOnlyList<ModInputAction> GetRegisteredActions();

        bool IsActionPressed(string actionName);
        bool IsActionJustPressed(string actionName);
        bool IsActionJustReleased(string actionName);
        float GetActionStrength(string actionName);

        void RebindKey(string actionName, Key newKey);
        void RebindJoypadButton(string actionName, JoyButton newButton);
        void ResetActionToDefault(string actionName);

        Key GetBoundKey(string actionName);
        JoyButton GetBoundJoyButton(string actionName);
    }
}
