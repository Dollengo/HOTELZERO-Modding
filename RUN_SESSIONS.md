# Run Sessions (SDK v1.3.1)

The Play menu offers Offline, Host and Join. Runs use at most six local slots. Only authenticated saves created on the current device count toward that limit. Save IDs are stable; displayed slot numbers are recalculated after deletion.

## Checkpoints and admission

The host saves at displayed floors 5, 10, 15, 20, and so on, and at every mysterious shop. A shop is also saved before leaving so purchases are retained. Loading resumes the checkpoint floor; its procedural level is generated again. This is a checkpoint save, not a serialization of every live physics object, enemy, or ongoing animation.

Online games have at most three participants. New connections are accepted only in the hotel, on checkpoint floors, or at a mysterious shop. Godot's authentication stage validates the Steam transport identity before scene replication and gameplay RPCs. Join errors are localized. The permanent squad reserves each admitted player's position even while disconnected. Once three identities have played, a different identity cannot replace an absent member. Only the original host loads an online save.

The checkpoint includes each player's health, money, weapon slot order, magazines, reserves, knife durability, tactic item, level, XP, skill points, tree seed, perk ranks, phases, and selections. Offline and host saves remain on the originating device. Joining clients receive their own player snapshot, the destination scene, floor, and achievement eligibility; they do not receive host save files, encryption keys or other players' inventories.

The mod list shown in Continue records the last session's enabled mods, limited to four visible names. Loading never enables, disables, installs or reorders the player's mods.

## Read-only integration

`IModContext.Runs` exposes `IModRunService`:

```csharp
private IModContext _context;

public void OnLoad(IModContext context)
{
    _context = context;
    context.Runs.CheckpointSaved += OnCheckpoint;
}

private void OnCheckpoint(ModRunStatus state)
{
    _context.Logger.Info($"Checkpoint: floor {state.Floor}, squad {state.SquadCount}");
}

public void OnUnload()
{
    _context.Runs.CheckpointSaved -= OnCheckpoint;
}
```

`Status` is a detached, immutable observation with `IsActive`, `IsMultiplayer`, `Floor`, `IsShopping`, `CanJoin`, `AchievementsDisabled`, and `SquadCount`. `CanJoin` reports checkpoint availability; a particular invitee must still pass identity, roster and capacity checks. The API provides no core save mutation, enumeration, import, export, deletion, key access, roster replacement or admission override. Events run on the game thread. Unsubscribe on unload.

`context.Save` retains its existing world-mod session metadata purpose. It is separate from protected run slots. Metadata snapshots do not authorize edits to gameplay saves. Per-mod custom item internals require an explicit future persistence contract; arbitrary mod objects and executable code are not deserialized from run files.

## Achievements and security

Achievement disqualification is permanent for the entire saved run and applies to every participant. Removing a disabling mod or reconnecting does not restore eligibility. Normal mods have no API for clearing this flag.

Saves use AES-256-GCM authentication, a device identifier and a locally generated key. Windows protects that key with user-scoped DPAPI. Other platforms keep the key in a user-only file and reject a different device identifier. Foreign, malformed, oversized or unauthenticated files are ignored. Writes are atomic; deletion does not renumber stable save IDs.

This is tamper resistance, not an absolute sandbox. Native C# mods run inside the game process, and an attacker controlling the executable, process, OS or keys can defeat local protections. No entirely offline local save format can guarantee secrecy, prevent rollback, or prevent all copying from a compromised device. Network admission is host-enforced; the existing game still contains client-authoritative gameplay systems. Do not present these protections as a server-authoritative anti-cheat service.

## Multiplayer join compatibility

Before a client loads the host scene, HOTELZERO checks the host's enabled packages by mod ID, normalized version and content SHA-256. Missing packages appear in the required-mods menu. Workshop downloads open the selected item's subscription page; returning to the game refreshes installation status. Matching installed host packages can be activated when joining. This does not change the existing behavior when loading your own local save.

The client may explicitly skip missing downloads after a warning. Extra guest mods that change gameplay, world mechanics, collision, difficulty, enemies, weapons, abilities or progression must be disabled unless their exact package is active on the host. Cosmetic assets, diagnostic HUDs and graphics-only optimization are permitted. Declare capabilities accurately: the game also records actual gameplay hook/content/rule registrations, so `achievement_category: Cosmetic` cannot hide a gameplay API registration. General-purpose replacements/customizers of gameplay scenes require the host to have the same package; use visual/UI/graphics facilities for purely cosmetic changes.

Workshop synchronization preserves disabled preferences. Enabling/disabling packages remains a main-menu operation; Workshop callbacks defer changes to the active gameplay mod set until returning to the menu.

The compatibility check is not a sandbox or cryptographic remote attestation of arbitrary C#/native mod code. Gameplay-affecting settings should also be designed to agree across peers. Core multiplayer authentication, squad/save ownership and scene admission remain unavailable as mod capabilities.
