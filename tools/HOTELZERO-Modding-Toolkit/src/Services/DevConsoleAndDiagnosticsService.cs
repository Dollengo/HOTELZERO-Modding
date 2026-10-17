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
            Console.WriteLine("                HOTELZERO MODDING TOOLKIT — DIAGNOSTIC REPORT                   ");
            Console.WriteLine("================================================================================");

            Console.WriteLine($"\n[1. INSTALLATION STATUS]");
            Console.WriteLine($"  - Found: {(detect.IsFound ? "YES (Valid)" : "NO")}");
            Console.WriteLine($"  - Game Directory: {detect.GameDirectory ?? "N/A"}");
            Console.WriteLine($"  - Game Version: {detect.GameVersion}");
            Console.WriteLine($"  - API Version: {detect.ApiVersion}");
            Console.WriteLine($"  - User Mods Directory: {detect.UserModsDirectory}");

            Console.WriteLine($"\n[2. INSTALLED PACKAGES (user://Mods/)]");
            if (Directory.Exists(detect.UserModsDirectory))
            {
                var zips = Directory.GetFiles(detect.UserModsDirectory, "*.zip");
                if (zips.Length == 0)
                {
                    Console.WriteLine("  (No .zip packages installed)");
                }
                else
                {
                    foreach (var z in zips)
                    {
                        var fi = new FileInfo(z);
                        Console.WriteLine($"  • {fi.Name,-30} | {fi.Length / 1024,6} KB | Modified: {fi.LastWriteTime:yyyy-MM-dd HH:mm}");
                    }
                }
            }
            else
            {
                Console.WriteLine("  (User mods directory not initialized yet)");
            }

            // 3. World Snapshot & Session Persistence
            Console.WriteLine($"\n[3. ACTIVE RUN SESSION PERSISTENCE (session_world_snapshot.json)]");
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

                    Console.WriteLine($"  - Session ID: {sid}");
                    Console.WriteLine($"  - World/Scenario Modifying: {(worldMod ? "YES (Saves record persistent world snapshot)" : "NO")}");
                    Console.WriteLine($"  - Achievement Eligibility: {(eligible ? "ELIGIBLE (Achievements enabled)" : "DISQUALIFIED")}");

                    if (root.TryGetProperty("disqualification_reasons", out var pR) && pR.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var item in pR.EnumerateArray())
                        {
                            Console.WriteLine($"    ! Reason: {item.GetString()}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  - Error reading session snapshot: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("  (No active session snapshot file found)");
            }

            // 4. Input Bindings
            Console.WriteLine($"\n[4. CUSTOM INPUT ACTION BINDINGS (input_bindings.json)]");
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
                    Console.WriteLine($"  - Error reading custom input bindings: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("  (Default bindings active, no player overrides persisted)");
            }

            Console.WriteLine("\n================================================================================");
        }

        public static void TailLogs(string explicitGamePath = null, string severityFilter = null, string modIdFilter = null)
        {
            var detect = GameDetector.Detect(explicitGamePath);
            string logPath = Path.Combine(detect.UserModsDirectory, "logs", "modding.log");

            Console.WriteLine($"Inspecting log file: '{logPath}'\n");
            if (!File.Exists(logPath))
            {
                Console.WriteLine("Log file has not been created by the game yet.");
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
