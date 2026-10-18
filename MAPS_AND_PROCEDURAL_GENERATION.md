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
