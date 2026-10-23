# Security Model and Sandboxing

HOTELZERO implements robust security boundaries to protect the player's system, ensure engine stability, and safeguard the game's proprietary assets.

---

## 1. ZIP File Safety Controls (`ModSecurity.cs`)

Before any archive is opened or unpacked, the security subsystem performs strict checks:

1. **Zip Slip Prevention**:
   - Every file entry's target path is checked using canonical full paths.
   - Any path escaping the designated extraction directory via `..` or drive letters is rejected immediately.
2. **Zip Bomb Defense**:
   - Maximum allowed entries: `2,000` files per archive.
   - Maximum uncompressed single file size: `100 MB`.
   - Maximum cumulative uncompressed size: `500 MB`.
   - Compression ratio limit: entries with a compression ratio exceeding `100:1` are flagged and aborted.
3. **Restricted File Types**:
   - Archives containing batch scripts (`.bat`, `.cmd`, `.ps1`), shell scripts (`.sh`), executable binaries (`.exe`), or system libraries (`.so`, `.dylib`) are rejected. Only standard assets and managed .NET assemblies targeting the modding API are admitted.

---

## 2. Protection of Game Assets and Cryptography

1. **Zero Access to Encryption Keys**: The internal PCK encryption key and proprietary `.pck` structure remain completely isolated within the engine runtime.
2. **Non-Writable `res://`**: The mod loader strictly operates in `user://Mods/`. External mods cannot alter or overwrite the read-only exported `res://` tree.
3. **No Unpacking Required**: Modders never need to unpack the game's internal `.pck` to create or test mods.

---

## 3. Achievement Integrity & Tamper Resistance

1. **Non-Self-Reported Classification**: The mod loader dynamically analyzes requested permissions, modified systems, and assemblies. Declaring a mod as `"Cosmetic"` in `mod.json` will not bypass checks if the mod implements gameplay or stamina hooks.
2. **Session Freezing**: Once a session begins with a cheat mod enabled, that run is permanently disqualified from achievements. Disabling the mod mid-run does not retroactively restore eligibility.
3. **Internal Auth Tokens**: The `AchievementManager` requires an internal engine authentication GUID token to register progress, preventing external assemblies from calling achievement unlocks directly.

## Protected runs (SDK 1.3.1)

Core runs use authenticated device-bound encryption and host-enforced Steam identity admission. The SDK reserves `save.core*`, `save.import*`, `save.export*`, `save.decrypt*`, `save.device*`, `save.*`, `multiplayer.admission*`, `multiplayer.roster*` and `achievements.override*` permissions. Validators reject these declarations. Read-only `context.Runs` remains available.

These APIs and validators are not a native-code sandbox. In-process C# mods or an attacker controlling the executable can bypass local application checks. Encryption cannot guarantee protection against a compromised OS/process or rollback. See [Run Sessions](RUN_SESSIONS.md) for the actual boundaries.
