using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace HotelZero.Modding
{
    /// <summary>
    /// Schema and validator for mod.json manifest files required in all HOTELZERO mod ZIP packages.
    /// </summary>
    public class ModManifest
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("version")]
        public string Version { get; set; } = "v1.0.0";

        [JsonPropertyName("min_api_version")]
        public string MinApiVersion { get; set; } = "v1.0.0";

        [JsonPropertyName("max_api_version")]
        public string MaxApiVersion { get; set; } = string.Empty;

        [JsonPropertyName("game_version")]
        public string GameVersion { get; set; } = "*";

        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;

        [JsonPropertyName("author")]
        public string Author { get; set; } = string.Empty;

        [JsonPropertyName("icon")]
        public string Icon { get; set; } = string.Empty;

        [JsonPropertyName("license_id")]
        public string LicenseId { get; set; } = string.Empty;

        [JsonPropertyName("license_version")]
        public string LicenseVersion { get; set; } = string.Empty;

        [JsonPropertyName("dependencies")]
        public Dictionary<string, string> Dependencies { get; set; } = new(StringComparer.OrdinalIgnoreCase);

        [JsonPropertyName("incompatibilities")]
        public List<string> Incompatibilities { get; set; } = new();

        [JsonPropertyName("extension_points")]
        public List<string> ExtensionPoints { get; set; } = new();

        [JsonPropertyName("permissions")]
        public List<string> Permissions { get; set; } = new();

        [JsonPropertyName("achievement_category")]
        public string AchievementCategory { get; set; } = "Cosmetic";

        [JsonPropertyName("achievement_restriction_reason")]
        public string AchievementRestrictionReason { get; set; } = string.Empty;

        [JsonPropertyName("gameplay_systems")]
        public List<string> GameplaySystems { get; set; } = new();

        [JsonPropertyName("entry_dll")]
        public string EntryDll { get; set; } = string.Empty;

        [JsonPropertyName("entry_class")]
        public string EntryClass { get; set; } = string.Empty;

        // SemVer Regex: Matches optional 'v' prefix, major.minor.patch, and optional pre-release / build
        private static readonly Regex SemVerRegex = new(
            @"^v?(0|[1-9]\d*)\.(0|[1-9]\d*)\.(0|[1-9]\d*)(?:-((?:0|[1-9]\d*|\d*[a-zA-Z-][0-9a-zA-Z-]*)(?:\.(?:0|[1-9]\d*|\d*[a-zA-Z-][0-9a-zA-Z-]*))*))?(?:\+([0-9a-zA-Z-]+(?:\.[0-9a-zA-Z-]+)*))?$",
            RegexOptions.Compiled);

        private static readonly Regex ModIdRegex = new(
            @"^[a-zA-Z0-9_\-\.]+$",
            RegexOptions.Compiled);

        /// <summary>
        /// Validates the manifest fields and returns a list of error messages, or an empty list if valid.
        /// </summary>
        public static bool IsReservedRunPermission(string permission)
        {
            string value = permission?.Trim().ToLowerInvariant() ?? "";
            return value == "save.*" || value.StartsWith("save.core") || value.StartsWith("save.import") ||
                value.StartsWith("save.export") || value.StartsWith("save.decrypt") || value.StartsWith("save.device") ||
                value.StartsWith("multiplayer.admission") || value.StartsWith("multiplayer.roster") ||
                value.StartsWith("achievements.override");
        }

        public List<string> Validate()
        {
            var errors = new List<string>();
            foreach (string permission in Permissions ?? new())
                if (IsReservedRunPermission(permission)) errors.Add($"Reserved core capability is unavailable to mods: '{permission}'.");

            if (string.IsNullOrWhiteSpace(Id))
            {
                errors.Add("O identificador do mod ('id') é obrigatório.");
            }
            else if (!ModIdRegex.IsMatch(Id))
            {
                errors.Add($"O identificador '{Id}' contém caracteres inválidos. Use apenas letras, números, hífen, underline ou ponto.");
            }

            if (string.IsNullOrWhiteSpace(Name))
            {
                errors.Add("O nome de exibição do mod ('name') é obrigatório.");
            }

            if (string.IsNullOrWhiteSpace(Version) || !SemVerRegex.IsMatch(Version))
            {
                errors.Add($"A versão '{Version}' não segue o padrão SemVer (ex: v1.0.0 ou 1.0.0).");
            }

            if (!string.IsNullOrWhiteSpace(MinApiVersion) && !SemVerRegex.IsMatch(MinApiVersion))
            {
                errors.Add($"A versão mínima da API '{MinApiVersion}' não segue o padrão SemVer.");
            }

            if (!string.IsNullOrWhiteSpace(MaxApiVersion) && !SemVerRegex.IsMatch(MaxApiVersion))
            {
                errors.Add($"A versão máxima da API '{MaxApiVersion}' não segue o padrão SemVer.");
            }

            if (string.IsNullOrWhiteSpace(LicenseId))
            {
                errors.Add("O identificador de licença ('license_id') é obrigatório. Mods para HOTELZERO devem adotar a 'HZML'.");
            }
            else if (!string.Equals(LicenseId, "HZML", StringComparison.OrdinalIgnoreCase))
            {
                errors.Add($"Licença '{LicenseId}' não suportada. A licença oficial do HOTELZERO é a 'HZML'.");
            }

            if (string.IsNullOrWhiteSpace(LicenseVersion))
            {
                errors.Add("A versão da licença ('license_version') é obrigatória (ex: 1.0).");
            }

            return errors;
        }

        /// <summary>
        /// Normalizes a SemVer string to ensure it begins with 'v', matching HOTELZERO specification (e.g. v1.0.0).
        /// </summary>
        public static string NormalizeVersion(string rawVersion)
        {
            if (string.IsNullOrWhiteSpace(rawVersion)) return "v1.0.0";
            rawVersion = rawVersion.Trim();
            if (!rawVersion.StartsWith("v", StringComparison.OrdinalIgnoreCase))
            {
                return "v" + rawVersion;
            }
            return "v" + rawVersion.Substring(1);
        }

        /// <summary>
        /// Gets the normalized version string formatted as vMAJOR.MINOR.PATCH.
        /// </summary>
        public string GetFormattedVersion()
        {
            return NormalizeVersion(Version);
        }

        /// <summary>
        /// Compares two SemVer strings (e.g. "v1.2.0" vs "v1.1.5").
        /// Returns -1 if v1 &lt; v2, 0 if equal, 1 if v1 &gt; v2.
        /// </summary>
        public static int CompareVersions(string v1, string v2)
        {
            var p1 = ParseVersionParts(v1);
            var p2 = ParseVersionParts(v2);

            for (int i = 0; i < 3; i++)
            {
                if (p1[i] < p2[i]) return -1;
                if (p1[i] > p2[i]) return 1;
            }
            return 0;
        }

        private static int[] ParseVersionParts(string v)
        {
            if (string.IsNullOrWhiteSpace(v)) return new int[] { 0, 0, 0 };
            v = v.Trim().TrimStart('v', 'V');
            int dashIdx = v.IndexOfAny(new char[] { '-', '+' });
            if (dashIdx >= 0) v = v.Substring(0, dashIdx);

            string[] tokens = v.Split('.');
            int[] result = new int[3];
            for (int i = 0; i < 3 && i < tokens.Length; i++)
            {
                if (int.TryParse(tokens[i], out int val))
                    result[i] = val;
            }
            return result;
        }

        /// <summary>
        /// Parses a JSON string into a ModManifest.
        /// </summary>
        public static ModManifest FromJson(string json)
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                ReadCommentHandling = JsonCommentHandling.Skip,
                AllowTrailingCommas = true
            };
            return JsonSerializer.Deserialize<ModManifest>(json, options) ?? new ModManifest();
        }

        /// <summary>
        /// Serializes this ModManifest into formatted JSON.
        /// </summary>
        public string ToJson()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };
            return JsonSerializer.Serialize(this, options);
        }
    }
}
