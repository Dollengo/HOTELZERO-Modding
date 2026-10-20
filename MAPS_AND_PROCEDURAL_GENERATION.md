# Priority 3: Floors, Room Packs & Match Events Modding

The hotel's endless corridors and rooms are generated procedurally per floor. The `IModRoomService` and `IModScenarioService` interfaces allow modders to create entire themed floor packs, puzzle/trap rooms, and dynamic match events.

---

## 1. Themed Floor Packs

Create complete environmental transformations for the infinite hotel:

| Theme | Suggested Visuals & Props | Ambient Tone |
| :--- | :--- | :--- |
| **Hospital** | Stretchers, flickering fluorescent lamps, operating tables | Cold Cyan / Sterile White |
| **Abandoned Hotel** | Overgrown ivy, broken floorboards, water leaks | Deep Sepia / Amber |
| **Laboratory** | Containment tubes, server racks, warning terminals | Toxic Green / Dark Blue |
| **Underground Vault** | Reinforced blast doors, gold bars, laser grids | Industrial Yellow / Rust |

### Registering a Custom Floor Pack

```csharp
using Godot;
using HotelZero.Modding;

public class HospitalExpansionsMod : IMod
{
    public void OnLoad(IModContext context)
    {
        var hospitalPack = new CustomFloorPack("hospital_ward", "Abandoned Hospital Ward", FloorTheme.Hospital)
        {
            AppliesToFloorMin = 11,
            AppliesToFloorMax = 20,
            AmbientLightingColor = new Color(0.18f, 0.28f, 0.32f),
            LightEnergy = 0.75f
        };

        context.Rooms.RegisterFloorPack(hospitalPack);
    }

    public void OnUnload() { }
}
```

---

## 2. Traps & Puzzle Rooms

Create rooms with hazard mechanics and high-tier loot:

```csharp
var gasTrapRoom = new TrapRoomDefinition
{
    RoomId = "toxic_chamber",
    Trap = TrapType.ToxicGas,
    Puzzle = PuzzleType.KeycardLock,
    RewardItemId = "prototype_revolver",
    MoneyReward = 350,
    OnTrapTriggered = (roomNode, player) =>
    {
        // Start gas timer or hazard damage
    },
    OnPuzzleSolved = (roomNode, player) =>
    {
        // Unlock vault door
    }
};

context.Rooms.RegisterTrapRoom(gasTrapRoom);
```

---

## 3. Dynamic Floor Match Events

Create random events that alter pacing across an entire floor:

```csharp
var blackoutEvent = new CustomFloorEventDefinition("blackout", "Emergency Blackout")
{
    Description = "Generators have failed. Corridors are pitch black.",
    ChancePerFloor = 0.20f,
    OnEventStarted = (floorRoot, floorNumber) =>
    {
        context.Logger.Info($"Blackout initiated on floor {floorNumber}!");
    }
};

context.Rooms.RegisterFloorEvent(blackoutEvent);
```

---

## 4. Interactive Terminals & Characters (`AttachInteractableIcon`)

The base game does not use autonomous NPCs; lore terminals, characters, and examine triggers can be added with custom 3D models and `AttachInteractableIcon`:

```csharp
// Attach an official HOTELZERO InteractableIcon prompt to any 3D node
context.Interactions.AttachInteractableIcon(
    parent: characterOrTerminalNode,
    localOffset: new Vector3(0, 1.8f, 0),
    prompt: "Examine Terminal",
    onInteract: (interactor) =>
    {
        context.Logger.Info("Terminal accessed by player!");
    },
    radius: 2.5f
);
```

---

## 5. Procedural Room Registration (`CustomProceduralRoom`)

In SDK v1.2.2, modders can directly inject custom room scenes into the base procedural generation system (`HotelCorridors.cs`) without modifying procedural source code:

```csharp
var customRoom = new CustomProceduralRoom
{
    RoomId = "mod_secret_laboratory",
    ModId = context.Manifest.Id,
    RoomScene = GD.Load<PackedScene>("res://Scenes/room.tscn"),
    SelectionWeight = 1.5f,
    MinFloor = 2,
    MaxFloor = 50,
    CompatibleCorridorContexts = new List<string> { "Standard", "*" },
    OnRoomSpawned = (roomInstance, floorNumber) =>
    {
        context.Logger.Info($"Lab room generated on floor {floorNumber}!");
        // Safely add props, clues, or custom hazards
    }
};

context.Rooms.RegisterProceduralRoom(customRoom);
```

### Key Parameters:
- `RoomId`: Unique resource identifier preventing collisions.
- `SelectionWeight`: Float weight determining relative spawn probability compared to base game rooms.
- `MinFloor` / `MaxFloor`: Floor constraints controlling when the room begins and ceases to appear.
- `CompatibleCorridorContexts`: Context tags for corridor matching (e.g. `"Standard"`, `"Hospital"`, or `"*"`).
- `OnRoomSpawned`: Lifecycle action invoked immediately after procedural placement and door alignment.

---

## 6. Controlled Scene Customization & Overrides

SDK v1.2.2 establishes a secure architecture where authorized scenes can be visually customized post-instantiation while internal game mechanics remain protected:

| Authorized Scene | Path | Typical Customizations |
| :--- | :--- | :--- |
| **`ModAuthorizedScene.Lobby`** | `res://Scenes/hotel.tscn` | Amber lighting, welcome counters, decorative furniture |
| **`ModAuthorizedScene.Corridors`** | `res://Scenes/hotel_corridors.tscn` | Navigation lighting, atmospheric fog, posters, flickering bulbs |
| **`ModAuthorizedScene.BaseRoom`** | `res://Scenes/room.tscn` | Interior wall materials, bed/desk variations, clutter |
| **`ModAuthorizedScene.OutsideEnvironment`** | `res://Scenes/outside_enviroment.tscn` | Weather effects, exterior moonlighting, window vistas |
| **`ModAuthorizedScene.MainMenuBackground`** | `res://Scenes/main_menu_bg.tscn` | Background neon lighting, vehicle models, street props |

### Example: Customizing the Lobby and Corridors
```csharp
context.Scenes.RegisterSceneCustomizer(ModAuthorizedScene.Lobby, lobbyRoot =>
{
    var lamps = lobbyRoot.GetNodeOrNull<Node3D>("Enviroment/Lamps");
    // Restyle lighting without touching base game elevator or round timers
});

context.Scenes.RegisterSceneCustomizer(ModAuthorizedScene.Corridors, corridorsRoot =>
{
    // Restyle corridor decor post-instantiation
});
```

---

## 7. Official Elevator Reuse & Visual Variations (`IModElevatorService`)

The official elevator (`res://Scenes/elevator.tscn`, provided in `sdk/scenes/elevator.tscn`) is available as a public reusable asset:

### 7.1. Instantiating the Base Elevator
```csharp
var elevator = context.Elevators.CreateElevatorInstance();
context.Elevators.ConnectElevatorTrigger(elevator, onActivated: () =>
{
    context.Logger.Info("Elevator activated in custom level!");
});
```

### 7.2. Themed Visual Variations
Modders can customize wall, floor, door, and roof materials/colors, lights, and soundtracks without touching private scripts:

```csharp
var neonConfig = new ElevatorVisualConfig
{
    WallColor = new Color(0.1f, 0.12f, 0.18f),
    DoorColor = new Color(0.15f, 0.18f, 0.25f),
    LightColor = new Color(0.2f, 0.85f, 1.0f),
    LightEnergy = 1.4f,
    CustomDecorator = root =>
    {
        // Add custom neon sign
    }
};

var themedElevator = context.Elevators.CreateElevatorInstance(neonConfig);
```

