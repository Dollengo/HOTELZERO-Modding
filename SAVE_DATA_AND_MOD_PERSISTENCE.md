# Save Data & Mod Persistence Guide

HOTELZERO features a world and run snapshot system that tracks which mods were active when a game session started, specifically identifying mods that introduce 3D objects, modify room layouts, or alter procedural generation.

---

## 1. Why Save Snapshots Matter

Mods fall into distinct categories regarding persistence:
1. **Transient / Visual Only**: UI, audio, language, or shader replacements that do not alter the saved world state.
2. **Persistent World Modifiers**: Mods that inject custom 3D props into rooms, add custom floor themes, alter procedural generation seeds, or register narrative story entities.

If a player begins a run with a mod that alters the world, future save reloading must know which mods are required to reconstruct that world state correctly.

---

## 2. Session World Snapshot Structure

Whenever a new game session begins (via `ModManager.StartGameplaySession()`), the engine captures a snapshot of all active mods and saves it to:

`user://Mods/metadata/session_world_snapshot.json`

Example snapshot content:
```json
{
  "session_id": "a91b4cf2-8321-4f1a-b32b-e1c8e1a12001",
  "created_utc": "2026-10-16T22:00:00.0000000Z",
  "engine_api_version": "1.0.0",
  "has_world_modifications": true,
  "is_achievement_eligible": false,
  "disqualification_reasons": [
    "mod 'Modding Showcase' alters gameplay balance and survival mechanics."
  ],
  "active_mods": [
    {
      "mod_id": "modding_showcase",
      "version": "1.0.0",
      "api_version": "1.0.0",
      "alters_world": true,
      "alters_procedural_gen": true,
      "disables_achievements": true
    },
    {
      "mod_id": "modding_devtools_demo",
      "version": "1.0.0",
      "api_version": "1.0.0",
      "alters_world": false,
      "alters_procedural_gen": false,
      "disables_achievements": false
    }
  ]
}
```

---

## 3. Registering World Alterations in C#

If your mod injects 3D props or custom rooms, register them via `context.Scenario`:

```csharp
public void OnLoad(IModContext context)
{
    // Register custom 3D prop injection
    context.Scenario.RegisterPropInjection(new ModScenarioPropDefinition
    {
        Id = "showcase_kinetic_pedestal",
        TargetRoomType = "StandardRoom",
        TargetFloor = 1,
        Weight = 1.0f,
        SpawnChance = 0.5f,
        SceneFactory = () =>
        {
            var node = new Node3D();
            node.Name = "ModProp_ShowcaseKineticPedestal";
            return node;
        }
    });

    // Mark the run save snapshot as having persistent world content
    context.Save.RecordCustomSaveData("has_kinetic_pedestal", "true");
}
```

The engine automatically inspects registered scenario props, narrative definitions, and manifest permissions (`scenario.room`, `scenario.inject`, `level.gen`) to flag the session as `has_world_modifications = true`.

---

## 4. Save Compatibility & Permadeath Rules

- **Permadeath**: When the player dies in HOTELZERO, the active run save is deleted in accordance with the game's core rogue-lite mechanics. The snapshot metadata lifecycle matches the run lifecycle.
- **Future Checkpoint & Floor Restore**: The snapshot format separates session identity (`session_id`) from floor-specific progress, ensuring seamless future compatibility when multi-floor checkpoint returns are introduced.
- **Missing Mod Detection**: When loading a future checkpoint that requires world-modifying mods, the engine compares the snapshot `active_mods` against currently installed mods, alerting the player if required content is missing.
