# Terminal commands

> **Spoilers:** this page explains how everything works.

![The ship's terminal showing part of this mod's list of pages](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/terminal-rnd.jpg)

*Part of the list of pages from `CRD`. Taken in the game (v81).*

Use these on the ship's terminal. Capital letters don't matter. `CRD` is the word for every page. `RND`, the old word, still works the same way, so `RND STATUS` and `CRD STATUS` are the same. `CRD STORE`, `CRD SCRAP` and `CRD` are also listed under the game's `HELP`.

| Command | What it does |
|---|---|
| `CRD STORE` | Shows what you can buy, with prices, your credits and how many ordered items are on the way |
| `CRD STORE <name> <amount>` | Orders gear |
| `CRD SCRAP` | Lists scrap you can buy for research, with prices. Which scrap is listed is the `[Scrap store] Listed` setting. See [Buying and making gear](Buying-and-Making-Gear.md). |
| `CRD SCRAP <name> <amount>` | Orders scrap. It comes by dropship the next time you land at the Company. |
| `CONFIRM` or `DENY` | Answers when you've placed an order |
| `CRD` | Lists these pages |
| `CRD STATUS` | Shows what each robot is doing, and which gear is ready to take |
| `CRD PROJECTS` | Shows the research projects by what they improve: offense, defense and gear. `CRD PROJECTS OFFENSE` lists one kind a page at a time, `CRD PROJECTS NOW` only what your scrap can research now, and `CRD PROJECTS <name>` the scrap that improves each stat. |
| `CRD PICK <name>` | Changes the project on a bench, the day its scrap goes down (the same as [R] at the bench) |
| `CRD UNLOCKED` | Shows unlocked gear and upgraded vanilla items, and what they do now. For unlocked gear, it also shows the price, how many are ready, and progress to the next effect level. |
| `CRD ITEMS` | Shows what discovered scrap researches into, and up to three moons where it's found |
| `CRD MOONS` | Shows the research scrap on each moon |
| `CRD CODEX` | Lists the notes you can read |
| `CRD CODEX <name>` | Shows one note and what that gear is researched from |
| `CRD COLLECTION` | Lists the creatures, and ticks those you've put on a bench as a specimen or sample |

You can only order things from the store. The other pages just show information. To start research or make gear, go to a bench at the Company. See [Research](Research.md).

[Messages and tips](Messages-and-Tips.md) explains the messages these pages can show.

## Ordering gear
![The ship's terminal showing the start of the Company R&D store](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/terminal-store.jpg)

*The start of `CRD STORE`, with every item unlocked. Taken in the game (v81).*

**Example:** once you've unlocked the Flare Pack, type `CRD STORE flare 3` to order three.

- You can order 1 to 10 at a time. If you leave out the amount, you order 1.
- Spaces and punctuation in the name don't matter.
- The mod looks for an exact name first. If there isn't one, it looks for names that **start** with what you typed, then names that **contain** it. If it finds more than one, it asks you which you want.
- You can shorten `CONFIRM` and `DENY`, even to `C` and `D`. If you type something else, the order is dropped.
- The amount is the number of **purchases**. Yield upgrades give you extra items with each one. A Company Shotgun also comes with shells.

See [Buying and making gear](Buying-and-Making-Gear.md) for prices and delivery.

## Discovering scrap
By default, `CRD ITEMS` and `CRD MOONS` only name an item after someone has put it **on a bench** in this save. Holding it there isn't enough. You can put it down and take it straight back, and it still counts. It stays discovered for the rest of the save.

`CRD ITEMS` also says how many items are left to discover. This only counts items named in a recipe. Other scrap is added to the page after you've put it on a bench.

If you turn on `Spoilers` in [Settings](Settings.md), you'll see everything:
- every named item and tag on `CRD ITEMS`
- all the research scrap on `CRD MOONS`
- every creature's name on `CRD COLLECTION`
- every note on `CRD CODEX`

This only changes what **you** see. When it's off, the codex only includes robot repair and gear you've unlocked. It doesn't include vanilla upgrades.

## Moon percentages
On `CRD MOONS`, each percentage is that item's share of the moon's scrap list:

**item's spawn weight / total spawn weight for that moon x 100**

It isn't the chance of finding at least one. It doesn't include the extra Broken robot that the mod can add either. See [Robots](Robots.md).

The numbers come from the lists in your game, so they include modded moons and scrap. For each moon, it names up to five discovered items, with the biggest shares first. It also counts the ones you haven't discovered.

## Debug commands
**For testing only:** if `Commands` is on in the `Debug` section of [Settings](Settings.md), the host can type `crd help` in chat to list the test commands.
