# Hooks and Overrides Architecture

This document describes how HOTELZERO enables replacing, extending, or removing mechanics without altering core engine scripts directly.

---

## 1. Extensibility Architecture

HOTELZERO uses an event-driven and interface-driven inversion-of-control pattern:
1. Core game systems (e.g. `Player.cs`, `Enemy.cs`, `HotelCorridors.cs`) do not implement hard-coded logic exclusively.
2. At key execution points, systems query `ModManager.Instance` for registered hooks.
3. If no hooks are registered, the engine falls back to standard vanilla mechanics with zero performance overhead.

---

## 2. Replacing vs. Extending Mechanics

### Extending a Mechanic
An extending hook modifies variables or performs secondary actions while preserving the original system:

```csharp
// Example: Modifying jump force while keeping standard jump logic
public float ModifyJumpForce(float baseForce) => baseForce * 1.2f;
```

### Replacing a Mechanic
A replacing hook consumes the event entirely or overrides the engine's default logic:

```csharp
// Example: Bypassing standard stamina consumption completely
public bool IsInfiniteStaminaRequested() => true;
```

---

## 3. Removing an Unwanted Mechanic
If a mod aims to remove a feature (for instance, removing sprint exhaustion or disabling specific enemy types):

```csharp
public class DisableEnemyTypeHook : IEnemyHook
{
    public string ModId { get; }
    public int Priority => 100;

    public DisableEnemyTypeHook(string modId) => ModId = modId;

    public void OnEnemySpawned(Node3D enemy, string enemyType)
    {
        if (enemyType == "Crawler")
        {
            // Remove the enemy from the scene tree safely
            enemy.QueueFree();
        }
    }

    public void ModifyEnemyStats(string enemyType, ref float health, ref float speed, ref float damage) { }
    public void OnEnemyKilled(Node3D enemy, Node3D? killer) { }
}
```

---

## 4. Priority and Multiple Hooks
Hooks can specify a numeric `Priority`:
- Range: any integer (default is `0`).
- Hooks with higher priority values execute first.
- Modders can use priority values (e.g. `100` or `-50`) to ensure compatibility with other mods.
