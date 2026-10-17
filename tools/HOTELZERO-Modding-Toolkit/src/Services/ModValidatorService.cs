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
                report.Errors.Add($"Diretório do projeto não encontrado: '{projectDirectory}'");
                return report;
            }

            string manifestPath = Path.Combine(projectDirectory, "mod.json");
            if (!File.Exists(manifestPath))
            {
                report.Errors.Add($"Arquivo de manifesto 'mod.json' ausente na raiz do projeto: '{projectDirectory}'");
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
                report.Errors.Add($"Erro ao parsear 'mod.json': {ex.Message}");
                return report;
            }

            if (manifest == null)
            {
                report.Errors.Add("Manifesto vazio ou inválido.");
                return report;
            }

            // 2. Validate Fields
            if (string.IsNullOrWhiteSpace(manifest.Id) || !Regex.IsMatch(manifest.Id, @"^[a-z0-9_-]+$"))
            {
                report.Errors.Add($"Campo 'id' inválido: '{manifest.Id}'. Deve conter apenas letras minúsculas, números, '_' ou '-'.");
            }

            if (string.IsNullOrWhiteSpace(manifest.Name))
            {
                report.Errors.Add("Campo 'name' é obrigatório no manifesto.");
            }

            if (string.IsNullOrWhiteSpace(manifest.Version) || !Regex.IsMatch(manifest.Version, @"^v?\d+\.\d+\.\d+$"))
            {
                report.Errors.Add($"Campo 'version' inválido: '{manifest.Version}'. Use formato semântico (ex: 1.0.0 ou v1.0.0).");
            }

            // 3. Entrypoint and DLL validation
            if (!string.IsNullOrWhiteSpace(manifest.EntryDll))
            {
                string dllPath = Path.Combine(projectDirectory, manifest.EntryDll);
                if (!File.Exists(dllPath))
                {
                    report.Warnings.Add($"Assembly de entrada não encontrado em '{manifest.EntryDll}'. Execute 'hzmod build' para compilá-lo.");
                }
            }

            if (!string.IsNullOrWhiteSpace(manifest.Icon))
            {
                string iconPath = Path.Combine(projectDirectory, manifest.Icon);
                if (!File.Exists(iconPath))
                {
                    report.Warnings.Add($"Ícone '{manifest.Icon}' declarado mas não encontrado no diretório do mod.");
                }
            }

            // 4. Anti-Tamper Achievement Classification Check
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
                                                  s.Equals("health", StringComparison.OrdinalIgnoreCase));

            if (isCheat)
            {
                report.InferredAchievementCategory = "CheatOrTamper";
                report.DisablesAchievements = true;
                report.DisqualificationReason = "este mod utiliza capacidades de trapaça ou modificações não autorizadas.";
            }
            else if (isGameplay)
            {
                report.InferredAchievementCategory = "GameplayImpact";
                report.DisablesAchievements = true;
                report.DisqualificationReason = "este mod altera a jogabilidade e o balanceamento de sobrevivência.";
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
                report.Warnings.Add($"Aviso de Integridade: O mod declarou '{manifest.AchievementCategory}', " +
                                    $"mas as permissões reais classificam-no como '{report.InferredAchievementCategory}'. " +
                                    "O motor de jogo priorizará a classificação real e desativará conquistas se aplicável.");
            }
        }
    }
}
