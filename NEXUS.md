[size=5][b]FishyClient[/b][/size]

A MelonLoader mod for [b]How to Fish[/b] with 68 features, an in-game menu, rebindable hotkeys, saveable profiles and full English/French text.

Built for messing about in lobbies with friends: teleport each other around, spawn whatever you want, tune your gun, ride a seagull, or just turn everything rainbow.

[size=4][b]Before anything else: client or host[/b][/size]

How to Fish is host-authoritative, but it does not check everything. Some values the host recomputes and simply will not accept from you; others it takes on trust. That single distinction decides whether a feature does anything at all, so every one of them is tagged in the menu:

[list]
[*][b]CLIENT[/b] — works from any client, even against a host with no mods
[*][b]HOST[/b] — only does something while [i]you[/i] host the lobby
[/list]

Switch on a HOST feature while somebody else is hosting and nothing happens. The menu marks it in amber and the status bar tells you which side you are on, so you are never left wondering whether it broke.

[size=4][b]What is in it[/b][/size]

[b]Player (12)[/b]
Movement speed and jumping, blink teleport with waypoints, extended grab range, Ghost Mode (damage immunity that works [i]without[/i] hosting), god mode, rapid fire with infinite ammo and instant reload, recoil and spread control, melee swing speed, projectile damage, free item spawning, instant weapon upgrades and attachments, and chat commands to drive the mod without opening the menu.

[b]Online (13)[/b]
Teleport other players to you or launch them skyward, deal damage, take what someone is holding or make them holster it, revive downed players from anywhere, loop somebody's crouch animation, coloured chat the whole lobby sees, a guard against markup other people send at you, chat spoofing, heal and kick as host, spawn colours, and three ways to join a game: a lobby browser, join-by-SteamID and join-by-lobby-ID.

[b]Fun (15)[/b]
Telekinesis on any loose item, local rainbow everything, gravity playground, remote detonator, radio hijacking, graffiti and effects, a soundboard, seagull riding, projectile storms, fake chat lines, the ending credits on demand, every skin and achievement unlocked, the developer console the game already ships with, plus boss and bird control for hosts.

[b]World (9)[/b]
Damage multipliers, time scale, boat hijacking, tsunami waves, match settings, creature spawning, seagull snatching, island warping and a spawn point editor.

[b]Visuals (8)[/b]
Uncapped FOV and sensitivity, a radar overlay for nearby fish and players, third person camera, colour grading and disco mode, a skin changer (including the game's own animated Rainbow skin, which everyone sees), nametag restyling, chat restyling, and an overlay listing what you have switched on.

[b]Fishing (6)[/b]
Auto fishing, fight assist, instant perfect grilling and trophy stamping, plus instant bite, fish weight and loot control for hosts.

[b]Economy (2)[/b]
Free shopping, and money control for hosts.

[b]Settings (3)[/b]
Language, accent colour and interface scale; named profiles you can save and reload in one click; and a panic key that switches every toggle off at once.

[size=4][b]Requirements[/b][/size]

[list]
[*]How to Fish on Steam
[*]MelonLoader 0.7.3 or newer
[/list]

[size=4][b]Installation[/b][/size]

[list=1]
[*]Install MelonLoader into your How to Fish folder
[*]Drop [b]FishyClient.dll[/b] into the [b]Mods[/b] folder
[*]Start the game and press [b]F5[/b]
[/list]

The menu key is rebindable, and so is every toggle feature.

[size=4][b]Playing together[/b][/size]

Steam lobbies advertise the game version and the join check drops you when it does not match. That is the game's own behaviour, not the mod's. FishyClient does not change the version string, so a modded player and an unmodded one can still play together.

[size=4][b]What this mod cannot do[/b][/size]

Some things people reasonably expect are genuinely impossible, and it is better to say so than to ship something that quietly does nothing:

[list]
[*][b]You cannot browse strangers' lobbies.[/b] The game creates lobbies as friends-only and never queries a lobby list. Steam does not publish a friends-only lobby to non-friends, so no client-side code can find one. The browser does find lobbies your Steam contacts are in, people from your recent-players list, and other FishyClient users who published theirs.
[*][b]You cannot spoof a chat name as a client.[/b] The host reads the sender from the Steam connection, not from the message. It works while hosting, and only then.
[*][b]A rainbow [i]player[/i] skin is local.[/b] Those colours are server-owned with no change callback, so an animated cycle never reaches anyone else. Item and boat skins do replicate, which is what the skin changer uses.
[*][b]A seagull cannot carry a living player.[/b] The carry code is typed against items and a player is not one. A dead player's body [i]is[/i] an item, which is why the gull can take a corpse.
[/list]

[size=4][b]A word on using it[/b][/size]

A lot of this reaches into other people's sessions. That is good fun among friends who know the mod is there, and unpleasant for strangers who do not. Use it in lobbies where everyone is in on it.

[size=4][b]Source[/b][/size]

Full source at [url=https://github.com/wtfwhothis/FishyClient]github.com/wtfwhothis/FishyClient[/url]. Adding a feature takes one folder and no registration anywhere — reflection discovers it, the menu renders it and preferences persist it.
