# Confetti Lobby Example

This sample decorates the hotel's reception and registers two physical Confetti Grenades per shop. The confetti burst is cosmetic, and its animation plays for peers running the same mod.

Version 1.0.1 uses the same model for the pickup, held item and toss. Correct held sizing requires a HOTELZERO build with the tactical model import-scale fix.

Copy the packaged [confetti_lobby_example.zip](../confetti_lobby_example.zip) into your HOTELZERO `Mods` directory and enable it in the game. To rebuild it from the SDK root, run `hzmod build examples/confetti_lobby_example` and then `hzmod pack examples/confetti_lobby_example`.

- `/confetti` uses one owned Confetti Grenade.
- `/give confetti_grenade 2` grants two units to the host, up to the stack limit.
- `/give PlayerName confetti_grenade` grants a unit to a specific player.
- `/spawn confetti_grenade` creates a physical pickup in front of the host.
- `confetti_lobby_example:confetti_grenade` is the fully qualified item ID.

The sample registers its scenery through the public lobby customizer and its independent tactical item, shop offer and effect through the shop API. Runs using this custom item mod have achievements disabled.
