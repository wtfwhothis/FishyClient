# FishyClient

<img width="1657" height="949" alt="21b065a8-b409-4a0a-9ee0-0ecedd859169" src="https://github.com/user-attachments/assets/8724d09b-a5b3-4886-8811-88a68d9211a7" />


A MelonLoader mod for **How to Fish** (Dazed Games), built for messing about in private lobbies with friends.

81 features across eight categories, an in-game menu with search, per-feature hotkeys, saveable profiles,
and English/French localisation.

> **Play nice.** Many of these features reach into other players' sessions — teleporting them, taking their
> items, spoofing chat. That is fun among friends who are in on it and unpleasant to strangers who are not.
> Use it in lobbies where everyone knows the mod is there.

---

## Requirements

- **How to Fish** on Steam
- **MelonLoader 0.7.3+** installed into the game folder
- **.NET SDK** to build (no Visual Studio needed — the project pulls its own reference assemblies)

## Build

```
dotnet build
```

The output lands in `bin/Debug/FishyClient.dll` and is copied straight into the game's `Mods` folder.
Close the game first, or the copy fails because the DLL is still mapped in memory.

Start the game and press **F5** to open the menu. The key is rebindable in *Settings → Appearance*.

---

## Everyone must run the same build

Steam lobbies advertise the game version, and the join path drops you if it does not match. That check
is the game's own, not the mod's — but it means every friend needs the identical game version. The mod
does not change the version string, so a modded and an unmodded player can still play together.

## Client or host

This is the single most important thing to understand before using anything.

How to Fish is host-authoritative, but its validation is uneven. Some things the host recomputes and
simply will not accept from a client; others it takes on trust. Every feature is tagged in the menu:

| Badge | Meaning |
|---|---|
| **CLIENT** | Works from any client, against an unmodded host |
| **HOST** | Only takes effect while *you* host the lobby |

A `HOST` feature you switch on while someone else is hosting does nothing. The menu shows its marker in
amber and the status strip tells you which side you are on, so you are never left guessing.

---

## Features

### Player
| Feature | Scope | What it does |
|---|---|---|
| Movement | Client | Speed, jump and swimming tweaks |
| Teleport | Client | Blink forward, save and recall a waypoint |
| Extended Reach | Client | Grab items from much further away |
| Ghost Mode | Client | Refuses every source of damage — works without hosting |
| God Mode | Host | The game's own global god mode |
| Aimbot | Client | Pulls the camera onto the nearest fish or player in the cone |
| Silent Aim | Client | Redirects shots onto the target without moving the camera |
| Rapid Fire | Client | Fire-rate cap, infinite ammo, instant reload |
| Recoil Control | Client | Recoil, spread and projectiles per shot |
| Melee Speed | Client | Swing speed and reach |
| Projectile Damage | Client | Multiplies the damage your shots carry |
| Item Giver | Client | Spawn any item or weapon in front of you, free |
| Weapon Upgrades | Client | Max out bullet tiers, sharpness and attachments |
| Chat Commands | Client | Drive the mod by typing in chat, locally |

### Online
| Feature | Scope | What it does |
|---|---|---|
| Player Teleport | Client | Bring players to you, go to them, launch them up |
| Player Damage | Client | Damage a player or everyone, bypassing friendly fire |
| Item Tools | Client | Take what someone holds, or make them put it away |
| Field Medic | Client | Revive downed players, no proximity needed |
| Puppet Show | Client | Loop someone's crouch and chew animations |
| Coloured Chat | Client | Colour the messages you send, lobby-wide |
| Chat Guard | Client | Neutralise markup other players send at you |
| Chat Spoofer | Host | Send a message under any Steam identity |
| Lobby Admin | Host | Heal and kick |
| Spawn Colours | Host | Choose the colours everyone spawns with |
| Lobby Browser | Client | Steam lobby search, recent-players scan, publish your own |
| Force Join | Client | Join by a player's SteamID64 |
| Lobby Link | Client | Share and join by raw lobby ID |

### Fishing
| Feature | Scope | What it does |
|---|---|---|
| Auto Fishing | Client | Reels in and recasts on its own |
| Fight Assist | Client | Tames how hard a hooked fish fights |
| Master Chef | Client | Perfect-grills and trophy-stamps everything nearby |
| Instant Bite | Host | Shrinks the wait before a bite |
| Fish Weight | Host | Scales the weight rolled, and so the value |
| Loot Control | Host | Bends the catch roll toward shiny results |

### World
| Feature | Scope | What it does |
|---|---|---|
| Damage Control | Client | Multiplies the damage you deal to creatures |
| Time Scale | Client | Slows or speeds the world locally |
| Boat Hijack | Client | Take the wheel from anywhere |
| Tsunami | Client | Raises the waves |
| Flatten Waves | Client | Sets the wave height to zero so the sea stays flat and the boat stops heaving (conflicts with Tsunami) |
| Disable Tree Sway | Client | Freezes the wind animation on trees, grass and plants (the Windy shaders) |
| Match Settings | Host | Friendly fire, one-shot mode, difficulty |
| Spawner | Host | Drop creatures in front of you |
| Seagull Snatch | Host | Send a gull after a body or a held item |
| Island Warp | Host | Move the lobby to another island |
| Spawn Editor | Host | Move the respawn point, recall the boat |

### Visuals
| Feature | Scope | What it does |
|---|---|---|
| Camera | Client | FOV and sensitivity past the in-game sliders |
| Disable Head Bob | Client | Removes the walk bob on your camera, and the footstep sounds tied to it |
| Disable Camera Sway | Client | Keeps the camera level, removing the strafe roll and fall tilt |
| Disable Screen Shake | Client | Removes camera shake from explosions, the boss and other sources |
| Disable Water Splashes | Client | No splash particles where things hit the water, including boat wake and propeller froth |
| Smooth Camera | Client | Damps camera height changes so bumps and stairs stop snapping your view; optional smooth turns |
| Steady Tool | Client | Holds the tool rock-steady while you look around, strafe or move the mouse |
| Lock ADS FOV | Client | Keeps the FOV unchanged while aiming down sights, so the screen stops zooming in and out |
| Reduce Post Effects | Client | Disables motion blur, chromatic aberration and film grain, plus depth of field and vignette |
| Comfort Pack | Client | One switch for the whole motion-sickness set: bob, sway, shake, smoothing, steady tool, splashes, tree sway and waves |
| ESP | Client | Boxes, tracers and labels on fish and players through walls |
| Third Person | Client | Pulls the camera back |
| Visual Effects | Client | Saturation, contrast, disco |
| Skin Changer | Client | Any skin on your item or the boat — everyone sees it |
| Nametags | Client | Recolour and resize floating names |
| Chat Restyle | Client | Recolour incoming chat, optional timestamps |
| Active Overlay | Client | Lists what is switched on, menu closed |

### Fun
| Feature | Scope | What it does |
|---|---|---|
| Telekinesis | Client | Pull any loose item to you |
| Rainbow Everything | Client | Cycles your skin — your screen only |
| Physics Playground | Client | Gravity, and fling what you hold |
| Remote Detonator | Client | Set off explosives at a distance |
| Radio Hijack | Client | Retune the radios in the world |
| Graffiti | Client | Place decals and play effects |
| Soundboard | Client | Play any of the game's sounds |
| Seagull Ride | Client | Stick to a gull and fly |
| Projectile Storm | Client | Fires a capped burst |
| Fake Chat Line | Client | A fake chat line only you see |
| Roll the Credits | Client | Triggers the ending sequence |
| Unlocks | Client | Every skin, achievement and journal entry |
| Cheat Console | Client | Unlocks the developer console the game ships with |
| Boss Control | Host | Boss health and immortality |
| Bird Control | Host | Summon the albatross, sic it on someone |

### Economy
| Feature | Scope | What it does |
|---|---|---|
| Free Shopping | Client | Baits, boat upgrades and items at no cost |
| Money | Host | Grant cash, or make everything affordable |

### Settings
| Feature | What it does |
|---|---|
| Appearance | Language, accent colour, interface scale, menu key |
| Profiles | Save every setting under a name and switch in one click |
| Quick Access | A panic key that switches every toggle off |

---

## Architecture

```
src/
  FishyClientMod.cs        MelonMod entry point
  Core/                    Feature base, reflection registry, game-state bridge, notifications
  Options/                 Declarative option model the menu renders generically
  Persistence/             MelonPreferences binding and named profiles
  Input/                   Hotkey dispatch and key capture
  Localization/            i18n tables, locales, startup key audit
  Ui/                      Theme, animation, widgets, menu shell
  Features/<Category>/     One folder per feature, Harmony patches beside them
decompiled/                ILSpy output of Assembly-CSharp (git-ignored)
GAME_NOTES.md              Map of the game code and its network authority model
```

### Adding a feature

Create a folder under `src/Features/<Category>/` and derive from `Feature`. Reflection discovery picks it
up, the menu renders it, preferences persist it, and it gets a hotkey row for free. The only other edit is
its locale keys.

```csharp
public sealed class ExampleFeature : Feature
{
    public ExampleFeature()
    {
        Strength = Register(new FloatOption("strength", 1f, 0f, 5f));
    }

    public override string Id => "example";

    public override FeatureCategory Category => FeatureCategory.Fun;

    public FloatOption Strength { get; }
}
```

A feature whose options only fire commands declares `: base(true)` and `IsToggleable => false`. The menu
then renders it permanently open with no on/off switch, because "enable this so you can press a button"
is a step that helps nobody.

Harmony patches reach their feature through the registry and must never act while it is off:

```csharp
[HarmonyPatch(typeof(SomeGameType), "SomeMethod")]
internal static class SomeMethodPatch
{
    private static void Postfix(ref float __result)
    {
        var feature = FeatureRegistry.Resolve<ExampleFeature>();
        if (feature == null || !feature.IsActive)
        {
            return;
        }

        __result *= feature.Strength.Value;
    }
}
```

### Conventions

- No comments in code — naming carries the meaning
- Everything in English; user-facing text goes through `Localization.Strings`
- One feature per folder, no dead code
- `GameState` is the only place that touches game singletons directly

---

## Verifying a build

Harmony fails quietly when a signature drifts, which is what happens after a game update. Two checks catch
it before you launch:

- **Patch targets** — load `Mono.Cecil` from the MelonLoader folder, read the shipped `Assembly-CSharp.dll`,
  and confirm every `HarmonyPatch(typeof(X), "M")` and `FieldRefAccess<X, T>("f")` in the source resolves
  against it. This validates against the DLL the game actually loads, not against decompiled snapshots.
- **Localisation** — cross-check every registered feature and option id against the locale tables, and both
  locales against each other. `LocalizationAudit` also logs anything missing at startup.

## Regenerating the decompiled source

```
dotnet tool install --global ilspycmd
ilspycmd -p -o decompiled --nested-directories -r "<game>/How to Fish_Data/Managed" "<game>/How to Fish_Data/Managed/Assembly-CSharp.dll"
```

`decompiled/` is excluded from compilation and from git. `GAME_NOTES.md` maps the parts that matter:
key classes, exact Harmony targets, and which side of the client/host line each one falls on.

---

## Known limits

Some things people ask for genuinely cannot be done, and it is better to say so than to ship something
that quietly does nothing:

- **A stranger's lobby cannot be browsed.** The game creates lobbies as friends-only and never queries a
  lobby list. Steam does not publish a friends-only lobby to non-friends, so no client-side code can find
  one. Joining works by lobby ID, by SteamID, or through Steam's own friends list.
- **A chat name cannot be spoofed from a client.** The host derives the sender from the Steam connection,
  not from the message. It works while hosting, and only then.
- **A rainbow *player* skin is local.** Those colours are server-owned sync variables with no change
  callback, so an animated cycle never reaches anyone else. Item and boat skins do replicate — that is what
  Skin Changer uses.
- **A bird cannot carry a living player.** The carry path is typed against items, and a player is not one.
  A dead player's body *is* an item, which is why Seagull Snatch works on corpses.

## Licence

No licence granted. Personal project, published for reference.
