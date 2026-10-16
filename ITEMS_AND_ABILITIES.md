# Items and Abilities Modding

HOTELZERO features modular weapon handling and item definitions that can be extended or overridden via the modding API.

---

## 1. Registering Custom Items

You can register custom items into `ModRegistry` during `OnModLoaded`:

```csharp
using HotelZero.Modding;
using HotelZero.Modding.API;

public class CustomWeaponMod : IModEntry
{
    public void OnModLoaded(ModContext context)
    {
        // Define item properties
        var itemDef = new CustomItemDefinition
        {
            Id = "revolver_incendiary",
            DisplayName = "Incendiary Revolver",
            ItemType = "Weapon",
            Description = "A custom revolver loaded with incendiary hollow-point rounds.",
            MaxStack = 1,
            CustomProperties = new Dictionary<string, object>
            {
                { "Damage", 45f },
                { "FireRate", 1.8f },
                { "BurnDuration", 3.0f }
            }
        };

        context.Registry.RegisterCustomItem(itemDef.Id, itemDef);
        context.Logger.Info($"Registered custom weapon: {itemDef.DisplayName}");
    }

    public void OnModUnloaded()
    {
        // Handled automatically by ModRegistry.UnregisterAllForMod
    }
}
```

---

## 2. Modifying Weapon Damage at Runtime

Using `ICombatHook`, you can dynamically modify the damage inflicted by specific weapons or create custom status effects:

```csharp
public class FireDamageCombatHook : ICombatHook
{
    public string ModId { get; }
    public int Priority => 10;

    public FireDamageCombatHook(string modId) => ModId = modId;

    public bool IsInvulnerabilityRequested() => false;
    public float ModifyDamageReceived(float incomingDamage, Node3D? attacker) => incomingDamage;

    public float ModifyDamageDealt(float baseDamage, Node3D target, string weaponId)
    {
        if (weaponId == "revolver_incendiary")
        {
            return baseDamage * 1.3f; // 30% additional incendiary blast damage
        }
        return baseDamage;
    }

    public void OnHitLanded(Node3D victim, float finalDamage, bool isHeadshot)
    {
        if (isHeadshot)
        {
            GD.Print($"Critical headshot registered: {finalDamage} damage!");
        }
    }
}
```

---

## 3. Custom Item Icons and Visuals

Store custom item icons in `assets/textures/` inside your `.zip`. Load them at runtime:

```csharp
string iconPath = System.IO.Path.Combine(context.ModDirectory, "assets/textures/weapon_icon.png");
var iconTexture = ModAssetLoader.LoadTexture(iconPath);
```
