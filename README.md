# Company R&D

A Lethal Company mod that turns the Company moon into a research base. Bring scrap back from the moons, hand it to a research robot at its bench, and unlock gear you can't get anywhere else. Research takes real quotas of time, so every visit to the Company becomes a checkpoint, and finding a particular piece of scrap actually matters.

> **Status: early development (0.2).** It's playable but rough. Placeholder menus, only two pieces of gear so far.

## How it plays
- **Research robots** stand at narrow benches on the Company moon. Hold a piece of scrap at a bench, pick a project, and the robot works on it until the next **100% buying day** (the quota deadline).
- **The scrap is the cost.** There's no credit fee: you give up the scrap instead of selling it. If you change your mind, pick it back up off the bench before you leave that day.
- **Gear** you've researched is bought for yourself at the bench with ship credits.
- **Researching the same thing again** improves its **effect** or its **duration** (one moon → one quota → several quotas → permanent). Each step needs more copies of the scrap: 1, 2, 4, 8…
- **Stations can be moved:** move a robot and its bench together anywhere on the Company moon.
- **Multiplayer:** the host decides. Everyone in the lobby needs the mod.

### Broken robots
Broken robots are new scrap: curled-up robots found on moons, in a random colour. They're heavy and carried two-handed. Research one at a bench (**Repair into a new robot**) and by the deadline it's another research robot, in the same colour.

### Gear in 0.2
| Gear | Effect | Researched from |
|---|---|---|
| Featherfall | Less fall damage | Hairdryer, or anything tagged `air` |
| Plating | Less damage taken | Metal sheet, Stop sign, Yield sign, or anything tagged `metal` |

The full design (specimens, weapons, recall beacons, more robots, and more) is in [TECH-TREE.md](TECH-TREE.md). How the interface should look is in [STYLEBOOK.md](STYLEBOOK.md).

## Terminal
Type **`RND`** on the ship terminal (it's listed under `HELP`). The terminal pages are read-only; research starts at a bench on the Company moon.
| Command | Shows |
|---|---|
| `RND` | The list of Company R&D pages |
| `RND STATUS` | Your robots and what each is researching |
| `RND UNLOCKED` | Gear you've researched, with its level, duration and price |
| `RND ITEMS` | Which scrap researches into what: only scrap you've found, unless `Spoilers = true` in the config |

## Debug commands (for testing)
Turn them on in the config: `[Debug] Commands = true`. Only the host can use them. Press **/** to open chat and type:
| Command | Does |
|---|---|
| `crd test` | Puts test scrap (Hairdryer, Stop sign, Metal sheet, Yield sign) in the ship, then flies to the Company and lands. Start in orbit. |
| `crd scrap` | Just the test scrap |
| `crd brokenbot [n]` | Puts broken robot scrap in the ship (1 by default) |
| `crd company` | Just fly to the Company and land |
| `crd finish` | Finish all research in progress now |
| `crd credits <n>` | Set ship credits |
| `crd robot` | Add another robot in a random colour |
| `crd lineup` | Add one robot in every colour, in a row |
| `crd paint <colour> [station]` | Recolour a robot (`crd paint` alone lists the colours) |
| `crd here [station]` | Move a station to where you're standing, facing where you look |
| `crd where` | Distance to each station; details go in the log |
| `crd help` | List the commands in game |

## Modded scrap
Other mods can make their scrap researchable by shipping a `CompanyRnD.json` anywhere in their plugin folder:
```json
{ "items": { "Golden Spoon": ["metal"], "Leaf Blower": ["air", "noisy"] } }
```
Players can also add tags in the config (`ExtraTags`), and the mod guesses tags from item names when nothing else covers an item.

## Config
`BepInEx/config/isabel.companyrnd.cfg` has these settings:
- what survives getting fired (gear, scrap, upgrades, cosmetics, research in progress)
- whether anyone or only the host can manage research
- the cost curve
- the price multiplier
- spoilers
- extra tags for modded scrap

## Building
- **Mod:** .NET SDK 8. In `src/CompanyRnD`, run `dotnet build -c Release`. It builds against your Lethal Company install and a BepInEx profile; the paths are at the top of `CompanyRnD.csproj`.
- **Models:** Blender 4.4 and Unity **2022.3.62f2** (the game's exact version). The Unity-ready models are in `unity-assets/`. `unity-project/Assets/Editor/BundleBuilder.cs` builds them into the `companyrnd` asset bundle headlessly. The scripts in `tools/` rebuild `unity-assets/` from the original downloads:
  - Robot: [Robot M.A.N.U.L. on Sketchfab](https://sketchfab.com/3d-models/robot-manul-9e95bc80bfa643d8b890cfa4f83e8b3d)
  - Bench: [Tool Table on Sketchfab](https://sketchfab.com/3d-models/tool-table-d0f262cd5b4f440fa3db4e5ab4595902)

## Licence
- **Code** (everything in `src/`, `tools/` and `unity-project/Assets/Editor/`): **GPL-3.0**, see [LICENSE](LICENSE).
- **3D models and textures** (`unity-assets/`) are **not GPL**. Each folder has its own `LICENSE.md`, and there are credits in [CREDITS.md](CREDITS.md):
  - Robot: CC BY 4.0, by Andrei Milin
  - Bench: CC BY-NC-SA 4.0, by Percy

  Because the bench is NonCommercial, this mod is and will stay **free**.
