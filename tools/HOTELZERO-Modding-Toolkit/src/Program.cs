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
                        Console.WriteLine($"[ERRO] Comando desconhecido: '{command}'. Use 'hzmod help' para ver os comandos disponíveis.");
                        return 1;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[FALHA FATAL]: {ex.Message}\n{ex.StackTrace}");
                return 1;
            }
        }

        private static void PrintHelp()
        {
            Console.WriteLine("""
================================================================================
              HOTELZERO MODDING TOOLKIT (hzmod) — CLI OFICIAL
================================================================================

USO:
  hzmod <comando> [opções]

COMANDOS:
  detect [--game-path <caminho>]
      Localiza e valida a instalação do HOTELZERO no computador.

  new <NomeDoMod> [--id <id>] [--author <autor>] [--template <gameplay|tools>]
      Cria um projeto de mod compilável a partir dos templates oficiais.

  validate [caminho-do-projeto]
      Valida o manifesto 'mod.json', dependências e integridade anti-tamper.

  build [caminho-do-projeto] [--release|--debug]
      Compila o projeto C# do mod e exibe erros/avisos detalhados.

  pack [caminho-do-projeto] [--output <arquivo.zip>]
      Compila e gera o pacote .zip oficial pronto para instalação.

  install [caminho-do-projeto] [--game-path <caminho>]
      Compila, empacota e instala o mod na pasta 'user://Mods/' do jogo.

  diag / console [--game-path <caminho>]
      Exibe relatório de diagnóstico: mods instalados, persistência e conquistas.

  logs [--level <INFO|WARN|ERROR>] [--mod <id>]
      Exibe e filtra o histórico do arquivo 'modding.log'.

  check-achievements [caminho-do-projeto]
      Avalia o impacto do mod na elegibilidade das conquistas oficiais.

  test
      Executa a suíte de testes unitários automatizados do Toolkit.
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
                Console.WriteLine($"  Versão do Jogo: {result.GameVersion}");
                Console.WriteLine($"  Versão da API: {result.ApiVersion}");
                Console.WriteLine($"  Pasta de Mods: {result.UserModsDirectory}");
                return 0;
            }
            return 1;
        }

        private static int HandleNew(string[] args)
        {
            if (args.Length < 2)
            {
                Console.WriteLine("[ERRO] Informe o nome do mod. Exemplo: hzmod new SuperFlashlight --id super_flashlight");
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
                Console.WriteLine($"[SUCESSO] Mod '{report.Manifest?.Name}' ({report.Manifest?.Id}) é válido!");
                Console.WriteLine($"  - Versão: {report.Manifest?.Version}");
                Console.WriteLine($"  - Classificação de Conquistas: {report.InferredAchievementCategory}");
                Console.WriteLine($"  - Desativa Conquistas: {(report.DisablesAchievements ? "SIM" : "NÃO")}");
                if (report.DisablesAchievements)
                {
                    Console.WriteLine($"  - Motivo: {report.DisqualificationReason}");
                }
                foreach (var w in report.Warnings)
                {
                    Console.WriteLine($"  [AVISO]: {w}");
                }
                return 0;
            }

            Console.WriteLine("[ERRO DE VALIDAÇÃO]:");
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

            Console.WriteLine($"Compilando mod em: '{path}' (Configuração: {(release ? "Release" : "Debug")})...");
            var (ok, output) = ModBuilderAndPacker.Build(path, release);

            Console.WriteLine(output);
            return ok ? 0 : 1;
        }

        private static int HandlePack(string[] args)
        {
            string path = args.Length > 1 && !args[1].StartsWith("--") ? args[1] : Directory.GetCurrentDirectory();
            string output = GetArgValue(args, "--output");

            Console.WriteLine($"Empacotando mod em: '{path}'...");
            var (ok, zipPath, err) = ModBuilderAndPacker.Pack(path, output);

            if (ok)
            {
                Console.WriteLine($"[SUCESSO] Pacote ZIP gerado: '{zipPath}'");
                return 0;
            }

            Console.WriteLine($"[ERRO AO EMPACOTAR]: {err}");
            return 1;
        }

        private static int HandleInstall(string[] args)
        {
            string path = args.Length > 1 && !args[1].StartsWith("--") ? args[1] : Directory.GetCurrentDirectory();
            string gamePath = GetArgValue(args, "--game-path");

            Console.WriteLine($"Instalando mod em desenvolvimento: '{path}'...");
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

            Console.WriteLine($"Avaliação de Conquistas para: '{report.Manifest?.Name ?? path}'");
            Console.WriteLine($"  - Categoria Observada: {report.InferredAchievementCategory}");
            Console.WriteLine($"  - Elegibilidade de Conquistas: {(report.DisablesAchievements ? "DESQUALIFICADAS (DangerIcon visível)" : "PERMITIDAS (Cosmético/Compatível)")}");
            if (report.DisablesAchievements)
            {
                Console.WriteLine($"  - Justificativa Oficial: {report.DisqualificationReason}");
            }
            return 0;
        }

        private static int HandleTest(string[] args)
        {
            Console.WriteLine("=== EXECUTANDO TESTES DO HOTELZERO MODDING TOOLKIT ===");
            bool allPassed = ToolkitTestSuite.RunTests();
            Console.WriteLine($"=== RESULTADO DOS TESTES DO TOOLKIT: {(allPassed ? "TODOS PASSARAM" : "FALHA")} ===");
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
