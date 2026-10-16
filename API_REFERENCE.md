# HOTELZERO Modding API Reference

This document provides technical documentation of the C# interfaces, classes, and namespaces exposed by the HOTELZERO Modding API.

---

## Namespaces Overview

- **`HotelZero.Modding`**: Core engine loader, manifests, registries, and security.
- **`HotelZero.Modding.API`**: Public lifecycle interfaces and mod entry points.
- **`HotelZero.Modding.API.Hooks`**: Gameplay extension hooks for stamina, movement, jumping, combat, enemies, level generation, and events.
- **`HotelZero.Modding.Achievements`**: Integrity verification and session tracking.

---

## 1. Lifecycle Interface: `IModEntry`

The main entry point for C# code mods.

```csharp
namespace HotelZero.Modding.API
{
    public interface IModEntry
    {
        /// <summary>
        /// Called when the mod is loaded and activated by the ModManager.
        /// Register all hooks, asset overrides, and event subscribers here.
        /// </summary>
        void OnModLoaded(ModContext context);

        /// <summary>
        /// Called when the mod is deactivated or unloaded.
        /// Unregister all custom listeners to prevent memory leaks.
        /// </summary>
        void OnModUnloaded();
    }
}
```

### `ModContext` Properties

- `string ModId { get; }`: The unique identifier from `mod.json`.
- `string ModDirectory { get; }`: Absolute path to the extracted mod directory in `user://Mods/Installed/<id>/`.
- `ModManifest Manifest { get; }`: Full manifest configuration.
- `ModLogger Logger { get; }`: Scoped logger printing to both Godot console and `user://Mods/logs/modding.log`.
- `ModRegistry Registry { get; }`: The registry used to bind hooks, assets, and custom items.

---

## 2. Gameplay Hook Interfaces

All gameplay hooks implement `IGameplayHook`:

```csharp
public interface IGameplayHook
{
    string ModId { get; }
    int Priority { get; } // Higher priority hooks execute first
}
```

### 2.1. `IStaminaHook`

Intercepts player stamina consumption and sprint mechanics.

```csharp
public interface IStaminaHook : IGameplayHook
{
    // Return true to enable infinite sprint stamina (disqualifies achievements)
    bool IsInfiniteStaminaRequested();

    // Modify stamina consumption rate (e.g. 0.5f for half drain)
    float ModifyStaminaCost(float baseCost, string actionType);
}
```

### 2.2. `IJumpHook`

Intercepts jumping mechanics and mid-air jumps.

```csharp
public interface IJumpHook : IGameplayHook
{
    // Return true to allow infinite or multi-jumps in mid-air
    bool CanAirJump(int currentAirJumps, bool isGrounded);

    // Modify vertical impulse velocity
    float ModifyJumpForce(float baseForce);

    // Notification fired on jump execution
    void OnJump(Node3D player, bool wasAirJump);
}
```

### 2.3. `IMovementHook`

Alters horizontal velocity, walk speeds, and crouch parameters.

```csharp
public interface IMovementHook : IGameplayHook
{
    float ModifyWalkSpeed(float baseSpeed);
    float ModifySprintSpeed(float baseSpeed);
    float ModifyCrouchSpeed(float baseSpeed);
    Vector3 ModifyVelocity(Vector3 currentVelocity, float delta);
}
```

### 2.4. `ICombatHook`

Modifies incoming and outgoing damage, invulnerability, and weapon stats.

```csharp
public interface ICombatHook : IGameplayHook
{
    // Return true to make player completely invulnerable
    bool IsInvulnerabilityRequested();

    // Modify damage applied to player
    float ModifyDamageReceived(float incomingDamage, Node3D? attacker);

    // Modify weapon damage dealt to enemies
    float ModifyDamageDealt(float baseDamage, Node3D target, string weaponId);

    // Notification on bullet impact
    void OnHitLanded(Node3D victim, float finalDamage, bool isHeadshot);
}
```

### 2.5. `IEnemyHook`

Intercepts enemy spawning, AI behaviors, and death drops.

```csharp
public interface IEnemyHook : IGameplayHook
{
    void OnEnemySpawned(Node3D enemy, string enemyType);
    void ModifyEnemyStats(string enemyType, ref float health, ref float speed, ref float damage);
    void OnEnemyKilled(Node3D enemy, Node3D? killer);
}
```

### 2.6. `ILevelGenHook`

Intercepts procedural floor generation, room placement, and obstacle spawning.

```csharp
public interface ILevelGenHook : IGameplayHook
{
    void BeforeGenerateLevel(int floorNumber, Godot.Collections.Dictionary<string, Variant> parameters);
    void OnRoomSpawned(Node3D roomNode, string roomType, int floorNumber);
    void AfterGenerateLevel(int floorNumber, Node3D levelRoot);
}
```

### 2.7. `IGameEventHook`

Observes global game lifecycle and session transitions.

```csharp
public interface IGameEventHook : IGameplayHook
{
    void OnSessionStarted(string sessionId);
    void OnFloorChanged(int newFloor);
    void OnPlayerSpawned(Node3D player);
    void OnPlayerDied(Node3D player, string cause);
    void OnSessionEnded(string sessionId, bool completed);
}
```

---

## 3. Safe Runtime Asset Loading (`ModAssetLoader`)

The `ModAssetLoader` provides safe methods to load external files into Godot objects without unpacking protected package resources:

```csharp
// Load external PNG/JPG textures safely
Texture2D? tex = ModAssetLoader.LoadTexture(absoluteImagePath);

// Load external OGG Vorbis, MP3, or WAV sound files
AudioStream? audio = ModAssetLoader.LoadAudio(absoluteAudioPath);

// Instantiate external GLTF/GLB 3D models safely
Node3D? model = ModAssetLoader.LoadGltfModel(absoluteGltfPath);
```

---

## 4. ModRegistry API

Mods register their implementations via `ModRegistry`:

```csharp
public class ModRegistry
{
    // Register gameplay hooks
    public void RegisterHook<T>(T hook) where T : class, IGameplayHook;
    public void UnregisterHook<T>(T hook) where T : class, IGameplayHook;

    // Register texture replacements
    public void RegisterAssetOverride(string targetVirtualPath, Texture2D customTexture, string modId);

    // Register custom items and weapons
    public void RegisterCustomItem(string itemId, CustomItemDefinition itemDef);

    // Clean unregistration of all elements by ModId
    public void UnregisterAllForMod(string modId);
}
```
