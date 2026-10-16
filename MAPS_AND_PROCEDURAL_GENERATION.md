# Maps and Procedural Generation Modding

The hotel's endless corridors and rooms are generated procedurally per floor. The `ILevelGenHook` interface allows modders to intercept room layouts, alter floor difficulty, and inject custom rooms.

---

## 1. Intercepting Level Generation

Implement `ILevelGenHook` to observe and modify the level generation pipeline:

```csharp
using Godot;
using Godot.Collections;
using HotelZero.Modding.API.Hooks;

public class CustomLevelGenHook : ILevelGenHook
{
    public string ModId { get; }
    public int Priority => 5;

    public CustomLevelGenHook(string modId) => ModId = modId;

    public void BeforeGenerateLevel(int floorNumber, Dictionary<string, Variant> parameters)
    {
        GD.Print($"[CustomLevelGen] Generating Floor {floorNumber}");

        // Adjust room count or hazard density
        if (floorNumber > 5)
        {
            parameters["ExtraHazardDensity"] = 1.25f;
            parameters["DarknessLevel"] = 0.8f;
        }
    }

    public void OnRoomSpawned(Node3D roomNode, string roomType, int floorNumber)
    {
        // Intercept room placement to add custom props or decals
        if (roomType == "Corridor")
        {
            // Spawn flickering light effect or custom floor decals
        }
    }

    public void AfterGenerateLevel(int floorNumber, Node3D levelRoot)
    {
        GD.Print($"[CustomLevelGen] Completed procedural build of Floor {floorNumber}. Total nodes: {levelRoot.GetChildCount()}");
    }
}
```

---

## 2. Room Types and Anchors
Standard procedural rooms include:
- `Corridor`: Connecting hallways.
- `GuestRoom`: Side bedrooms containing loot or hazards.
- `Elevator`: Entrance and exit transitions between floors.
- `Lobby`: Wide initial staging ground.

Custom models and scenes placed inside spawned rooms should align with the standard 4-meter corridor grid.
