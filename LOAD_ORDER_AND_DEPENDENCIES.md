# Load Order, Dependencies, and Conflicts

When multiple mods are installed, HOTELZERO ensures reliable execution order and validates compatibility requirements before loading.

---

## 1. Declaring Dependencies

In `mod.json`, specify dependencies as a dictionary of mod IDs and minimum SemVer strings:

```json
{
  "id": "advanced_combat_expansion",
  "name": "Advanced Combat Expansion",
  "version": "v1.4.0",
  "dependencies": {
    "hotelzero_core_api": "v1.0.0",
    "weapon_framework": "v2.1.0"
  }
}
```

If a required dependency is missing or its version is lower than specified:
1. The dependent mod is marked invalid (`IsValid = false`).
2. An error is written to `user://Mods/logs/modding.log`.
3. The mod is skipped to prevent engine crashes or runtime exceptions.

---

## 2. Incompatibilities and Conflicts

Declare conflicting mod IDs in the `incompatibilities` array:

```json
{
  "id": "alternative_physics_mod",
  "name": "Alternative Physics",
  "version": "v1.0.0",
  "incompatibilities": [
    "realistic_movement_mod"
  ]
}
```

If an incompatible mod is detected and active, the loader disables the conflicting mod and logs a clear warning.

---

## 3. Dependency-Ordered Loading

HOTELZERO sorts active mods using topological sorting based on their dependency graph:
1. Independent mods and libraries load first.
2. Dependent mods load subsequently.
3. Cyclic dependencies are detected and halted gracefully with an error entry in the log.
