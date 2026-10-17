using System;
using System.IO;
using System.Linq;
using HotelZero.Modding.Toolkit.Services;

namespace HotelZero.Modding.Toolkit
{
    class Program
    {
        static int Main(string[] args)
        {
            if (args.Length == 0 || args[0] == "help" || args[0] == "--help" || args[0] == "-h")
            {
                PrintHelp();
                return 0;
            }

            string command = args[0].ToLowerInvariant();

            try
            {
                switch (command)
                {
                    case "detect":
                        return HandleDetect(args);

                    case "new":
                        return HandleNew(args);

                    case "validate":
                        return HandleValidate(args);

                    case "build":
                        return HandleBuild(args);

                    case "pack":
                        return HandlePack(args);

                    case "install":
                        return HandleInstall(args);

                    case "diag":
                    case "console":
                        return HandleDiag(args);

                    case "logs":
                        return HandleLogs(args);

                    case "check-achievements":
                        return HandleCheckAchievements(args);

                    case "test":
                        return HandleTest(args);

                    default:
                        Console.WriteLine($"[ERROR] Unknown command: '{command}'. Run 'hzmod help' to view available commands.");
                        return 1;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[FATAL ERROR]: {ex.Message}\n{ex.StackTrace}");
                return 1;
            }
        }

        private static void PrintHelp()
        {
            Console.WriteLine("""
================================================================================
              HOTELZERO MODDING TOOLKIT (hzmod) — OFFICIAL CLI
================================================================================

USAGE:
  hzmod <command> [options]

COMMANDS:
  detect [--game-path <path>]
      Locates and validates the local HOTELZERO installation, engine, and API versions.

  new <ModName> [--id <id>] [--author <name>] [--template <gameplay|tools>]
      Scaffolds a new, ready-to-compile C# mod project from official templates.

  validate [project-path]
      Validates 'mod.json', dependencies, file integrity, and anti-tamper classification.

  build [project-path] [--release|--debug]
      Compiles the mod's C# project and outputs detailed errors/warnings with line numbers.

  pack [project-path] [--output <archive.zip>]
      Compiles and packages the mod into an official .zip archive ready for distribution.

  install [project-path] [--game-path <path>]
      Compiles, packages, and installs the mod into the user Mods directory (%APPDATA%/Godot/app_userdata/HOTELZERO/Mods).

  diag / console [--game-path <path>]
      Displays a diagnostic report: installed mods, session persistence, and achievements.

  logs [--level <INFO|WARN|ERROR>] [--mod <id>]
      Tails and filters historical modding logs from 'modding.log'.

  check-achievements [project-path]
      Evaluates mod capabilities and predicts in-engine achievement classification.

  test
      Runs the automated unit and integration test suite for the Toolkit.
================================================================================
""");
        }

        private static int HandleDetect(string[] args)
        {
            string gamePath = GetArgValue(args, "--game-path");
            var result = GameDetector.Detect(gamePath);

            Console.WriteLine(result.StatusMessage);
            if (result.IsFound)
            {
                Console.WriteLine($"  Game Version: {result.GameVersion}");
                Console.WriteLine($"  API Version: {result.ApiVersion}");
                Console.WriteLine($"  User Mods Directory: {result.UserModsDirectory}");
                return 0;
            }
            return 1;
        }

        private static int HandleNew(string[] args)
        {
            if (args.Length < 2)
            {
                Console.WriteLine("[ERROR] Please specify the mod name. Example: hzmod new SuperLantern --id super_lantern");
                return 1;
            }

            string modName = args[1];
            string modId = GetArgValue(args, "--id") ?? modName.ToLowerInvariant().Replace(' ', '_');
            string author = GetArgValue(args, "--author") ?? "Community Modder";
            string template = GetArgValue(args, "--template") ?? "gameplay";

            var (ok, msg) = ProjectTemplateService.CreateProject(Directory.GetCurrentDirectory(), modName, modId, author, template);
            Console.WriteLine(msg);
            return ok ? 0 : 1;
        }

        private static int HandleValidate(string[] args)
        {
            string path = args.Length > 1 && !args[1].StartsWith("--") ? args[1] : Directory.GetCurrentDirectory();
            var report = ModValidatorService.Validate(path);

            if (report.IsValid)
            {
                Console.WriteLine($"[SUCCESS] Mod '{report.Manifest?.Name}' ({report.Manifest?.Id}) is valid!");
                Console.WriteLine($"  - Version: {report.Manifest?.Version}");
                Console.WriteLine($"  - Achievement Category: {report.InferredAchievementCategory}");
                Console.WriteLine($"  - Disables Achievements: {(report.DisablesAchievements ? "YES" : "NO")}");
                if (report.DisablesAchievements)
                {
                    Console.WriteLine($"  - Reason: {report.DisqualificationReason}");
                }
                foreach (var w in report.Warnings)
                {
                    Console.WriteLine($"  [WARNING]: {w}");
                }
                return 0;
            }

            Console.WriteLine("[VALIDATION ERRORS]:");
            foreach (var err in report.Errors)
            {
                Console.WriteLine($"  • {err}");
            }
            return 1;
        }

        private static int HandleBuild(string[] args)
        {
            string path = args.Length > 1 && !args[1].StartsWith("--") ? args[1] : Directory.GetCurrentDirectory();
            bool release = !args.Contains("--debug");

            Console.WriteLine($"Compiling mod in: '{path}' (Configuration: {(release ? "Release" : "Debug")})...");
            var (ok, output) = ModBuilderAndPacker.Build(path, release);

            Console.WriteLine(output);
            return ok ? 0 : 1;
        }

        private static int HandlePack(string[] args)
        {
            string path = args.Length > 1 && !args[1].StartsWith("--") ? args[1] : Directory.GetCurrentDirectory();
            string output = GetArgValue(args, "--output");

            Console.WriteLine($"Packaging mod in: '{path}'...");
            var (ok, zipPath, err) = ModBuilderAndPacker.Pack(path, output);

            if (ok)
            {
                Console.WriteLine($"[SUCCESS] ZIP package created: '{zipPath}'");
                return 0;
            }

            Console.WriteLine($"[PACKAGING ERROR]: {err}");
            return 1;
        }

        private static int HandleInstall(string[] args)
        {
            string path = args.Length > 1 && !args[1].StartsWith("--") ? args[1] : Directory.GetCurrentDirectory();
            string gamePath = GetArgValue(args, "--game-path");

            Console.WriteLine($"Installing mod under development from: '{path}'...");
            var (ok, msg) = ModBuilderAndPacker.Install(path, gamePath);

            Console.WriteLine(msg);
            return ok ? 0 : 1;
        }

        private static int HandleDiag(string[] args)
        {
            string gamePath = GetArgValue(args, "--game-path");
            DevConsoleAndDiagnosticsService.PrintDiagnosticReport(gamePath);
            return 0;
        }

        private static int HandleLogs(string[] args)
        {
            string gamePath = GetArgValue(args, "--game-path");
            string level = GetArgValue(args, "--level");
            string mod = GetArgValue(args, "--mod");

            DevConsoleAndDiagnosticsService.TailLogs(gamePath, level, mod);
            return 0;
        }

        private static int HandleCheckAchievements(string[] args)
        {
            string path = args.Length > 1 && !args[1].StartsWith("--") ? args[1] : Directory.GetCurrentDirectory();
            var report = ModValidatorService.Validate(path);

            Console.WriteLine($"Achievement Policy Evaluation for: '{report.Manifest?.Name ?? path}'");
            Console.WriteLine($"  - Inferred Category: {report.InferredAchievementCategory}");
            Console.WriteLine($"  - Achievement Eligibility: {(report.DisablesAchievements ? "DISQUALIFIED (DangerIcon visible)" : "ELIGIBLE (Cosmetic / Compatible)")}");
            if (report.DisablesAchievements)
            {
                Console.WriteLine($"  - Official Justification: {report.DisqualificationReason}");
            }
            return 0;
        }

        private static int HandleTest(string[] args)
        {
            Console.WriteLine("=== RUNNING HOTELZERO MODDING TOOLKIT AUTOMATED TESTS ===");
            bool allPassed = ToolkitTestSuite.RunTests();
            Console.WriteLine($"=== TOOLKIT TEST SUITE RESULT: {(allPassed ? "ALL PASSED" : "FAILED")} ===");
            return allPassed ? 0 : 1;
        }

        private static string GetArgValue(string[] args, string flag)
        {
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (args[i].Equals(flag, StringComparison.OrdinalIgnoreCase))
                {
                    return args[i + 1];
                }
            }
            return null;
        }
    }
}
