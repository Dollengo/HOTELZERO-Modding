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
                return (false, "Identificador de mod inválido. Use apenas letras minúsculas, números, '-' e '_'.");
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
                return (false, $"O diretório de destino já existe e não está vazio: '{projectDir}'");
            }

            Directory.CreateDirectory(projectDir);
            Directory.CreateDirectory(Path.Combine(projectDir, "src"));
            Directory.CreateDirectory(Path.Combine(projectDir, "assemblies"));

            // 1. Generate mod.json
            string isGameplay = template.ToLowerInvariant() == "gameplay" ? "GameplayImpact" : "CompatibleContent";
            string manifestContent = $$"""
{
  "id": "{{modId}}",
  "name": "{{modName}}",
  "version": "1.0.0",
  "min_api_version": "1.0.0",
  "game_version": "0.1.*",
  "description": "Mod criado com o HOTELZERO Modding Toolkit.",
  "author": "{{author}}",
  "icon": "icon.png",
  "entry_dll": "assemblies/{{modId}}.dll",
  "entry_class": "{{modId}}.ModEntry",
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

            // 2. Generate .csproj
            string sdkLibDir = @"d:\Projetos\Godot\HOTELZERO\HOTELZERO_Modding\lib";
            string godotDll = Path.Combine(sdkLibDir, "GodotSharp.dll");
            string apiDll = Path.Combine(sdkLibDir, "HotelZero.ModAPI.dll");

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

            // 3. Generate src/Entry.cs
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
            _context.Logger.Info("Mod '{{modName}}' inicializado com sucesso!");
        }

        public void OnUnload()
        {
            _context?.Logger.Info("Mod '{{modName}}' descarregado.");
            _context = null;
        }
    }
}
""";
            File.WriteAllText(Path.Combine(projectDir, "src", "ModEntry.cs"), entryCsContent);

            // 4. Generate README.md
            string readmeContent = $$"""
# {{modName}}

Criado com **HOTELZERO Modding Toolkit**.

## Compilação
```bash
hzmod build
```

## Empacotamento
```bash
hzmod pack
```

## Instalação Rápida
```bash
hzmod install
```
""";
            File.WriteAllText(Path.Combine(projectDir, "README.md"), readmeContent);

            // 5. Copy starter icon if available
            string starterIcon = @"d:\Projetos\Godot\HOTELZERO\HOTELZERO_Modding\examples\ModdingShowcase\icon.png";
            if (File.Exists(starterIcon))
            {
                File.Copy(starterIcon, Path.Combine(projectDir, "icon.png"), true);
            }

            return (true, $"Projeto de mod criado com sucesso em: '{projectDir}'");
        }
    }
}
