using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace HotelZero.Modding.Toolkit.Services
{
    public static class DevConsoleAndDiagnosticsService
    {
        public static void PrintDiagnosticReport(string explicitGamePath = null)
        {
            var detect = GameDetector.Detect(explicitGamePath);
            Console.WriteLine("================================================================================");
            Console.WriteLine("                HOTELZERO MODDING TOOLKIT — RELATÓRIO DE DIAGNÓSTICO             ");
            Console.WriteLine("================================================================================");

            Console.WriteLine($"\n[1. ESTADO DA INSTALAÇÃO]");
            Console.WriteLine($"  - Encontrado: {(detect.IsFound ? "SIM (Válido)" : "NÃO")}");
            Console.WriteLine($"  - Pasta do Jogo: {detect.GameDirectory ?? "N/A"}");
            Console.WriteLine($"  - Versão do Jogo: {detect.GameVersion}");
            Console.WriteLine($"  - Versão da API: {detect.ApiVersion}");
            Console.WriteLine($"  - Pasta de Mods do Usuário: {detect.UserModsDirectory}");

            Console.WriteLine($"\n[2. PACOTES INSTALADOS (user://Mods/)]");
            if (Directory.Exists(detect.UserModsDirectory))
            {
                var zips = Directory.GetFiles(detect.UserModsDirectory, "*.zip");
                if (zips.Length == 0)
                {
                    Console.WriteLine("  (Nenhum mod .zip instalado)");
                }
                else
                {
                    foreach (var z in zips)
                    {
                        var fi = new FileInfo(z);
                        Console.WriteLine($"  • {fi.Name,-30} | {fi.Length / 1024,6} KB | Modificado: {fi.LastWriteTime:yyyy-MM-dd HH:mm}");
                    }
                }
            }
            else
            {
                Console.WriteLine("  (Pasta de mods ainda não inicializada)");
            }

            // 3. World Snapshot & Session Persistence
            Console.WriteLine($"\n[3. PERSISTÊNCIA DA SESSÃO ATIVA (session_world_snapshot.json)]");
            string snapshotPath = Path.Combine(detect.UserModsDirectory, "metadata", "session_world_snapshot.json");
            if (File.Exists(snapshotPath))
            {
                try
                {
                    string json = File.ReadAllText(snapshotPath);
                    using var doc = JsonDocument.Parse(json);
                    var root = doc.RootElement;

                    string sid = root.TryGetProperty("session_id", out var pSid) ? pSid.GetString() : "N/A";
                    bool worldMod = root.TryGetProperty("has_world_modifications", out var pW) && pW.GetBoolean();
                    bool eligible = root.TryGetProperty("is_achievement_eligible", out var pE) && pE.GetBoolean();

                    Console.WriteLine($"  - ID da Sessão: {sid}");
                    Console.WriteLine($"  - Modifica Mundo/Cenários: {(worldMod ? "SIM (Saves registrarão snapshot de mundo)" : "NÃO")}");
                    Console.WriteLine($"  - Elegibilidade de Conquistas: {(eligible ? "VÁLIDA (Conquistas ativas)" : "DESQUALIFICADA")}");

                    if (root.TryGetProperty("disqualification_reasons", out var pR) && pR.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var item in pR.EnumerateArray())
                        {
                            Console.WriteLine($"    ! Motivo: {item.GetString()}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  - Erro ao ler snapshot de sessão: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("  (Nenhum snapshot de sessão ativo)");
            }

            // 4. Input Bindings
            Console.WriteLine($"\n[4. REMAPEAMENTOS DE ENTRADA PERSONALIZADOS (input_bindings.json)]");
            string bindingsPath = Path.Combine(detect.UserModsDirectory, "metadata", "input_bindings.json");
            if (File.Exists(bindingsPath))
            {
                try
                {
                    string json = File.ReadAllText(bindingsPath);
                    Console.WriteLine("  " + json.Replace("\n", "\n  "));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  - Erro ao ler bindings: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("  (Configurações padrão ativas, nenhum remapeamento customizado persistido)");
            }

            Console.WriteLine("\n================================================================================");
        }

        public static void TailLogs(string explicitGamePath = null, string severityFilter = null, string modIdFilter = null)
        {
            var detect = GameDetector.Detect(explicitGamePath);
            string logPath = Path.Combine(detect.UserModsDirectory, "logs", "modding.log");

            Console.WriteLine($"Inspecionando arquivo de log: '{logPath}'\n");
            if (!File.Exists(logPath))
            {
                Console.WriteLine("Arquivo de log ainda não criado pelo jogo.");
                return;
            }

            var lines = File.ReadAllLines(logPath);
            var filtered = lines.Where(l =>
            {
                if (!string.IsNullOrWhiteSpace(severityFilter) && !l.Contains($"[{severityFilter.ToUpperInvariant()}]"))
                    return false;
                if (!string.IsNullOrWhiteSpace(modIdFilter) && !l.Contains($"[{modIdFilter}]"))
                    return false;
                return true;
            });

            foreach (var line in filtered)
            {
                Console.WriteLine(line);
            }
        }
    }
}
