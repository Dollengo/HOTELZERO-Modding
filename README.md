# HOTELZERO Modding SDK

Official tools, public API assemblies, documentation, and examples for creating HOTELZERO mods with Godot 4 and .NET.

## Current release

**SDK version:** 1.5.0
**Minimum game support:** HOTELZERO builds with the 1.5.0 item API

Download the current SDK from the [latest GitHub release](https://github.com/Dollengo/HOTELZERO-Modding/releases/latest).

The current package includes:

- The public `HotelZero.ModAPI` assembly and its dependencies.
- The `hzmod` Windows toolkit for creating, validating, building, and packaging mods.
- Public API source and documentation.
- Visual templates for physical item pickups, shop shelves, and drop panels.
- The **Confetti Lobby Example**, including source and a compiled distributable mod.

## Quick start

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) or a later SDK before building mods or using the developer toolkit.

```powershell
# Create a project from an official template.
hzmod new MyMod --id my_mod --author "YourName" --template gameplay

# Validate, build, and package it.
hzmod validate ./MyMod
hzmod build ./MyMod --release
hzmod pack ./MyMod --output ./dist/MyMod_v1.0.0.zip
```

Place the resulting `.zip` in the game's Mods directory. The development directory on Windows is:

```text
%APPDATA%\Godot\app_userdata\HOTELZERO\Mods\
```

## Custom items and shops

Registered custom items support the host's `/give` and `/spawn` commands, including autocomplete. Use the fully qualified name (`mod_id:item_id`) if multiple mods register the same item ID. Shop items can also use synchronized cosmetic effects after a host-authorized purchase or use.

Gameplay-affecting mods disable achievements for the run and require matching gameplay mods in multiplayer.

## Documentation

- [Getting started](GETTING_STARTED.md)
- [Toolkit reference](TOOLKIT.md)
- [Public API reference](API_REFERENCE.md)
- [Shop API](SHOP_API.md)
- [Items and abilities](ITEMS_AND_ABILITIES.md)
- [Mod structure](MOD_STRUCTURE.md)
- [Security model](SECURITY.md)
- [Confetti Lobby Example](examples/confetti_lobby_example/README.md)

## License

Mods distributed for HOTELZERO must comply with the [HOTELZERO Modding License](LICENSE_HZML.txt).
