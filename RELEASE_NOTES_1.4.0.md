# HOTELZERO Modding SDK v1.4.0

Physical shops are now part of the official mod API. Register finite shelf offers, add custom items with real physical drops, and reuse HOTELZERO's item aura and pickup panel in your own content.

- Shared multiplayer carts and host-validated purchases, with per-buyer order lines and physical delivery.
- Scoped shop/item registration, configurable prices, quantities and appearance chances.
- Custom item icons, names, inventory, consumption, multiplayer synchronization and run-save support.
- Reusable visual templates for item auras and dropped-item panels.
- A compiled PhysicalShopExample, updated public API assembly and English integration guide.
- Gameplay-altering shop and item mods restrict achievements for the affected save.

Built for .NET 8 and the project's Godot 4 .NET runtime. Older integrations can continue using the existing API; the new `Shops` context property is optional for older context implementations. The archive contains the public SDK and examples, with no protected game implementation or save credentials.
