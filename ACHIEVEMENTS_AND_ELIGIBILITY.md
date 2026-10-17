# Achievements & Mod Eligibility Specification

HOTELZERO implements an automated, anti-tamper integrity classification system to safeguard the authenticity of game achievements while allowing legitimate cosmetic, translation, and UI mods to run without penalties.

---

## 1. Classification Algorithm & Hierarchy

Every mod is categorized into one of five tiers based on deep inspection of its manifest, permissions, extension points, and registered C# hooks:

| Category | Icon Visible | Disables Achievements | Description |
|---|---|---|---|
| `Cosmetic` | No | No | Purely visual, audio, localization, or UI tweaks with zero gameplay advantage. |
| `CompatibleContent` | No | No | Story notes, lore items, or props that do not modify difficulty, stats, or survival balance. |
| `GameplayImpact` | Yes | Yes | Adds new jumps, changes enemy speed, modifies inventory capacity or weapon damage. |
| `CheatOrTamper` | Yes | Yes | Grants infinite stamina, invulnerability, air sprint, instant loot, or chat cheat commands. |
| `Unverifiable` | Yes | Yes | Unidentified binary assemblies or ambiguous permissions. Conservatively disqualified. |

---

## 2. Anti-Tamper Verification Rules

The engine does not trust self-declarations in `mod.json`. Even if a mod writes:
```json
{ "achievement_category": "Cosmetic" }
```
The engine evaluates the effective capabilities:
1. **Stamina Manipulation**: Any use of `stamina.infinite`, `IStaminaHook`, or `/stamina` overrides self-declared cosmetic status to `CheatOrTamper`.
2. **Infinite Jumps / Air Sprint**: Any hook providing unlimited vertical movement is classified as `GameplayImpact`.
3. **Cheat Commands & Inputs**: Custom chat commands or custom input actions that manipulate player stats flag the mod as `CheatOrTamper`.

### Generated Justification Messages
The engine provides transparent, human-readable explanations displayed in the `sample_mod.tscn` tooltip:
- `"this mod grants infinite stamina or alters stamina consumption."`
- `"the command '/...' alters gameplay attributes or provides cheat mechanisms."`
- `"this mod grants mid-air multi-jumps or unconstrained mobility."`
- `"this mod alters player damage, armor, or combat stats."`

---

## 3. Per-Session State & Immutability

1. **Calculated on Session Start**: Eligibility is determined at the moment a run begins (`ModManager.StartGameplaySession()`).
2. **Immutable During Run**: Once a session is disqualified due to active cheat or gameplay mods, disabling the mod in the Pause Menu **will not** restore achievement eligibility for that run.
3. **Clean Session Recovery**: Starting a brand new run with all cheat/gameplay mods disabled immediately restores full achievement eligibility.
