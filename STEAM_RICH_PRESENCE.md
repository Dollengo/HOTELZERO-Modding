# Steam Rich Presence

The existing GodotSteam integration is retained. `steam/initialization/app_id` controls the application ID.

`status` is the current description. `hz_status` and `steam_display=#HZ_Status` provide the enhanced description for a production application. Upload `richpresenceloc.vdf` to that application's Steamworks Rich Presence localization configuration and publish the configuration. A file bundled with the executable does not register localization tokens with Steam.

Descriptions follow actual state: `Main Menu`, `Singleplayer — Floor 14`, `Multiplayer — Floor 14`, or `Shopping — Floor 14`. Special shop floors follow the game's floor numbering. No player-count text is inserted into the description.

Every connected participant publishes `steam_player_group=<Steam lobby ID>` and `steam_player_group_size=<connected participant count, including self>`. All participants share the same group identifier. `connect=+connect_lobby <ID>` is published only while the host permits joining. Both Steam invites and rich-presence join requests use authenticated checkpoint admission. Party counts use connected game peers, not lobby capacity or pending Steam lobby members.

Steam controls the layout, language, and whether it displays a grouping/count line. The documented group fields enable native grouping; the API does not promise a literal second line or the exact phrase “Playing with 2 other people” in every Steam UI.

## App ID 480

480 belongs to Valve's Spacewar sample. HOTELZERO cannot upload its own localization catalogue to that application. With 480, the integration publishes the real `status`, group and connect fields, but does not claim that `#HZ_Status` exists. Custom enhanced descriptions require HOTELZERO's own App ID and a published localization token. Steam still identifies the running application as Spacewar. Do not replace Spacewar's tokens with fabricated ones or put player counts inside `status` to imitate Steam UI.

## Validation

Use two or three distinct Steam accounts on separate devices. Check host-only code copying; lowercase pasted codes; a closed floor; displayed floors 5/10/15; a shop; a full permanent squad; reconnecting a reserved member; and reloads with achievements already disabled. Verify every participant's group ID and count with the Steam rich presence testing page. A single logged-in Steam account cannot establish a meaningful cross-account test.

Official references:

- [SetRichPresence and special keys](https://partner.steamgames.com/doc/api/ISteamFriends#SetRichPresence)
- [Enhanced Rich Presence and friend grouping](https://partner.steamgames.com/doc/features/enhancedrichpresence)
- [Steam Rich Presence testing](https://steamcommunity.com/dev/testrichpresence)
- [SceneMultiplayer authentication](https://docs.godotengine.org/en/stable/classes/class_scenemultiplayer.html)
