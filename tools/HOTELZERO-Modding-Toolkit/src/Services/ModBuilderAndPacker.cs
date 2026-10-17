using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;

namespace HotelZero.Modding.Toolkit.Services
{
    public static class ModBuilderAndPacker
    {
        public static (bool Success, string Output) Build(string projectDirectory, bool release = true)
        {
            var val = ModValidatorService.Validate(projectDirectory);
            if (!val.IsValid)
            {
                return (false, "Falha na validação do projeto antes da compilação:\n" + string.Join("\n", val.Errors));
            }

            string[] csprojFiles = Directory.GetFiles(projectDirectory, "*.csproj");
            if (csprojFiles.Length == 0)
            {
                return (false, $"Nenhum arquivo .csproj encontrado em: '{projectDirectory}'");
            }

            string csproj = csprojFiles[0];
            string config = release ? "Release" : "Debug";

            var psi = new ProcessStartInfo
            {
                FileName = "dotnet",
                Arguments = $"build \"{csproj}\" -c {config} --nologo",
                WorkingDirectory = projectDirectory,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var proc = Process.Start(psi);
            if (proc == null)
            {
                return (false, "Não foi possível iniciar o processo 'dotnet'. Verifique se o .NET 8 SDK está no PATH.");
            }

            string stdout = proc.StandardOutput.ReadToEnd();
            string stderr = proc.StandardError.ReadToEnd();
            proc.WaitForExit();

            bool ok = proc.ExitCode == 0;
            string combined = stdout + (string.IsNullOrWhiteSpace(stderr) ? "" : "\n" + stderr);
            return (ok, combined);
        }

        public static (bool Success, string ZipPath, string Error) Pack(string projectDirectory, string outputZipPath = null)
        {
            var val = ModValidatorService.Validate(projectDirectory);
            if (!val.IsValid)
            {
                return (false, null, "Projeto inválido:\n" + string.Join("\n", val.Errors));
            }

            string modId = val.Manifest.Id;
            if (string.IsNullOrWhiteSpace(outputZipPath))
            {
                outputZipPath = Path.Combine(projectDirectory, $"{modId}.zip");
            }

            // Ensure assembly exists
            string dllPath = Path.Combine(projectDirectory, val.Manifest.EntryDll ?? $"assemblies/{modId}.dll");
            if (!File.Exists(dllPath))
            {
                // Auto build
                var (buildOk, buildOut) = Build(projectDirectory, true);
                if (!buildOk || !File.Exists(dllPath))
                {
                    return (false, null, $"Falha ao compilar assembly necessário:\n{buildOut}");
                }
            }

            try
            {
                if (File.Exists(outputZipPath))
                {
                    File.Delete(outputZipPath);
                }

                using var zip = ZipFile.Open(outputZipPath, ZipArchiveMode.Create);

                // Add mod.json
                zip.CreateEntryFromFile(Path.Combine(projectDirectory, "mod.json"), "mod.json");

                // Add icon if present
                if (!string.IsNullOrWhiteSpace(val.Manifest.Icon) && File.Exists(Path.Combine(projectDirectory, val.Manifest.Icon)))
                {
                    zip.CreateEntryFromFile(Path.Combine(projectDirectory, val.Manifest.Icon), val.Manifest.Icon);
                }

                // Add README if present
                string readme = Path.Combine(projectDirectory, "README.md");
                if (File.Exists(readme))
                {
                    zip.CreateEntryFromFile(readme, "README.md");
                }

                // Add entry DLL
                string relDll = val.Manifest.EntryDll.Replace('\\', '/');
                zip.CreateEntryFromFile(dllPath, relDll);

                return (true, outputZipPath, null);
            }
            catch (Exception ex)
            {
                return (false, null, $"Erro ao gerar arquivo .zip: {ex.Message}");
            }
        }

        public static (bool Success, string Message) Install(string projectDirectory, string explicitGamePath = null)
        {
            var detect = GameDetector.Detect(explicitGamePath);
            if (!detect.IsFound)
            {
                return (false, $"Não foi possível instalar: {detect.StatusMessage}");
            }

            var (packOk, zipPath, packErr) = Pack(projectDirectory);
            if (!packOk)
            {
                return (false, $"Falha ao empacotar mod para instalação: {packErr}");
            }

            try
            {
                string targetDir = detect.UserModsDirectory;
                Directory.CreateDirectory(targetDir);

                string destZip = Path.Combine(targetDir, Path.GetFileName(zipPath));
                File.Copy(zipPath, destZip, true);

                // Invalidate any previously extracted cache folder so engine extracts the fresh build
                string modId = Path.GetFileNameWithoutExtension(zipPath);
                string installedFolder = Path.Combine(targetDir, "Installed", modId);
                if (Directory.Exists(installedFolder))
                {
                    Directory.Delete(installedFolder, true);
                }

                return (true, $"Mod instalado com sucesso em: '{destZip}'.\n" +
                               $"O HOTELZERO recarregará e extrairá automaticamente a nova versão ao iniciar.");
            }
            catch (Exception ex)
            {
                return (false, $"Erro ao copiar pacote para a pasta de mods: {ex.Message}");
            }
        }
    }
}
