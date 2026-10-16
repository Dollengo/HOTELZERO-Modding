# Achievements and Mod Compatibility

HOTELZERO supports fair play and speedrunning integrity while embracing community modding. Mods are permitted, but achievements are selectively guarded based on how mods impact gameplay.

---

## 1. The 5 Mod Impact Categories

Every mod evaluated by the engine is assigned to one of five official categories:

1. **`Cosmetic`**:
   - Visual enhancements, custom textures, sound effects, or UI themes.
   - **Achievement Impact**: Full eligibility maintained. No `DangerIcon` displayed.
2. **`CompatibleContent`**:
   - Non-gameplay-breaking new content (e.g. lore books, aesthetic room props).
   - **Achievement Impact**: Full eligibility maintained.
3. **`GameplayImpact`**:
   - Tweaks to movement speeds, jump physics, enemy scaling, or room generation.
   - **Achievement Impact**: Disqualifies affected achievements (or the session). Displays `DangerIcon`.
4. **`CheatOrTamper`**:
   - Infinite stamina, invulnerability, noclip, direct achievement manipulation, or flight.
   - **Achievement Impact**: Completely disqualifies all achievements for the entire session. Displays `DangerIcon` with specific reason.
5. **`Unverifiable`**:
   - Mods running arbitrary binary code without strict permissions declarations or mods with validation errors.
   - **Achievement Impact**: Conservative fallback; achievements are disqualified to protect game integrity. Displays `DangerIcon`.

---

## 2. Dynamic Evaluation (Anti-Tamper Rule)

The engine does **not** rely solely on the `achievement_category` string provided in `mod.json`.
The loader checks:
- The actual permissions in `permissions` (e.g. `stamina.infinite`, `cheat`, `godmode`).
- Systems declared in `gameplay_systems` (e.g. `superstamina`, `combat`, `weapons`).
- Extension points targeted in `extension_points`.
- Presence of arbitrary compiled C# DLLs without `cosmetic_only` restrictions.

If a mod requests infinite stamina, it is automatically categorized as `CheatOrTamper`, regardless of what the author wrote in `mod.json`.

---

## 3. The `DangerIcon` and Contextual Tooltips

In the Mods list (`sample_mod.tscn`), if a mod is categorized as `GameplayImpact`, `CheatOrTamper`, or `Unverifiable`:
- The red warning triangle (`DangerIcon`) becomes visible.
- Hovering over the `DangerIcon` for 2 seconds smoothly fades in a contextual explanation below the item using `ElmsSans-Bold.ttf`.
- Example tooltips:
  - `Conquistas desativadas: este mod concede stamina infinita.`
  - `Conquistas desativadas: este mod permite pular ilimitadamente no ar.`
  - `Conquistas desativadas: este mod altera a invencibilidade do jogador.`
  - `Conquistas desativadas: não foi possível verificar com segurança o impacto deste mod.`

---

## 4. Session Integrity and Save Persistence

- **Session Start**: When a new run or floor starts, `SessionIntegrity` records all active mods and sets `IsEligibleForAchievements`.
- **Non-Retroactive**: If a cheat mod was active at any point during a session, turning off the mod does **not** restore eligibility for that ongoing session.
- **Fresh Runs**: Starting a brand-new run with cheat mods disabled immediately restores full achievement eligibility.
- **Save Persistence**: Session integrity state is persisted in `user://Mods/metadata/session_integrity.json` across game restarts.
