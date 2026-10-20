# Hotel Expansion Kit (Scenes & World Systems)

**SDK Version:** v1.2.2  
**License:** HZML v1.0  
**Category:** Cosmetic / Scene Expansion  

---

## Overview

The **Hotel Expansion Kit** is an official reference mod demonstrating how to use the expanded scene customization and procedural generation APIs introduced in HOTELZERO SDK v1.2.2.

It showcases **5 practical examples**:

1. **Lobby Customization (`res://Scenes/hotel.tscn`)** — How to hook post-instantiation decorators into the hotel lobby, customizing materials, lighting, and inserting decorative props while keeping base game internal game loops protected.
2. **Corridors Customization (`res://Scenes/hotel_corridors.tscn`)** — How to style floor corridors and attach atmosphere markers.
3. **Procedural Room Registration (`res://Scenes/room.tscn`)** — How to define and register new custom rooms into the procedural world generator, configure floor constraints, selection weights, and spawn callbacks.
4. **Outside Environment Customization (`res://Scenes/outside_enviroment.tscn`)** — How to customize or override the exterior weather, skyline, and window vista.
5. **Main Menu Background Customization (`res://Scenes/main_menu_bg.tscn`)** — How to safely customize or replace the 3D cinematic background scene.

---

## File Structure

```
HotelExpansionKit/
├── mod.json                     # Mod manifest
├── HotelExpansionKit.csproj     # C# build project referencing HotelZero.ModAPI
├── README.md                    # Documentation & usage instructions
├── assemblies/
│   └── HotelExpansionKit.dll    # Compiled mod assembly
└── src/
    └── HotelExpansionEntry.cs   # Source code with all 5 example implementations
```

---

## How It Works

### Example 1: Lobby Customization
```csharp
_context.Scenes.RegisterSceneCustomizer(ModAuthorizedScene.Lobby, OnLobbyInstantiated, context.Manifest.Id);

private void OnLobbyInstantiated(Node lobbyRoot)
{
    var lamps = lobbyRoot.GetNodeOrNull<Node3D>("Enviroment/Lamps");
    // Modify lighting colors and inject decorative 3D objects
}
```

### Example 3: Registering a Procedural Room
```csharp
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
        // Custom logic when this room is procedurally placed
    }
};

context.Rooms.RegisterProceduralRoom(customRoom);
```

---

## Testing & Packaging

1. Build assembly:
   ```bash
   dotnet build HotelExpansionKit.csproj
   ```
2. Package into a zip archive with `mod.json` at the root:
   ```bash
   hzmod pack . -o ../../downloads/HotelExpansionKit.zip
   ```
3. Copy or extract into `user://Mods/HotelExpansionKit/` or run directly in Godot.
