# SDK 1.4.0 — Physical shops and shared orders

Use `IModContext.Shops` to register finite shelf offers and custom items before a shop is entered. The host owns stock selection, grade rolls, reservations, money, checkout and delivery. Multiplayer participants must use matching gameplay mods. Clients do not submit prices, balances, buyer identities or item grants.

## Built-in offer

```csharp
context.Shops.RegisterOffer(new ModShopOffer {
    Id = "field-supplies", ItemId = "ammo_crate", Price = 180,
    Units = 2, SpawnChance = 0.65f
});
```

The shop accepts up to four offers (eight displayed units) across active mods. `Units` is 1–2; `SpawnChance` is 0–1; `Price` is 1–1,000,000. IDs are local to the calling mod. Built-in keys: `revolver`, `uzi`, `shotgun`, `sniper`, `knife`, `ammo_crate`, `helmet`, `armor_plates`, `grenade`, `smoke_grenade`, `stimulant`, `cigarette`. Firearms retain the game's per-unit grades; tactical items and armor remain ungraded. One displayed unit can be purchased once. The normal stock randomization can also remove a displayed unit.

## New items

Register a `ModShopItem` with a `CustomModItem` definition and a visual-only `PackedScene`, then reference its local ID from a `ModShopOffer`. Include localized display keys in your mod's own translations. Names and icons flow into the shelf prompt, cart rows and dropped-item panel automatically. Keep the model compact enough for a shelf and delivery lane (at most 0.72 m wide and 1.60 m deep in a flat orientation).

The runtime builds its own rigid body, convex collider, shared aura, drop panel, gravity and authoritative pickup flow. Do not place networking, item-grant or billing scripts on the visual scene. `WorldModel` contributes mesh geometry only. Use the existing weapon service for weapon-specific behavior; an arbitrary custom consumable is not automatically converted into a new firearm controller.

`GetOwnedCount(player, id)` reads this mod's custom inventory. `UseOwnedItem(player, id)` is host-only, checks ownership and reserves consumption before invoking the definition's `OnUse`. A failed callback restores the reserved unit. For client-side input handlers, call `RequestUseOwnedItem(player, id)` instead: it queues a bounded, replay-protected request and the host validates the owning player and inventory before consumption. Its return value means queued, not a completed use. Custom item counts are synchronized and included in run saves. `SpawnDrop(world, id, position)` is a host-only content spawning hook, suitable for an enemy/boss's validated death callback; do not run it on every peer. It can use this mod's custom IDs or the built-in keys above.

For presentation-only props, `CreateDropPanel()` and `CreateItemAura()` return the game's reusable visual scenes. The `visual_templates/` Godot project also contains self-contained copies with fonts, textures and their attribution files. These templates grant nothing and provide no billing or save access.

## Integrity and compatibility

Every shop/item registration is gameplay-affecting and disables achievements for the affected run, regardless of a mod's cosmetic declaration. Changing stock odds, favorable grades, prices, money or item grants cannot retain achievements through this API. Removing a mod does not repair an already restricted save.

Supported API validation protects transactions from unauthorized remote clients. Native C# mods run as trusted local code: install only trusted packages. The SDK is not a sandbox against a malicious host or arbitrary process modifications. Protected game assemblies, save signing code and credentials are not included.

Build the included `PhysicalShopExample` with the .NET 10 SDK or later. Copy that example folder into the game's user mod directory and enable it through the normal mod manager. After collecting a purchased ration, `/use_ration` demonstrates a host-validated consumption request from either player. Its compiled assembly is included; it does not require the game executable or implementation DLL to compile.

## Commands and cosmetic presentation

The host can use `/give [player] <item> [count]` and `/spawn <item> [count]` with
registered items. Built-in item names are reserved. Use `mod_id:item_id` if local
IDs collide. The host validates grants, stack sizes and physics spawns.

Set `ModShopItem.UseEffect` to a callback accepting the active scene, a world-space
origin and a normalized facing direction. The host invokes the effect after a
successful `OnUse` and replicates the presentation to matched peers. Keep gameplay
changes in `OnUse` and reserve `UseEffect` for visuals and audio. The bundled
[Confetti Lobby Example](examples/confetti_lobby_example/README.md) demonstrates both.
