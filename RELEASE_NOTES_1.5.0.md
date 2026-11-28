# HOTELZERO Modding SDK 1.5.0

- Registered custom items now work with the host's `/give` and `/spawn` commands, with autocomplete. Use `mod_id:item_id` when multiple mods use the same item ID.
- Shop items can present synchronized cosmetic effects after the host confirms use of an owned item.
- The bundled **Confetti Lobby Example** decorates the hotel lobby and adds a purchasable Confetti Grenade. The source and compiled mod are included.
- The Windows toolkit now finds its public API libraries from an extracted SDK. The SDK also includes the physical shop and drop-panel templates.

Requires a HOTELZERO build with support for the 1.5.0 item API. Gameplay-affecting mods restrict achievements and require matching gameplay mods in multiplayer.
