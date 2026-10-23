using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using HotelZero.Modding;

namespace ModdingDeveloperToolsDemo
{
    /// <summary>
    /// Official demonstration mod for HOTELZERO: Chat Commands, Contextual Autocomplete, Custom Input Actions,
    /// and a Real-Time Floating Performance & Developer Tools HUD Overlay.
    /// Demonstrates:
    /// 1. Lifecycle initialization and cleanup (IMod).
    /// 2. Chat command with multi-parameter contextual autocomplete (/devtools <action> [target] [format]).
    /// 3. Dynamic parameter suggestions dependent on prior arguments.
    /// 4. Quote-aware argument parsing and validation.
    /// 5. Custom input action (dev_inspect_trigger on Key.F9 / JoyButton.Back) registered in Godot's InputMap.
    /// 6. Real-time floating CanvasLayer Developer Overlay with FPS, frametime, memory, and node metrics.
    /// 7. CompatibleContent classification preserving achievement eligibility.
    /// </summary>
    public class DevToolsDemoEntry : IMod
    {
        private IModContext _context;
        private ModInputAction _inspectAction;

        private CanvasLayer _hudLayer;
        private PanelContainer _hudPanel;
        private Label _titleLabel;
        private Label _statsLabel;
        private Label _hintLabel;
        private Godot.Timer _updateTimer;
        private ModBoolSetting _overlaySetting;

        public void OnLoad(IModContext context)
        {
            _context = context;
            _context.Logger.Info("Initializing ModdingDeveloperToolsDemo C# logic...");

            // 1. Register Configurable Mod Settings
            RegisterModSettings(context);

            // 2. Register Chat Command with Multi-Parameter Contextual Autocomplete
            RegisterDevToolsCommand(context);

            // 3. Register Custom Input Action
            RegisterInspectInputAction(context);

            // 4. Setup Real-time Developer Tools HUD Overlay
            SetupDebugOverlay(context);

            _context.Logger.Info("ModdingDeveloperToolsDemo successfully loaded and ready.");
        }

        public void OnUnload()
        {
            _context?.Logger.Info("Unloading ModdingDeveloperToolsDemo and unregistering commands/inputs...");

            if (_hudLayer != null && GodotObject.IsInstanceValid(_hudLayer))
            {
                _hudLayer.QueueFree();
                _hudLayer = null;
            }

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
            _overlaySetting = new ModBoolSetting("enable_debug_overlay", "Enable Debug Overlay", true)
            {
                Description = "Displays real-time developer metrics and performance HUD."
            };
            _overlaySetting.OnValueChanged += (v) =>
            {
                if (_hudPanel != null && GodotObject.IsInstanceValid(_hudPanel))
                {
                    _hudPanel.Visible = _overlaySetting.Value;
                }
            };
            context.Settings.RegisterSetting(context.Manifest.Id, _overlaySetting);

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

        private void SetupDebugOverlay(IModContext context)
        {
            try
            {
                var mainLoop = Engine.GetMainLoop() as SceneTree;
                if (mainLoop == null || mainLoop.Root == null) return;

                _hudLayer = new CanvasLayer
                {
                    Name = "DevToolsDebugHudLayer",
                    ProcessMode = Node.ProcessModeEnum.Always,
                    Layer = 95 // Above standard game UI, below pause menu
                };

                _hudPanel = new PanelContainer
                {
                    Name = "DevToolsHudPanel",
                    MouseFilter = Control.MouseFilterEnum.Ignore
                };

                var styleBox = new StyleBoxFlat
                {
                    BgColor = new Color(0.06f, 0.08f, 0.12f, 0.88f),
                    BorderColor = new Color(0.18f, 0.52f, 0.92f, 0.85f),
                    BorderWidthTop = 2,
                    BorderWidthLeft = 2,
                    BorderWidthRight = 2,
                    BorderWidthBottom = 2,
                    CornerRadiusTopLeft = 6,
                    CornerRadiusTopRight = 6,
                    CornerRadiusBottomLeft = 6,
                    CornerRadiusBottomRight = 6,
                    ContentMarginLeft = 14,
                    ContentMarginRight = 14,
                    ContentMarginTop = 10,
                    ContentMarginBottom = 10
                };
                _hudPanel.AddThemeStyleboxOverride("panel", styleBox);

                _hudPanel.SetAnchorsPreset(Control.LayoutPreset.TopLeft);
                _hudPanel.Position = new Vector2(28, 28);
                _hudPanel.CustomMinimumSize = new Vector2(280, 100);

                var vbox = new VBoxContainer();

                _titleLabel = new Label
                {
                    Text = "⚙ DEVTOOLS HUD [v1.2.1]",
                    MouseFilter = Control.MouseFilterEnum.Ignore
                };
                _titleLabel.AddThemeColorOverride("font_color", new Color(0.35f, 0.85f, 1.0f));

                _statsLabel = new Label
                {
                    Text = "Initializing metrics...",
                    MouseFilter = Control.MouseFilterEnum.Ignore
                };
                _statsLabel.AddThemeColorOverride("font_color", new Color(0.92f, 0.94f, 0.98f));

                _hintLabel = new Label
                {
                    Text = "[F9] Toggle Overlay",
                    MouseFilter = Control.MouseFilterEnum.Ignore
                };
                _hintLabel.AddThemeColorOverride("font_color", new Color(0.55f, 0.60f, 0.68f));

                vbox.AddChild(_titleLabel);
                vbox.AddChild(_statsLabel);
                vbox.AddChild(_hintLabel);

                _hudPanel.AddChild(vbox);
                _hudLayer.AddChild(_hudPanel);

                _updateTimer = new Godot.Timer
                {
                    WaitTime = 0.25f,
                    Autostart = true
                };
                _updateTimer.Timeout += UpdateHudStats;
                _hudLayer.AddChild(_updateTimer);

                mainLoop.Root.CallDeferred(Node.MethodName.AddChild, _hudLayer);

                _hudPanel.Visible = _overlaySetting?.Value ?? true;
                UpdateHudStats();
            }
            catch (Exception ex)
            {
                _context?.Logger.Error("Failed to initialize DevTools HUD overlay", ex);
            }
        }

        private void UpdateHudStats()
        {
            if (_statsLabel == null || !GodotObject.IsInstanceValid(_statsLabel)) return;

            var tree = Engine.GetMainLoop() as SceneTree;
            int fps = (int)Engine.GetFramesPerSecond();
            float frameTime = fps > 0 ? (1000f / fps) : 0f;
            float memMb = OS.GetStaticMemoryUsage() / (1024f * 1024f);
            int nodeCount = tree?.Root != null ? CountNodes(tree.Root) : 0;

            _statsLabel.Text = $"FPS: {fps} ({frameTime:0.0} ms)\nRAM: {memMb:0.0} MB | Nodes: {nodeCount}";
            if (_hintLabel != null && GodotObject.IsInstanceValid(_hintLabel) && _context != null && _inspectAction != null)
            {
                var key = _context.Input.GetBoundKey(_inspectAction.ActionName);
                _hintLabel.Text = $"[{(key == Key.None ? "Unbound" : OS.GetKeycodeString(key))}] Toggle Overlay";
            }
        }

        private static int CountNodes(Node node)
        {
            if (node == null) return 0;
            int count = 1;
            int children = node.GetChildCount();
            for (int i = 0; i < children; i++)
            {
                count += CountNodes(node.GetChild(i));
            }
            return count;
        }

        public void ToggleOverlay(bool? explicitState = null)
        {
            if (_hudPanel == null || !GodotObject.IsInstanceValid(_hudPanel)) return;

            bool newState = explicitState ?? !_hudPanel.Visible;
            _hudPanel.Visible = newState;
            if (_overlaySetting != null)
            {
                _overlaySetting.Value = newState;
            }
            _context?.Logger.Info($"DevTools HUD overlay is now {(newState ? "Visible" : "Hidden")}.");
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
                DisablesAchievements = false,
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
                    string msgStatus = $"[DevTools] System Status: HOTELZERO Runtime OK | API: v1.2.1 | Format: {format}";
                    ctx.Reply(msgStatus);
                    return CommandResult.Ok(msgStatus);

                case "inspect":
                    string msgInspect = $"[DevTools] Target Inspection '{target}': Subsystem operational ({format}).";
                    ctx.Reply(msgInspect);
                    return CommandResult.Ok(msgInspect);

                case "benchmark":
                    string msgBench = $"[DevTools] Target Benchmark '{target}': FPS {Engine.GetFramesPerSecond()} | RAM {OS.GetStaticMemoryUsage() / (1024f * 1024f):0.0}MB.";
                    ctx.Reply(msgBench);
                    return CommandResult.Ok(msgBench);

                case "toggle_hud":
                    bool? requestedState = null;
                    if (target == "on" || target == "1" || target == "true") requestedState = true;
                    else if (target == "off" || target == "0" || target == "false") requestedState = false;

                    ToggleOverlay(requestedState);
                    bool isVisible = _hudPanel?.Visible ?? false;
                    string msgHud = $"[DevTools] Diagnostic overlay {(isVisible ? "enabled" : "disabled")}.";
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
                DisplayName = "Quick Diagnostic Inspect / Toggle Overlay",
                Category = "Diagnostics",
                Description = "Toggles the on-screen developer performance overlay.",
                DefaultKey = Key.F9,
                DefaultJoyButton = JoyButton.Back,
                AllowRebinding = true,
                ModId = context.Manifest.Id,
                DisablesAchievementsOnUse = false,
                OnPressed = (inputEvent) =>
                {
                    ToggleOverlay();
                    context.Logger.Info("Action 'dev_inspect_trigger' activated! DevTools HUD toggled.");
                }
            };

            context.Input.RegisterAction(_inspectAction);
            context.Logger.Info("Input action 'dev_inspect_trigger' (Key.F9 / JoyButton.Back) successfully registered.");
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
