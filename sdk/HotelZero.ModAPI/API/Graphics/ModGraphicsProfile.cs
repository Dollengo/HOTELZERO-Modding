using Godot;

namespace HotelZero.Modding
{
    /// <summary>
    /// Configuration profile for graphical enhancements, lighting, and post-processing effects declared by a mod.
    /// Mod developers can configure tone mapping, exposure, bloom/glow, color adjustments, and volumetric fog.
    /// </summary>
    public class ModGraphicsProfile
    {
        public string ModId { get; set; } = string.Empty;
        public int Priority { get; set; } = 100;

        // --- Bloom / Glow ---
        public bool? GlowEnabled { get; set; }
        public float? GlowIntensity { get; set; }
        public float? GlowBloom { get; set; }
        public float? GlowHdrThreshold { get; set; }

        // --- Exposure & Tone Mapping ---
        public float? TonemapExposure { get; set; }
        public Godot.Environment.ToneMapper? TonemapMode { get; set; }
        public float? TonemapWhite { get; set; }

        // --- Color Correction & Adjustments ---
        public bool? AdjustmentEnabled { get; set; }
        public float? AdjustmentBrightness { get; set; }
        public float? AdjustmentContrast { get; set; }
        public float? AdjustmentSaturation { get; set; }
        public Texture2D ColorCorrectionTexture { get; set; }

        // --- Volumetric Fog & Lighting ---
        public bool? VolumetricFogEnabled { get; set; }
        public float? VolumetricFogDensity { get; set; }
        public Color? VolumetricFogAlbedo { get; set; }
        public Color? AmbientLightColor { get; set; }
        public float? AmbientLightEnergy { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public ModGraphicsProfile() { }

        public ModGraphicsProfile(string modId, int priority = 100)
        {
            ModId = modId;
            Priority = priority;
        }

        public ModGraphicsProfile(string modId, string name, int priority = 100)
        {
            ModId = modId;
            Name = name;
            Priority = priority;
        }
    }
}
