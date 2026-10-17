using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using HotelZero.Modding;

namespace SuperStaminaMod
{
    /// <summary>
    /// Official functional C# sample mod for HOTELZERO.
    /// Demonstrates:
    /// 1. Lifecycle initialization and cleanup (IMod)
    /// 2. Executable gameplay hook (IStaminaHook)
    /// 3. Chat command with multi-parameter contextual autocomplete (/stamina <mode> [player] [duration])
    /// 4. Custom input action and keybinding (Key.H -> stamina_burst)
    /// 5. Custom usable item registered in the item system
    /// 6. Custom 3D room decoration injected into procedural generation
    /// 7. Integrity system compliance (disables achievements due to gameplay cheats)
    /// </summary>
    public class SuperStaminaEntry : IMod
    {
        private IModContext _context;
        private SuperStaminaHook _staminaHook;

        public void OnLoad(IModContext context)
        {
            _context = context;
            _context.Logger.Info("Initializing SuperStaminaMod C# logic...");

            // 1. Register Gameplay Hook for infinite stamina
            _staminaHook = new SuperStaminaHook();
            _context.Registry.RegisterHook(context.Manifest.Id, _staminaHook);
            _context.Logger.Info("Gameplay hook IStaminaHook registered successfully.");

            // 2. Register Chat Command with full multi-parameter contextual autocomplete
            RegisterStaminaCommand(context);

            // 3. Register Custom Input Action (Key.H -> stamina_burst)
            RegisterCustomInputAction(context);

            // 4. Register Custom Usable Item
            RegisterCustomItem(context);

            // 5. Register 3D Scenario Prop Injection
            RegisterScenarioProp(context);

            _context.Logger.Info("SuperStaminaMod fully loaded and integrated into HOTELZERO.");
        }

        public void OnUnload()
        {
            _context?.Logger.Info("SuperStaminaMod unloading. Cleaning up hooks and registrations...");
            if (_staminaHook != null && _context != null)
            {
                _context.Registry.UnregisterHook(_context.Manifest.Id, _staminaHook);
            }
            _staminaHook = null;
            _context = null;
        }

        private void RegisterStaminaCommand(IModContext context)
        {
            var command = new ModCommand
            {
                Name = "stamina",
                Aliases = new List<string> { "infstam_mod", "burst" },
                Description = "Configura modo de stamina turbo ou concede recarga instantânea (Mod).",
                Category = "Gameplay",
                ModId = context.Manifest.Id,
                RequiresServerAuthority = false,
                DisablesAchievements = true,
                DisqualificationReason = "o comando '/stamina' concede stamina infinita ou recarga instantânea.",
                Parameters = new List<ModCommandParameter>
                {
                    new ModCommandParameter
                    {
                        Name = "mode",
                        Type = ModCommandParameterType.Choice,
                        IsOptional = false,
                        Choices = new List<string> { "infinite", "burst", "reset" },
                        AutocompleteProvider = new ChoiceAutocompleteProvider(new[] { "infinite", "burst", "reset" })
                    },
                    new ModCommandParameter
                    {
                        Name = "target",
                        Type = ModCommandParameterType.PlayerName,
                        IsOptional = true,
                        AutocompleteProvider = new TargetPlayerAutocompleteProvider()
                    },
                    new ModCommandParameter
                    {
                        Name = "duration",
                        Type = ModCommandParameterType.String,
                        IsOptional = true,
                        AutocompleteProvider = new ContextualDurationAutocompleteProvider()
                    }
                },
                Handler = ExecuteStaminaCommand
            };

            context.Commands.RegisterCommand(command);
            context.Logger.Info("Chat command '/stamina' registered with parameter autocomplete.");
        }

        private CommandResult ExecuteStaminaCommand(CommandExecutionContext ctx)
        {
            string mode = ctx.Arguments.Count > 0 ? ctx.Arguments[0].ToLowerInvariant() : "infinite";
            string targetName = ctx.Arguments.Count > 1 ? ctx.Arguments[1] : "me";

            switch (mode)
            {
                case "infinite":
                    _staminaHook.IsInfiniteActive = true;
                    return CommandResult.Ok($"[SuperStamina] Modo de stamina infinita ATIVADO para {targetName}!");

                case "burst":
                    if (ctx.Sender != null)
                    {
                        var staminaNode = ctx.Sender.GetNodeOrNull("Stamina");
                        if (staminaNode != null)
                        {
                            staminaNode.Set("CurrentStamina", 100.0f);
                        }
                    }
                    return CommandResult.Ok($"[SuperStamina] Stamina recarregada para 100%!");

                case "reset":
                    _staminaHook.IsInfiniteActive = false;
                    return CommandResult.Ok($"[SuperStamina] Stamina restaurada ao comportamento padrão.");

                default:
                    return CommandResult.Error($"Modo desconhecido '{mode}'. Use 'infinite', 'burst' ou 'reset'.");
            }
        }

        private void RegisterCustomInputAction(IModContext context)
        {
            var action = new ModInputAction
            {
                ActionName = "stamina_burst",
                DisplayName = "Stamina Turbo Burst (Mod)",
                Description = "Recarrega instantaneamente a stamina do jogador.",
                ModId = context.Manifest.Id,
                DefaultKey = Key.H,
                DefaultJoyButton = JoyButton.Y,
                AllowRebinding = true,
                DisablesAchievementsOnUse = true,
                DisqualificationReason = "a tecla de atalho de Stamina Turbo foi utilizada para recuperar vigor.",
                OnPressed = (InputEvent @event) =>
                {
                    _context?.Logger.Info("Custom input 'stamina_burst' pressed via Key.H or Joypad!");
                    // Find active local player
                    var tree = Engine.GetMainLoop() as SceneTree;
                    var players = tree?.GetNodesInGroup("Player");
                    if (players != null)
                    {
                        foreach (Node node in players)
                        {
                            if (node is CharacterBody3D body)
                            {
                                var stam = body.GetNodeOrNull("Stamina");
                                if (stam != null)
                                {
                                    stam.Set("CurrentStamina", 100.0f);
                                }
                            }
                        }
                    }
                }
            };

            context.Input.RegisterAction(action);
            context.Logger.Info("Custom input action 'stamina_burst' (Key.H) registered.");
        }

        private void RegisterCustomItem(IModContext context)
        {
            var item = new CustomModItem
            {
                ItemId = "stamina_energy_vial",
                DisplayName = "Ampola Energética Supercharged",
                ModId = context.Manifest.Id,
                IsConsumable = true,
                DisablesAchievements = true,
                DisqualificationReason = "a ampola energética concede estamina infinita por 60 segundos.",
                OnUse = (CharacterBody3D player) =>
                {
                    _context?.Logger.Info($"Player '{player.Name}' consumiu a Ampola Energética!");
                    var stam = player.GetNodeOrNull("Stamina");
                    if (stam != null)
                    {
                        stam.Set("CurrentStamina", 100.0f);
                    }
                    return true;
                }
            };

            context.Items.RegisterItem(item);
            context.Logger.Info("Custom consumable item 'stamina_energy_vial' registered.");
        }

        private void RegisterScenarioProp(IModContext context)
        {
            var propInjection = new RoomPropInjection
            {
                Id = "superstamina_station_prop",
                ModId = context.Manifest.Id,
                TargetRoomType = "StandardRoom",
                RelativeOffset = new Vector3(0, 0.5f, 0),
                SpawnChance = 1.0f,
                NodeFactory = () =>
                {
                    // Creates a simple custom 3D marker/prop
                    var marker = new Node3D { Name = "SuperStaminaEnergyStation" };
                    var meshInstance = new MeshInstance3D
                    {
                        Mesh = new BoxMesh { Size = new Vector3(0.4f, 0.8f, 0.4f) }
                    };
                    marker.AddChild(meshInstance);
                    return marker;
                }
            };

            context.Scenario.RegisterPropInjection(propInjection);
            context.Logger.Info("3D room prop 'SuperStaminaEnergyStation' registered for floor 1.");
        }
    }

    /// <summary>
    /// Real C# gameplay hook altering stamina rules.
    /// </summary>
    public class SuperStaminaHook : IStaminaHook
    {
        public string HookId => "superstamina_hook";
        public int Priority => 100;
        public bool IsInfiniteActive { get; set; } = true;

        public bool IsInfiniteStaminaRequested => IsInfiniteActive;

        public float ModifyStaminaRegen(float baseRegen)
        {
            return IsInfiniteActive ? baseRegen * 10.0f : baseRegen;
        }

        public float ModifyStaminaCost(float baseCost, string actionType)
        {
            return IsInfiniteActive ? 0.0f : baseCost;
        }
    }

    /// <summary>
    /// Context-aware autocomplete provider for target players.
    /// </summary>
    public class TargetPlayerAutocompleteProvider : IParameterAutocompleteProvider
    {
        public IEnumerable<string> GetSuggestions(CommandAutocompleteContext context)
        {
            var list = new List<string> { "me", "all" };
            var tree = Engine.GetMainLoop() as SceneTree;
            if (tree != null)
            {
                foreach (Node node in tree.GetNodesInGroup("Player"))
                {
                    var v = node.Get("SyncUsername");
                    string pName = (v.VariantType == Variant.Type.String && !string.IsNullOrEmpty(v.AsString()))
                        ? v.AsString()
                        : node.Name;
                    if (!string.IsNullOrWhiteSpace(pName) && !list.Contains(pName))
                    {
                        list.Add(pName);
                    }
                }
            }

            string partial = context.PartialCurrentInput?.ToLowerInvariant() ?? "";
            return list.Where(s => string.IsNullOrEmpty(partial) || s.ToLowerInvariant().StartsWith(partial));
        }
    }

    /// <summary>
    /// Multi-parameter contextual provider: suggestions depend on the previously selected mode!
    /// </summary>
    public class ContextualDurationAutocompleteProvider : IParameterAutocompleteProvider
    {
        public IEnumerable<string> GetSuggestions(CommandAutocompleteContext context)
        {
            string mode = context.PreviousArguments.Count > 0 ? context.PreviousArguments[0].ToLowerInvariant() : "";

            IEnumerable<string> options;
            if (mode == "burst")
            {
                options = new[] { "instant", "5s", "10s", "30s" };
            }
            else if (mode == "infinite")
            {
                options = new[] { "permanent", "60s", "300s" };
            }
            else
            {
                options = new[] { "default" };
            }

            string partial = context.PartialCurrentInput?.ToLowerInvariant() ?? "";
            return options.Where(o => string.IsNullOrEmpty(partial) || o.ToLowerInvariant().StartsWith(partial));
        }
    }
}
