# Save Data and Mod Persistence

See [Run Sessions](RUN_SESSIONS.md) for v1.3.1 protected run slots, checkpoint rules, squads, device binding and the read-only observation API.

`context.Save` describes the mods active in a world session. Its `ModSaveSnapshot` metadata is separate from core run saves. The existing interface supports `CurrentSessionSnapshot`, `CaptureSessionSnapshot`, `PersistCurrentSnapshot` and `LoadSessionSnapshot`. It does not expose `RecordCustomSaveData`, core run mutation or a general object serializer.

World-mod metadata is stored under `user://Mods/metadata/`; protected run slots are authenticated independently. Changing metadata cannot change the squad, floor, inventory or achievement eligibility in a core run file. The Continue screen records the mods used during the last session and never changes enabled mods automatically.

Use `context.Runs.Status` or subscribe to `context.Runs.CheckpointSaved` for observation. Remove event subscriptions in `OnUnload`. Do not request core save access or an admission override: these capabilities are reserved.
