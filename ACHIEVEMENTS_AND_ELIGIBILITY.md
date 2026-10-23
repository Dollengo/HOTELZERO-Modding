# Achievements & Mod Eligibility Specification

HOTELZERO implements an automated, anti-tamper integrity classification system to safeguard the authenticity of game achievements while allowing legitimate cosmetic, translation, and UI mods to run without penalties.

---

## 1. Classification Algorithm & Hierarchy

Every mod is categorized into one of five tiers based on deep inspection of its manifest, permissions, extension points, and registered C# hooks:

| Category | Disables Achievements | Description |
|---|---|---|
| `Cosmetic` | No | Purely visual, audio, localization, or UI tweaks with zero gameplay advantage. |
| `CompatibleContent` | No | Story notes, lore items, or props that do not modify difficulty, stats, or survival balance. |
| `GameplayImpact` | Yes | Adds new jumps, changes enemy speed, modifies inventory capacity or weapon damage. |
| `CheatOrTamper` | Yes | Grants infinite stamina, invulnerability, air sprint, instant loot, or chat cheat commands. |
| `Unverifiable` | Yes | Unidentified binary assemblies or ambiguous permissions. Conservatively disqualified. |

---

## 2. Anti-Tamper Verification Rules

The engine does not trust self-declarations in `mod.json`. Even if a mod writes:
```json
{ "achievement_category": "Cosmetic" }
```
The engine evaluates the effective capabilities:
1. **Economic Cheats**: Any mod granting free shop items, free weapons, or infinite currency immediately flags as `CheatOrTamper` (*"this mod grants infinite money or free shop items and weapons."*).
2. **Mobility Exploits (Flight, Noclip, Speedhacks)**: Permitting flight, passing through walls (noclip), or altering locomotion speed triggers `CheatOrTamper` (*"this mod enables flight, noclip wall-penetration, or alters movement speed."*).
3. **Enemy Nerfs & Freezes**: Reducing enemy movement speed, freezing AI, or nerfing monster attack power triggers `CheatOrTamper` (*"this mod slows down, freezes, or weakens enemies."*).
4. **Combat Hacks**: Invulnerability (god mode) or one-hit kill weapons trigger `CheatOrTamper` (*"this mod grants invulnerability or overpowered one-hit kills."*).
5. **Anti-Tamper Spoofing**: Attempting to declare a mod as `Cosmetic` while registering combat hooks, damage multipliers, or stamina overrides is detected as spoofing and triggers `CheatOrTamper`.

### What Keeps Achievements 100% Eligible:
- **3D World Decorations**: Adding new furniture, lights, rugs, props, and decorative assets to rooms.
- **Narrative NPCs & Quest Boards**: Spawning story NPCs, dialogue trees, button choices, and mission logs that follow standard progression.
- **Exploratory Secret Rooms**: Adding hidden decorative rooms or visual corridor variations that do not bypass puzzle locks.
- **Custom UI & Tools**: Diagnostic overlays, FPS counters, and custom keybinding options in Godot's InputMap.
- **Aesthetic Shaders & Sound**: Film grain, ACES color grading, vignette, ambient sounds, and custom voice tracks.

### Generated Justification Messages
The engine provides transparent, human-readable explanations displayed in the `DangerIcon` tooltip:
- `"this mod grants infinite money or free shop items and weapons."`
- `"this mod enables flight, noclip wall-penetration, or alters movement speed."`
- `"this mod slows down, freezes, or weakens enemies."`
- `"this mod grants invulnerability or overpowered one-hit kills."`
- `"this mod was falsely marked as cosmetic but modifies combat or physics."`

---

## 3. Per-Session State & Immutability

1. **Calculated on Session Start**: Eligibility is determined at the moment a run begins (`ModManager.StartGameplaySession()`).
2. **Immutable During Run**: Once a session is disqualified due to active cheat or gameplay mods, disabling the mod in the Pause Menu **will not** restore achievement eligibility for that run.
3. **Clean Session Recovery**: Starting a brand new run with all cheat/gameplay mods disabled immediately restores full achievement eligibility.

## Saved run eligibility (SDK 1.3.1)

Run disqualification is sticky, survives reloads, and applies to all multiplayer participants. Disabling the responsible mod does not restore achievements. The Continue danger indicator reads the saved flag. `context.Runs.Status.AchievementsDisabled` is read-only.
