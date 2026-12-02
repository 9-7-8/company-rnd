# Company R&D

A Lethal Company mod that turns the Company moon into a home base. Bring scrap back from the moons, hand it to a research robot at its bench, and unlock gear you can't get anywhere else. Research takes real quotas of time, so every visit to the Company becomes a checkpoint, and finding a particular piece of scrap actually matters.

> **Status: early development.** It's playable and being tested. Expect rough edges.

**Stuck, or want every detail? [Read the wiki](wiki/Home.md).** It's full of spoilers: it explains every mechanic.

## Installing
Get it from Thunderstore: **[9_7_8-CompanyRnD](https://thunderstore.io/c/lethal-company/p/9_7_8/CompanyRnD/)** (install with a mod manager such as r2modman or the Thunderstore app). Requires **BepInExPack** and **LethalLib**. Everyone in the lobby needs the mod. It's tested alongside **More Company** and **Lategame Upgrades**.

## How it plays
- **Research robots** stand at benches on the ground outside the ship at the Company. Each station is a robot and its bench, and new robots line up to the left of the first one.
- **Starting research:** hold a piece of scrap (or any item a recipe asks for, such as vanilla gear or a specimen), look at an idle bench and press **E** to put it down. Then look at it on the bench: the middle of the screen says which project it's going to and what that changes. If it can go to more than one, **R** switches the project, until you leave that day. The scrap sits on the bench while the robot works on it.
- **Timing:** research finishes on the next **100% buying day**, the quota deadline.
- **The scrap is the cost.** There's no credit fee: you give up the scrap instead of selling it. Changed your mind? Take it back off the bench (**E**) before you leave that day.
- **Getting gear, two ways.** **Buy** it with ship credits by typing `CRD STORE` on the ship's terminal, from anywhere, and it comes by dropship. Or have a robot **make** it for free at its bench (**E** with empty hands): by the deadline day there's one per player, wrapped up on its bench. Look at the package and press **E** to take one. The robot keeps making more each quota until you stop it.
- **Kits:** passive gear you buy (Featherfall, Plating and so on) comes as a kit (a red toolbox). Pick it up and use it (**LMB**) to turn the effect on for yourself, at the levels researched when you use it. It won't let you waste one on an effect you already have that's at least as good. Passive gear made by a robot turns on when you take it.
- **Effects list:** the left of the screen shows which of the mod's effects are on you and how long each has left: seconds for short ones (Stim Shot, Shade Cloak, spore cloud cover, and the LIDAR Pulse and Trap Jammer you used), otherwise moons or quotas. **J** hides or shows it. The config can turn it off for good or change the key.
- **Improving gear:** researching the same thing again improves one **track**: **effect** (stronger), **duration** (lasts longer: one moon → one quota → several quotas → permanent, or more uses for usable gear), **yield** (more per purchase or production run) or **cooldown** (shorter wait between uses). Each step needs more copies of the scrap: 1, 2, 4, 8…
- **Every piece of scrap has a use**, modded scrap included, and each one has at least one project that never runs out (unless the settings turn all of those off). Players' bodies can't be researched.
- **Research hints:** the first time you pick up something you've never researched, a "Research this!" tip says so if it can go towards the mod's own gear or robots, or if it's vanilla gear that can be upgraded.
- **Moving stations:** look at a station empty-handed and press **B** (like moving ship furniture). **R** rotates and **B** or a click places it. Stations snap into an even row beside each other.
- **Robots have personality:** idle robots watch the nearest player, expectantly. Working robots look up if you come close, then go back to their scrap. They celebrate when a project's done.
- **Multiplayer:** the host decides, and everyone sees the same thing.

### Gear
Each piece of gear only works for the player who took it.
| Gear | Effect | Researched from |
|---|---|---|
| Featherfall | Less fall damage | Hairdryer, or anything tagged `air` |
| Plating | Less damage taken | Metal sheet, Stop sign, Yield sign, `metal` |
| Hushed Steps | Enemies hear you from less far away | Whoopie cushion, Toilet paper, `soft` |
| Low Profile | Enemies have to be closer to spot you | Comedy and Tragedy masks, `disguise` |
| Headlamp | A hands-free light on your head; **H** turns it on and off (`HeadlampKey` in the config) | Fancy lamp, `light` |
| Wayfinder | A compass bar pointing to the exits: main entrance, then fire exits, then distances | Steering wheel, `navigation` |
| Fog Vision | See further in fog | Magnifying glass, `optics` |
| Float Vest | Sink more slowly, hold your breath longer | Rubber Ducky, Plastic fish, `floaty` |

### Usable gear
Carried like any item (into your hands, not the utility belt); **LMB** uses it. Bought gear comes by dropship; gear a robot made appears at your feet when you take it. How many **uses** are left shows in the tips at the top right, and the **battery bar shows the cooldown** refilling after each use. All but the Turret SMG have their own small models.
| Gear | Looks like | Does | Researched from |
|---|---|---|---|
| Recall Beacon | a big old brick phone | Teleports you to the ship. At level 1 you drop what you're carrying; from level 2 you keep it | Broken teleporter core (new scrap) |
| Relay Beacon | a little radio | First use marks the spot; the next use teleports you back to it. Needs Recall Beacon | Broken teleporter core |
| LIDAR Pulse | a camera | Covers every wall, floor and ceiling around you in glowing dots for a few seconds (only you see them) | Laser pointer, `optics` |
| Trap Jammer | an MP3 player | Shuts off nearby turrets and mines for a while, with a whine, a yellow ring sweeping out and a ring around each thing it switched off | Remote, `electronic` |
| Scare Horn | a megaphone | A blast that stuns nearby enemies for a moment | Airhorn, Clown horn, `noisy` |
| Stim Shot | a green bottle | Full stamina and a burst of speed, with a hiss, a jolt and green sparks | Flask, Chemical jug, `chemical` |
| Flare Pack | a road flare | Drops a bright flare that everyone can see | Old phone, `light` |

**Tracks:** **effect** makes it stronger, **duration** gives more uses (1, 3, 5…, unlimited once permanent), **yield** gives more per purchase or production run, and **cooldown** shortens the wait between uses (never under 1 s).

### Weapons
| Weapon | What it is | Does | Researched from |
|---|---|---|---|
| Breaching Hammer | a sledgehammer | Hits twice as hard as a shovel and breaks locked doors open | Large axle, Big bolt, `metal` |
| Portable Mine | a block of explosive with a keypad | Pull the pin and throw it like a stun grenade; when its timer runs out it quietly arms as a real landmine where it lies. Enemies set it off too | Easter egg, Disarmed landmine, `explosive` |
| Frag Grenade | a round green grenade | Explodes instead of flashing. Needs Portable Mine | Easter egg, `explosive` |
| Company Shotgun | the vanilla shotgun | A shotgun and two shells | Shotgun, Ammo |
| Turret SMG | the turret's gun, without its legs | Quick shots with a muzzle flash: 1 damage each, enemies flinch back | Shotgun, Disarmed turret, `electronic` |
| Arc Rifle | a homemade Tesla coil gun | A green crackling beam that damages and stuns; kills small enemies | Apparatus |
| Shrink Ray | a red retro ray gun | A magenta beam that shrinks an enemy to half size for a while. Needs Arc Rifle | Apparatus, Magnifying glass, `optics` |
| Freeze Ray | a pale blue pistol | A blue beam. Each hit chills an enemy and slows it more; enough hits (4, fewer with upgrades) freeze it solid for a few seconds, and a frozen enemy takes **double damage** from anything. Needs Arc Rifle | Apparatus, Chemical jug, `chemical` |

The four guns run on a **battery** (the battery is the magazine) and recharge on the ship's charger. Their **effect** track raises damage, and their **battery** track gives more shots per charge.

### Upgrading vanilla gear
Every piece of vanilla store gear has an upgrade path. Put the item itself on a bench, **or scrap that goes with it** (no unlock needed). Upgrades apply to **every** copy the crew has or buys.

| Item | Vanilla scrap (and ours) | Also any scrap tagged |
|---|---|---|
| Shovel | Dust pan, Garbage lid, Stop sign, Yield sign | `digging` |
| Kitchen knife | Teeth, Egg beater, Cookie pan, Bone | `blade` |
| Flashlight | Fancy lamp | `lighting` |
| Pro-flashlight | Laser pointer, Magnifying glass | `lighting` |
| Walkie-talkie | Old phone, Ear, Tongue | `speech` |
| Boombox | Bell, Airhorn, Clown horn, Cash register, Zed Dog | `music` |
| Jetpack | V-type engine, Hairdryer, Toy train, Cracked jetpack thruster | `engine` |
| Extension ladder | Large axle, Metal sheet, Knee, Foot | `climbing` |
| Lockpicker | Toy cube, Gift, Hand, Big bolt | `lock` |
| TZP-Inhalant | Pill bottle, Perfume bottle, Candy, Red soda, Heart | `medicine` |
| Radar-booster | Clock, Control pad, Remote, Magic 7 ball, Steering wheel | `signal` |
| Spray paint | Painting, Brush, Toothpaste | `paint` |
| Weed killer | Bottles, Chemical jug, Mug, Plastic cup, Tea kettle | `garden` |
| Stun grenade | Homemade flashbang, Soccer ball, Easter egg, Egg | `thrown` |
| Zap gun | Hive, Gold bar, Golden cup, Ring, Toy robot | `precious` |
| Shotgun | Homemade flashbang, Ribcage | `gun` |

| Item | Stronger (effect) | Lasts longer (duration) | Faster (cooldown) |
|---|---|---|---|
| Shovel | hits harder | | swings faster |
| Kitchen knife | hits harder | | can hit again sooner |
| Flashlight, Pro-flashlight | brighter, further | battery | |
| Walkie-talkie | picks up voices from further | battery | |
| Jetpack | more thrust | fuel | |
| Stun grenade | stuns every enemy further away and for longer (replaces Stun Grenade+) | | |
| Zap gun | locks on and stuns faster | battery | |
| Boombox | | battery | |
| Radar-booster | | | flash recharges faster |
| Extension ladder | | stays up longer | |
| TZP-Inhalant, Spray paint, Weed killer | | each can lasts longer | |
| Lockpicker | | | picks faster |
| Shotgun | more damage a shot | holds more shells (3, 4, … up to 8) | reloads faster |

Each effect level is +25% (the shovel and knife add a whole point of damage), each duration level +50%, and each cooldown level 20% faster. **There is no maximum**: every step just needs twice the copies of the last (1, 2, 4, 8…), so a shovel can, with enough shovels, hit absurdly hard and swing absurdly fast. With `[Upgrades] BuyStockVersion = true`, the store also sells an un-upgraded "(stock)" copy of each.

### Specimens
Research the **Specimen Jar** (from a Jar of pickles), then hold it up to a creature and press **LMB**:
- Each specimen and sample has its own colour.
- **Small creatures** go into the jar if they're dead, stunned or shrunk (at effect level 3, even awake). The creature is gone and a **specimen** appears at your feet.
- **Big creatures** (Earth Leviathan, Forest Keeper, Old Bird, Eyeless dog) give a **tissue sample** instead. They have to be alive, and each one only gives one sample. Samples feed Hushed Steps and Low Profile.

| Specimen | Researches into | Does |
|---|---|---|
| Spore lizard | Spore Bomb | A cloud of spores; enemies can't see anyone inside it |
| Hygrodere | Slime Trap | A sticky puddle that slows enemies |
| Snare flea | Ceiling Hook | A grapple gun: pulls you up to the ledge or ceiling you're looking at |
| Bracken | Shade Cloak | Enemies can't see you for a few seconds |
| Coil-head | Stasis Mine | Freezes the first enemy that steps on it |
| Jester | Music Box Decoy | Plays the jester's tune and draws enemies to it |
| Hoarding bug | Hoarding Exoskeleton | Passive: what you carry feels lighter (up to 60% at level 5) |

There are no specimen displays (cut 2026-11-27); `RND COLLECTION` on the terminal is the collection.

**Research hints:** all scrap can be researched, so the tip on the right only appears for things you've never researched that can go towards the mod's own gear or robots, and for upgradeable vanilla gear.

**New scrap:** **broken teleporter cores** (a glowing purple crystal) and **cracked jetpack thrusters** (feed Featherfall and Jetpack upgrades) turn up on moons.

**Bringing back turrets and landmines:** switch one off with the Trap Jammer or its code at the ship's terminal, look at it from close up (about 3 m) and hold the interact key (E by default) for 1.5 seconds. It's replaced by a heavy two-handed item, a **Disarmed turret** (for the Turret SMG) or a **Disarmed landmine** (for the Portable Mine), that you can research or sell. The host checks that it's off and that you're close enough. Portable Mines can't be packed up.

### Broken robots
Broken robots are new scrap: curled-up robots in one of the robot colours. **Every moon has at least one each time you land** (except the Company, which has no scrap); if the normal scrap doesn't include one, the mod adds one. Turning off broken robots or robot repair in the config turns this off too. They're heavy and carried two-handed. Research one at a bench (**Repair into a new robot**), and by the deadline it's another research robot, in the same colour.

### The Company as a base
- **Items left at the Company stay there.** Anything you leave on the ground (or on a shelf) is put back when you return, even after quitting.
- **Ship furniture can go outside, at the Company only.** Use build mode (**B**) to place existing ship furniture, such as shelves, a sofa or a cupboard, anywhere at the Company. It stays there between visits and is gone everywhere else: on other moons you won't see it or bump into it, and it doesn't trail the ship. Move it back inside with **B**, or store it, to take it with you again.
- **The drop ship opens by itself** when it lands at the Company, since nothing left there is lost.

### Robot colours
There are **164** built-in colours, and you can add your own (see below). Each robot's colour is painted in game, so the mod stays small however many colours there are.

The full design (specimens, weapons, recall beacons and more) is in [TECH-TREE.md](TECH-TREE.md). How the interface should look is in [STYLEBOOK.md](STYLEBOOK.md).

## Terminal
Type **`CRD STORE`** to buy gear, or **`RND`** for the other pages (both are listed under `HELP`). `CRD` and `RND` both work for every page. Apart from the store, the pages are read-only; research and making gear are done at the benches.
| Command | Shows |
|---|---|
| `CRD STORE` | Everything you can buy from the mod, with prices and how many items are on the way |
| `CRD STORE <name> <amount>` | Order gear (part of the name is enough; 1 if you leave out the amount, up to 10), then `CONFIRM` or `DENY` |
| `RND` | The list of Company R&D pages |
| `RND STATUS` | Your robots, what each is researching or making, and gear ready to take |
| `RND UNLOCKED` | Gear you've researched, with its level, duration, price and how many are ready |
| `RND ITEMS` | Which scrap researches into what, and which moons it turns up on (only scrap you've used at a bench, unless `Spoilers = true`) |
| `RND MOONS` | Each moon's research scrap and its share of that moon's scrap (worked out from the game, so modded moons count) |
| `RND CODEX` | Notes on every piece of gear you've unlocked; `RND CODEX <name>` reads one |
| `RND COLLECTION` | The creatures and tissue samples you've researched |

## Debug commands (for testing)
Turn them on in the config with `[Debug] Commands = true`. Only the host can use them. Press **/** to open chat and type:
| Command | Does |
|---|---|
| `crd test` | The test kit for `TESTING.md`: unlocks all gear, sets 5000 credits, puts every gear item and weapon (with **unlimited uses**) and the vanilla gear the tests use in the ship, then flies to the Company |
| `crd scrap` | One of every research scrap (the full set for research tests) |
| `crd limited` | Gear uses count down again |
| `crd turn <x> <y> <z>` | Turn the model of the gear item you're holding (degrees), to find the right angle |
| `crd enemy <name>` | Spawns a creature in front of you to test gear on, even at the Company (`crd enemy` alone lists them) |
| `crd brokenbot [n]` | Puts broken robot scrap in the ship (1 by default) |
| `crd company` | Just fly to the Company and land |
| `crd finish` | Finish all research in progress now |
| `crd credits <n>` | Set ship credits |
| `crd unlock` | Unlock every piece of gear |
| `crd gear <id>` | One gear item or weapon at your feet (e.g. `recall`, `lidar`, `jar`, `arc`, `frag`; `crd gear` alone lists them) |
| `crd robot` | Add another robot in a random colour |
| `crd lineup` | Add one robot in every colour, in a row (newest colours first) |
| `crd paint <colour> [station]` | Recolour a robot (`crd paint` alone lists the colours) |
| `crd here [station]` | Move a station to where you're standing, facing where you look |
| `crd where` | Distance to each station; details go in the log |
| `crd help` | List the commands in game |

## Making your own robot colours
Robot colours are painted in game, so adding one doesn't need any build tools. There are two ways to do it.

### 1. By colour codes (recommended)
Make a file called `colours.json` in `BepInEx/config/CompanyRnD/` (create the folder if needed) and list your colours:
```json
[
  { "name": "my-robot", "body": "#32396f", "accent": "#ca9cbc", "metal": "#9e6795", "metallic": 0.6 }
]
```
| Field | What it paints | Notes |
|---|---|---|
| `name` | The colour's name | Lower case, no spaces (use `-`). The same name as a built-in colour replaces it. |
| `body` | The big panels (dark navy on the original robot) | |
| `accent` | The trim and chest plates (orange on the original) | |
| `metal` | The frame and joints (grey on the original) | Optional; leave it out to keep the original silver |
| `metallic` | How shiny the metal is, 0 to 1 | Optional; only used with `metal` (gold or chrome ≈ 0.9) |

Colours are `#rrggbb` hex codes. Two special values also work:
- **`"DARK:0.4"`** darkens the original paint instead of replacing it, so its scratches and shading stay. The number is how bright it ends up: 0.3 is near-black.
- **`"RAINBOW"`** paints a rainbow sweep.

Shading and wear from the original texture are kept on every colour. Restart the game, then type `crd paint my-robot` in chat (with debug commands on) to see it. There's a ready-to-copy file at [docs/colours.example.json](docs/colours.example.json).

**Other mods** can ship colours too: put a `CompanyRnD.colours.json` (same format) anywhere in your plugin folder.

### 2. Hand-painted (for gradients, patterns and decals)
1. Start from the robot's texture laid out flat: [unity-assets/Robot/Textures/Robot_BaseColor_factory.png](unity-assets/Robot/Textures/Robot_BaseColor_factory.png) (1024×1024).
2. To see which part is which, use [Robot_PaintMask.png](unity-assets/Robot/Textures/Robot_PaintMask.png) as a guide layer: **red = panels, green = trim, blue = metal**.
3. Paint over it in any image editor, keeping the same layout and size.
4. Save it as a PNG in `BepInEx/config/CompanyRnD/colours/`. The file name becomes the colour name, so `galaxy.png` adds the `galaxy` colour.
5. Restart the game.

Hand-painted colours replace the whole colour texture. The eye glow, shine and bumps still come from the original robot.

### Adding to the mod's built-in colours (developers)
- Add a line to `PALETTES` in `tools/robot_palettes.py`.
- Or import CSS colour blocks with `tools/import_palettes.py`. Label the colours `--panels`, `--trim` and `--metal` to choose exactly where each goes; unlabelled lists are assigned automatically.
- Then rebuild the bundle (see Building).
- `tools/robot_palettes.py` also renders preview PNGs for checking.

## Modded scrap
All modded scrap can be researched. The mod works out its tags in this order, and stops at the first one that has any:
1. Other mods' `CompanyRnD.json` files and the `ExtraTags` setting.
2. Our patches for popular scrap mods, in `src/CompanyRnD/Resources/scrap_patches.json` (item names and tags only). `tools/check_scrap_patches.py` checks them.
3. Guesses from the item's name.

It also matches any item a recipe asks for by name. If all that gives the scrap no project that never runs out, it also counts as the **closest vanilla scrap**. That's decided by the words and spelling of its name, whether it's conductive metal and whether it's two-handed (`ScrapMatch.cs`). It's never matched to the Apparatus, Shotgun or Kitchen knife, so those stay special. The result is meant to be the same on every PC with the same mods and tags.

Other mods can choose their scrap's uses by shipping a `CompanyRnD.json` anywhere in their plugin folder:
```json
{ "items": { "Golden Spoon": ["metal"], "Leaf Blower": ["air", "noisy"] } }
```
The tags the built-in gear uses are `air`, `metal`, `soft`, `disguise`, `light`, `navigation`, `optics`, `floaty`, `electronic`, `noisy`, `chemical` and `explosive`, plus one for each kind of vanilla gear (in the table under "Upgrading vanilla gear"). Players can also add tags in the config (`ExtraTags`), and the mod guesses tags from item names when nothing else covers an item.

## Config
`BepInEx/config/nine78.companyrnd.cfg` has these settings:
- **Getting fired:** what survives (gear, scrap and items left at the Company, research unlocks, furniture) and what happens to research in progress
- **Multiplayer:** whether anyone or only the host can manage research
- **Balance:** the cost curve for improvements, a price multiplier for all gear (`PriceMultiplier`), and another just for `Global` upgrades (`GlobalPriceMultiplier`). The second can be `n` (the default: the number of players in the lobby), a number such as `1` or `2`, or a number times n such as `0.5n`. Players are counted each time the ship lands or goes into orbit, so prices don't change with the number of players in between. The host's settings apply to everyone
- **Interface:** spoilers, and whether to show uses left at the top right (`ShowUsesLeft`, on); the effects list (`ShowEffects`, on) and the key that hides or shows it (`EffectsKey`, J)
- **Upgrades:** `BuyStockVersion` (off): also sell un-upgraded "(stock)" vanilla gear in `CRD STORE`
- **Modded scrap:** extra tags
- **Debug:** the `crd` chat commands
- **Gear - ..., Vanilla - ... and Scrap and specimens:** settings for each item (see below)

### Per-item settings (for modpack makers)
The defaults play exactly like the mod without them. **The host's settings apply to everyone** and are sent to players when they join.

| Section | Setting | What it does |
|---|---|---|
| `Gear - <name>` | `Enabled` | Off: it can't be researched, bought, made or used, and passive effects stop. |
| `Gear - <name>` (passive gear only) | `Scope` | `Individual` (default, more like vanilla): it only works for the player who turned it on. `Global` (more like Lategame Upgrades): when one player turns it on, the whole crew gets it for as long as it lasts. By default it costs as many times more as there are players (`GlobalPriceMultiplier` in `[Balance]`), and you can switch at any time without losing effects. It's for Featherfall, Plating, Hushed Steps, Low Profile, Headlamp, Wayfinder, Fog Vision, Hoarding Exoskeleton and Float Vest. Carried gear and weapons already work for whoever holds them, and vanilla upgrades already apply to every copy. |
| `Vanilla - <item>` | `Enabled` | Off: that item works like vanilla, even if it was upgraded before. |
| `Scrap and specimens` | one per item | Off: the scrap doesn't spawn, the Specimen Jar can't collect that specimen, or that trap can't be packed up. Any you already have can still be researched. |
| both item sections | `<Path>Gain` (0 to 100, default 1) | Multiplies what each level gives. 2 = each level counts as two, 0.5 = as half, **0 = turns that path off**. |
| both item sections | `<Path>CostCurve` (0 to 100, default 0) | Scrap cost: step *n* takes curve^(n-1) pieces, so 1 = always one piece and 3 = 1, 3, 9... Values below 1 count as 1, except **0, which uses `CostCurveBase`** from `[Balance]`. |

`<Path>` is `Effect`, `Duration`, `Cooldown` or `Yield`. Each item only lists the paths it has.

- **Saves are safe:** they store the plain researched levels, so changing a setting never damages one. Turning an item back on brings its research back.
- **Whole numbers:** things that only come whole (damage, shells, quotas, uses, items) round down. With a small gain, some steps change nothing by themselves, and the bench says how many steps the next change takes.
- **Caps:** capped gear (such as Featherfall and the Recall Beacon) keeps the same best result. The gain only changes how many levels it takes to get there.
- **Required gear:** if gear needs something that's off (the Shrink Ray needs the Arc Rifle), that requirement is skipped.
- **Dead ends:** if everything an item is researched from is off, the log warns you at startup.
- **Copies you already have:** Breaching Hammers, Frag Grenades, Portable Mines and shotguns keep working when their gear is off.
- **Registration:** disabled items stay registered with the game, so saves and joining players aren't affected.
- **Changing settings mid-game:** changes made with an in-game config editor apply straight away. If you edit the file by hand, restart the game.

## Testing
All tests were on Lethal Company **v81**, on one Windows PC, with **one player** (the host). **Multiplayer hasn't been tested**: nothing has been checked with a second player, and what the host sends to other players was only checked inside one game. Most testing is an automated in-game self-test; early builds were also played by hand. The last full self-test was on **0.5.3** (160 of 160). **0.5.4** only adds LethalConfig support, and no game run of 0.5.4 is recorded.

### How a test run works
1. `sh tools/selftest.sh [profile]` copies the build from the repo into a mod-manager test profile and starts the game through Steam with `--rnd-selftest`. It won't start while the game is already open or when the PC is short on memory. The default profile, `RnD-SelfTest`, has only BepInEx, LethalLib and Company R&D.
2. The mod's test driver (`src/CompanyRnD/SelfTest*.cs`) picks LAN and hosts a game on a throwaway save, the same way the Host button does.
3. It lands on **Experimentation** first: each battery weapon (Arc Rifle, Turret SMG, Shrink Ray, Freeze Ray) on a spawned Hoarding bug, the Specimen Jar on a stunned one, every usable gadget outside and the LIDAR Pulse and Trap Jammer inside the facility, the Relay Beacon (mark and return), the Recall Beacon (inside back to the ship), packing up a switched-off turret and landmine, then take-off.
4. **In orbit:** every gear item spawns visibly; every kind of scrap has a project that never runs out; the game's own save and load of ship items is run on our items, and gear keeps its uses; per-item settings are changed and put back; `CRD STORE` orders (a wrong total is refused, a real one is charged).
5. It flies to **the Company**: research start, unlock, effect and cancel; making gear; the dropship bringing a kit; Company storage; a full robot repair (pick up a real broken robot, hand it in, wait for deadline day, then check the new robot researches, makes gear and is saved).
6. It lands on a moon again to check that one-moon effects last through the Company and run out after the next moon.
7. Every item with its own model is picked up and dropped: only that model may show, and it must rest on the floor. Screenshots go to `BepInEx/CompanyRnD-looks` for a person to look at.
8. It checks the log for Company R&D errors, writes every result to `BepInEx/CompanyRnD-selftest.txt` in the profile (first line `ALL PASSED` or `n FAILED`), deletes the throwaway save and quits. It gives up after 15 minutes.

The test uses shortcuts a player can't: it spawns items and enemies, and sends some requests itself (picking up a trap, using a kit, handing in a robot) instead of pressing keys. It can't judge looks, sounds or feel.

Other automated runs, started the same way with an extra word:
- `reload-crash` / `reload-quit` (`tools/reload_test.sh`, four launches): during a Company visit, swap a stored item with one in the ship, then crash the game for real or quit to the menu; the next launch loads the save and counts every item.
- `reload-fired` / `reload-fired-deadline`: the crew is fired with the game's own ejection, then stored items, ship items and end dates are checked.
- `arrivals`: fires all four battery guns until empty at levels 0 to 10 and compares the shots with the bench; checks that dropship and robot Flare Packs and 23 kinds of stored item rest on the ground after two trips.
- `wiki` / `wikiplay`: saves the game's own numbers and pictures; `tools/wiki_game_check.py` compares them with the wiki (upgrade levels up to 10, prices, accepted items, moon scrap chances).

### Runs
| Date | Version | Mods installed | What was checked | Result |
|---|---|---|---|---|
| 2026-11-27 | 0.1 to 0.2 (before release) | Test profile with More Company | Played by hand on the Company moon and one moon; Claude read the mod's `[RNDTEST]` log lines | Research, Company storage, dropship, furniture, gear and weapons worked. Found: the mod's stuns were ignored (fixed), monsters can't walk on the Company moon (so moon tests are needed) |
| 2026-11-27 | 0.3.0 to 0.3.2 | Self-test profile | First self-tests: 20, then 47 checks | Found that a robot repair could stop research finishing that day (fixed in 0.3.1); 47 of 47 at 0.3.2 |
| 2026-11-28 | 0.4.0 | RnD-SelfTest | Self-test with per-item settings | 62 of 62 |
| 2026-11-28 | 0.5.0 build | RnD-ScrapTest: plus Boom_Scraps, HSRScrapLIB, UsualScrap, ReindogAndFriends and their dependencies | 255 kinds of scrap (186 modded) each have a project | 62 of 63; the failing scrap patch was fixed |
| 2026-11-28 | 0.5.0 | RnD-SelfTest | Self-test with robot repair, ship save and load, storage, trap pickup | 93 of 95: our items were hidden from the game's own searches. Fixed, then 107 of 107 |
| 2026-11-28 | 0.5.1 | RnD-SelfTest | Self-test with `CRD STORE`, kits, effects list, 15 new models, `Scope`, `GlobalPriceMultiplier` | 118, 132, 135 of 135; 146 of 147 (Flare Pack couldn't be picked up, fixed); 152, 155, then 160 of 160 |
| 2026-11-28 | 0.5.2 | Crew Expendable's test profile; then a 171-plugin modpack | `CompanyRnD.Api` (carried gear, prices, charge), checked by Crew Expendable's self-test | 83 of 83; it loaded in the large pack |
| 2026-11-29 | 0.5.3 builds | RnD-SelfTest | Real crash and real quit with stored items | All passed: every item back where it was at the last save, nothing lost or doubled |
| 2026-11-29 | 0.5.3 builds | RnD-SelfTest | Being fired | 20 of 20, and it confirmed end dates were wrong after firing. Fixed, then 26 of 26 (Keep) and 27 of 27 (Restart on deadline day) |
| 2026-11-29 | 0.5.3 builds | RnD-SelfTest | Battery gun shots and resting heights (`arrivals`) | 15 of 20: battery guns got the wrong number of shots. Fixed, then 25 of 25 |
| 2026-11-29 | 0.5.3 | RnD-SelfTest | Full self-test on the release build | 160 of 160 |
| 2026-11-29 to 2026-11-30 | 0.5.3 | Pegasus in a Jar's tests; Firing & Team Wipe Patcher's test packs (with Lategame Upgrades 3.14.3 and other mods) | Those mods' own self-tests with Company R&D installed, including its four settings for being fired | Passed (pegasus 87 of 87 and 91 of 91; the patcher 64 of 64) |

### Not tested
- **Anything with two or more players**, including `Scope` set to `Global`, `GlobalPriceMultiplier`, a client buying from `CRD STORE`, a client packing up traps, and the host's settings reaching a client over a real connection.
- **Real key presses** for picking up traps, using kits and handing in robots (the test sends those requests itself).
- **A real quota deadline** played through (the test uses the mod's own timer), and a new save in a used slot.
- **Monsters that walk or look** reacting to Hushed Steps, Low Profile, the Spore Bomb, Shade Cloak, Stasis Mine, Slime Trap and Music Box Decoy; Featherfall, Plating, Wayfinder, Fog Vision and Float Vest in real play.
- **Looks and feel** of the new models in hand and on other players, and the effects list on screen.
- **Upgrade level 11 and above** against the wiki.
- **0.5.4's LethalConfig menu** in the game.

## Building
- **Mod:** .NET SDK 8. In `src/CompanyRnD`, run `dotnet build -c Release`. It builds against your Lethal Company install and a BepInEx profile with LethalLib; the paths are at the top of `CompanyRnD.csproj`.
- **Models:** Blender 4.4 and Unity **2022.3.62f2** (the game's exact version).
  - The Unity-ready models are in `unity-assets/`.
  - `unity-project/Assets/Editor/BundleBuilder.cs` builds them into the `companyrnd` asset bundle headlessly.
  - The original downloads are in [`model-sources/`](model-sources/README.md), each with its source and licence. The scripts in `tools/` make `unity-assets/` from them:
    - Robot: [Robot M.A.N.U.L. on Sketchfab](https://sketchfab.com/3d-models/robot-manul-9e95bc80bfa643d8b890cfa4f83e8b3d)
    - Bench: [Metal Table on Sketchfab](https://sketchfab.com/3d-models/metal-table-fbx-1k-10mb-f14cee677b8449dabb1b3cdd887afed1)
  - The robot's animations and the curled-up broken robot are posed by script in `tools/blender_robot_anim.py`.
  - Gear and scrap props are made with `tools/blender_bake_prop.py`: one mesh, a small triangle budget and one small texture each. `tools/glb_old_colours.py` first fixes the colours in some older .glb files; `tools/recolour_prop.py` makes a texture pale so it can be tinted in game.
  - `sh tools/build_all.sh` does everything: props into Unity, the bundle, then the mod. Unity Hub has to be running (it holds the licence). The build won't install into the profile while the game is running.

## Licence
- **Code** (everything in `src/`, `tools/` and `unity-project/Assets/Editor/`): **GPL-3.0**, see [LICENSE](LICENSE).
- **3D models and textures** (`unity-assets/` and the originals in `model-sources/`) are **not GPL**. The originals are included so anyone can change and rebuild them. Each `unity-assets/` folder has its own `LICENSE.md`, each original has a `source.txt`, and there are credits in [CREDITS.md](CREDITS.md):
  - Robot and broken robot: CC BY 4.0, by Andrei Milin
  - Bench: CC BY 4.0, by Combinators
  - Gear and scrap props (`unity-assets/Props/`): CC0 (Quaternius, FlakDeau, GualtierisGG, Kenney, CreativeTrio), the Ceiling Hook's grapple gun, CC BY 4.0, by Shaz, 14 more CC BY 4.0 models, and the Arc Rifle, **CC BY-NC 4.0** (noncommercial only) (artists in CREDITS.md)

  Because the bench is NonCommercial, this mod is and will stay **free**.

<details>
<summary>Every test run (42)</summary>

| Date | Mod version | Game | Players | Other mods installed | What was done | Result |
|---|---|---|---|---|---|---|
| 2026-11-27 | 0.1 to 0.2 (before release) | v81 | 1 | Dev test profile, with More Company | Four sessions played by hand, mostly on the Company moon and one on a moon; the mod's `[RNDTEST]` log lines were read afterwards | Research, storage, dropship, furniture, most gear and weapons worked. Found: the mod's stuns were ignored (fixed), and monsters can't walk on the Company moon |
| 2026-11-27 | 0.3.0 build | v81 | 1 | Dev test profile | First automated self-test (20 checks) | Found that a robot repair could stop research finishing that day; fixed in 0.3.1 |
| 2026-11-27 | 0.3.1 to 0.3.2 builds | v81 | 1 | RnD-SelfTest (none) | Self-test with a moon leg on Experimentation; several runs, exact count not recorded | Early runs hung on every moon landing because of how the test hosted (a test fault, fixed); last run 47 of 47 |
| 2026-11-28 | 0.4.0 | v81 | 1 | RnD-SelfTest (none) | Self-test with per-item settings | 62 of 62 |
| 2026-11-28 | 0.4.1 build (became 0.5.0) | v81 | 1 | RnD-SelfTest (none) | Self-test, plus old settings carried over | 62 of 62 |
| 2026-11-28 | 0.5.0 build | v81 | 1 | RnD-ScrapTest: Boom_Scraps, HSRScrapLIB, UsualScrap, ReindogAndFriends and their dependencies | Self-test with 255 kinds of scrap (186 modded) | 62 of 63; one scrap mod patch failed (fixed) |
| 2026-11-28 | 0.5.0 build | v81 | 1 | Test profile | Self-test with robot repair and trap pickup | 93 of 95: packed-up traps weren't found, because the mod's items were hidden from the game's own searches (fixed) |
| 2026-11-28 | 0.5.0 | v81 | 1 | RnD-SelfTest (none) | Self-test with robot repair, ship save and load, storage, trap pickup | 107 of 107 |
| 2026-11-28 | 0.5.1 build | v81 | 1 | RnD-SelfTest (none) | Self-test with `CRD STORE`, kits, effects list | 118 of 118 |
| 2026-11-28 | 0.5.1 build | v81 | 1 | RnD-SelfTest (none) | Self-test with the new models (run 1 of 3) | 132 of 132 |
| 2026-11-28 | 0.5.1 build | v81 | 1 | RnD-SelfTest (none) | Self-test with the new models (run 2 of 3) | 135 of 135 |
| 2026-11-28 | 0.5.1 build | v81 | 1 | RnD-SelfTest (none) | Self-test with the new models (run 3 of 3) | 146 of 147: the Flare Pack couldn't be picked up off the floor (fixed) |
| 2026-11-28 | 0.5.1 build | v81 | 1 | RnD-SelfTest (none) | Self-test with replacement models | 152 of 152 |
| 2026-11-28 | 0.5.1 build | v81 | 1 | RnD-SelfTest (none) | Self-test with a broken robot on every moon and the scrap totals fix | 155 of 155 |
| 2026-11-28 | 0.5.1 | v81 | 1 | RnD-SelfTest (none) | Self-test with `Scope` and `GlobalPriceMultiplier` | 160 of 160 |
| 2026-11-28 | 0.5.2 | v81 | 1 | Crew Expendable 0.1.0 (CE-SelfTest-RnD) | Crew Expendable's self-test using `CompanyRnD.Api` | 81 of 81 |
| 2026-11-28 | 0.5.2 | v81 | 1 | Crew Expendable 0.1.0 (CE-SelfTest-RnD) | The same, with gear choosing | 83 of 83 |
| 2026-11-28 | 0.5.2 | v81 | 1 | Copy of a 171-plugin modpack, with Crew Expendable and Suit Tailor | Crew Expendable's full-pack test on Experimentation | 60 of 63; the failures were Crew Expendable's and other mods', not Company R&D's |
| 2026-11-28 | 0.5.2 | v81 | 1 | The same pack | Crew Expendable's full-pack retest | 63 of 64; the failure was another mod's items |
| 2026-11-29 | 0.5.3 build | v81 | 1 | Pegasus in a Jar | Pegasus test 4: pegasus checks, then the new bench at the Company | 77 of 77 |
| 2026-11-29 | 0.5.3 build | v81 | 1 | RnD-SelfTest (none) | Wiki run 1: item pictures and the game's numbers | 4 of 4 checks; the numbers matched the wiki up to level 10 except 4 real gaps (wiki fixed); found see-through Turret SMG and Disarmed turret models |
| 2026-11-29 | 0.5.3 build | v81 | 1 | RnD-SelfTest (none) | Wiki run 2: pictures retaken, level 11 | Numbers matched, including level 11 |
| 2026-11-29 | 0.5.3 build | v81 | 1 | RnD-SelfTest (none) | Wiki run 3: stored items | Stopped by low memory; showed Flare Packs spawning partly buried |
| 2026-11-29 | 0.5.3 build | v81 | 1 | RnD-SelfTest (none) | Wiki run 4: stored items over two trips, turret models | 18 of 18; turret models visible |
| 2026-11-29 | 0.5.3 build | v81 | 1 | Pegasus in a Jar | Pegasus wiki run with Company R&D | 82 of 84; both failures were the pegasus's |
| 2026-11-29 | 0.5.3 build | v81 | 1 | RnD-SelfTest (none) | Run 6 (`wikiplay`): gear in use, terminal pages, Flare Pack fix, scrap on 7 landings | 27 of 27 |
| 2026-11-29 | 0.5.3 build | v81 | 1 | Pegasus in a Jar | Run 7: pegasus test with Company R&D | 84 of 84 |
| 2026-11-29 | 0.5.3 build | v81 | 1 | RnD-SelfTest (none) | Run 14: full self-test with all the day's fixes | 160 of 160 |
| 2026-11-29 | 0.5.3 build | v81 | 1 | Pegasus in a Jar | Run 15: pegasus test with Company R&D | 87 of 87 |
| 2026-11-29 | 0.5.3 build | v81 | 1 | RnD-SelfTest (none) | Runs 16 to 19: stored items after a real crash and after quitting, each followed by a load check | All passed: nothing lost or doubled |
| 2026-11-29 | 0.5.3 build | v81 | 1 | RnD-SelfTest (none) | Run 20: being fired | 20 of 20; confirmed end dates stayed wrong after firing |
| 2026-11-29 | 0.5.3 build | v81 | 1 | RnD-SelfTest (none) | Runs 22 and 23: the end-date fix (Keep, then Restart on deadline day) | 26 of 26 and 27 of 27 |
| 2026-11-29 | 0.5.3 build | v81 | 1 | RnD-SelfTest (none) | Run 30: full self-test with the end-date fix | 160 of 160 |
| 2026-11-29 | 0.5.3 build | v81 | 1 | RnD-SelfTest (none) | Run 32 (`arrivals`): battery gun shots, resting heights | 15 of 20: battery guns had the wrong number of shots (fixed); the test's dropship order was wrong |
| 2026-11-29 | 0.5.3 build | v81 | 1 | RnD-SelfTest (none) | Run 33 (`arrivals`) with the fixes | 25 of 25 |
| 2026-11-29 | 0.5.3 build | v81 | 1 | Pegasus in a Jar | Run 39: pegasus test with Company R&D | 90 of 92; both failures were in the pegasus test |
| 2026-11-29 | 0.5.3 build | v81 | 1 | Pegasus in a Jar | Run 40: the same, test fixed | 91 of 91 |
| 2026-11-29 | 0.5.3 build | v81 | 1 | Pegasus in a Jar | Run 49: the same, on pegasus's final build | 91 of 91 |
| 2026-11-29 | 0.5.3 | v81 | 1 | RnD-SelfTest (none) | Run 57: full self-test on the release build | 160 of 160 |
| 2026-11-30 | 0.5.2 | v81 | 1 | Firing & Team Wipe Patcher, Lategame Upgrades and other mods (FTWP-All) | Patcher run 34: Company R&D's four settings for being fired | 64 of 64 |
| 2026-11-30 | 0.5.3 | v81 | 1 | Firing & Team Wipe Patcher and other mods (a patcher test pack) | Patcher runs 48 and 49: team wipe and being fired | 88 of 88 and 164 of 164 |
| 2026-11-30 | 0.5.3 | v81 | 1 | Firing & Team Wipe Patcher, Lategame Upgrades 3.14.3 and other mods | Patcher run 54: Company R&D's settings for being fired | 64 of 64 |

</details>
