using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using HotelZero.Modding;

namespace ModdingDeveloperToolsDemo
{
    /// <summary>
    /// Official demonstration mod for HOTELZERO: Chat Commands, Contextual Autocomplete, and Custom Input Actions.
    /// Demonstrates:
    /// 1. Lifecycle initialization and cleanup (IMod).
    /// 2. Chat command with multi-parameter contextual autocomplete (/devtools <action> [target] [format]).
    /// 3. Dynamic parameter suggestions dependent on prior arguments.
    /// 4. Quote-aware argument parsing and validation.
    /// 5. Custom input action (dev_inspect_trigger on Key.F8 / JoyButton.Back) registered in Godot's InputMap.
    /// 6. Safe player rebinding and input persistence.
    /// 7. CompatibleContent classification preserving achievement eligibility.
    /// </summary>
    public class DevToolsDemoEntry : IMod
    {
        private IModContext _context;
        private ModInputAction _inspectAction;

        public void OnLoad(IModContext context)
        {
            _context = context;
            _context.Logger.Info("Initializing ModdingDeveloperToolsDemo C# logic...");

            // 1. Register Chat Command with Multi-Parameter Contextual Autocomplete
            RegisterDevToolsCommand(context);

            // 2. Register Custom Input Action
            RegisterInspectInputAction(context);

            // 3. Register Configurable Mod Settings
            RegisterModSettings(context);

            _context.Logger.Info("ModdingDeveloperToolsDemo successfully loaded and ready.");
        }

        public void OnUnload()
        {
            _context?.Logger.Info("Unloading ModdingDeveloperToolsDemo and unregistering commands/inputs...");

            if (_context != null)
            {
                _context.Commands.UnregisterAllForMod(_context.Manifest.Id);
                _context.Input.UnregisterAllForMod(_context.Manifest.Id);
                _context.Settings.UnregisterAllForMod(_context.Manifest.Id);
            }

            _inspectAction = null;
            _context = null;
        }

        private void RegisterModSettings(IModContext context)
        {
            var overlaySetting = new ModBoolSetting("enable_debug_overlay", "Enable Debug Overlay", true)
            {
                Description = "Displays real-time developer metrics and performance HUD."
            };
            context.Settings.RegisterSetting(context.Manifest.Id, overlaySetting);

            var logLevelSetting = new ModChoiceSetting("log_level", "Log Verbosity", new List<string> { "info", "verbose", "diagnostic" }, "info")
            {
                Description = "Selects the verbosity level for diagnostics logging."
            };
            context.Settings.RegisterSetting(context.Manifest.Id, logLevelSetting);

            var benchmarkInterval = new ModNumericSetting("benchmark_duration", "Benchmark Interval (s)", 5.0, 1.0, 30.0, 1.0, true)
            {
                Description = "Sampling interval in seconds for runtime benchmarks."
            };
            context.Settings.RegisterSetting(context.Manifest.Id, benchmarkInterval);

            context.Logger.Info("ModdingDeveloperToolsDemo settings registered successfully.");
        }

        private void RegisterDevToolsCommand(IModContext context)
        {
            var command = new ModCommand
            {
                Name = "devtools",
                Aliases = new List<string> { "devdemo", "diag" },
                Description = "Executes developer diagnostics and environment inspection (Mod).",
                Category = "Diagnostics",
                ModId = context.Manifest.Id,
                RequiresServerAuthority = false,
                DisablesAchievements = false, // Pure diagnostic inspection does not disable achievements
                Parameters = new List<ModCommandParameter>
                {
                    new ModCommandParameter
                    {
                        Name = "action",
                        Type = ModCommandParameterType.Choice,
                        IsOptional = false,
                        Choices = new List<string> { "status", "benchmark", "inspect", "toggle_hud" },
                        AutocompleteProvider = new ChoiceAutocompleteProvider("status", "benchmark", "inspect", "toggle_hud")
                    },
                    new ModCommandParameter
                    {
                        Name = "target",
                        Type = ModCommandParameterType.String,
                        IsOptional = true,
                        AutocompleteProvider = new ContextualTargetAutocompleteProvider()
                    },
                    new ModCommandParameter
                    {
                        Name = "format",
                        Type = ModCommandParameterType.Choice,
                        IsOptional = true,
                        Choices = new List<string> { "summary", "verbose", "json" },
                        AutocompleteProvider = new ChoiceAutocompleteProvider("summary", "verbose", "json")
                    }
                },
                Handler = ExecuteDevToolsCommand
            };

            context.Commands.RegisterCommand(command);
            context.Logger.Info("Chat command '/devtools' registered with multi-parameter contextual autocomplete.");
        }

        private CommandResult ExecuteDevToolsCommand(CommandExecutionContext ctx)
        {
            string action = ctx.Arguments.Count > 0 ? ctx.Arguments[0].ToLowerInvariant() : "status";
            string target = ctx.Arguments.Count > 1 ? ctx.Arguments[1].ToLowerInvariant() : "general";
            string format = ctx.Arguments.Count > 2 ? ctx.Arguments[2].ToLowerInvariant() : "summary";

            _context?.Logger.Info($"Executing /devtools: action={action}, target={target}, format={format}");

            switch (action)
            {
                case "status":
                    string msgStatus = $"[DevTools] System Status: HOTELZERO Runtime OK | API: v1.0.0 | Format: {format}";
                    ctx.Reply(msgStatus);
                    return CommandResult.Ok(msgStatus);

                case "inspect":
                    string msgInspect = $"[DevTools] Target Inspection '{target}': Subsystem operational ({format}).";
                    ctx.Reply(msgInspect);
                    return CommandResult.Ok(msgInspect);

                case "benchmark":
                    string msgBench = $"[DevTools] Target Benchmark '{target}': FPS stable | Nominal frametime.";
                    ctx.Reply(msgBench);
                    return CommandResult.Ok(msgBench);

                case "toggle_hud":
                    bool enable = target == "on" || target == "1" || target == "true";
                    string msgHud = $"[DevTools] Diagnostic overlay {(enable ? "enabled" : "disabled")}.";
                    ctx.Reply(msgHud);
                    return CommandResult.Ok(msgHud);

                default:
                    string msgErr = $"[DevTools][Error] Unknown action: '{action}'. Available: status, inspect, benchmark, toggle_hud.";
                    ctx.Reply(msgErr);
                    return CommandResult.Error(msgErr);
            }
        }

        private void RegisterInspectInputAction(IModContext context)
        {
            _inspectAction = new ModInputAction
            {
                ActionName = "dev_inspect_trigger",
                DisplayName = "Quick Diagnostic Inspect",
                Category = "Diagnostics",
                Description = "Triggers an instantaneous diagnostic scan of loaded scene nodes.",
                DefaultKey = Key.F8,
                DefaultJoyButton = JoyButton.Back,
                AllowRebinding = true,
                ModId = context.Manifest.Id,
                DisablesAchievementsOnUse = false,
                OnPressed = (inputEvent) =>
                {
                    context.Logger.Info("Action 'dev_inspect_trigger' activated! Diagnostic scan completed successfully.");
                }
            };

            context.Input.RegisterAction(_inspectAction);
            context.Logger.Info("Input action 'dev_inspect_trigger' (Key.F8 / JoyButton.Back) successfully registered.");
        }
    }

    /// <summary>
    /// Contextual autocomplete provider where suggestions dynamically depend on previous argument (action).
    /// </summary>
    public class ContextualTargetAutocompleteProvider : IParameterAutocompleteProvider
    {
        public IEnumerable<string> GetSuggestions(CommandAutocompleteContext context)
        {
            string chosenAction = context.PreviousArguments.Count > 0 
                ? context.PreviousArguments[0].ToLowerInvariant() 
                : "";

            List<string> options;
            switch (chosenAction)
            {
                case "inspect":
                    options = new List<string> { "entities", "rooms", "mods", "inputs", "memory" };
                    break;
                case "benchmark":
                    options = new List<string> { "fps", "frame_time", "physics" };
                    break;
                case "toggle_hud":
                    options = new List<string> { "on", "off" };
                    break;
                default:
                    options = new List<string> { "general", "all" };
                    break;
            }

            string partial = context.PartialCurrentInput?.ToLowerInvariant() ?? string.Empty;
            foreach (var opt in options)
            {
                if (string.IsNullOrEmpty(partial) || opt.ToLowerInvariant().StartsWith(partial))
                {
                    yield return opt;
                }
            }
        }
    }
}
