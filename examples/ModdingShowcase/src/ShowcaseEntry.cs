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

            // 5. Register Extensible Mod Settings
            RegisterModSettings(context);

            // 6. Register Graphics Profile
            RegisterGraphicsProfile(context);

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
                _context.Graphics.UnregisterAllForMod(_context.Manifest.Id);
            }

            _jumpHook = null;
            _combatHook = null;
            _context = null;
        }

        private void RegisterModSettings(IModContext context)
        {
            var jumpToggle = new ModBoolSetting("enable_kinetic_jump", "Enable Kinetic Jump", true)
            {
                Description = "Toggles mid-air double propulsion thrust."
            };
            context.Settings.RegisterSetting(context.Manifest.Id, jumpToggle);

            var callsign = new ModTextSetting("agent_callsign", "Agent Callsign", "Specter")
            {
                Description = "Tactical callsign alphanumeric string (up to 12 chars).",
                Placeholder = "Callsign...",
                MaxLength = 12,
                ConstraintType = TextConstraintType.Alphanumeric
            };
            context.Settings.RegisterSetting(context.Manifest.Id, callsign);

            var shieldCap = new ModNumericSetting("shield_capacity", "Shield Capacity", 15.0, 10.0, 20.0, 1.0, true)
            {
                Description = "Kinetic shield capacity limit (strictly between 10 and 20 HP)."
            };
            context.Settings.RegisterSetting(context.Manifest.Id, shieldCap);

            context.Logger.Info("Mod settings (Boolean, Text, Numeric) registered successfully.");
        }

        private void RegisterGraphicsProfile(IModContext context)
        {
            var profile = new ModGraphicsProfile(context.Manifest.Id, "Cinematic Atmosphere")
            {
                Description = "Atmospheric bloom and ACES tonemapping adjustment.",
                GlowEnabled = true,
                GlowBloom = 0.15f,
                GlowIntensity = 0.8f,
                TonemapMode = Godot.Environment.ToneMapper.Aces,
                TonemapExposure = 1.05f
            };
            context.Graphics.RegisterProfile(profile);
            context.Logger.Info("Graphics profile 'showcase_cinematic' registered successfully.");
        }

        private void RegisterKineticItem(IModContext context)
        {
            var batteryItem = new CustomModItem("kinetic_battery", "Reusable Kinetic Battery", 
                "Kinetic energy storage device that restores energy and activates temporary propulsion.")
            {
                ModId = context.Manifest.Id,
                MaxStack = 5,
                IsConsumable = true,
                OnUse = (playerBody) =>
                {
                    context.Logger.Info("Player used Kinetic Battery! Energy and propulsion restored.");
                    return true;
                }
            };

            context.Items.RegisterItem(batteryItem);
            context.Logger.Info("Custom item 'kinetic_battery' registered in inventory.");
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
            context.Logger.Info("3D scenario prop injection 'showcase_kinetic_pedestal' registered for GuestRoom.");
        }

        private void RegisterNarrativeStory(IModContext context)
        {
            var quest = new CustomStoryDefinition("showcase_kinetic_quest", "Operation Kinetic Overdrive",
                "Investigate the kinetic energy pedestal in guest rooms and activate thruster jump.")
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
                    context.Logger.Info("Narrative quest started: Operation Kinetic Overdrive.");
                },
                OnStoryFinished = (player, success) =>
                {
                    context.Logger.Info($"Narrative quest completed (success={success}): Operation Kinetic Overdrive.");
                }
            };

            context.Stories.RegisterStory(quest);
            context.Logger.Info("Custom story/quest 'showcase_kinetic_quest' registered.");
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
                _logger?.Info("Kinetic double-jump executed by player in mid-air!");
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
            _logger?.Info($"Kinetic shield absorbed 20% of impact ({incomingDamage:F1} -> {absorbed:F1}).");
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
