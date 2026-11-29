# Priority 2: Enemies, Bosses, and AI Modding

HOTELZERO allows modders to create custom enemies, mini-bosses, full milestone bosses, mimic prop disguises, isolated-player hunters, and custom AI decision hooks via `context.Enemies` and `context.Optimization`.

---

## 1. Custom Enemies & Boss Encounters


### 1.1. 10-Floor Alternative Bosses

Milestone floors (Floors 10, 20, 30, etc.) can be given custom alternative boss encounters:

```csharp
using Godot;
using HotelZero.Modding;

public class HotelBossesMod : IMod
{
    public void OnLoad(IModContext context)
    {
        var mirrorShadowBoss = new CustomBossDefinition("mirror_shadow_boss", "The Mirror Shadow")
        {
            BossTitle = "THE DOPPELGÄNGER",
            BossSubtitle = "Floor 10 Nightmare",
            MaxHealth = 2200f,
            AttackDamage = 50f,
            PhasesCount = 3,
            TargetFloors = new List<int> { 10, 20 },
            OnPhaseChanged = (bossBody, newPhase) =>
            {
                context.Logger.Info($"Boss entered phase {newPhase}!");
            }
        };

        context.Enemies.RegisterBoss(mirrorShadowBoss);
        context.Enemies.RegisterFloorBossAlternative(10, mirrorShadowBoss, weight: 1.5f);
    }

    public void OnUnload() { }
}
```

### 1.2. Hunter / Stalker Boss Archetype

Create an intelligent hunter that actively tracks isolated players:

```csharp
var stalker = new CustomBossDefinition("shadow_stalker", "Shadow Stalker")
{
    Archetype = EnemyBehaviorArchetype.HunterStalker,
    AttackDamage = 65f,
    BaseSpeed = 7.0f
};

context.Enemies.RegisterBoss(stalker);
```

### 1.3. Mimic Prop Disguises

Turn ordinary hotel objects (potted plants, armchairs, luggage, crates) into lethal surprises:

```csharp
var plantMimic = new MimicPropDefinition
{
    MimicId = "potted_plant_mimic",
    DisguisePropType = "plant",
    AmbushEnemyId = "crawler_ambusher",
    TriggerRadius = 2.0f,
    SurpriseAttackDamage = 40f,
    OnAmbushTriggered = (propNode, player) =>
    {
        context.Audio.PlaySpatialSound(jumpscareSound, propNode.GlobalPosition, volumeDb: 3.0f);
    }
};

context.Enemies.RegisterMimic(plantMimic);
```

---

## 2. Improving and Customizing Enemy AI (`IEnemyAiHook`)

Modders can modernize, tune, or rewrite enemy decision making at runtime:

```csharp
public class AdvancedCombatAiHook : IEnemyAiHook
{
    public string HookId => "advanced_combat_ai";
    public string ModId => "ai_overhaul_mod";
    public int Priority => 100;

    public bool ShouldIntercept(CharacterBody3D enemy) => true;

    public void OnAiDecision(CharacterBody3D enemy, CharacterBody3D currentTarget, ref Vector3 targetVelocity, ref bool shouldAttack, double delta)
    {
        // Custom flanking or evasion logic
        if (currentTarget != null)
        {
            float dist = enemy.GlobalPosition.DistanceTo(currentTarget.GlobalPosition);
            if (dist < 4.0f)
            {
                shouldAttack = true;
            }
        }
    }

    public void OnEnemyDamaged(CharacterBody3D enemy, ref float damage, Node3D attacker) { }
    public void OnEnemyAlerted(CharacterBody3D enemy, CharacterBody3D target) { }
}

// In OnLoad:
context.Enemies.RegisterAiHook(new AdvancedCombatAiHook());
```

---

## 3. Performance & AI Optimization

For dense hordes or large hotel corridors, throttle AI update frequency for distant enemies using `context.Optimization`:

```csharp
context.Optimization.ApplySettings(new ModOptimizationSettings
{
    MaxDrawDistance = 85.0f,
    EntityLodDistance = 25.0f,
    AiTickThrottleInterval = 2 // Distant enemies calculate navigation on alternating frames
});
```
