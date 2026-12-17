# HOTELZERO Modding SDK

The official SDK for building HOTELZERO mods. It includes the public C# API, the `hzmod` command-line toolkit, Godot scene templates, and examples for adding content such as items, UI, and gameplay systems.

## Requirements

- The [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) or later for building C# mods and using the developer toolkit.
- A compatible version of HOTELZERO for testing your mod in-game.
- The Godot .NET editor when creating or editing Godot scenes and assets. Use the version recommended in the documentation.

## How mods work

A mod packages a manifest, its compiled assemblies when needed, and any assets the mod uses. HOTELZERO reads the manifest to identify the mod and its dependencies, then loads compatible content through the public modding API. The toolkit can scaffold a project, validate it, build it, and package it for distribution.

Start with the [latest SDK release](https://github.com/Dollengo/HOTELZERO-Modding/releases/latest). The [official documentation site](https://dollengo.github.io/HOTELZERO-Modding/) has the complete setup, development, testing, and packaging instructions, along with examples and the API reference.

Mods distributed for HOTELZERO are subject to the [HOTELZERO Modding License](LICENSE_HZML.txt).
