using System;
using System.Collections.Generic;
using Godot;
using HotelZero.Modding;

namespace HotelExpansionKit
{
    /// <summary>
    /// Official demonstration mod for HOTELZERO SDK v1.2.2.
    /// Demonstrates 5 core scene and world expansion systems:
    /// 1. Lobby Customization (hotel.tscn)
    /// 2. Corridors Customization (hotel_corridors.tscn)
    /// 3. Procedural Room Registration & Floor Context Matching (room.tscn)
    /// 4. Outside Environment Customization (outside_enviroment.tscn)
    /// 5. Main Menu Background Customization (main_menu_bg.tscn)
    /// </summary>
    public class HotelExpansionEntry : IMod
    {
        private IModContext _context;

        public void OnLoad(IModContext context)
        {
            _context = context;
            _context.Logger.Info("Initializing HotelExpansionKit (Scenes & World Systems)...");

            // =========================================================================
            // EXAMPLE 1: Lobby Customization (res://Scenes/hotel.tscn)
            // =========================================================================
            // Modders can customize visual materials, lighting, or inject 3D props into
            // the official Lobby without needing access to base game internal scripts.
            _context.Scenes.RegisterSceneCustomizer(ModAuthorizedScene.Lobby, OnLobbyInstantiated, context.Manifest.Id);
            _context.Logger.Info("Example 1: Registered Lobby scene customizer.");

            // =========================================================================
            // EXAMPLE 2: Corridors Customization (res://Scenes/hotel_corridors.tscn)
            // =========================================================================
            // Enhances corridor visuals with custom mood lighting and decorative elements.
            _context.Scenes.RegisterSceneCustomizer(ModAuthorizedScene.Corridors, OnCorridorsInstantiated, context.Manifest.Id);
            _context.Logger.Info("Example 2: Registered Corridors scene customizer.");

            // =========================================================================
            // EXAMPLE 3: Procedural Room Creation & Registration (res://Scenes/room.tscn)
            // =========================================================================
            // Registers a custom room into the procedural world generator with floor ranges,
            // selection weights, corridor compatibility, and spawn lifecycle callbacks.
            RegisterCustomProceduralRoom(context);
            _context.Logger.Info("Example 3: Registered custom procedural room into world generator.");

            // =========================================================================
            // EXAMPLE 4: Outside Environment Customization (res://Scenes/outside_enviroment.tscn)
            // =========================================================================
            // Customizes or replaces the exterior skyline/fog visible through hotel windows.
            _context.Scenes.RegisterSceneCustomizer(ModAuthorizedScene.OutsideEnvironment, OnOutsideEnvironmentInstantiated, context.Manifest.Id);
            _context.Logger.Info("Example 4: Registered Outside Environment customizer.");

            // =========================================================================
            // EXAMPLE 5: Main Menu Background Customization (res://Scenes/main_menu_bg.tscn)
            // =========================================================================
            // Customizes the 3D cinematic background scene rendered behind the main menu.
            _context.Scenes.RegisterSceneCustomizer(ModAuthorizedScene.MainMenuBackground, OnMainMenuBackgroundInstantiated, context.Manifest.Id);
            _context.Logger.Info("Example 5: Registered Main Menu Background customizer.");

            _context.Logger.Info("HotelExpansionKit successfully loaded!");
        }

        public void OnUnload()
        {
            _context?.Logger.Info("Unloading HotelExpansionKit...");
            _context?.Scenes.UnregisterAllForMod(_context.Manifest.Id);
            _context?.Rooms.UnregisterAllForMod(_context.Manifest.Id);
        }

        // --- Example 1: Lobby Customization Implementation ---
        private void OnLobbyInstantiated(Node lobbyRoot)
        {
            _context.Logger.Info("[HotelExpansionKit] Customizing Lobby visual atmosphere...");

            // Adjust ambient chandelier / lamp colors to an atmospheric amber tone
            var lamps = lobbyRoot.GetNodeOrNull<Node3D>("Enviroment/Lamps");
            if (lamps != null)
            {
                foreach (Node child in lamps.GetChildren())
                {
                    if (child is OmniLight3D light)
                    {
                        light.LightColor = new Color(1.0f, 0.85f, 0.65f); // Warm atmospheric amber
                        light.LightEnergy = 1.2f;
                    }
                }
            }

            // Create and attach a decorative custom welcome sign to the lobby counter
            var counter = lobbyRoot.GetNodeOrNull<Node3D>("Enviroment/Counter") ?? lobbyRoot;
            var welcomeLabel = new Label3D
            {
                Name = "ModWelcomeSign",
                Text = "WELCOME TO THE GRAND ZERO\n- Community Modded Edition -",
                FontSize = 24,
                Modulate = new Color(0.9f, 0.85f, 0.7f),
                Position = new Vector3(0, 2.2f, -1.0f)
            };
            counter.AddChild(welcomeLabel);
        }

        // --- Example 2: Corridors Customization Implementation ---
        private void OnCorridorsInstantiated(Node corridorsRoot)
        {
            _context.Logger.Info("[HotelExpansionKit] Customizing Corridors ambiance...");

            // Apply slight cool tint to corridor navigation area
            var navRegion = corridorsRoot.GetNodeOrNull<NavigationRegion3D>("NavigationRegion3D");
            if (navRegion != null)
            {
                var marker = new Label3D
                {
                    Name = "FloorAtmosphereMarker",
                    Text = "✦ SECTOR A-1 ✦",
                    FontSize = 18,
                    Modulate = new Color(0.4f, 0.7f, 1.0f, 0.8f),
                    Position = new Vector3(0, 3.2f, 0)
                };
                navRegion.AddChild(marker);
            }
        }

        // --- Example 3: Procedural Room Registration Implementation ---
        private void RegisterCustomProceduralRoom(IModContext context)
        {
            // Create a procedural room definition:
            // - RoomId: Unique identifier
            // - RoomScene: PackedScene (here loaded from official base room or custom mod scene)
            // - SelectionWeight: Higher value means higher probability when spawning rooms
            // - MinFloor / MaxFloor: Restricts room appearance to specified hotel floors
            // - CompatibleCorridorContexts: Context matching ("Standard", "Hospital", "*")
            // - OnRoomSpawned: Callback executed immediately after the room is procedurally placed
            var customRoom = new CustomProceduralRoom
            {
                RoomId = "mod_secret_laboratory_room",
                ModId = context.Manifest.Id,
                RoomScene = GD.Load<PackedScene>("res://Scenes/room.tscn"),
                SelectionWeight = 1.75f,
                MinFloor = 2,
                MaxFloor = 99,
                CompatibleCorridorContexts = new List<string> { "Standard", "*" },
                OnRoomSpawned = (roomInstance, floorNumber) =>
                {
                    context.Logger.Info($"[HotelExpansionKit] Procedural room spawned on floor {floorNumber}!");

                    // Add custom decorative lab console inside the procedural room
                    var labConsole = new Label3D
                    {
                        Name = "LabConsoleDisplay",
                        Text = $"[RESERVED LAB - FLOOR {floorNumber}]\nStatus: EXPERIMENTAL",
                        FontSize = 20,
                        Modulate = new Color(0.2f, 1.0f, 0.5f),
                        Position = new Vector3(0, 1.8f, 2.0f)
                    };
                    roomInstance.AddChild(labConsole);
                }
            };

            context.Rooms.RegisterProceduralRoom(customRoom);
        }

        // --- Example 4: Outside Environment Customization Implementation ---
        private void OnOutsideEnvironmentInstantiated(Node envRoot)
        {
            _context.Logger.Info("[HotelExpansionKit] Customizing Outside Environment...");

            // Adjust directional / ambient lighting of exterior skyline
            foreach (Node child in envRoot.GetChildren())
            {
                if (child is DirectionalLight3D sun)
                {
                    sun.LightColor = new Color(0.3f, 0.35f, 0.5f); // Moonlight night ambiance
                    sun.LightEnergy = 0.6f;
                }
            }
        }

        // --- Example 5: Main Menu Background Customization Implementation ---
        private void OnMainMenuBackgroundInstantiated(Node bgRoot)
        {
            _context.Logger.Info("[HotelExpansionKit] Customizing Main Menu 3D Background...");

            // Attach a custom aesthetic night light to the background radio boombox
            var boombox = bgRoot.GetNodeOrNull<Node3D>("Boombox");
            if (boombox != null)
            {
                var omni = new OmniLight3D
                {
                    Name = "ModBoomboxGlow",
                    LightColor = new Color(0.2f, 0.8f, 1.0f),
                    LightEnergy = 1.5f,
                    OmniRange = 4.0f
                };
                boombox.AddChild(omni);
            }
        }
    }
}
