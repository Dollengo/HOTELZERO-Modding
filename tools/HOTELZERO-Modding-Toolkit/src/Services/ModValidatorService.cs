using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
using HotelZero.Modding;

namespace HotelZero.Modding.Toolkit.Services
{
    public class ValidationReport
    {
        public bool IsValid => Errors.Count == 0;
        public List<string> Errors { get; } = new();
        public List<string> Warnings { get; } = new();
        public ModManifest Manifest { get; set; }
        public string InferredAchievementCategory { get; set; }
        public bool DisablesAchievements { get; set; }
        public string DisqualificationReason { get; set; }
    }

    public static class ModValidatorService
    {
        public static ValidationReport Validate(string projectDirectory)
        {
            var report = new ValidationReport();

            if (!Directory.Exists(projectDirectory))
            {
                report.Errors.Add($"Project directory not found: '{projectDirectory}'");
                return report;
            }

            string manifestPath = Path.Combine(projectDirectory, "mod.json");
            if (!File.Exists(manifestPath))
            {
                report.Errors.Add($"Manifest file 'mod.json' is missing from project root: '{projectDirectory}'");
                return report;
            }

            // 1. JSON Parsing
            ModManifest manifest = null;
            try
            {
                string json = File.ReadAllText(manifestPath);
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                manifest = JsonSerializer.Deserialize<ModManifest>(json, options);
                report.Manifest = manifest;
            }
            catch (Exception ex)
            {
                report.Errors.Add($"Error parsing 'mod.json': {ex.Message}");
                return report;
            }

            if (manifest == null)
            {
                report.Errors.Add("Manifest file is empty or invalid.");
                return report;
            }

            // 2. Validate Fields
            if (string.IsNullOrWhiteSpace(manifest.Id) || !Regex.IsMatch(manifest.Id, @"^[a-z0-9_-]+$"))
            {
                report.Errors.Add($"Invalid 'id' field: '{manifest.Id}'. Must contain only lowercase letters, digits, '_' or '-'.");
            }

            if (string.IsNullOrWhiteSpace(manifest.Name))
            {
                report.Errors.Add("Field 'name' is required in manifest.");
            }

            if (string.IsNullOrWhiteSpace(manifest.Version) || !Regex.IsMatch(manifest.Version, @"^v?\d+\.\d+\.\d+$"))
            {
                report.Errors.Add($"Invalid 'version' field: '{manifest.Version}'. Use Semantic Versioning format (e.g. 1.0.0 or v1.0.0).");
            }

            // 3. Entrypoint and DLL validation
            foreach (string permission in manifest.Permissions ?? new())
                if (ModManifest.IsReservedRunPermission(permission)) report.Errors.Add($"Reserved core capability is unavailable to mods: '{permission}'.");

            if (!string.IsNullOrWhiteSpace(manifest.EntryDll))
            {
                string dllPath = Path.Combine(projectDirectory, manifest.EntryDll);
                if (!File.Exists(dllPath))
                {
                    report.Warnings.Add($"Entry assembly not found at '{manifest.EntryDll}'. Run 'hzmod build' to compile it.");
                }
            }

            if (!string.IsNullOrWhiteSpace(manifest.Icon))
            {
                string iconPath = Path.Combine(projectDirectory, manifest.Icon);
                if (!File.Exists(iconPath))
                {
                    report.Warnings.Add($"Icon file '{manifest.Icon}' was declared but does not exist in the mod folder.");
                }
            }

            // 4. Validate HZML License requirements (Section 5 & 6)
            string licensePath = Path.Combine(projectDirectory, "LICENSE.txt");
            if (!File.Exists(licensePath))
            {
                report.Errors.Add("Mandatory 'LICENSE.txt' containing the HOTELZERO Modding License (HZML) is missing from mod root.");
            }
            else
            {
                string licContent = File.ReadAllText(licensePath);
                if (!licContent.Contains("HOTELZERO MODDING LICENSE") && !licContent.Contains("HZML"))
                {
                    report.Warnings.Add("The 'LICENSE.txt' file does not appear to contain the official HOTELZERO Modding License (HZML).");
                }
            }

            if (string.IsNullOrWhiteSpace(manifest.LicenseId))
            {
                report.Errors.Add("Field 'license_id' is required in mod.json (must be 'HZML').");
            }
            else if (!manifest.LicenseId.Equals("HZML", StringComparison.OrdinalIgnoreCase))
            {
                report.Errors.Add($"Invalid 'license_id': '{manifest.LicenseId}'. Official mods must declare 'HZML'.");
            }

            if (string.IsNullOrWhiteSpace(manifest.LicenseVersion))
            {
                report.Errors.Add("Field 'license_version' is required in mod.json (e.g. '1.0').");
            }

            // 5. Anti-Tamper Achievement Classification Check
            EvaluateAchievementImpact(manifest, report);

            return report;
        }

        private static void EvaluateAchievementImpact(ModManifest manifest, ValidationReport report)
        {
            var perms = manifest.Permissions ?? new List<string>();
            var systems = manifest.GameplaySystems ?? new List<string>();

            bool isCheat = perms.Exists(p => p.Contains("infinite", StringComparison.OrdinalIgnoreCase) ||
                                             p.Contains("cheat", StringComparison.OrdinalIgnoreCase)) ||
                           systems.Exists(s => s.Contains("infinitestamina", StringComparison.OrdinalIgnoreCase));

            bool isGameplay = perms.Exists(p => p.StartsWith("gameplay.", StringComparison.OrdinalIgnoreCase)) ||
                              systems.Exists(s => s.Equals("stamina", StringComparison.OrdinalIgnoreCase) ||
                                                  s.Equals("movement", StringComparison.OrdinalIgnoreCase) ||
                                                  s.Equals("jump", StringComparison.OrdinalIgnoreCase) ||
                                                  s.Equals("combat", StringComparison.OrdinalIgnoreCase) ||
                                                  s.Equals("health", StringComparison.OrdinalIgnoreCase) ||
                                                  s.Equals("shop", StringComparison.OrdinalIgnoreCase) ||
                                                  s.Equals("items", StringComparison.OrdinalIgnoreCase) ||
                                                  s.Equals("economy", StringComparison.OrdinalIgnoreCase));

            if (isCheat)
            {
                report.InferredAchievementCategory = "CheatOrTamper";
                report.DisablesAchievements = true;
                report.DisqualificationReason = "this mod utilizes cheat capabilities or unauthorized tampering.";
            }
            else if (isGameplay)
            {
                report.InferredAchievementCategory = "GameplayImpact";
                report.DisablesAchievements = true;
                report.DisqualificationReason = "this mod modifies survival gameplay and difficulty balancing.";
            }
            else
            {
                report.InferredAchievementCategory = "CompatibleContent";
                report.DisablesAchievements = false;
                report.DisqualificationReason = string.Empty;
            }

            if (!string.IsNullOrWhiteSpace(manifest.AchievementCategory) &&
                !string.Equals(manifest.AchievementCategory, report.InferredAchievementCategory, StringComparison.OrdinalIgnoreCase))
            {
                report.Warnings.Add($"Integrity Notice: The mod declared category '{manifest.AchievementCategory}', " +
                                    $"but its effective permissions classify it as '{report.InferredAchievementCategory}'. " +
                                    "The game engine will prioritize effective capabilities and disqualify achievements if applicable.");
            }
        }
    }
}
