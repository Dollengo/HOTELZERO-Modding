# Items, Equipment, and Abilities Modding

HOTELZERO features modular item definitions, combat hooks, equipment systems, secret synergies, and character abilities.

---

## 1. Priority 1: More Items & Equipment

Modders can create custom weapons with unique mechanics, tactical equipment, armor, consumables, and passive relics using `context.Items`.

### 1.1. Weapons with Unique Effects & Side-Effects

```csharp
using Godot;
using HotelZero.Modding;

public class CustomWeaponsMod : IMod
{
    public void OnLoad(IModContext context)
    {
        var bloodPactBlade = new CustomModItem("blood_pact_blade", "Blood Pact Dagger")
        {
            Category = ModItemCategory.Weapon,
            Rarity = ModItemRarity.Cursed,
            IsEquippable = true,
            Description = "Deals massive damage, but slowly drains health while drawn.",
            SideEffectDescription = "Drains 1.5 HP/s while equipped.",
            
            // Damage scaling
            ModifyDamageDealt = (baseDmg) => baseDmg * 2.2f,

            // Cursed side effect
            OnSideEffectTick = (player, delta) =>
            {
                // Custom tick logic (e.g. minor health drain)
            },

            // On-hit lifesteal proc
            OnHitEnemy = (player, target, damage) =>
            {
                context.Logger.Info($"Blood Pact struck enemy for {damage} damage!");
            }
        };

        context.Items.RegisterItem(bloodPactBlade);
    }

    public void OnUnload() { }
}
```

### 1.2. Secret Item Combinations & Synergies

Pairing specific items together automatically triggers exclusive synergy bonuses:

```csharp
var adrenalineSynergy = new ItemSynergyDefinition("chem_overdrive", "Chemical Overdrive")
{
    Description = "Equipping both Combat Stims and Energy Drink grants +50% sprint speed.",
    RequiredItemIds = new List<string> { "combat_stim", "energy_drink" },
    OnActivated = (player) =>
    {
        GD.Print("[Synergy Active] Chemical Overdrive activated!");
    },
    OnDeactivated = (player) =>
    {
        GD.Print("[Synergy Deactivated] Chemical Overdrive ended.");
    }
};

context.Items.RegisterSynergy(adrenalineSynergy);
```

---

## 2. Priority 4: Custom Builds & Abilities

Create specialized archetypes with `context.Abilities`:

### 2.1. Build Archetypes

| Build Archetype | Primary Mechanics | API Points |
| :--- | :--- | :--- |
| **Speedster** | Extreme sprint multipliers, dash cooldown resets, momentum slide | `ModifyMoveSpeed`, `OnActivate` |
| **Immortal Tank** | High armor rating, posture resistance, thorns damage reflection | `ArmorRating`, `ModifyDamageTaken` |
| **Demolitionist** | On-kill chain reaction explosions, cluster shrapnel | `OnKillEnemy`, `OnHitEnemy` |

### 2.2. Registering an Explosive Chain Reaction Passive

```csharp
var chainExplosion = new CustomPassiveEffect("chain_demolition", "Chain Demolition")
{
    Description = "Defeating an enemy triggers a volatile detonation dealing 60 AoE damage.",
    OnKillEnemy = (player, killedTarget, overkillDamage) =>
    {
        if (killedTarget != null)
        {
            // Spawn explosion AoE effect at enemy position
            Vector3 pos = killedTarget.GlobalPosition;
            context.Audio.PlaySpatialSound(explosionSfx, pos, volumeDb: 4.0f);
        }
    }
};

context.Abilities.RegisterPassive(chainExplosion);
```

### 2.3. Roguelike Upgrade Cards

Offer players selectable upgrade cards upon floor completion:

```csharp
var ironWillCard = new UpgradeCardDefinition("card_iron_will", "Iron Will", "Take 25% less damage for the rest of the run.")
{
    Rarity = ModItemRarity.Rare,
    OnSelected = (player) =>
    {
        context.Abilities.ApplyPassive(player, "perk_iron_will");
    }
};

context.Abilities.RegisterUpgradeCard(ironWillCard);
```
