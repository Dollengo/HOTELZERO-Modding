using System;
using System.IO;
using System.Text.RegularExpressions;

namespace HotelZero.Modding.Toolkit.Services
{
    public class GameDetectionResult
    {
        public bool IsFound { get; set; }
        public string GameDirectory { get; set; }
        public string ProjectFilePath { get; set; }
        public string GameAssemblyPath { get; set; }
        public string UserModsDirectory { get; set; }
        public string GameVersion { get; set; } = "Unknown";
        public string ApiVersion { get; set; } = "1.0.0";
        public string StatusMessage { get; set; }
    }

    public static class GameDetector
    {
        public static GameDetectionResult Detect(string explicitPath = null)
        {
            var result = new GameDetectionResult();

            // 1. Resolve User Mods directory (%APPDATA%\Godot\app_userdata\HOTELZERO\Mods on Windows, ~/.local/share/... on Linux)
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string userMods = Path.Combine(appData, "Godot", "app_userdata", "HOTELZERO", "Mods");
            result.UserModsDirectory = userMods;

            // 2. Candidate game project directories
            string envGamePath = Environment.GetEnvironmentVariable("HOTELZERO_GAME_PATH");
            string toolBase = AppDomain.CurrentDomain.BaseDirectory;
            string parentRepo = Path.GetFullPath(Path.Combine(toolBase, @"..\..\..\..\..\"));

            string[] candidates = !string.IsNullOrWhiteSpace(explicitPath)
                ? new[] { explicitPath }
                : new[]
                {
                    envGamePath,
                    Directory.GetCurrentDirectory(),
                    parentRepo,
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "HOTELZERO"),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Steam", "steamapps", "common", "HOTELZERO")
                };

            foreach (var cand in candidates)
            {
                if (string.IsNullOrWhiteSpace(cand) || !Directory.Exists(cand))
                    continue;

                string projFile = Path.Combine(cand, "project.godot");
                string csprojFile = Path.Combine(cand, "HOTELZERO.csproj");

                if (File.Exists(projFile) || File.Exists(csprojFile))
                {
                    result.IsFound = true;
                    result.GameDirectory = cand;
                    result.ProjectFilePath = File.Exists(projFile) ? projFile : csprojFile;

                    // Locate game compiled assembly
                    string candDll1 = Path.Combine(cand, ".godot", "mono", "temp", "bin", "Debug", "HOTELZERO.dll");
                    string candDll2 = Path.Combine(cand, "bin", "Release", "net8.0", "HOTELZERO.dll");
                    string candDll3 = Path.Combine(cand, "HOTELZERO.dll");

                    if (File.Exists(candDll1)) result.GameAssemblyPath = candDll1;
                    else if (File.Exists(candDll2)) result.GameAssemblyPath = candDll2;
                    else if (File.Exists(candDll3)) result.GameAssemblyPath = candDll3;

                    // Read game version from project.godot if available
                    if (File.Exists(projFile))
                    {
                        string content = File.ReadAllText(projFile);
                        var match = Regex.Match(content, @"config/version=""([^""]+)""");
                        if (match.Success)
                        {
                            result.GameVersion = match.Groups[1].Value;
                        }
                    }

                    result.StatusMessage = $"HOTELZERO installation successfully detected at: '{cand}'";
                    return result;
                }
            }

            result.IsFound = false;
            result.StatusMessage = "HOTELZERO installation was not found automatically in standard locations. " +
                                   "Use the '--game-path <path>' option or set the HOTELZERO_GAME_PATH environment variable.";
            return result;
        }
    }
}
