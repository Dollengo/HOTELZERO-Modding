using System;
using System.Collections.Generic;
using Godot;

namespace HotelZero.Modding
{
    // ═════════════════════════════════════════════════════════════════════
    //  PRIORITY 6: UI, HUD & CUSTOMIZATION API
    // ═════════════════════════════════════════════════════════════════════

    public class CustomHudElement
    {
        public string ElementId { get; set; } = string.Empty;
        public string ModId { get; set; } = string.Empty;
        public int Layer { get; set; } = 10;
        public bool VisibleInPauseMenu { get; set; } = false;
        public Func<Control> Factory { get; set; }

        public CustomHudElement() { }

        public CustomHudElement(string elementId, Func<Control> factory, int layer = 10)
        {
            ElementId = elementId;
            Factory = factory;
            Layer = layer;
        }
    }

    public class CameraModifierConfig
    {
        public float FovOffset { get; set; } = 0.0f;
        public float CameraBobMultiplier { get; set; } = 1.0f;
        public float ScreenShakeMultiplier { get; set; } = 1.0f;
        public float TiltAngleOffset { get; set; } = 0.0f;
        public bool ReduceFlashes { get; set; } = false;
    }

    public class TypographyOverrideRule
    {
        public string TargetNodeNameOrType { get; set; } = string.Empty; // e.g. "Label", "Button", "Mods", "*" or exact Node Name
        public Font Font { get; set; }
        public int? FontSize { get; set; }
        public HorizontalAlignment? HorizontalAlign { get; set; }
        public VerticalAlignment? VerticalAlign { get; set; }
        public Color? FontColor { get; set; }
        public string Text { get; set; }
    }

    public interface IModUiService
    {
        // --- Font, Text, Size & Alignment Customization ---
        void SetGlobalFont(Font font);
        Font GetGlobalFont();
        void SetControlFont(Control control, Font font);
        void SetControlFontSize(Control control, int fontSize);
        void SetControlAlignment(Control control, HorizontalAlignment? horizontalAlign = null, VerticalAlignment? verticalAlign = null);
        void SetControlText(Control control, string text);

        void RegisterTypographyOverride(string modId, TypographyOverrideRule rule);
        void RegisterTextOverride(string originalTextOrKey, string replacementText);
        string GetTextOverride(string originalTextOrKey);
        void ApplyTypographyOverrides(Node rootNode);

        // --- HUD, Camera & Crosshairs ---
        void RegisterHudElement(CustomHudElement element);
        void RemoveHudElement(string elementId);
        void UnregisterAllForMod(string modId);

        void SetCameraModifier(CameraModifierConfig config);
        CameraModifierConfig GetCameraModifier();

        void SetCrosshairCustomization(Texture2D texture, Color? tint = null);
        void ResetCrosshair();

        IReadOnlyList<CustomHudElement> GetAllHudElements();

        // --- Safe HUD & Gameplay Telemetry ---
        PlayerHudState GetPlayerHudState();

        // --- Menu Customization Hooks ---
        void RegisterEquipmentMenuCustomizer(Action<Control> customizer);
        void RegisterPauseMenuCustomizer(Action<Control> customizer);
        void RegisterMainMenuCustomizer(Action<Control> customizer);
        void ApplyEquipmentMenuCustomizers(Control equipmentMenuNode);
        void ApplyPauseMenuCustomizers(Control pauseMenuNode);
        void ApplyMainMenuCustomizers(Control mainMenuNode);
    }

    /// <summary>
    /// Safe, read-only telemetry snapshot of player and gameplay state for custom HUD elements and mod UI.
    /// Exposes necessary display data without distributing or exposing internal Player scripts.
    /// </summary>
    public class PlayerHudState
    {
        public int CurrentHealth { get; set; } = 100;
        public int MaxHealth { get; set; } = 100;
        public int CurrentAmmo { get; set; } = 0;
        public int CurrentReserveAmmo { get; set; } = 0;
        public int CurrentPockets { get; set; } = 0;
        public int CurrentMoney { get; set; } = 0;
        public int CurrentFloor { get; set; } = 1;
        public string CurrentWeaponName { get; set; } = string.Empty;
        public bool IsAlive { get; set; } = true;
        public bool IsInElevator { get; set; } = false;
    }
}
