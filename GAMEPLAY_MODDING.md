# Gameplay Modding Guide

HOTELZERO provides an extensible architecture where all core mechanics—movement, stamina, jump physics, and combat—can be customized or augmented via typed C# hooks.

---

## 1. Creating a Gameplay Hook Class

To modify gameplay, your mod assembly must implement one or more of the interfaces in `HotelZero.Modding.API.Hooks`.

Here is a complete example of a mod that implements a Double Jump mechanic:

```csharp
using Godot;
using HotelZero.Modding.API;
using HotelZero.Modding.API.Hooks;

namespace DoubleJumpMod
{
    public class DoubleJumpEntry : IModEntry
    {
        private DoubleJumpHook? _hook;

        public void OnModLoaded(ModContext context)
        {
            _hook = new DoubleJumpHook(context.ModId);
            context.Registry.RegisterHook<IJumpHook>(_hook);
            context.Logger.Info("Double Jump hook registered successfully.");
        }

        public void OnModUnloaded()
        {
            // Clean unregistration prevents memory leaks
            _hook = null;
        }
    }

    public class DoubleJumpHook : IJumpHook
    {
        public string ModId { get; }
        public int Priority => 10; // Executes with priority 10

        public DoubleJumpHook(string modId)
        {
            ModId = modId;
        }

        public bool CanAirJump(int currentAirJumps, bool isGrounded)
        {
            // Allow 1 extra jump in mid-air
            return !isGrounded && currentAirJumps < 1;
        }

        public float ModifyJumpForce(float baseForce)
        {
            return baseForce * 1.1f; // 10% higher jump
        }

        public void OnJump(Node3D player, bool wasAirJump)
        {
            if (wasAirJump)
            {
                GD.Print("Player executed an air jump!");
            }
        }
    }
}
```

---

## 2. Modifying Stamina Consumption

You can make stamina consumption more forgiving or completely infinite:

```csharp
public class EnduranceHook : IStaminaHook
{
    public string ModId { get; }
    public int Priority => 0;

    public EnduranceHook(string modId) => ModId = modId;

    public bool IsInfiniteStaminaRequested()
    {
        // Return false for balanced mods to preserve achievements
        return false;
    }

    public float ModifyStaminaCost(float baseCost, string actionType)
    {
        // Reduce sprint stamina drain by 50%
        if (actionType == "sprint")
            return baseCost * 0.5f;

        return baseCost;
    }
}
```

> **Notice**: Returning `true` from `IsInfiniteStaminaRequested()` or declaring `stamina.infinite` in `mod.json` will trigger the `DangerIcon` and disqualify achievements for that game session.

---

## 3. Custom Movement Mechanics

Adjust walk, sprint, and crouch velocities using `IMovementHook`:

```csharp
public class SpeedHook : IMovementHook
{
    public string ModId { get; }
    public int Priority => 5;

    public SpeedHook(string modId) => ModId = modId;

    public float ModifyWalkSpeed(float baseSpeed) => baseSpeed * 1.25f;
    public float ModifySprintSpeed(float baseSpeed) => baseSpeed * 1.35f;
    public float ModifyCrouchSpeed(float baseSpeed) => baseSpeed * 1.5f;

    public Vector3 ModifyVelocity(Vector3 currentVelocity, float delta)
    {
        // Optional custom physics or drift adjustments
        return currentVelocity;
    }
}
```

---

## 4. Priority Resolution

When multiple active mods implement the same hook:
- Hooks are executed in descending order of `Priority` (`100` executes before `10`, which executes before `0`).
- If one hook requests `IsInfiniteStaminaRequested() == true`, the engine grants infinite stamina immediately.
- Speed and damage multipliers chain progressively across registered hooks.
