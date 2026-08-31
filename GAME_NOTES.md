# How to Fish — Modding Notes (MelonLoader + Harmony)

> Target: private co-op modding between friends. Decompiled source lives under `decompiled/` (game classes at the root, global namespace). All file paths below are relative to `decompiled/`.
>
> **Verification status:** Every Harmony target signature in this document was read directly from the decompiled source. Where the six source reports contradicted each other, the disagreement was resolved by reading the actual code — see **Known Pitfalls → Corrections** at the bottom.

---

## 1. Architecture Overview

**Engine & framework.** How to Fish is a Unity game networked with **FishNet** (Multipass transport over FishySteamworks for online play, UnityTransport for offline localhost). Steam provides the lobby layer (`SteamManager`, `ConnectionManager`): the lobby owner becomes the FishNet **server (host)**, and everyone else is a **client** connecting to the host's SteamID. Networked types derive from `NetworkBehaviour`; shared world state is expressed as `SyncVar<T>` / `SyncList` / `SyncDictionary` that the **server writes and clients mirror read-only**. Because the code was decompiled from IL, every FishNet RPC is split into a `RpcWriter___` (runs on the sender), a `RpcReader___` (deserializes on the receiver), and a `RpcLogic___` (the actual behavior). **To change what an RPC *does*, patch the `RpcLogic___` method; to change what is *sent*, patch the public wrapper.** FishNet code-gen also rewrites `Awake`, so hand-written init logic lives in `Awake_UserLogic_*` methods.

**Authority model — the single most important thing for modding.** This is a classic **host-authoritative** design, but validation is uneven. `Server.cs` is the central hub and registers ~57 RPCs; **55 of them are `[ServerRpc(RequireOwnership = false)]`**, meaning *any* client may invoke them against *any* object and the host runs the logic without an ownership check. Some paths are genuinely validated host-side (money balance, difficulty/friendly-fire settings, lobby membership for chat/spawn), but many are not (creature damage, player position, several purchase costs). The practical split:

- **Client-authoritative / unvalidated (a plain client mod works against an unmodded host):** player movement & teleport (`Server.UpdatePlayerPosRot` / `TeleportPlayer` do zero position/speed validation), creature damage (`Server.HitCreature` applies the client's raw `int` damage with no clamp), self-reported underwater damage (the victim's own client calls `Server.HitPlayer` on itself), bait position / line length (relayed to observers verbatim), and **three purchase RPCs that trust a client-supplied cost** (`BuyBait`, `BuyBoatMotor`, `BuyBoatRadar`) plus `BuyItem`'s client-controlled `isFree` flag.
- **Host-authoritative (only takes effect when *you* host):** the money balance (`MoneyManager._money`), the fish/loot roll and shiny odds and bite timing (`CreatureManager`, runs only on the server tick), fish weight roll (`CreatureUtils`, rolled in `Creature.OnStartServer`), match settings (`ServerSettings` friendly-fire / one-shot / difficulty), god mode (`PlayerManager.InGodMode` is only *read* inside the host's `PlayerVitals.TakeDamage`), boat physics (`Boat.ApplyInputForce` runs under `IsServerInitialized`), and the entire `DazedCommands` `/` console (double-gated by `ClientSettings.CheatsEnabled` **and** `IsServerInitialized`).

**Built-in cheat layer & persistence.** The game ships a full developer console: `DazedCommands` handles `/spawn`, `/spawndrip`, `/addmoney`, `/godmode`, `/oneshot`, `/killboss`, `/nextisland`, `/allskins`, `/finishgame`, etc., gated by `ClientSettings.CheatsEnabled` (a plain `static bool`) plus a host check. Cheats are normally unlocked only through a hidden `ButtonManager.CheatsButton` that appears when `SteamManager.IsDev` is true — a **hardcoded whitelist of 7 SteamID64s**. There are also scattered dev hotkeys (M/N = ±99999 money, G/H = damage/heal, O = next island, T = timescale, U = hide HUD). Because `ClientSettings.CheatsEnabled` is just a public static, the lowest-effort mod is simply `ClientSettings.ToggleCheats(true)` (and/or force `SteamManager.IsDev`), then **host** to get the money/spawn commands to actually fire. Saves are **plain, unencrypted JSON** written by `SaveSystem` to `Application.persistentDataPath/Saves/<serverName>.txt` (no checksum on server saves), so money and unlocks can be edited offline. **Gotcha for friend groups:** lobbies advertise a `"version"` metadata equal to `Application.version` and the join path rejects mismatches (`SteamManager.cs:201`), so if a mod changes the game version, all friends must run the same version or they cannot join each other.

---

## 2. Themes — Key Classes & Members

### Theme A — Core Fishing Loop (cast, bite, roll, physics fight)

| Class | File | Role |
|---|---|---|
| `FishingRod` | `FishingRod.cs` | Base rod `Tool`. Owner simulates cast/reel/line length and pushes bait pos + line length + rod rotation to the host each tick with **no validation**. |
| `FishingRodCast` | `FishingRodCast.cs` | Standard casting rod: real cast (`StartCast`), reel-in (`StartReel`, SmoothDamp), left-click reel / right-click pull-back-to-cast. |
| `Bait` | `Bait.cs` | Hook object. Accrues `TimeUnderWater`, rolls `RandomizedCatchTime` on submerge. Registers in `static Bait.BaitsUnderWater`. `SpringJoint.maxDistance = LineLength` is the physical line. |
| `BaitInfo` | `BaitInfo.cs` | ScriptableObject = **the odds table**: `List<ItemInfoWeight> ItemWeights`, `Vector2 CatchTimeMinMax`, `bool RequireReelingToCatch`, `float LostOnBaitChance`, `int Cost`. |
| `CreatureManager` | `CreatureManager.cs` | **Host-only.** Polls underwater baits each server tick; on timer elapse does the weighted roll and spawns+attaches the fish. Holds `_shinyCreatureChance = 1`. |
| `Fishable` / `ItemInfoWeight` | `Fishable.cs` / `ItemInfoWeight.cs` | `Fishable` wraps the `Item` prefab to spawn; `ItemInfoWeight` = `{Fishable, float weight}`. |
| `Fish` | `Fish.cs` | The "fight engine": random `HingeJoint` motor torque on timers = the minigame difficulty. Runs only on the simulating client (`_rigSync.IsSimulatedLocal`). |
| `Item` | `Item.cs` | Base networked item. `SyncVar<FishingRod> _rodAttachedTo`; `InitializeBait` builds the FixedJoint + catch UI on the catching client. |
| `Creature` | `Creature.cs` | Fish/creature base (`: Item`). `SyncVar<int> _hp`, `SyncVar<bool> _isDrip`. Client-authoritative damage path. |
| `ItemExtraRigidbody` | `ItemExtraRigidbody.cs` | "Slam fish into terrain" kill: impact damage clamped by rod's `MinMaxFishVelForDamage * VelDamageMulti`, then auto-releases the fish. |
| `PlayerInventory` | `PlayerInventory.cs` | Owned baits + current bait index. `ServerOnBaitUsed()` rolls `LostOnBaitChance` to consume bait on release. |

**Key members:** `Bait.RandomizedCatchTime` (private set, rolled `Random.Range(CatchTimeMinMax.x, .y)` at `Bait.cs:185`), `Bait.IncreaseUnderwaterTime()` (timer only advances if `!RequireReelingToCatch` OR `_flatVelMagSqr > 5f`, `Bait.cs:217`), `CreatureManager.GetRandomItem(Vector3, List<ItemInfoWeight>)` (cumulative-weight roll; the `position` param + a downward raycast are computed and **discarded** — an abandoned biome system).

### Theme B — Fish & Creature Data (species, rarity, weight, bosses)

| Class | File | Role |
|---|---|---|
| `Item` | `Item.cs` | Holds serialized stats: `byte _id`, base `_weight`, `_worth`; `SyncVar<float> _syncedRandomWeight`; `TotalWorth` sale formula. |
| `Creature` | `Creature.cs` | Per-species stats are `[SerializeField]` fields on the prefab (no ScriptableObject DB). HP, shiny, boss config, endangered, journal, hit/death. |
| `AttackingFish` | `AttackingFish.cs` | Hostile fish (Piranha, BowheadWhale inherit): lunges + contact damage via `Server.HitPlayer`. |
| `CreatureManager` | `CreatureManager.cs` | Bite selection + shiny roll (see Theme A). |
| `CreatureUtils` | `CreatureUtils.cs` | `GetWeightWithStandardDeviation(int seed)`: Gaussian(mean 1, sd 0.15) clamped 0.25–1.75, seeded by `GameInfo.Seed + ObjectId` (deterministic per lobby). |
| `BossManager` | `BossManager.cs` | Boss lifecycle. `GetBossMaxHp(int, float=0.5)` (+50% base HP per extra player), `GetBossDamage`, despawn timer, `_isImmortal`. |
| `GameInfo` | `GameInfo.cs` | Central registry: `AllBaits`, `GetSpawnable(name/id)`, `IDToItem(byte)`, `GetCreature(index)`, `Seed`, `CooknessWorthCurve`. Loads via `Resources.LoadAll`. |
| `BowheadWhale` / `Pufferfish` / `Spidercrab` | resp. `.cs` | Bosses. Bowhead = final boss (two phases, lava, fly-slam, drops trophy + meat). |
| `AlbatrossSpawner` / `Bird` | `.cs` | Albatross mini-boss summoned by baiting a trigger zone; seagulls steal food, host-driven via `ObserverSetPos` RPC. |
| `DazedCommands` | `DazedCommands.cs` | Built-in cheat console (see Theme F). |

**Key members:** `Creature.LocalHit(...)` (client-computes damage incl. headshot, then `Server.Instance.HitCreature(this, player, damage, point, dir)` at `Creature.cs:288`), `Creature.ServerChangeHp(int)` (`Creature.cs:312`, no validation), `Item.TotalWorth` = `_worth * randomWeight * cooknessCurve * bettingMulti * killScoreMulti`. **Note:** the `Rarity` enum (Common/Rare/Legendary) is only for item/boat *skins* (casino), not fish; fish rarity = spawn weight + the `_isDrip` shiny flag.

### Theme C — Player & Equipment (movement, inventory, boat)

| Class | File | Role |
|---|---|---|
| `Player` | `Player.cs` | Root `NetworkBehaviour`, `static LocalPlayer`, exposes all subcomponents, `BlockInputs` gate. |
| `PlayerMovement` | `PlayerMovement.cs` | **Client-simulated** movement; position relayed to host with no validation. Holds all speed/jump/crouch/underwater fields. |
| `PlayerInventory` | `PlayerInventory.cs` | **Server-authoritative** `SyncDictionary<byte,Item>`, current slot/bait/extra-slots, owned baits. |
| `PlayerHolding` | `PlayerHolding.cs` | Grab scan (`_grabRange`/`_grabRadius`), held-item physics, drop force. |
| `PlayerCamera` | `PlayerCamera.cs` | **Local-only** look/FOV/head-bob. `static _sensitivity`, `SetFOV`/`SetSensitivity` — safe cosmetic tweaks. |
| `Attachments` | `Attachments.cs` | **Server-authoritative** SyncVars for sight/barrel/bullet/mag/laser; derived combat stats. |
| `Boat` | `Boat.cs` | **Server-authoritative**; physics run only on host, clients get unreliable position snapshots. |
| `BaitPurchasable` | `BaitPurchasable.cs` | Shop interactable that sends a **client-supplied `_customCost`** to `Server.BuyBait` (host trusts it). |
| `Server` | `Server.cs` | Central `[ServerRpc(RequireOwnership=false)]` hub for every client→host action. |
| `PlayerManager` | `PlayerManager.cs` | Player registry + `static InGodMode` (only read host-side in `PlayerVitals.TakeDamage`). |
| `PlayerVitals` | `PlayerVitals.cs` | **Host-side** health/damage. `TakeDamage(int, Vector3, Vector3, bool)` gated by `IsServerInitialized`. |

**Key members:** `PlayerMovement.UpdateMoveSpeed()` (`:440`), `PlayerMovement.JumpInput(InputAction.CallbackContext)` (`:308`), `PlayerMovement.UnderWaterCheck()` (`:572`, self-reports drown damage), `PlayerVitals.TakeDamage(int amount, Vector3 pos=default, Vector3 force=default, bool ignoreInvulnerability=false)` (`:309`).

### Theme D — Economy, Progression & Saving

| Class | File | Role |
|---|---|---|
| `MoneyManager` | `MoneyManager.cs` | **THE money store.** `SyncVar<int> _money` (server-authoritative), mirrored to `static int Money`. All earn/spend funnels through host-only statics. |
| `Server` | `Server.cs` | Purchase RPCs. Some validate cost server-side (`BuyItem` cost, `UnlockPocket`), some trust the client (`BuyBait`/`BuyBoatMotor`/`BuyBoatRadar`, `BuyItem.isFree`). |
| `SaveManager` | `SaveManager.cs` | `ServerSaveObject` (money, islands, unlocks) + `LocalSaveObject` (cosmetics). `SaveServer()` snapshots `MoneyManager.Money`. |
| `SaveSystem` | `SaveSystem.cs` | Raw JSON file I/O under `Saves/`. **No encryption/checksum on server saves.** |
| `AutoSaver` | `AutoSaver.cs` | Coroutine flushing the save every 1–60 min while server is up. |
| `SellBox` | `SellBox.cs` | Physical sell trigger → `MoneyManager.SellItem(item)` (credits `TotalWorth`). Host-only. |
| `CasinoManager` / `BetButton` / `CasinoBox` | `.cs` | Roulette bets on *items* (multiplies `Item` worth ×2/×35), not the money int. Host decides outcome. |
| `SlotMachineManager` | `SlotMachineManager.cs` | Cosmetic-skin gambling saved to the *local* save. `SetCheatSkin(Item, byte)` rigs the roll. |
| `AchievementManager` | `AchievementManager.cs` | **Fully client-side** Steam achievements + skin unlocks. `ToggleAllAchievements(bool)`. |

**Key members:** `MoneyManager.AddMoney(int amount, Player player)` (`:63`, host-only), `MoneyManager.SellItem(Item)` (`:73`), `MoneyManager.CanAfford(int)` (`:112`), `Item.TotalWorth` getter. **Money is genuinely server-authoritative and validated** — a non-host client cannot fabricate cash. To change money you must host (then M key / `/addmoney`) or edit the save file.

### Theme E — Multiplayer (lobby, RPC surface, authority)

| Class | File | Role |
|---|---|---|
| `ConnectionManager` | `ConnectionManager.cs` | Bridges Steam lobbies to FishNet. `CreateOnlineLobby` = host; `JoinOnlineLobby(CSteamID)` = client. |
| `SteamManager` | `SteamManager.cs` | Lobby lifecycle. `IsDev` (7 hardcoded SteamIDs, `:50`), `IsCurrentLobbyMember` (auth gate for spawn/chat), version check (`:201`). |
| `Server` | `Server.cs` | 57 RPCs; the primary client→host attack surface. Most are `RequireOwnership=false`. |
| `Client` | `Client.cs` | Per-connection behaviour; `SendSpawnPlayer` → `Server.SpawnPlayer`. |
| `ServerSettings` | `ServerSettings.cs` | Host-authoritative SyncVars: `_useFriendlyFire`, `_useOneShot`, `_difficulty` → `HealthMultiplier`/`DamageMultiplier`. |
| `FishNetNetProvider` | `MetaVoiceChat/NetProviders/FishNet/FishNetNetProvider.cs` | Voice over FishNet. Unlike gameplay RPCs, `ServerRelayFrame` **does** enforce ownership. |

**Key members:** `Server.HitCreature(Creature, Player playerWhoHit, int damage, Vector3 hitPoint, Vector3 dir)` (`:188`), `Server.HitPlayer(...)`, `Server.SendChatMessage(string, NetworkConnection=null)` (steam-auth gated), `Server.SpawnPlayer(...)` (steam-auth gated). `RpcLogic___HitCreature___215526726` at `Server.cs:1389` calls `ServerChangeHp(damage)` with no clamp.

### Theme F — UI & Cross-Cutting Systems (menus, HUD, chat, cheats)

| Class | File | Role |
|---|---|---|
| `ChatManager` | `ChatManager.cs` | Local chat UI. `SendTypedMessage()` routes `/` through `DazedCommands.IsServerCommand`, else `Server.SendChatMessage`. `static ChatMessage(string)` prints a local line (rich text allowed). |
| `OnlineChatManager` | `OnlineChatManager.cs` | `[ObserversRpc] SendChatMessage(ulong, string)` → `ChatManager.ChatMessage` on all clients. |
| `DazedCommands` | `DazedCommands.cs` | `/` cheat console. `IsServerCommand(string)` at `:55` requires `CheatsEnabled && IsServerInitialized`. |
| `ClientCommands` | `ClientCommands.cs` | `!` commands (`!invertx`/`!inverty`). **Dead code — `IsClientCommand` is never called** (ChatManager only dispatches `/`). |
| `ClientSettings` | `ClientSettings.cs` | `static bool CheatsEnabled { get; private set; }` + `ToggleCheats(bool)`. Trivial gate. |
| `ButtonManager` | `ButtonManager.cs` | Every menu callback + hidden `CheatsButton()` (only works when `IsDev`). |
| `PauseManager` | `PauseManager.cs` | Pause menu; `IsPaused` is the canonical "a menu is open" check; unlocks the cursor. |
| `PlayerUI` | `PlayerUI.cs` | Static HUD facade. `FXCanvasTrans` (parent your UI here), `CanvasTextPrefab`, `ToggleUIDisabled(bool)`. |
| `AudioManager` | `AudioManager.cs` | `PlayGlobalClip(string, ...)`, `GetClip(string)`, `SetVolume`. |
| `GameInfo` | `GameInfo.cs` | `CurCamera`, `Input`, color palette, `GetSpawnable(name)`. |

---

## 3. Top Mod Ideas (ranked easiest → hardest)

Each lists the **exact Harmony target** and a `[CLIENT]` tag (works as a plain client vs an unmodded host) or `[HOST]` (requires you to host).

1. **Unlock all cheats** `[CLIENT]` (local effects only; money/spawn commands still need host)
   Just call `ClientSettings.ToggleCheats(true)` — it's a public static, no patch needed. To reveal the dev UI and make the in-game cheat button work, also postfix `SteamManager.get_IsDev` → return `true`.
   Target: `public static void ClientSettings.ToggleCheats(bool to)` / `public static bool SteamManager.IsDev { get; }`

2. **Custom / uncapped FOV & sensitivity** `[CLIENT]` (purely cosmetic, safe)
   Postfix to force values beyond the UI slider range.
   Target: `private void PlayerCamera.SetFov()` (`PlayerCamera.cs`) or the statics `PlayerCamera.SetFOV(float)` / `SetSensitivity(float)`

3. **Fish-info / catch-log overlay** `[CLIENT]` (read-only, undetectable)
   Subscribe to the events instead of patching where possible: `Item.OnHookItem`, `Creature.OnCreatureDeath`. For live tooltips, postfix `Creature.InspectInput`. Build HUD in a postfix of `PlayerUI.InitializeLocal(Player)`, parenting to `PlayerUI.FXCanvasTrans`.
   Target: `protected virtual void OnDeath()` / `public override void Creature.InspectInput(InputAction.CallbackContext)`

4. **One-hit-catch / damage multiplier** `[CLIENT]` — works against an unmodded host
   Prefix multiply the `damage` int before it is sent. The host applies it verbatim (`ServerChangeHp`, no clamp).
   Target: `public override void Creature.LocalHit(Transform hitTransform, Vector3 point, Vector3 dir, Player player, int damage, bool rangedHit, Vector3 force = default, bool fromNpc = false)` (`Creature.cs:260`)

5. **No-drown** `[CLIENT]`
   The victim's own client reports drown damage; prefix-return to simply not send it.
   Target: `private void PlayerMovement.UnderWaterCheck()` (`PlayerMovement.cs:572`)

6. **Speed hack / infinite jump / fly** `[CLIENT]` — movement is client-simulated and the position is trusted
   Speed: postfix and overwrite `_curMoveSpeed`. Jump/fly: prefix to unconditionally call `Jump()`.
   Target: `private void PlayerMovement.UpdateMoveSpeed()` (`:440`) and `private void PlayerMovement.JumpInput(InputAction.CallbackContext context)` (`:308`)

7. **Free baits / free boat motor / free radar** `[CLIENT]` — the host trusts a client-supplied cost
   Prefix `BaitPurchasable.Interact` to force `_customCost = 0`, or call `Server.Instance.BuyBait(player, index, 0)` directly. `RpcLogic___BuyBait` only checks `CanAfford(cost)` on the value you sent. Identical trick on `BuyBoatMotor` / `BuyBoatRadar`.
   Target: `public override void BaitPurchasable.Interact(Player player)` → sends `Server.BuyBait(Player, byte, int cost)` (`Server.cs:230`; logic `RpcLogic___BuyBait___4169050770` at `:1681`)

8. **Free items** `[CLIENT]` — exploit `BuyItem`'s client-controlled `isFree`
   Call `Server.Instance.BuyItem(id, player, heldItem, pos, rot, isFree: true)`. The wire writes `isFree` (`Server.cs:1573`) and the host skips both `CanAfford` and `RemoveMoney` when it's true (`:1585`/`:1593`).
   Target: `public void Server.BuyItem(byte itemID, Player player, Item replacedItem, Vector3 pos, Quaternion rot, bool isFree = false)` (`Server.cs:218`)

9. **Teleport / reach** `[CLIENT]` — position RPCs are unvalidated
   Call the RPC with any position; host relays it to observers.
   Target: `[ServerRpc(RequireOwnership=false)] Server.TeleportPlayer(Player, Vector3 pos, float rot)` / `Server.UpdatePlayerPosRot(...)`

10. **Long-range item grab / telekinesis** `[CLIENT]`
    Field-patch `_grabRange` / `_grabRadius` large in a prefix; the scan/target selection is local (pickup still routes through the server, which is fine).
    Target: `private void PlayerHolding.ScanForGrabbableItem()` (`PlayerHolding.cs`)

11. **Custom chat-command framework** `[CLIENT]` (dispatch is local)
    Prefix `ChatManager.SendTypedMessage` (or `DazedCommands.IsServerCommand`, returning `true` + `__result=true` when handled) to intercept your own prefix before vanilla parsing. Note `ClientCommands` is dead code — this is where you'd revive `!` commands.
    Target: `public void ChatManager.SendTypedMessage()` / `public static bool DazedCommands.IsServerCommand(string fullCommand)` (`:55`)

12. **Instant-bite / AFK auto-fishing** `[HOST]` — bite logic runs only on the server tick
    Prefix `Bait.UnderwaterCheck` to zero `RandomizedCatchTime` (private setter — use `AccessTools`/`Traverse`). **Gotcha:** with `RequireReelingToCatch` baits the timer only advances while `_flatVelMagSqr > 5f`, so also prefix `Bait.IncreaseUnderwaterTime` to bypass that check.
    Target: `private void Bait.UnderwaterCheck()` (`Bait.cs:174`) + `private void Bait.IncreaseUnderwaterTime()` (`:215`)

13. **Rigged loot table / always-legendary / guaranteed shiny** `[HOST]`
    Postfix `GetRandomItem` to force a chosen `Fishable`; the discarded `position` param + downward raycast are free real estate for depth/biome tables. For shiny, bump `_shinyCreatureChance` or `SetDrip` in `HookItem`.
    Target: `public Fishable CreatureManager.GetRandomItem(Vector3 position, List<ItemInfoWeight> weights)` (`CreatureManager.cs:145`) and `private void CreatureManager.HookItem(Item itemPrefab, Bait bait)` (`:131`)

14. **Chonker / trophy-fish weights** `[HOST]` — affects everyone's displayed kg + sale price
    Postfix to widen or remove the 0.25–1.75 clamp. Rolled once server-side into the `_syncedRandomWeight` SyncVar.
    Target: `public static float CreatureUtils.GetWeightWithStandardDeviation(int seed)` (`CreatureUtils.cs:6`)

15. **Give money / free shopping / difficulty presets** `[HOST]` — money & settings are host-authoritative
    Prefix `MoneyManager.AddMoney` to force an amount, or prefix `MoneyManager.CanAfford` → `true` (makes every server-validated purchase pass). Difficulty: `BossManager.GetBossMaxHp` / `ServerSettings` setters.
    Target: `public static void MoneyManager.AddMoney(int amount, Player player)` (`:63`) / `public static bool MoneyManager.CanAfford(int cost)` (`:112`)

---

## 4. Known Pitfalls

**Weapon upgrade RPCs have no ownership check (found 2026-08-31).** `Server.BuyAttachment(Weapon, byte)`, `Server.BuyBulletUpgrade(Weapon)` and `Server.BuySharpnessUpgrade(Melee)` are all `[ServerRpc(RequireOwnership = false)]`, and their `RpcLogic___` bodies only null-check the weapon reference and re-derive the cost — none of them verify the caller is holding, or even owns, the weapon object passed in (`Server.cs:2341`, `:2384`, `:2421`). A client can enumerate any `Weapon`/`Melee` in the scene and remotely upgrade it without proximity or possession. Money is a single shared `SyncVar<int>` (`MoneyManager.cs:14`), so the `Holder` parameter passed to `RemoveMoney` has no balance consequence either way. `GetAttachmentCost` falls back to `0` for an attachment the weapon doesn't support, and `SetAttachment` internally no-ops via `CanAttach`, so attempting an incompatible attachment is a harmless free no-op. Implemented as `Features/Player/WeaponUpgrades`.

**Corrections (report contradictions resolved by reading the source):**

- **`BuyBait` / `BuyBoatMotor` / `BuyBoatRadar` trust the client-supplied cost.** One report claimed all purchases are fully server-validated. **False.** `RpcLogic___BuyBait___4169050770` (`Server.cs:1683`) only does `CanAfford(P_2)` then `RemoveMoney(P_2)` where `P_2` is the client's number — pass `0` for free. Same for `BuyBoatMotor` (`:2605`) and `BuyBoatRadar` (`:2641`). These are `[CLIENT]`-exploitable.
- **`BuyItem` is cost-safe but `isFree`-exploitable.** The cost is looked up server-side (`item.Cost`, `:1585`), so you can't spoof the price — but the client-supplied `isFree` bool is written to the wire (`:1573`) and, when true, the host skips the affordability check and the deduction entirely. So free items *are* reachable from a client via `isFree: true`. `UnlockPocket` (`:1645`) genuinely looks up cost server-side and has no such flag — it is safe.
- **`ClientCommands` (`!` commands) is dead code.** `ChatManager.SendTypedMessage` (`ChatManager.cs:89`) only calls `DazedCommands.IsServerCommand`; `ClientCommands.IsClientCommand` is never invoked. If you want `!` commands, wire them in yourself.

**General traps:**

- **Host-only code no-ops on a client.** `MoneyManager.AddMoney`/`RemoveMoney`/`SellItem`, `ServerSettings` setters, `Boat.ApplyInputForce`, `PlayerVitals.TakeDamage`, and `CreatureManager`'s roll all guard on `IsServerInitialized`. Setting `PlayerManager.InGodMode` on a client does nothing — it's only read inside the host's `TakeDamage` (`PlayerVitals.cs:311`).
- **SyncVars are server-written.** Editing `MoneyManager.Money`, `PlayerVitals` health, `PlayerInventory._items`/`_ownedBaits`, `Attachments`, `Boat`, `Creature._hp`/`_isDrip`, `ServerSettings`, etc. locally on a non-host client is **cosmetic only and will desync** — the host is the writer and re-pushes the real value.
- **RPC triplets.** Patch `RpcLogic___*` to change behavior on the *receiving* (host) side; patch the public wrapper / `RpcWriter___*` to change what is *sent*. Method names carry an ILSpy hash suffix (e.g. `RpcLogic___BuyBait___4169050770`) — match by name prefix or use `AccessTools.Method` with the full mangled name.
- **Code-gen `Awake`.** FishNet replaces `Awake`; user init lives in `Awake_UserLogic_*`. Don't patch `Awake` expecting the original body.
- **`RequireReelingToCatch` bite gate.** `Bait.IncreaseUnderwaterTime` only advances the timer when `_flatVelMagSqr > 5f` (`Bait.cs:217`). AFK-fishing mods must patch this too.
- **Version lockstep.** `SteamManager.cs:201` rejects joins when lobby `"version"` metadata != `Application.version`. If your mod changes the version string, everyone must run the identical build. Keep it identical across friends.
- **Anti-tamper trip.** The `SkipIntro` path calls `MainMenuManager.InstantCrash()` when `CheatsEnabled` is false — be careful patching the intro/cheat flow.
- **Chat rich-text.** The networked `ChatManager.ChatMessage(CSteamID, string)` overload wraps the body in `<noparse>` (blocks TMP injection); the local `ChatMessage(string)` overload does **not**, so mod-local notifications can use rich text freely.
- **Steam-validated RPCs.** `SpawnPlayer` and `SendChatMessage` verify the sender via `SteamManager.IsCurrentLobbyMember` — sender identity can't be spoofed on those two (message *content* still isn't validated).
- **Saves are plain JSON.** `Saves/<serverName>.txt`, no checksum on server saves — editable offline, but only the *host's* save drives the shared world.

---

## 5. Verifying a Signature in dnSpy Before Patching

Harmony fails silently or throws if your target signature is even slightly off (wrong param count, wrong overload, a `private`/`static` mismatch, or a stale ILSpy hash). Confirm every target in dnSpy first:

1. **Open the game assembly.** Load `Assembly-CSharp.dll` (usually `How to Fish_Data/Managed/`) in dnSpy. This is the *live* IL — always trust it over the decompiled `.cs` snapshots if they differ.
2. **Find the type & method.** Ctrl+Shift+K (search), type the class name (e.g. `CreatureManager`), open it, and locate the method. For overloads (e.g. two `ChatMessage`), expand the type in the Assembly Explorer to see each signature separately.
3. **Read the exact signature.** Click the method and check the C# header: return type, `public`/`private`, `static` or instance, and every parameter type **in order** including defaults. For a Harmony patch you need: the declaring `Type`, the method `Name`, and the parameter `Type[]` to disambiguate overloads — e.g. `AccessTools.Method(typeof(Creature), "LocalHit", new[] { typeof(Transform), typeof(Vector3), typeof(Vector3), typeof(Player), typeof(int), typeof(bool), typeof(Vector3), typeof(bool) })`.
4. **Handle the RPC hash suffix.** For `RpcLogic___`/`RpcWriter___`/`RpcReader___` methods, copy the **full** mangled name (with the numeric suffix, e.g. `RpcLogic___BuyBait___4169050770`) exactly as dnSpy shows it — the suffix can differ between builds, so re-check it after any game update.
5. **Confirm parameter names for `__args` / field access.** dnSpy shows the real parameter and field names (decompiled `P_0`/`P_1` are placeholders). Use the dnSpy names in `[HarmonyPatch]` and when reading private fields via `Traverse`/`AccessTools.Field`.
6. **Right-click → Analyze** to see callers/callees — use this to confirm *which* method actually runs at runtime (e.g. that `Creature.LocalHit` really reaches `Server.HitCreature`, or that a value is host-only) before committing to a patch point.
7. **Sanity-check host vs client.** In the method body, look for `if (base.IsServerInitialized)` / `IsServerInitialized` guards — their presence tells you immediately whether the patch will do anything on a plain client or requires hosting.
