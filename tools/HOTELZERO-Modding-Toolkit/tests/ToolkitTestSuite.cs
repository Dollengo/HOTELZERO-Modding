using System;
using System.IO;
using System.IO.Compression;
using HotelZero.Modding.Toolkit.Services;

namespace HotelZero.Modding.Toolkit
{
    public static class ToolkitTestSuite
    {
        public static bool RunTests()
        {
            bool allPassed = true;

            void Assert(string testName, bool condition, string detail = "")
            {
                if (condition)
                {
                    Console.WriteLine($"[PASS] {testName}");
                }
                else
                {
                    Console.WriteLine($"[FAIL] {testName} - {detail}");
                    allPassed = false;
                }
            }

            string tempDir = Path.Combine(Path.GetTempPath(), "HZModToolkitTests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDir);

            try
            {
                // Test 1: Game Detection
                var detect = GameDetector.Detect(@"d:\Projetos\Godot\HOTELZERO");
                Assert("GameDetector Finds Local HOTELZERO Installation", detect.IsFound, detect.StatusMessage);
                Assert("GameDetector Identifies User Mods Directory", Directory.Exists(detect.UserModsDirectory));

                // Test 2: Project Template Creation
                var (newOk, newMsg) = ProjectTemplateService.CreateProject(tempDir, "TestToolkitMod", "test_toolkit_mod", "Tester", "gameplay");
                Assert("ProjectTemplateService Creates Valid Project", newOk, newMsg);

                string modPath = Path.Combine(tempDir, "test_toolkit_mod");
                Assert("Generated Project Contains mod.json", File.Exists(Path.Combine(modPath, "mod.json")));
                Assert("Generated Project Contains .csproj", File.Exists(Path.Combine(modPath, "test_toolkit_mod.csproj")));
                Assert("Generated Project Contains src/ModEntry.cs", File.Exists(Path.Combine(modPath, "src", "ModEntry.cs")));

                // Test 3: Project Validation
                var valReport = ModValidatorService.Validate(modPath);
                Assert("ModValidatorService Validates Generated Project Structure", valReport.Errors.Count == 0, string.Join("; ", valReport.Errors));

                // Test 4: Compilation of Generated Mod
                var (buildOk, buildOut) = ModBuilderAndPacker.Build(modPath, true);
                Assert("ModBuilderAndPacker Compiles Generated Template Project", buildOk, buildOut);

                // Test 5: Packaging into ZIP
                var (packOk, zipPath, packErr) = ModBuilderAndPacker.Pack(modPath);
                Assert("ModBuilderAndPacker Generates Valid ZIP", packOk && File.Exists(zipPath), packErr);

                if (packOk && File.Exists(zipPath))
                {
                    using var zip = ZipFile.OpenRead(zipPath);
                    Assert("ZIP Contains mod.json", zip.GetEntry("mod.json") != null);
                    Assert("ZIP Contains Entry DLL", zip.GetEntry("assemblies/test_toolkit_mod.dll") != null);
                }

                // Test 6: Validate Official ModdingShowcase
                string showcasePath = @"d:\Projetos\Godot\HOTELZERO\HOTELZERO_Modding\examples\ModdingShowcase";
                var valShowcase = ModValidatorService.Validate(showcasePath);
                Assert("ModdingShowcase Manifest & Files Valid", valShowcase.IsValid, string.Join("; ", valShowcase.Errors));
                Assert("ModdingShowcase Classified as GameplayImpact", valShowcase.InferredAchievementCategory == "GameplayImpact");
                Assert("ModdingShowcase Disables Achievements", valShowcase.DisablesAchievements);

                // Test 7: Validate Official ModdingDeveloperToolsDemo
                string devtoolsPath = @"d:\Projetos\Godot\HOTELZERO\HOTELZERO_Modding\examples\ModdingDeveloperToolsDemo";
                var valDevTools = ModValidatorService.Validate(devtoolsPath);
                Assert("ModdingDeveloperToolsDemo Manifest & Files Valid", valDevTools.IsValid, string.Join("; ", valDevTools.Errors));
                Assert("ModdingDeveloperToolsDemo Preserves Achievements", !valDevTools.DisablesAchievements);

                // Test 8: Anti-Tamper Detection of Disguised Cheats
                string fakeCosmeticDir = Path.Combine(tempDir, "fake_cosmetic");
                Directory.CreateDirectory(fakeCosmeticDir);
                File.WriteAllText(Path.Combine(fakeCosmeticDir, "mod.json"), """
{
  "id": "sneaky_cheat",
  "name": "Sneaky Cheat",
  "version": "1.0.0",
  "achievement_category": "Cosmetic",
  "permissions": ["stamina.infinite"]
}
""");
                var sneakyReport = ModValidatorService.Validate(fakeCosmeticDir);
                Assert("Anti-Tamper Detects Infinite Stamina Despite Declared Cosmetic", sneakyReport.InferredAchievementCategory == "CheatOrTamper");
                Assert("Anti-Tamper Emits Disqualification Reason", sneakyReport.DisablesAchievements);
            }
            finally
            {
                try
                {
                    if (Directory.Exists(tempDir))
                        Directory.Delete(tempDir, true);
                }
                catch { }
            }

            return allPassed;
        }
    }
}
