# Settings

> **Spoilers:** this page explains how everything works.

The settings file is `BepInEx/config/nine78.companyrnd.cfg`. If you edit it by hand, restart the game afterwards. If you use an in-game config editor, changes to the host settings listed below apply straight away.

## Whose settings count?
The **host's** values for these settings are sent to everyone:
- all the per-item settings
- `CostCurveBase`
- `PriceMultiplier`
- `GlobalPriceMultiplier`

The host's values also count for everything in `Getting fired`.

For `AnyoneCanUse`, the host's value decides what's allowed. Each player's **own** value decides which bench controls they see, so everyone should use the same one.

The `Interface` settings only affect your own game.

## Main settings
| Section | Setting | Default | What it does |
|---|---|---|---|
| Getting fired | `KeepGear` | `true` | Keeps the wearable gear effects players have |
| Getting fired | `KeepScrap` | `true` | Keeps items stored at the Company |
| Getting fired | `KeepUpgrades` | `true` | Keeps unlocks, levels and progress towards the next level |
| Getting fired | `KeepCosmetics` | `true` | **Doesn't do anything yet** |
| Getting fired | `ResearchInProgress` | `Keep` | Can be `Keep`, `Restart` or `Delete` (see below) |
| Multiplayer | `AnyoneCanUse` | `true` | If this is off, only the host can start, switch or cancel research, start or stop making gear, and rename or move robots. Anyone can still buy gear or take finished gear. |
| Balance | `CostCurveBase` | `2` | Sets how fast scrap costs grow. Values below 1 count as 1. |
| Balance | `PriceMultiplier` | `1` | Multiplies gear prices, but not (stock) items |
| Balance | `GlobalPriceMultiplier` | `n` | Also multiplies the price of `Global` wearable gear (see below) |
| Upgrades | `BuyStockVersion` | `false` | Also sells (stock) items without upgrades in `CRD STORE`. Read the warning below first. Restart the game to apply it. |
| Interface | `Spoilers` | `false` | Shows every recipe in the bench menu, and shows more on the terminal and in tips |
| Interface | `HeadlampKey` | `H` | Turns your Headlamp on or off |
| Interface | `ShowEffects` | `true` | Shows the effects list. If this is off, it never appears. |
| Interface | `EffectsKey` | `J` | Hides or shows the effects list. Use `None` if you don't want a key. |
| Interface | `ShowUsesLeft` | `true` | Shows how many uses are left on the gear you're holding |
| Modded scrap | `ExtraTags` | Empty | Gives tags to any scrap. See [Other mods](Other-Mods.md). |
| Debug | `Commands` | `false` | Turns on test commands in chat, for the host only |
| Debug | `TestLog` | `false` | Adds extra test details to the log |

### GlobalPriceMultiplier
`n` is the number of players in the lobby, and is always at least 1. They're counted when the ship lands and when it goes into orbit.

It can be:
- `n`
- a number from 0 to 1000, such as `1` or `2`
- a number times n, such as `0.5n`, `0.5 * n` or `n * 0.5`

Use a decimal **point**, not a comma. If the mod can't read the value, it uses `n`.

### Before you turn on BuyStockVersion
- It changes where items sit in the game's item list. In a save you already have, **modded items may turn into different items**. Back up the save first.
- It also adds networked items, and those have to match in everyone's game. **Use the same value for everyone in the lobby.**
- [Upgrading vanilla items](Upgrading-Vanilla-Items.md) explains what it sells.

### Getting fired
These are always kept:
- your robots, with their names, colours and places
- finished gear on their benches
- the list of discovered scrap
- the saved spots for furniture outside at the Company (the mod doesn't clear these, but the game might take the furniture away)

Orders that haven't arrived are cancelled. If `KeepUpgrades` is off, you can't take finished gear until you've unlocked it again.

`ResearchInProgress` can be:
- **Keep:** the project keeps its old finish date.
- **Restart:** the project finishes on the first deadline day after you're fired.
- **Delete:** the project is removed, **and so is the item on the bench**.

**`Keep` can take much longer than you'd expect.** Finish dates use the number of quotas you've met. A note in the code says the game sets that number back to 0 when you're fired. That means you might need to meet several quotas again before the project finishes.

The same thing can happen to gear being made and to effects that last for quotas. `ResearchInProgress` doesn't change either of them. To reset a robot that's making gear, stop it and start it again. [What you keep and lose](What-You-Keep-and-Lose.md) has an example. If `KeepGear` is off, all effects are removed.

## Per-item settings
The **host's** values count for everyone. If you keep the defaults, nothing changes.

### Turning things off
| Setting | What happens when it's off |
|---|---|
| `Enabled` for gear | It can't be researched, bought, made or used. Its wearable effect stops, and robots making it stop. Breaching Hammers, Frag Grenades, Portable Mines and Shotguns you already have still work. |
| `Enabled` for robot repair | Broken robots can't be repaired, and the mod doesn't add an extra one to each moon |
| `Enabled` for a vanilla item | It can't be upgraded, and works as if it never had been |
| Anything in `Scrap and specimens` | Scrap stops spawning, the jar can't collect that specimen or sample, or that trap can't be packed up. You can still research any you already have, if what it makes is on. |

Your research is kept, and works again if you turn the item back on. Everything stays registered with the game, so turning things off doesn't change the item list in your save.

When the game starts, the log warns you about some gear you can't research any more. The warning is for gear with no tags, if everything on its recipe has been turned off.

### Scope
Each kind of wearable gear has a `Scope` setting. It can be `Individual` (the default) or `Global`. See [Wearable gear](Wearable-Gear.md).

### Gain: how much each level gives
Settings such as `EffectGain` and `DurationGain` go from 0 to 100, and the default is 1. They don't change the levels in your save. They change the level your items actually work at:

| Path | The level it works at |
|---|---|
| Effect | 1 + (researched level - 1) x Gain |
| Duration, cooldown and yield | Researched level x Gain |

- With `2`, each new level counts as two. With `0.5`, it counts as half.
- `0` turns that path off. Effect stays at level 1, and the others stay at 0.
- The result is rounded to three decimal places.
- Damage, shells, quotas, uses and the number of items are then rounded down. This means a step might not change anything by itself. If that happens, the bench says how many steps the next change takes.
- Limits stay the same, but take more or fewer levels to reach. Gear still becomes permanent, or gets unlimited uses, when its duration works at level 11.

### CostCurve: how much scrap each step needs
Settings such as `EffectCostCurve` go from 0 to 100. The default is 0, which means **use `CostCurveBase`**.

**pieces for step *n* = curve^(n-1)**

| Curve | Pieces for steps 1, 2, 3 and 4 |
|---|---|
| 1 | 1, 1, 1, 1 |
| 1.5 | 1, 2, 2, 3 |
| 2 | 1, 2, 4, 8 |
| 3 | 1, 3, 9, 27 |

The result is rounded to a whole number from 1 to 1,000,000. Numbers between 0 and 1 count as 1.

### Every gear and vanilla section
Every section has `Enabled`. Each path listed here also has two settings, a Gain and a CostCurve. For example, *Effect* means `EffectGain` and `EffectCostCurve`.

| Section | Paths | Scope setting |
|---|---|---|
| `Gear - Robot repair` | - | - |
| `Gear - Featherfall` | Effect, Duration | Yes |
| `Gear - Plating` | Effect, Duration | Yes |
| `Gear - Hushed Steps` | Effect, Duration | Yes |
| `Gear - Low Profile` | Effect, Duration | Yes |
| `Gear - Headlamp` | Effect, Duration | Yes |
| `Gear - Wayfinder` | Effect, Duration | Yes |
| `Gear - Fog Vision` | Effect, Duration | Yes |
| `Gear - Recall Beacon` | Effect, Duration, Yield, Cooldown | - |
| `Gear - Relay Beacon` | Effect, Duration, Yield, Cooldown | - |
| `Gear - LIDAR Pulse` | Effect, Duration, Yield, Cooldown | - |
| `Gear - Trap Jammer` | Effect, Duration, Yield, Cooldown | - |
| `Gear - Scare Horn` | Effect, Duration, Yield, Cooldown | - |
| `Gear - Stim Shot` | Effect, Duration, Yield, Cooldown | - |
| `Gear - Flare Pack` | Effect, Duration, Yield, Cooldown | - |
| `Vanilla - Shovel` | Effect, Cooldown | - |
| `Vanilla - Kitchen knife` | Effect, Cooldown | - |
| `Vanilla - Flashlight` | Effect, Duration | - |
| `Vanilla - Pro-flashlight` | Effect, Duration | - |
| `Vanilla - Walkie-talkie` | Effect, Duration | - |
| `Vanilla - Boombox` | Duration | - |
| `Vanilla - Jetpack` | Effect, Duration | - |
| `Vanilla - Extension ladder` | Duration | - |
| `Vanilla - Lockpicker` | Cooldown | - |
| `Vanilla - TZP-Inhalant` | Duration | - |
| `Vanilla - Radar-booster` | Cooldown | - |
| `Vanilla - Spray paint` | Duration | - |
| `Vanilla - Weed killer` | Duration | - |
| `Vanilla - Stun grenade` | Effect | - |
| `Vanilla - Zap gun` | Effect, Duration | - |
| `Vanilla - Shotgun` | Effect, Duration, Cooldown | - |
| `Gear - Breaching Hammer` | Yield | - |
| `Gear - Portable Mine` | Yield | - |
| `Gear - Frag Grenade` | Effect, Yield | - |
| `Gear - Company Shotgun` | Yield | - |
| `Gear - Turret SMG` | Cooldown | - |
| `Gear - Arc Rifle` | Effect, Cooldown | - |
| `Gear - Shrink Ray` | Effect, Cooldown | - |
| `Gear - Freeze Ray` | Effect, Cooldown | - |
| `Gear - Hoarding Exoskeleton` | Effect, Duration | Yes |
| `Gear - Specimen Jar` | Effect, Duration, Yield, Cooldown | - |
| `Gear - Spore Bomb` | Effect, Duration, Yield, Cooldown | - |
| `Gear - Slime Trap` | Effect, Duration, Yield, Cooldown | - |
| `Gear - Ceiling Hook` | Effect, Duration, Yield, Cooldown | - |
| `Gear - Shade Cloak` | Effect, Duration, Yield, Cooldown | - |
| `Gear - Stasis Mine` | Effect, Duration, Yield, Cooldown | - |
| `Gear - Music Box Decoy` | Effect, Duration, Yield, Cooldown | - |
| `Gear - Float Vest` | Effect, Duration | Yes |

### Scrap and specimens
The `Scrap and specimens` section has one on/off setting for each of these. They're all on by default:

- `Broken robot`
- `Broken teleporter core`
- `Cracked jetpack thruster`
- `Hoarding bug specimen`
- `Spore lizard specimen`
- `Hygrodere specimen`
- `Snare flea specimen`
- `Bracken specimen`
- `Coil-head specimen`
- `Jester specimen`
- `Earth Leviathan tissue sample`
- `Forest Keeper tissue sample`
- `Old Bird tissue sample`
- `Eyeless dog tissue sample`
- `Disarmed turret`
- `Disarmed landmine`
