using System;
using System.Collections.Generic;
using Godot;
using HotelZero.Modding;

namespace UIAndElevatorExpansionKit
{
    /// <summary>
    /// Official demonstration mod for HOTELZERO SDK v1.2.2.
    /// Demonstrates 5 core UI, Credits, and Elevator systems:
    /// 6. Main Menu Customization preserving protected DollengoLogo (Menu/DollengoLogo)
    /// 7. Official Mod Credits Registration appended to the game's credits roll
    /// 8. HUD & Equipment / Pause Menu Customizers + Safe Player Telemetry
    /// 9. Official Base Elevator Scene Reuse in custom scenes
    /// 10. Elevator Visual Variations & Theming without exposing base game internal scripts
    /// </summary>
    public class UIAndElevatorEntry : IMod
    {
        private IModContext _context;

        public void OnLoad(IModContext context)
        {
            _context = context;
            if (context.Runs != null) context.Runs.CheckpointSaved += OnCheckpointSaved;
            _context.Logger.Info("Initializing UIAndElevatorExpansionKit...");

            // =========================================================================
            // EXAMPLE 6: Main Menu Customization (Preserving DollengoLogo)
            // =========================================================================
            // Modders can re-theme, style, and rearrange the Main Menu layout.
            // RESTRICTION: The node "Menu/DollengoLogo" is protected by the game's anti-tamper
            // system and must remain functional to access the official credits screen.
            _context.UI.RegisterMainMenuCustomizer(OnMainMenuCustomized);
            _context.Logger.Info("Example 6: Registered Main Menu customizer (with protected DollengoLogo).");

            // =========================================================================
            // EXAMPLE 7: Mod Credits Registration
            // =========================================================================
            // Registers mod attribution metadata (mod name, author, role, contributors)
            // that the base game automatically appends to the official Credits screen.
            RegisterModCredits(context);
            _context.Logger.Info("Example 7: Registered Mod Credits into official credits roll.");

            // =========================================================================
            // EXAMPLE 8: HUD & Equipment / Pause Menu Customization
            // =========================================================================
            // Customizes UI through official extension points and queries safe player telemetry
            // (CurrentHealth, Ammo, Floor, etc.) without requiring Player scripts.
            RegisterHudAndMenuCustomizers(context);
            _context.Logger.Info("Example 8: Registered HUD element & Menu customizers.");

            // =========================================================================
            // EXAMPLE 9: Elevator Reuse in Custom Content
            // =========================================================================
            // Instantiates the official base elevator scene (elevator.tscn) and hooks
            // custom transition / level-completion callbacks.
            DemonstrateElevatorReuse(context);
            _context.Logger.Info("Example 9: Demonstrated base elevator instantiation and triggers.");

            // =========================================================================
            // EXAMPLE 10: Elevator Visual Variation & Theming
            // =========================================================================
            // Creates themed elevator variations (e.g. Vintage Brass, Cyber Neon)
            // with custom wall/floor materials, lighting colors, and soundtrack.
            RegisterElevatorVariations(context);
            _context.Logger.Info("Example 10: Registered Elevator visual variations.");

            _context.Logger.Info("UIAndElevatorExpansionKit successfully loaded!");
        }

        public void OnUnload()
        {
            if (_context?.Runs != null) _context.Runs.CheckpointSaved -= OnCheckpointSaved;
            _context?.Logger.Info("Unloading UIAndElevatorExpansionKit...");
            _context?.Credits.UnregisterModCredit(_context.Manifest.Id);
            _context?.UI.UnregisterAllForMod(_context.Manifest.Id);
            _context?.Elevators.UnregisterAllForMod(_context.Manifest.Id);
        }

        // --- Example 6: Main Menu Customization Implementation ---
        private void OnCheckpointSaved(ModRunStatus state)
        {
            _context.Logger.Info($"Run checkpoint: floor {state.Floor}; squad {state.SquadCount}; achievements disabled: {state.AchievementsDisabled}");
        }

        private void OnMainMenuCustomized(Control menuRoot)
        {
            _context.Logger.Info("[UIAndElevatorExpansionKit] Applying Main Menu customization...");

            // Add an aesthetic community badge below the version label
            var menuPanel = menuRoot.GetNodeOrNull<Control>("Menu");
            if (menuPanel != null)
            {
                var moddedBadge = new Label
                {
                    Name = "ModdedVersionBadge",
                    Text = "✦ MODDED CLIENT — HOTELZERO v1.2.2 ✦",
                    Position = new Vector2(30, 980),
                    Modulate = new Color(0.6f, 0.8f, 1.0f, 0.9f)
                };
                menuPanel.AddChild(moddedBadge);
            }

            // NOTE: Even if a modder modifies Menu buttons, Menu/DollengoLogo is preserved
            // and restored by the base game engine. Modders should NOT attempt to remove it.
        }

        // --- Example 7: Mod Credits Registration Implementation ---
        private void RegisterModCredits(IModContext context)
        {
            var credit = new ModCreditEntry
            {
                ModId = context.Manifest.Id,
                ModName = "UI & Elevator Expansion Kit",
                Author = "Dollengo & Community Dev Team",
                RoleOrDescription = "UI Extensions, Elevator Variations & Modding SDK Showcase",
                Contributors = new List<string> { "Lead Designer", "Audio Engineer", "Community Modder" }
            };

            context.Credits.RegisterModCredit(credit);
        }

        // --- Example 8: HUD & Menu Customization Implementation ---
        private void RegisterHudAndMenuCustomizers(IModContext context)
        {
            // 8a. Custom HUD Element displaying safe telemetry (Floor & Health)
            var hudWidget = new CustomHudElement(
                "mod_telemetry_hud_badge",
                () =>
                {
                    var label = new Label
                    {
                        Name = "ModTelemetryLabel",
                        Position = new Vector2(20, 20),
                        Modulate = new Color(0.85f, 0.85f, 0.9f, 0.8f)
                    };

                    // Timer to refresh safe telemetry display
                    var timer = new Godot.Timer { WaitTime = 0.5f, Autostart = true };
                    timer.Timeout += () =>
                    {
                        if (GodotObject.IsInstanceValid(label))
                        {
                            var state = context.UI.GetPlayerHudState();
                            label.Text = $"[HOTELZERO] Floor: {state.CurrentFloor} | HP: {state.CurrentHealth}/{state.MaxHealth}";
                        }
                    };
                    label.AddChild(timer);
                    return label;
                },
                layer: 15
            );
            context.UI.RegisterHudElement(hudWidget);

            // 8b. Equipment Menu Customizer
            context.UI.RegisterEquipmentMenuCustomizer(equipmentControl =>
            {
                context.Logger.Info("[UIAndElevatorExpansionKit] Equipment menu opened. Applying custom styling.");
                // Customize tab background or add custom stat tooltips
                var skills = equipmentControl.GetNodeOrNull<Control>("SkillsTab")
                    ?? equipmentControl.GetParent()?.GetNodeOrNull<Control>("SkillsTab");
                if (skills == null) return;
                foreach (Node node in skills.FindChildren("ProgressStep", "TextureProgressBar", true, false))
                {
                    var bar = (TextureProgressBar)node;
                    bar.TintProgress = new Color(0.25f, 0.85f, 1f);
                    bar.TintUnder = new Color(0.35f, 0.4f, 0.5f);
                    // TextureUnder, TextureProgress, Material and FillMode can also be customized.
                    // The game owns Value (0..2) and hides the bar while Value == 0.
                }
            });

            // 8c. Pause Menu Customizer
            context.UI.RegisterPauseMenuCustomizer(pauseControl =>
            {
                context.Logger.Info("[UIAndElevatorExpansionKit] Pause menu opened. Applying custom styling.");
                // NOTE: Main/DangerIcon and Main/DangerIcon/ModName are protected by the engine
                // and automatically display when active mods disable achievements.
            });
        }

        // --- Example 9: Base Elevator Reuse Implementation ---
        private void DemonstrateElevatorReuse(IModContext context)
        {
            // Instantiates the official base elevator scene without modifying internal files
            var elevatorInstance = context.Elevators.CreateElevatorInstance();
            if (elevatorInstance != null)
            {
                // Connect custom map completion trigger
                context.Elevators.ConnectElevatorTrigger(
                    elevatorInstance,
                    onActivated: () =>
                    {
                        context.Logger.Info("[UIAndElevatorExpansionKit] Player pressed the elevator button in custom map!");
                    },
                    onPlayerEntered: (character) =>
                    {
                        context.Logger.Info($"[UIAndElevatorExpansionKit] Character '{character.Name}' entered elevator zone.");
                    }
                );
            }
        }

        // --- Example 10: Elevator Visual Variations & Theming Implementation ---
        private void RegisterElevatorVariations(IModContext context)
        {
            // Define an atmospheric Cyber Neon elevator configuration:
            // - Custom wall & floor colors
            // - Custom cyan/blue lighting energy
            // - Custom decorator to add neon signs inside the elevator
            var neonConfig = new ElevatorVisualConfig
            {
                WallColor = new Color(0.1f, 0.12f, 0.18f),
                FloorColor = new Color(0.05f, 0.05f, 0.08f),
                DoorColor = new Color(0.15f, 0.18f, 0.25f),
                RoofColor = new Color(0.08f, 0.08f, 0.12f),
                LightColor = new Color(0.2f, 0.85f, 1.0f), // Neon cyan
                LightEnergy = 1.4f,
                CustomDecorator = (elevatorRoot) =>
                {
                    context.Logger.Info("[UIAndElevatorExpansionKit] Applying Neon elevator interior decorator...");

                    var neonSign = new Label3D
                    {
                        Name = "NeonElevatorSign",
                        Text = "⚡ CYBER TRANSIT ⚡",
                        FontSize = 22,
                        Modulate = new Color(0.3f, 1.0f, 0.9f),
                        Position = new Vector3(0, 3.2f, -1.8f)
                    };
                    elevatorRoot.AddChild(neonSign);
                }
            };

            // Instantiate elevator with this custom visual styling
            var themedElevator = context.Elevators.CreateElevatorInstance(neonConfig);
            if (themedElevator != null)
            {
                context.Logger.Info("Themed elevator instance created successfully.");
            }
        }
    }
}
