# What you keep and lose

> **Spoilers:** this page explains how everything works.

This page uses the default settings. It was written from the mod's code. Automatic tests have checked stored items after a crash and after quitting (see *Quitting or crashing at the Company*). **The rest hasn't been confirmed by playing.** The two *quit* and *crash* columns are the least certain, because they also depend on when the game saves.

## How saving works
There are two sets of saved data, and they don't always save at the same time:
1. **The mod's research file:** this has your research, robots, projects, finished gear, effects, furniture spots and discovered scrap. The host's game saves it **straight away** after most changes.
2. **The game's own save:** this has your credits, quota and the items in the ship. The game saves it when it normally would. A note in the mod's code says credits are only saved in orbit.

**They can get out of step** if the game closes between the two saves. For example, the research file might say you used some scrap or a kit, while the game's save still has that item. We haven't confirmed what happens in each case. The safest way to stop playing is to go into orbit, wait for the game to save, then quit.

Two things are different:
- **Orders** are only saved in orbit, at the same time as the game.
- **Items left at the Company** have their own rules. See *Quitting or crashing at the Company*, below.

## The table
- **Kept:** this doesn't change it.
- **Game's rules:** the mod doesn't change this, so the game's own rules apply. We haven't listed those unless the mod's code or notes confirm them.
- **\*** means the mod saved its part, but it could be out of step with the game's save.
- *Whole crew dies* and *Left behind* are about the ship leaving a moon. If the ship goes through its normal takeoff, one-moon effects count down. We haven't confirmed that it does this every time.

| | You die | Whole crew dies | Left behind | Quota met | Fired | Quit and come back | Crash | Save deleted |
|---|---|---|---|---|---|---|---|---|
| **Research and levels** | Kept | Kept | Kept | Kept | Kept. Lost if `KeepUpgrades` is off | Kept\* | Kept\* | Deleted |
| **Projects in progress** | Kept | Kept | Kept | They finish when the deadline day starts | `ResearchInProgress` decides: `Keep`, `Restart` or `Delete`. See below | Kept\* | Kept\* | Deleted |
| **Scrap on a bench** | It's part of its project | It's part of its project | It's part of its project | It's used up when the project finishes | Kept with its project. Lost with `Delete` | Kept with its project\* | Kept with its project\* | Deleted |
| **Gear being made** | Kept | Kept | Kept | The batch finishes when the deadline day starts, then another one starts | Kept, but may finish late. See below | Kept\* | Kept\* | Deleted |
| **Finished gear still on a bench** | Kept | Kept | Kept | Kept | Kept. If `KeepUpgrades` is off, unlock the gear again before you take it | Kept\* | Kept\* | Deleted |
| **Orders waiting for a dropship** | Kept | Kept | Kept | Kept | Cancelled | Back to the game's last save in orbit | Back to the game's last save in orbit | Deleted |
| **Gear on the dropship** | Kept until the dropship leaves | Lost when the dropship leaves | Lost when the dropship leaves | Doesn't change it | Lost | Not saved as being on the dropship. Its order goes back to the game's last save in orbit | Same as quitting | Deleted |
| **Wearable effects: one moon** | Kept | Count down when the ship leaves | Count down when the ship leaves. It doesn't matter who was left behind | Kept | Kept. Removed if `KeepGear` is off | Kept\* | Kept\* | Deleted |
| **Wearable effects: quotas** | Kept | Kept | Kept | End when their last deadline day starts | Kept, but may last longer. See below. Removed if `KeepGear` is off | Kept\* | Kept\* | Deleted |
| **Wearable effects: permanent** | Kept | Kept | Kept | Kept | Kept. Removed if `KeepGear` is off | Kept\* | Kept\* | Deleted |
| **Timed effects and placed things** | See below | Placed things disappear in orbit | Placed things disappear in orbit | Doesn't change them | Not saved | Lost | Lost | Not saved |
| **Gear you're holding** | Game's rules | Game's rules | Game's rules | Game's rules | Game's rules | Game's rules | Game's rules | Game's rules |
| **Gear in the ship** | Game's rules | Game's rules | Game's rules | Game's rules | Game's rules | Game's rules. Uses left are saved with the item. Waits and Relay Beacon spots aren't | Game's rules | Game's rules |
| **Gear left on a moon** | Game's rules | Lost, as usual in the game | Lost, as usual in the game | Doesn't change it | Doesn't change it | Game's rules | Game's rules | Doesn't change it |
| **Items left at the Company** | Kept if they're outside the ship when it leaves | Kept, if the game clears the Company's items in its usual way | Kept if they're outside the ship when it leaves | Kept | Kept. Lost if `KeepScrap` is off | After 0.5.2, back to the last save in orbit. 0.5.2 can lose or double some. See below | After 0.5.2, back to the last save in orbit. **In 0.5.2, you could lose them all.** See below | Deleted |
| **Specimens and samples (the items)** | Game's rules | Game's rules | Game's rules | Game's rules | Game's rules. If they're stored at the Company, use that row | Game's rules | Game's rules | Game's rules |
| **Your collection** | Kept | Kept | Kept | Kept | Kept | Kept\* | Kept\* | Deleted |
| **Robots, their names, colours and places** | Kept | Kept | Kept | Kept | Kept, whatever the settings | Kept\* | Kept\* | Deleted. A new save can use the same place for its first station |
| **Discovered scrap** | Kept | Kept | Kept | Kept | Kept, whatever the settings | Kept\* | Kept\* | Deleted |
| **Furniture placed at the Company: its spot** | Kept | Kept | Kept | Kept | Kept by the mod. See below | Kept\* | Kept\* | Deleted |

*Deleted* means deleting the save in the game's menu while this mod is installed. If you delete it without the mod, see [Problems and fixes](Problems-and-Fixes.md). The mod's notes say its carried items follow the game's normal rules: items in the ship are saved, and items left behind on a moon are lost. The Company is the exception.

## Quitting or crashing at the Company
**This changes in the version after 0.5.2.** Check your version in your mod manager.

**In 0.5.2, you could lose everything stored there.** After putting your stored items back, the mod emptied its saved list. If the game crashed before the list was saved again, everything stored there could be lost. Quitting during a visit could also lose or double items that were moved between the ship and the Company. If you have 0.5.2, **leave the Company and wait for the game to save in orbit before you quit**. If an item matters to you, keep it in the ship.

**After 0.5.2, both lists are saved around the same time:**
1. When the ship leaves, the mod makes a new list of the items left outside.
2. It saves that list in orbit, when the game saves the items in the ship.
3. When you come back, your stored items are put back. The saved list is **kept** until the mod saves the next one.

If you quit or crash during a visit, stored items and items in the ship should go back to the last save in orbit. **You lose what you did with those items since then,** but moving them between the ship and the Company shouldn't lose or double them. Research and other changes save at different times (see *How saving works*, above), so they can still be out of step. The game's save and the mod's file are written one after the other, so a crash between them could still make them different.

**We tested this with one player** (a build after 0.5.2, v81). With two items stored at the Company and one in the ship, we swapped one stored item with the one in the ship. Then we ended the game in two ways and loaded the save again:

| How the game ended | After loading |
|---|---|
| **It really crashed** | Everything was back where it was at the last save in orbit, with **nothing lost or doubled**. The gear in the ship still had its 2 uses |
| **We quit, using the same code as the game's menu** | The same |

Both times, the saved list was still right after visiting the Company and leaving again. **We haven't tested** a crash at the moment the game and the mod are saving, or multiplayer.

## When you get fired
**We tested this with one player and the default settings** (a build after 0.5.2, v81). We used the game's own way to eject the crew, which runs the same sequence as being fired. With 5 quotas met, we had a project, a robot making gear and a quota effect, all due at the next deadline:

| What | After being fired |
|---|---|
| Items stored at the Company | **Kept**, with one of each |
| The item in the ship | Lost |
| Quotas met | Back to **0** |
| The end dates of the project, the robot's job and the effect | **Still 5.** They won't end until you've met 5 more quotas and reached the next deadline day |

This is a known problem, and it isn't fixed yet. The sections below explain it. We haven't tested `Restart`, `Delete` or the other settings for being fired.

### Why a project can finish very late
Finish dates are stored as a number of quotas met. The game sets this number back to 0 when you're fired. With `ResearchInProgress` on `Keep`, the mod doesn't change the project's finish date.

**Example:** you've met 5 quotas, and the project is due on the next deadline day. You're fired, so the number goes back to 0. Now you need to meet 5 quotas again before you reach the deadline day when it finishes. `Restart` makes it finish on your first deadline day instead. `Delete` removes the project and its scrap.

**Gear being made has the same problem,** even with `Restart` or `Delete`. To fix it, stop the robot at its bench, then start making the gear again.

### Why an effect can last too long
Effects that last for quotas use the same numbers. If `KeepGear` is on, the mod doesn't change their end dates, so they can last for many more quotas. One-moon and permanent effects don't have this problem.

### Furniture
The mod remembers where furniture was placed outside at the Company, even after you're fired. If you get the same piece again, **it might be hidden in the ship and appear at its old spot at the Company**. We haven't confirmed whether this happens. If it does, use build mode to move it back into the ship while you're at the Company.

## When each effect ends
| Effect | When it ends |
|---|---|
| Wearable gear: one moon | When the ship leaves the next moon, or the one you're on now. Leaving the Company doesn't count. |
| Wearable gear: quotas | When the last deadline day it counts starts. If you turn it on before a deadline day, that day is the first one counted. If you turn it on *on* a deadline day, the next quota's deadline day is the first one. |
| Wearable gear: permanent | It doesn't end by itself. With `KeepGear` off, getting fired removes it. |
| [Stim Shot](Item-Stim-Shot.md) | After its seconds, or when you die |
| [Shade Cloak](Item-Shade-Cloak.md) | After its seconds. If you use another one, its timer starts again. Dying doesn't stop the timer. |
| [LIDAR Pulse](Item-LIDAR-Pulse.md) dots | After their seconds, even if you die |
| [Trap Jammer](Item-Trap-Jammer.md) | Traps switch back on after its seconds, unless they've been packed up or removed. Your death doesn't stop it. |
| [Flare Pack](Item-Flare-Pack.md) light | After its seconds. The mod doesn't end it early. |
| [Spore Bomb](Item-Spore-Bomb.md) cloud, [Slime Trap](Item-Slime-Trap.md) puddle and [Music Box Decoy](Item-Music-Box-Decoy.md) | After their seconds, or when the ship goes into orbit. You can die without ending them. |
| [Stasis Mine](Item-Stasis-Mine.md) | When it stuns an enemy, after 600 seconds, or when the ship goes into orbit |
| [Shrink Ray](Item-Shrink-Ray.md) | After its seconds, or when the enemy dies. Another hit starts its timer again. |
| [Freeze Ray](Item-Freeze-Ray.md) chill | 6 seconds after the last hit, or when the enemy freezes or dies |
| [Freeze Ray](Item-Freeze-Ray.md) freeze | After its seconds |

If you die, the effects list is cleared. This only clears the timers for your Stim Shot, Trap Jammer and LIDAR Pulse **in the list**. The Trap Jammer and the LIDAR dots keep going until their real time is up. When the host turns an item off, its wearable effect stops, but comes back if it's turned on again while time is left. Timed effects that have already started aren't stopped, though the list can change.

## Protect your save
See [Problems and fixes](Problems-and-Fixes.md) for how to back up the game's save and the research file together. If the research file can't be read, the mod starts with a new one. **It can then save over the old file, so close the game and make a copy of the old file straight away.**
