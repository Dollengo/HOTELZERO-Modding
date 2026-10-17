# HOTELZERO Modding Toolkit (`hzmod`)

The official developer CLI tool for creating, compiling, packaging, validating, installing, and debugging C# mods for HOTELZERO.

## Building
```bash
dotnet build HotelZero.Modding.Toolkit.csproj -c Release
```

## Running
```bash
dotnet bin/Release/net8.0/hzmod.dll --help
```

## Running Toolkit Automated Tests
```bash
dotnet bin/Release/net8.0/hzmod.dll test
```

For full documentation and usage examples, refer to [TOOLKIT.md](../../TOOLKIT.md).
