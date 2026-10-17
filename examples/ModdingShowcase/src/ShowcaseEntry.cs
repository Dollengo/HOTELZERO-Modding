using System;
using System.Collections.Generic;
using Godot;
using HotelZero.Modding;

namespace ModdingShowcase
{
    /// <summary>
    /// Official demonstration mod for HOTELZERO: Gameplay, Items, 3D Scenarios, and Stories.
    /// Demonstrates:
    /// 1. Lifecycle management via IMod (OnLoad and OnUnload).
    /// 2. Executable gameplay hook: Kinetic Double-Jump (IJumpHook).
    /// 3. Executable gameplay hook: Kinetic Shield Absorption (ICombatHook).
    /// 4. Custom usable consumable item: Kinetic Battery (IModItemService).
    /// 5. Custom 3D room decoration injected into procedural generation (IModScenarioService).
    /// 6. Custom narrative quest line: "Operation Kinetic Overdrive" (IModNarrativeService).
    /// 7. World persistence snapshot contribution.
    /// </summary>
    public class ShowcaseEntry : IMod
    {
        private IModContext _context;
        private KineticJumpHook _jumpHook;
        private KineticCombatHook _combatHook;

        public void OnLoad(IModContext context)
        {
            _context = context;
            _context.Logger.Info("Initializing ModdingShowcase C# gameplay mechanics...");

            // 1. Register Gameplay Hooks
            _jumpHook = new KineticJumpHook(_context.Logger);
            _context.Registry.RegisterHook(context.Manifest.Id, _jumpHook);

            _combatHook = new KineticCombatHook(_context.Logger);
            _context.Registry.RegisterHook(context.Manifest.Id, _combatHook);
            _context.Logger.Info("Gameplay hooks (KineticJumpHook, KineticCombatHook) registered successfully.");

            // 2. Register Custom Usable Item
            RegisterKineticItem(context);

            // 3. Register 3D Scenario Room Decoration
            RegisterScenarioProp(context);

            // 4. Register Narrative Quest
            RegisterNarrativeStory(context);

            _context.Logger.Info("ModdingShowcase fully loaded and active.");
        }

        public void OnUnload()
        {
            _context?.Logger.Info("Unloading ModdingShowcase and cleaning up registrations...");

            if (_jumpHook != null && _context != null)
            {
                _context.Registry.UnregisterHook(_context.Manifest.Id, _jumpHook);
            }

            if (_combatHook != null && _context != null)
            {
                _context.Registry.UnregisterHook(_context.Manifest.Id, _combatHook);
            }

            if (_context != null)
            {
                _context.Items.UnregisterAllForMod(_context.Manifest.Id);
                _context.Scenario.UnregisterAllForMod(_context.Manifest.Id);
                _context.Stories.UnregisterAllForMod(_context.Manifest.Id);
            }

            _jumpHook = null;
            _combatHook = null;
            _context = null;
        }

        private void RegisterKineticItem(IModContext context)
        {
            var batteryItem = new CustomModItem("kinetic_battery", "Bateria Cinética Reutilizável", 
                "Dispositivo de armazenamento cinético que restaura energia e ativa impulso temporário.")
            {
                ModId = context.Manifest.Id,
                MaxStack = 5,
                IsConsumable = true,
                OnUse = (playerBody) =>
                {
                    context.Logger.Info("Jogador usou a Bateria Cinética! Energia e impulsos restaurados.");
                    return true;
                }
            };

            context.Items.RegisterItem(batteryItem);
            context.Logger.Info("Item customizado 'kinetic_battery' registrado no inventário.");
        }

        private void RegisterScenarioProp(IModContext context)
        {
            var pedestalProp = new RoomPropInjection("showcase_kinetic_pedestal", "GuestRoom", () =>
            {
                var rootNode = new Node3D();
                rootNode.Name = "ModProp_KineticPedestal";

                // Visual beacon light
                var beacon = new OmniLight3D();
                beacon.Name = "KineticBeaconLight";
                beacon.LightColor = new Color(0.2f, 0.7f, 1.0f);
                beacon.OmniRange = 4.5f;
                rootNode.AddChild(beacon);

                return rootNode;
            }, spawnChance: 0.75f)
            {
                ModId = context.Manifest.Id,
                ModifiesWorldSave = true
            };

            context.Scenario.RegisterProp(pedestalProp);
            context.Logger.Info("Injeção de cenário 3D 'showcase_kinetic_pedestal' registrada para GuestRoom.");
        }

        private void RegisterNarrativeStory(IModContext context)
        {
            var quest = new CustomStoryDefinition("showcase_kinetic_quest", "Operação Sobrecarga Cinética",
                "Investigue o pedestal de energia cinética nos quartos e ative o salto propulsor.")
            {
                ModId = context.Manifest.Id,
                ObjectiveIds = new List<string>
                {
                    "find_pedestal",
                    "perform_kinetic_jump",
                    "recharge_battery"
                },
                OnStoryStarted = (player) =>
                {
                    context.Logger.Info("Narrativa iniciada: Operação Sobrecarga Cinética.");
                },
                OnStoryFinished = (player, success) =>
                {
                    context.Logger.Info($"Narrativa finalizada (sucesso={success}): Sobrecarga Cinética.");
                }
            };

            context.Stories.RegisterStory(quest);
            context.Logger.Info("História/Missão customizada 'showcase_kinetic_quest' registrada.");
        }
    }

    /// <summary>
    /// Custom C# Gameplay Hook providing Kinetic Double-Jump functionality.
    /// </summary>
    public class KineticJumpHook : IJumpHook
    {
        private readonly IModLogger _logger;
        public string HookId => "kinetic_jump_hook";
        public string ModId => "modding_showcase";
        public int Priority => 10;

        public KineticJumpHook(IModLogger logger)
        {
            _logger = logger;
        }

        public bool CanAirJump(int currentAirJumps, bool isGrounded)
        {
            // Allow exactly 1 kinetic mid-air jump
            return currentAirJumps < 1;
        }

        public float ModifyJumpForce(float baseForce)
        {
            // Provide a 1.2x boost for kinetic jumps
            return baseForce * 1.20f;
        }

        public void OnJump(Node3D player, bool wasAirJump)
        {
            if (wasAirJump)
            {
                _logger?.Info("Salto duplo cinético executado pelo jogador no ar!");
            }
        }
    }

    /// <summary>
    /// Custom C# Gameplay Hook absorbing 20% of incoming damage into kinetic shield.
    /// </summary>
    public class KineticCombatHook : ICombatHook
    {
        private readonly IModLogger _logger;
        public string HookId => "kinetic_combat_hook";
        public string ModId => "modding_showcase";
        public int Priority => 5;

        public KineticCombatHook(IModLogger logger)
        {
            _logger = logger;
        }

        public bool IsInvulnerabilityRequested => false;

        public float ModifyDamageReceived(float incomingDamage, Node3D attacker)
        {
            // Absorb 20% of damage
            float absorbed = incomingDamage * 0.80f;
            _logger?.Info($"Escudo cinético absorveu 20% do impacto ({incomingDamage:F1} -> {absorbed:F1}).");
            return absorbed;
        }

        public float ModifyDamageDealt(float baseDamage, Node3D target, string weaponId)
        {
            return baseDamage;
        }

        public void OnHitLanded(Node3D victim, float finalDamage, bool isHeadshot)
        {
        }
    }
}
