using System;
using System.Collections.Generic;
using Godot;
using HotelZero.Modding;

namespace RetroHotel_Cosmetic
{
    /// <summary>
    /// Purely cosmetic visual enhancement mod for HOTELZERO.
    /// Demonstrates:
    /// 1. Cosmetic categorization that preserves 100% achievement eligibility.
    /// 2. Configurable retro shader settings (Film Grain, Vignette, Color Warmth).
    /// 3. Real-time shader & graphics profile updates in both MainMenu and PauseMenu.
    /// </summary>
    public class RetroHotelEntry : IMod
    {
        private IModContext _context;
        private CanvasLayer _overlayLayer;
        private ColorRect _overlayRect;
        private ShaderMaterial _overlayMaterial;
        private ModGraphicsProfile _graphicsProfile;

        private ModBoolSetting _grainSetting;
        private ModNumericSetting _vignetteSetting;
        private ModChoiceSetting _colorFilter;

        private const string RetroShaderCode = @"
shader_type canvas_item;

uniform float vignette_intensity : hint_range(0.0, 1.0) = 0.45;
uniform bool enable_grain = true;
uniform float grain_amount : hint_range(0.0, 0.2) = 0.04;
uniform vec4 tint_color : source_color = vec4(1.0, 0.98, 0.92, 1.0);

float random(vec2 uv) {
    return fract(sin(dot(uv.xy, vec2(12.9898, 78.233))) * 43758.5453123);
}

void fragment() {
    vec2 uv = SCREEN_UV;

    // Vignette
    vec2 center = uv - 0.5;
    float dist = length(center);
    float vignette = smoothstep(0.85, 0.2, dist * (1.0 + vignette_intensity));

    // Film grain
    float grain = 0.0;
    if (enable_grain) {
        float noise = random(uv + vec2(TIME * 0.13, TIME * 0.27));
        grain = (noise - 0.5) * grain_amount;
    }

    vec4 col = vec4(0.0, 0.0, 0.0, (1.0 - vignette) * vignette_intensity * 0.85);
    col.rgb += grain;
    col.a = clamp(col.a + abs(grain) * 1.5, 0.0, 0.85);

    COLOR = col * tint_color;
}
";

        public void OnLoad(IModContext context)
        {
            _context = context;
            _context.Logger.Info("Initializing RetroHotel_Cosmetic visual enhancements...");

            RegisterSettings(context);
            SetupGraphicsProfile(context);
            SetupVisualOverlay();

            _context.Logger.Info("RetroHotel_Cosmetic successfully loaded. Achievements remain fully eligible.");
        }

        public void OnUnload()
        {
            _context?.Logger.Info("Unloading RetroHotel_Cosmetic...");

            if (_overlayLayer != null && GodotObject.IsInstanceValid(_overlayLayer))
            {
                _overlayLayer.QueueFree();
                _overlayLayer = null;
            }

            if (_context != null)
            {
                _context.Graphics?.UnregisterAllForMod(_context.Manifest.Id);
                _context.Settings?.UnregisterAllForMod(_context.Manifest.Id);
            }

            _context = null;
        }

        private void RegisterSettings(IModContext context)
        {
            _grainSetting = new ModBoolSetting("enable_film_grain", "Enable Film Grain", true)
            {
                Description = "Applies 90s CCTV grain overlay to cameras."
            };
            _grainSetting.OnValueChanged += (v) => ApplyCurrentSettings();
            context.Settings.RegisterSetting(context.Manifest.Id, _grainSetting);

            _vignetteSetting = new ModNumericSetting("vignette_intensity", "Vignette Intensity", 0.45, 0.0, 1.0, 0.05, false)
            {
                Description = "Controls retro edge darkening intensity."
            };
            _vignetteSetting.OnValueChanged += (v) => ApplyCurrentSettings();
            context.Settings.RegisterSetting(context.Manifest.Id, _vignetteSetting);

            _colorFilter = new ModChoiceSetting("color_profile", "Color Profile", new List<string> { "classic_hotel", "sepia_1984", "cold_corridor" }, "classic_hotel")
            {
                Description = "Aesthetic color grading palette."
            };
            _colorFilter.OnValueChanged += (v) => ApplyCurrentSettings();
            context.Settings.RegisterSetting(context.Manifest.Id, _colorFilter);

            context.Logger.Info("RetroHotel_Cosmetic settings registered successfully.");
        }

        private void SetupGraphicsProfile(IModContext context)
        {
            try
            {
                _graphicsProfile = new ModGraphicsProfile(context.Manifest.Id, "Retro Hotel Aesthetics", priority: 150)
                {
                    AdjustmentEnabled = true,
                    AdjustmentBrightness = 1.04f,
                    AdjustmentContrast = 1.15f,
                    AdjustmentSaturation = 0.88f,
                    GlowEnabled = true,
                    GlowIntensity = 0.75f,
                    GlowBloom = 0.20f,
                    GlowHdrThreshold = 1.0f,
                    TonemapMode = Godot.Environment.ToneMapper.Aces,
                    TonemapExposure = 1.0f
                };

                context.Graphics.RegisterProfile(_graphicsProfile);
            }
            catch (Exception ex)
            {
                context.Logger.Warn($"Failed to register graphics profile: {ex.Message}");
            }
        }

        private void SetupVisualOverlay()
        {
            try
            {
                var mainLoop = Engine.GetMainLoop() as SceneTree;
                if (mainLoop == null || mainLoop.Root == null) return;

                _overlayLayer = new CanvasLayer
                {
                    Name = "RetroHotelVisualsOverlay",
                    Layer = 80 // Behind pause menu (100) but in front of 3D game rendering
                };

                _overlayRect = new ColorRect
                {
                    Name = "RetroPostProcessRect",
                    MouseFilter = Control.MouseFilterEnum.Ignore
                };
                _overlayRect.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

                var shader = new Shader { Code = RetroShaderCode };
                _overlayMaterial = new ShaderMaterial { Shader = shader };
                _overlayRect.Material = _overlayMaterial;

                _overlayLayer.AddChild(_overlayRect);
                mainLoop.Root.CallDeferred(Node.MethodName.AddChild, _overlayLayer);

                ApplyCurrentSettings();
            }
            catch (Exception ex)
            {
                _context?.Logger.Error("Failed to initialize RetroHotel visual overlay", ex);
            }
        }

        private void ApplyCurrentSettings()
        {
            try
            {
                bool grain = _grainSetting?.Value ?? true;
                float vignette = (float)(_vignetteSetting?.Value ?? 0.45);
                string profile = _colorFilter?.Value ?? "classic_hotel";

                if (_overlayMaterial != null)
                {
                    _overlayMaterial.SetShaderParameter("enable_grain", grain);
                    _overlayMaterial.SetShaderParameter("vignette_intensity", vignette);

                    Color tint = profile switch
                    {
                        "sepia_1984" => new Color(1.05f, 0.95f, 0.80f, 1.0f),
                        "cold_corridor" => new Color(0.85f, 0.95f, 1.05f, 1.0f),
                        _ => new Color(1.0f, 0.98f, 0.94f, 1.0f)
                    };
                    _overlayMaterial.SetShaderParameter("tint_color", tint);
                }

                if (_graphicsProfile != null && _context != null)
                {
                    switch (profile)
                    {
                        case "sepia_1984":
                            _graphicsProfile.AdjustmentSaturation = 0.55f;
                            _graphicsProfile.AdjustmentContrast = 1.20f;
                            _graphicsProfile.AdjustmentBrightness = 1.02f;
                            _graphicsProfile.AmbientLightColor = new Color(1.0f, 0.90f, 0.72f);
                            break;
                        case "cold_corridor":
                            _graphicsProfile.AdjustmentSaturation = 0.75f;
                            _graphicsProfile.AdjustmentContrast = 1.12f;
                            _graphicsProfile.AdjustmentBrightness = 1.0f;
                            _graphicsProfile.AmbientLightColor = new Color(0.82f, 0.90f, 1.02f);
                            break;
                        default:
                            _graphicsProfile.AdjustmentSaturation = 0.88f;
                            _graphicsProfile.AdjustmentContrast = 1.15f;
                            _graphicsProfile.AdjustmentBrightness = 1.04f;
                            _graphicsProfile.AmbientLightColor = new Color(1.0f, 0.96f, 0.92f);
                            break;
                    }

                    var tree = Engine.GetMainLoop() as SceneTree;
                    if (tree != null)
                    {
                        _context.Graphics.RefreshActiveEnvironment(tree);
                    }
                }
            }
            catch (Exception ex)
            {
                _context?.Logger.Warn($"Failed to update visual settings: {ex.Message}");
            }
        }
    }
}
