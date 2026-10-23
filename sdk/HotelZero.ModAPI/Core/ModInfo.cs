using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Loader;
using Godot;

namespace HotelZero.Modding
{
    /// <summary>
    /// Encapsulates the runtime state of an installed mod, including manifest data,
    /// installation path, loaded textures, dynamically calculated achievement impact,
    /// and active C# mod instance (if any).
    /// </summary>
    public class ModInfo
    {
        public ModManifest Manifest { get; set; } = new();

        public string ZipFilePath { get; set; } = string.Empty;

        public string InstallDirectory { get; set; } = string.Empty;

        public bool IsEnabled { get; set; } = true;

        public bool IsValid { get; set; } = true;

        public bool IsWorkshopMod { get; set; } = false;

        public ulong WorkshopFileId { get; set; } = 0;

        public bool HasLicenseFile { get; set; } = false;

        public List<string> ValidationErrors { get; set; } = new();

        public Texture2D IconTexture { get; set; }

        public AchievementImpactCategory CalculatedCategory { get; set; } = AchievementImpactCategory.Cosmetic;

        public string CalculatedRestrictionReason { get; set; } = string.Empty;

        public Assembly ModAssembly { get; set; }

        public IMod ModInstance { get; set; }

        public AssemblyLoadContext LoadContext { get; set; }

        public string Id => Manifest.Id;

        public string DisplayName => string.IsNullOrWhiteSpace(Manifest.Name) ? Manifest.Id : Manifest.Name;

        public static bool UseGodotTranslations { get; set; } = true;

        public string FormattedVersion => Manifest.GetFormattedVersion();

        /// <summary>
        /// Returns the description or the exact mandatory fallback string if empty.
        /// (Section 13: "Se o mod não possuir descrição, mostre exatamente: Sem descrição.")
        /// </summary>
        public string GetDescriptionOrFallback()
        {
            if (string.IsNullOrWhiteSpace(Manifest?.Description))
            {
                if (UseGodotTranslations)
                {
                    try
                    {
                        return TranslationServer.Translate("UI_NO_DESCRIPTION");
                    }
                    catch { }
                }
                return "Sem descrição";
            }

            string rawDesc = Manifest.Description.Trim();
            if (UseGodotTranslations)
            {
                try
                {
                    string key = Manifest.Id switch
                    {
                        "modding_showcase" => "MOD_DESC_SHOWCASE",
                        "modding_devtools_demo" => "MOD_DESC_DEVTOOLS",
                        "retro_hotel_cosmetic" => "MOD_DESC_RETRO_HOTEL",
                        _ => rawDesc
                    };

                    string translated = TranslationServer.Translate(key);
                    if (translated != key)
                    {
                        return translated;
                    }

                    return TranslationServer.Translate(rawDesc);
                }
                catch { }
            }

            return rawDesc;
        }

        /// <summary>
        /// Indicates whether this mod impairs achievement eligibility based on its calculated category.
        /// (Section 17: DangerIcon visibility).
        /// </summary>
        public bool DisablesAchievements =>
            CalculatedCategory == AchievementImpactCategory.GameplayImpact ||
            CalculatedCategory == AchievementImpactCategory.CheatOrTamper ||
            CalculatedCategory == AchievementImpactCategory.Unverifiable;

        /// <summary>
        /// Returns formatted justification message for DangerIcon tooltip or HUD notifications.
        /// </summary>
        public string GetAchievementRestrictionExplanation()
        {
            if (!DisablesAchievements)
                return string.Empty;

            if (UseGodotTranslations)
            {
                try
                {
                    if (!string.IsNullOrWhiteSpace(CalculatedRestrictionReason))
                    {
                        return TranslationServer.Translate(CalculatedRestrictionReason);
                    }

                    return CalculatedCategory switch
                    {
                        AchievementImpactCategory.CheatOrTamper => TranslationServer.Translate("MOD_RESTRICTION_CHEAT"),
                        AchievementImpactCategory.GameplayImpact => TranslationServer.Translate("MOD_RESTRICTION_GAMEPLAY"),
                        AchievementImpactCategory.Unverifiable => TranslationServer.Translate("MOD_RESTRICTION_UNVERIFIABLE"),
                        _ => TranslationServer.Translate("MOD_RESTRICTION_INCOMPATIBLE")
                    };
                }
                catch { }
            }

            if (!string.IsNullOrWhiteSpace(CalculatedRestrictionReason))
            {
                return $"Conquistas desativadas: {CalculatedRestrictionReason}";
            }

            return CalculatedCategory switch
            {
                AchievementImpactCategory.CheatOrTamper => "Conquistas desativadas: este mod altera regras fundamentais de trapaça ou integridade.",
                AchievementImpactCategory.GameplayImpact => "Conquistas desativadas: este mod altera o balanceamento e as regras de gameplay.",
                AchievementImpactCategory.Unverifiable => "Conquistas desativadas: não foi possível verificar com segurança o impacto deste mod.",
                _ => "Conquistas desativadas por modificação incompatível."
            };
        }
    }
}
