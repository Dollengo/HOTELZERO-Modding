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
    /// </summary>
    public class RetroHotelEntry : IMod
    {
        private IModContext _context;

        public void OnLoad(IModContext context)
        {
            _context = context;
            _context.Logger.Info("Initializing RetroHotel_Cosmetic visual enhancements...");

            RegisterSettings(context);

            _context.Logger.Info("RetroHotel_Cosmetic successfully loaded. Achievements remain fully eligible.");
        }

        public void OnUnload()
        {
            _context?.Logger.Info("Unloading RetroHotel_Cosmetic...");
            if (_context != null)
            {
                _context.Settings.UnregisterAllForMod(_context.Manifest.Id);
            }
            _context = null;
        }

        private void RegisterSettings(IModContext context)
        {
            var grainSetting = new ModBoolSetting("enable_film_grain", "Enable Film Grain", true)
            {
                Description = "Applies 90s CCTV grain overlay to cameras."
            };
            context.Settings.RegisterSetting(context.Manifest.Id, grainSetting);

            var vignetteSetting = new ModNumericSetting("vignette_intensity", "Vignette Intensity", 0.45, 0.0, 1.0, 0.05, false)
            {
                Description = "Controls retro edge darkening intensity."
            };
            context.Settings.RegisterSetting(context.Manifest.Id, vignetteSetting);

            var colorFilter = new ModChoiceSetting("color_profile", "Color Profile", new List<string> { "classic_hotel", "sepia_1984", "cold_corridor" }, "classic_hotel")
            {
                Description = "Aesthetic color grading palette."
            };
            context.Settings.RegisterSetting(context.Manifest.Id, colorFilter);

            context.Logger.Info("RetroHotel_Cosmetic settings registered successfully.");
        }
    }
}
