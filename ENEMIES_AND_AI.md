# Enemies and AI Modding

HOTELZERO allows modders to intercept monster spawning, modify existing enemy stats, and create custom AI behaviors through `IEnemyHook`.

---

## 1. Intercepting Enemy Stats

Using `IEnemyHook.ModifyEnemyStats`, you can tune the difficulty of hotel threats, scale health per floor, or create nightmare variants:

```csharp
using Godot;
using HotelZero.Modding.API.Hooks;

public class NightmareEnemyHook : IEnemyHook
{
    public string ModId { get; }
    public int Priority => 10;

    public NightmareEnemyHook(string modId) => ModId = modId;

    public void OnEnemySpawned(Node3D enemy, string enemyType)
    {
        GD.Print($"[NightmareMod] Spawned enemy of type: {enemyType}");
        // Attach custom particle VFX, audio emitters, or secondary scripts
    }

    public void ModifyEnemyStats(string enemyType, ref float health, ref float speed, ref float damage)
    {
        // Buff all standard stalkers
        if (enemyType == "Stalker" || enemyType == "Crawler")
        {
            health *= 1.5f; // 50% more health
            speed *= 1.2f;  // 20% faster movement
            damage *= 1.3f; // 30% more lethal
        }
    }

    public void OnEnemyKilled(Node3D enemy, Node3D? killer)
    {
        // Custom drop logic or explosion effects
        GD.Print($"[NightmareMod] Enemy eliminated by: {killer?.Name ?? "environment"}");
    }
}
```

---

## 2. Spawning Custom 3D Monster Models

You can load a custom 3D model at runtime using `ModAssetLoader.LoadGltfModel` and attach it to an enemy instance:

```csharp
public void OnEnemySpawned(Node3D enemy, string enemyType)
{
    if (enemyType == "Boss")
    {
        string customModelPath = System.IO.Path.Combine(ModDir, "assets/models/custom_boss.glb");
        var customVisual = HotelZero.Modding.ModAssetLoader.LoadGltfModel(customModelPath);

        if (customVisual != null)
        {
            // Replace or hide default mesh
            var defaultMesh = enemy.FindChild("MeshInstance3D", true, false) as VisualInstance3D;
            if (defaultMesh != null)
                defaultMesh.Visible = false;

            enemy.AddChild(customVisual);
        }
    }
}
```

---

## 3. Best Practices
- Always check for null when accessing nodes in `OnEnemySpawned`.
- Use `ModLogger` to output informative debug messages.
- Clean up any spawned audio emitters or custom timers in `OnModUnloaded()`.
