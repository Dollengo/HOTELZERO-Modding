# ModdingShowcase — Official Gameplay & Content Demonstration Mod

This is the official demonstration mod for HOTELZERO illustrating:
1. **Programmable C# Gameplay Mechanics**: Implements `IJumpHook` (Kinetic Double Jump) and `ICombatHook` (Kinetic Damage Absorption).
2. **Custom Usable Items**: Registers `kinetic_battery` with real consumption logic in the item registry.
3. **3D Scenario Room Decoration**: Injects a custom 3D beacon pedestal into procedural room generation via `IModScenarioService`.
4. **Narrative Quests**: Registers the multi-step story objective "Operation Kinetic Overdrive".
5. **Save State & World Persistence**: Contributes persistent flags to the run save snapshot (`session_world_snapshot.json`).
6. **Achievement Policy**: Correctly classifies under `GameplayImpact` because of double-jump mobility.

This gameplay example does not register a graphics profile or change the game's brightness, contrast, exposure, tonemapping or bloom. Graphics customization is demonstrated separately by `RetroHotel_Cosmetic`.

---

## Building the Mod

To compile the C# assembly:
```bash
dotnet build ModdingShowcase.csproj -c Release
```
This produces `assemblies/ModdingShowcase.dll`.

## Packaging into `.zip`

Pack the following files into `ModdingShowcase.zip`:
- `mod.json`
- `icon.png`
- `README.md`
- `assemblies/ModdingShowcase.dll`

Place `ModdingShowcase.zip` into `user://Mods/` (`%APPDATA%\Godot\app_userdata\HOTELZERO\Mods\`).
