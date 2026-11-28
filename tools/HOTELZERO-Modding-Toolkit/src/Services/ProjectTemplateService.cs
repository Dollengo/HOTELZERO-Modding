using System;
using System.IO;
using System.Text.RegularExpressions;

namespace HotelZero.Modding.Toolkit.Services
{
    public static class ProjectTemplateService
    {
        public static (bool Success, string Message) CreateProject(
            string destinationFolder, string modName, string modId, string author, string template = "gameplay")
        {
            if (string.IsNullOrWhiteSpace(modId) || !Regex.IsMatch(modId, @"^[a-z0-9_-]+$"))
            {
                return (false, "Invalid mod identifier. Use only lowercase letters, digits, '-', and '_'.");
            }

            if (string.IsNullOrWhiteSpace(modName))
            {
                modName = "CustomHotelMod";
            }

            if (string.IsNullOrWhiteSpace(author))
            {
                author = "HOTELZERO Modder";
            }

            string projectDir = Path.Combine(destinationFolder, modId);
            if (Directory.Exists(projectDir) && Directory.GetFileSystemEntries(projectDir).Length > 0)
            {
                return (false, $"Target directory already exists and is not empty: '{projectDir}'");
            }

            string sdkLibDir = ResolveSdkLibDir();
            if (sdkLibDir == null)
                return (false, "SDK libraries were not found. Extract the SDK or set HOTELZERO_MOD_SDK to its root or lib directory.");

            Directory.CreateDirectory(projectDir);
            Directory.CreateDirectory(Path.Combine(projectDir, "src"));
            Directory.CreateDirectory(Path.Combine(projectDir, "assemblies"));

            // Resolve SDK library folder dynamically
            string godotDll = Path.Combine(sdkLibDir, "GodotSharp.dll");
            string apiDll = Path.Combine(sdkLibDir, "HotelZero.ModAPI.dll");

            // 1. Generate mod.json
            string isGameplay = template.ToLowerInvariant() == "gameplay" ? "GameplayImpact" : "CompatibleContent";
            string manifestContent = $$"""
{
  "id": "{{modId}}",
  "name": "{{modName}}",
  "version": "1.0.0",
  "min_api_version": "1.0.0",
  "game_version": "0.1.*",
  "description": "Custom mod created with the HOTELZERO Modding Toolkit.",
  "author": "{{author}}",
  "icon": "icon.png",
  "entry_dll": "assemblies/{{modId}}.dll",
  "entry_class": "{{modId}}.ModEntry",
  "license_id": "HZML",
  "license_version": "1.0",
  "achievement_category": "{{isGameplay}}",
  "permissions": [
    "gameplay.movement"
  ],
  "gameplay_systems": [
    "movement"
  ]
}
""";
            File.WriteAllText(Path.Combine(projectDir, "mod.json"), manifestContent);

            // 1.1 Generate LICENSE.txt with official HZML
            string rootLicensePath = Path.Combine(sdkLibDir, "..", "LICENSE_HZML.txt");
            if (File.Exists(rootLicensePath))
            {
                File.Copy(rootLicensePath, Path.Combine(projectDir, "LICENSE.txt"), true);
            }
            else
            {
                File.WriteAllText(Path.Combine(projectDir, "LICENSE.txt"), "HOTELZERO MODDING LICENSE (HZML v1.0)\nSee official documentation for complete terms.");
            }

            // 2. Generate .csproj
            string csprojContent = $$"""
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>disable</Nullable>
    <OutputPath>assemblies\</OutputPath>
    <AppendTargetFrameworkToOutputPath>false</AppendTargetFrameworkToOutputPath>
    <CopyLocalLockFileAssemblies>false</CopyLocalLockFileAssemblies>
    <AssemblyName>{{modId}}</AssemblyName>
    <RootNamespace>{{modId}}</RootNamespace>
  </PropertyGroup>

  <ItemGroup>
    <Reference Include="GodotSharp">
      <HintPath>{{godotDll}}</HintPath>
      <Private>false</Private>
    </Reference>
    <Reference Include="HotelZero.ModAPI">
      <HintPath>{{apiDll}}</HintPath>
      <Private>false</Private>
    </Reference>
  </ItemGroup>
</Project>
""";
            File.WriteAllText(Path.Combine(projectDir, $"{modId}.csproj"), csprojContent);

            // 3. Generate src/ModEntry.cs
            string entryCsContent = $$"""
using System;
using Godot;
using HotelZero.Modding;

namespace {{modId}}
{
    public class ModEntry : IMod
    {
        private IModContext _context;

        public void OnLoad(IModContext context)
        {
            _context = context;
            _context.Logger.Info("Mod '{{modName}}' loaded successfully!");
        }

        public void OnUnload()
        {
            _context?.Logger.Info("Mod '{{modName}}' unloaded.");
            _context = null;
        }
    }
}
""";
            File.WriteAllText(Path.Combine(projectDir, "src", "ModEntry.cs"), entryCsContent);

            // 4. Generate README.md
            string readmeContent = $$"""
# {{modName}}

Created with the official **HOTELZERO Modding Toolkit**.

## Compilation
```bash
hzmod build
```

## Packaging
```bash
hzmod pack
```

## Fast Installation
```bash
hzmod install
```
""";
            File.WriteAllText(Path.Combine(projectDir, "README.md"), readmeContent);

            // 5. Copy starter icon if available
            string starterIcon = Path.Combine(sdkLibDir, "..", "examples", "ModdingShowcase", "icon.png");
            if (File.Exists(starterIcon))
            {
                File.Copy(starterIcon, Path.Combine(projectDir, "icon.png"), true);
            }

            return (true, $"Mod project successfully created at: '{projectDir}'");
        }

        private static string ResolveSdkLibDir()
        {
            static bool HasLibraries(string path) =>
                File.Exists(Path.Combine(path, "GodotSharp.dll")) && File.Exists(Path.Combine(path, "HotelZero.ModAPI.dll"));

            // Check explicit environment variable first
            string envSdk = Environment.GetEnvironmentVariable("HOTELZERO_MOD_SDK");
            if (!string.IsNullOrWhiteSpace(envSdk))
            {
                string path = Path.GetFullPath(envSdk);
                if (HasLibraries(path)) return path;
                if (HasLibraries(Path.Combine(path, "lib"))) return Path.Combine(path, "lib");
            }

            foreach (string start in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
            {
                for (var dir = new DirectoryInfo(start); dir != null; dir = dir.Parent)
                {
                    string candidate = Path.Combine(dir.FullName, "lib");
                    if (HasLibraries(candidate)) return candidate;
                }
            }
            return null;
        }
    }
}
