# Planning your research

> **Spoilers:** this page explains how everything works.

This page is about planning over several quotas. The numbers use the default settings and the game's own scrap, with no other mods. [Research](Research.md) covers the basics, and [Glossary](Glossary.md) explains the words.

## What opens what
Most gear doesn't need anything else first. This table only shows gear that does. Its counts assume you can get every item when you need it.

| To unlock | You need first | Shortest way | Fewest pieces | Fewest deadline days |
|---|---|---|---|---|
| [Relay Beacon](Item-Relay-Beacon.md) | [Recall Beacon](Item-Recall-Beacon.md) | Unlock [Recall Beacon](Item-Recall-Beacon.md), then [Relay Beacon](Item-Relay-Beacon.md). | 2 | 2 |
| [Frag Grenade](Item-Frag-Grenade.md) | [Portable Mine](Item-Portable-Mine.md) | Unlock [Portable Mine](Item-Portable-Mine.md), then [Frag Grenade](Item-Frag-Grenade.md). | 2 | 2 |
| [Shrink Ray](Item-Shrink-Ray.md) | [Arc Rifle](Item-Arc-Rifle.md) | Unlock [Arc Rifle](Item-Arc-Rifle.md), then [Shrink Ray](Item-Shrink-Ray.md). | 2 | 2 |
| [Freeze Ray](Item-Freeze-Ray.md) | [Arc Rifle](Item-Arc-Rifle.md) | Unlock [Arc Rifle](Item-Arc-Rifle.md), then [Freeze Ray](Item-Freeze-Ray.md). | 2 | 2 |
| [Hoarding Exoskeleton](Item-Hoarding-Exoskeleton.md) | [Specimen Jar](Item-Specimen-Jar.md) and [Hoarding bug specimen](Item-Hoarding-bug-specimen.md) | Unlock the [Specimen Jar](Item-Specimen-Jar.md), get one, then use it to get [Hoarding bug specimen](Item-Hoarding-bug-specimen.md). Research that to unlock [Hoarding Exoskeleton](Item-Hoarding-Exoskeleton.md). | 2 | 2 |
| [Spore Bomb](Item-Spore-Bomb.md) | [Specimen Jar](Item-Specimen-Jar.md) and [Spore lizard specimen](Item-Spore-lizard-specimen.md) | Unlock the [Specimen Jar](Item-Specimen-Jar.md), get one, then use it to get [Spore lizard specimen](Item-Spore-lizard-specimen.md). Research that to unlock [Spore Bomb](Item-Spore-Bomb.md). | 2 | 2 |
| [Slime Trap](Item-Slime-Trap.md) | [Specimen Jar](Item-Specimen-Jar.md) and [Hygrodere specimen](Item-Hygrodere-specimen.md) | Unlock the [Specimen Jar](Item-Specimen-Jar.md), get one, then use it to get [Hygrodere specimen](Item-Hygrodere-specimen.md). Research that to unlock [Slime Trap](Item-Slime-Trap.md). | 2 | 2 |
| [Ceiling Hook](Item-Ceiling-Hook.md) | [Specimen Jar](Item-Specimen-Jar.md) and [Snare flea specimen](Item-Snare-flea-specimen.md) | Unlock the [Specimen Jar](Item-Specimen-Jar.md), get one, then use it to get [Snare flea specimen](Item-Snare-flea-specimen.md). Research that to unlock [Ceiling Hook](Item-Ceiling-Hook.md). | 2 | 2 |
| [Shade Cloak](Item-Shade-Cloak.md) | [Specimen Jar](Item-Specimen-Jar.md) and [Bracken specimen](Item-Bracken-specimen.md) | Unlock the [Specimen Jar](Item-Specimen-Jar.md), get one, then use it to get [Bracken specimen](Item-Bracken-specimen.md). Research that to unlock [Shade Cloak](Item-Shade-Cloak.md). | 2 | 2 |
| [Stasis Mine](Item-Stasis-Mine.md) | [Specimen Jar](Item-Specimen-Jar.md) and [Coil-head specimen](Item-Coil-head-specimen.md) | Unlock the [Specimen Jar](Item-Specimen-Jar.md), get one, then use it to get [Coil-head specimen](Item-Coil-head-specimen.md). Research that to unlock [Stasis Mine](Item-Stasis-Mine.md). | 2 | 2 |
| [Music Box Decoy](Item-Music-Box-Decoy.md) | [Specimen Jar](Item-Specimen-Jar.md) and [Jester specimen](Item-Jester-specimen.md) | Unlock the [Specimen Jar](Item-Specimen-Jar.md), get one, then use it to get [Jester specimen](Item-Jester-specimen.md). Research that to unlock [Music Box Decoy](Item-Music-Box-Decoy.md). | 2 | 2 |

- **Specimens:** you need a [Specimen Jar](Item-Specimen-Jar.md) and the right creature. Until the jar is at effect level 3, small creatures have to be dead, stunned or shrunk. That doesn't have to come from the mod's gear, because killing one works too.
- **Trap items:** you don't need a Trap Jammer to get a [Disarmed turret](Item-Disarmed-turret.md) or [Disarmed landmine](Item-Disarmed-landmine.md). You can switch a trap off with its code on the ship's terminal. You don't need either item, because their recipes also accept other things.
- **The Arc Rifle only accepts an Apparatus.** You need a new Apparatus for its unlock and for every upgrade. You could also use one for the Shrink Ray or Freeze Ray, but each has other items that work.
- **Vanilla items** don't need unlocking.

## How time works
- Each robot can finish **one project per quota at most**, on the deadline day. With N robots, that's up to N projects. After the first unlock of a chain finishes, you can start the next.
- **If you start before the deadline day,** it finishes when that day starts. **If you start on the deadline day,** it finishes on the next quota's deadline day.
- You don't have to be at the Company when research finishes. You do have to go there to start the next project.
- Making gear uses the robot for the same amount of time. Its batches repeat until you stop them. Stopping only loses that robot's current batch.

### An example with two robots
| When | Robot A | Robot B |
|---|---|---|
| Quota 1, before the deadline day | Start unlocking the [Recall Beacon](Item-Recall-Beacon.md) | Start the first [Shovel](Item-Shovel.md) effect step |
| Quota 1's deadline day | The unlock is finished. Start unlocking the [Relay Beacon](Item-Relay-Beacon.md). | The step is finished, so the Shovel is at effect level 2. Start making Recall Beacons. |
| Quota 2, before the deadline day | Busy | Busy making a batch |
| Quota 2's deadline day | The Relay Beacon is unlocked. Start another project. | Take the Recall Beacons. The next batch starts by itself. Stop it if you want this robot to do research. |
| Quota 3's deadline day | That project finishes | The next batch, or the research, finishes |

Two things affect this:
- Robot A can only start the Relay Beacon after the Recall Beacon is unlocked, so it takes two deadline days.
- If a robot is idle partway through a quota, going to the Company **before** the deadline day means it can still finish a project that quota. If you wait until the deadline day, it can't.

## What paths cost
Each path has its own count. This table includes every step up to that level, but **not the unlock**. It assumes every robot has scrap for this path from the first day, and starts a project for each deadline day. If you can't visit the Company between deadline days, or a robot does something else, it takes longer.

| Path | Level | Pieces | Deadline days with 1 robot | Deadline days with 2 robots | Deadline days with 4 robots |
|---|---|---|---|---|---|
| Effect | 1 | 0 | 0 | 0 | 0 |
| Effect | 3 | 3 | 3 | 2 | 1 |
| Effect | 5 | 15 | 15 | 8 | 4 |
| Effect | 10 | 511 | 511 | 256 | 128 |
| Duration, yield or cooldown | 1 | 1 | 1 | 1 | 1 |
| Duration, yield or cooldown | 3 | 7 | 7 | 4 | 2 |
| Duration, yield or cooldown | 5 | 31 | 31 | 16 | 8 |
| Duration, yield or cooldown | 10 | 1,023 | 1,023 | 512 | 256 |

- **Add 1 piece and 1 deadline day for an unlock,** plus the same for each item you need to unlock first. Extra robots can't make this part faster, because each unlock has to finish before the next can start.
- If you upgrade several paths at once, add their pieces together before you divide by the number of robots, then round up.
- A path with a limit might not have all these levels.

### Each item's costs
"Unlock" is the number of pieces it takes to unlock that item itself. In the last column, a dash means the path ends before that level.

| Item | Unlock | Paths | Pieces to reach levels 1, 3, 5 and 10 |
|---|---|---|---|
| [Featherfall](Item-Featherfall.md) | 1 | Effect (up to level 5); Duration (up to level 11) | Effect: 0, 3, 15, -; Duration: 1, 7, 31, 1,023 |
| [Plating](Item-Plating.md) | 1 | Effect; Duration (up to level 11) | Effect: 0, 3, 15, 511; Duration: 1, 7, 31, 1,023 |
| [Hushed Steps](Item-Hushed-Steps.md) | 1 | Effect; Duration (up to level 11) | Effect: 0, 3, 15, 511; Duration: 1, 7, 31, 1,023 |
| [Low Profile](Item-Low-Profile.md) | 1 | Effect; Duration (up to level 11) | Effect: 0, 3, 15, 511; Duration: 1, 7, 31, 1,023 |
| [Headlamp](Item-Headlamp.md) | 1 | Effect; Duration (up to level 11) | Effect: 0, 3, 15, 511; Duration: 1, 7, 31, 1,023 |
| [Wayfinder](Item-Wayfinder.md) | 1 | Effect (up to level 3); Duration (up to level 11) | Effect: 0, 3, -, -; Duration: 1, 7, 31, 1,023 |
| [Fog Vision](Item-Fog-Vision.md) | 1 | Effect; Duration (up to level 11) | Effect: 0, 3, 15, 511; Duration: 1, 7, 31, 1,023 |
| [Hoarding Exoskeleton](Item-Hoarding-Exoskeleton.md) | 1 | Effect; Duration (up to level 11) | Effect: 0, 3, 15, 511; Duration: 1, 7, 31, 1,023 |
| [Float Vest](Item-Float-Vest.md) | 1 | Effect; Duration (up to level 11) | Effect: 0, 3, 15, 511; Duration: 1, 7, 31, 1,023 |
| [Recall Beacon](Item-Recall-Beacon.md) | 1 | Effect (up to level 2); Duration (up to level 11); Yield; Cooldown (up to level 7) | Effect: 0, -, -, -; Duration: 1, 7, 31, 1,023; Yield: 1, 7, 31, 1,023; Cooldown: 1, 7, 31, - |
| [Relay Beacon](Item-Relay-Beacon.md) | 1 | Effect (up to level 2); Duration (up to level 11); Yield; Cooldown (up to level 9) | Effect: 0, -, -, -; Duration: 1, 7, 31, 1,023; Yield: 1, 7, 31, 1,023; Cooldown: 1, 7, 31, - |
| [LIDAR Pulse](Item-LIDAR-Pulse.md) | 1 | Effect; Duration (up to level 11); Yield; Cooldown (up to level 8) | Effect: 0, 3, 15, 511; Duration: 1, 7, 31, 1,023; Yield: 1, 7, 31, 1,023; Cooldown: 1, 7, 31, - |
| [Trap Jammer](Item-Trap-Jammer.md) | 1 | Effect; Duration (up to level 11); Yield; Cooldown (up to level 7) | Effect: 0, 3, 15, 511; Duration: 1, 7, 31, 1,023; Yield: 1, 7, 31, 1,023; Cooldown: 1, 7, 31, - |
| [Scare Horn](Item-Scare-Horn.md) | 1 | Effect; Duration (up to level 11); Yield; Cooldown (up to level 7) | Effect: 0, 3, 15, 511; Duration: 1, 7, 31, 1,023; Yield: 1, 7, 31, 1,023; Cooldown: 1, 7, 31, - |
| [Stim Shot](Item-Stim-Shot.md) | 1 | Effect; Duration (up to level 11); Yield; Cooldown (up to level 7) | Effect: 0, 3, 15, 511; Duration: 1, 7, 31, 1,023; Yield: 1, 7, 31, 1,023; Cooldown: 1, 7, 31, - |
| [Flare Pack](Item-Flare-Pack.md) | 1 | Effect; Duration (up to level 11); Yield; Cooldown (up to level 7) | Effect: 0, 3, 15, 511; Duration: 1, 7, 31, 1,023; Yield: 1, 7, 31, 1,023; Cooldown: 1, 7, 31, - |
| [Specimen Jar](Item-Specimen-Jar.md) | 1 | Effect; Duration (up to level 11); Yield; Cooldown (up to level 2) | Effect: 0, 3, 15, 511; Duration: 1, 7, 31, 1,023; Yield: 1, 7, 31, 1,023; Cooldown: 1, -, -, - |
| [Spore Bomb](Item-Spore-Bomb.md) | 1 | Effect; Duration (up to level 11); Yield; Cooldown (up to level 9) | Effect: 0, 3, 15, 511; Duration: 1, 7, 31, 1,023; Yield: 1, 7, 31, 1,023; Cooldown: 1, 7, 31, - |
| [Slime Trap](Item-Slime-Trap.md) | 1 | Effect; Duration (up to level 11); Yield; Cooldown (up to level 7) | Effect: 0, 3, 15, 511; Duration: 1, 7, 31, 1,023; Yield: 1, 7, 31, 1,023; Cooldown: 1, 7, 31, - |
| [Ceiling Hook](Item-Ceiling-Hook.md) | 1 | Effect; Duration (up to level 11); Yield; Cooldown (up to level 5) | Effect: 0, 3, 15, 511; Duration: 1, 7, 31, 1,023; Yield: 1, 7, 31, 1,023; Cooldown: 1, 7, 31, - |
| [Shade Cloak](Item-Shade-Cloak.md) | 1 | Effect; Duration (up to level 11); Yield; Cooldown (up to level 10) | Effect: 0, 3, 15, 511; Duration: 1, 7, 31, 1,023; Yield: 1, 7, 31, 1,023; Cooldown: 1, 7, 31, 1,023 |
| [Stasis Mine](Item-Stasis-Mine.md) | 1 | Effect; Duration (up to level 11); Yield; Cooldown (up to level 5) | Effect: 0, 3, 15, 511; Duration: 1, 7, 31, 1,023; Yield: 1, 7, 31, 1,023; Cooldown: 1, 7, 31, - |
| [Music Box Decoy](Item-Music-Box-Decoy.md) | 1 | Effect; Duration (up to level 11); Yield; Cooldown (up to level 9) | Effect: 0, 3, 15, 511; Duration: 1, 7, 31, 1,023; Yield: 1, 7, 31, 1,023; Cooldown: 1, 7, 31, - |
| [Breaching Hammer](Item-Breaching-Hammer.md) | 1 | Yield | Yield: 1, 7, 31, 1,023 |
| [Portable Mine](Item-Portable-Mine.md) | 1 | Yield | Yield: 1, 7, 31, 1,023 |
| [Frag Grenade](Item-Frag-Grenade.md) | 1 | Effect; Yield | Effect: 0, 3, 15, 511; Yield: 1, 7, 31, 1,023 |
| [Company Shotgun](Item-Company-Shotgun.md) | 1 | Yield | Yield: 1, 7, 31, 1,023 |
| [Turret SMG](Item-Turret-SMG.md) | 1 | Cooldown | Cooldown: 1, 7, 31, 1,023 |
| [Arc Rifle](Item-Arc-Rifle.md) | 1 | Effect; Cooldown | Effect: 0, 3, 15, 511; Cooldown: 1, 7, 31, 1,023 |
| [Shrink Ray](Item-Shrink-Ray.md) | 1 | Effect; Cooldown | Effect: 0, 3, 15, 511; Cooldown: 1, 7, 31, 1,023 |
| [Freeze Ray](Item-Freeze-Ray.md) | 1 | Effect; Cooldown | Effect: 0, 3, 15, 511; Cooldown: 1, 7, 31, 1,023 |
| [Shovel](Item-Shovel.md) | 0 | Effect; Cooldown | Effect: 0, 3, 15, 511; Cooldown: 1, 7, 31, 1,023 |
| [Kitchen knife](Item-Kitchen-knife.md) | 0 | Effect; Cooldown | Effect: 0, 3, 15, 511; Cooldown: 1, 7, 31, 1,023 |
| [Flashlight](Item-Flashlight.md) | 0 | Effect; Duration | Effect: 0, 3, 15, 511; Duration: 1, 7, 31, 1,023 |
| [Pro-flashlight](Item-Pro-flashlight.md) | 0 | Effect; Duration | Effect: 0, 3, 15, 511; Duration: 1, 7, 31, 1,023 |
| [Walkie-talkie](Item-Walkie-talkie.md) | 0 | Effect; Duration | Effect: 0, 3, 15, 511; Duration: 1, 7, 31, 1,023 |
| [Boombox](Item-Boombox.md) | 0 | Duration | Duration: 1, 7, 31, 1,023 |
| [Jetpack](Item-Jetpack.md) | 0 | Effect; Duration | Effect: 0, 3, 15, 511; Duration: 1, 7, 31, 1,023 |
| [Extension ladder](Item-Extension-ladder.md) | 0 | Duration | Duration: 1, 7, 31, 1,023 |
| [Lockpicker](Item-Lockpicker.md) | 0 | Cooldown | Cooldown: 1, 7, 31, 1,023 |
| [TZP-Inhalant](Item-TZP-Inhalant.md) | 0 | Duration | Duration: 1, 7, 31, 1,023 |
| [Radar-booster](Item-Radar-booster.md) | 0 | Cooldown | Cooldown: 1, 7, 31, 1,023 |
| [Spray paint](Item-Spray-paint.md) | 0 | Duration | Duration: 1, 7, 31, 1,023 |
| [Weed killer](Item-Weed-killer.md) | 0 | Duration | Duration: 1, 7, 31, 1,023 |
| [Stun grenade](Item-Stun-grenade.md) | 0 | Effect | Effect: 0, 3, 15, 511 |
| [Zap gun](Item-Zap-gun.md) | 0 | Effect; Duration | Effect: 0, 3, 15, 511; Duration: 1, 7, 31, 1,023 |
| [Shotgun](Item-Shotgun.md) | 0 | Effect; Duration; Cooldown | Effect: 0, 3, 15, 511; Duration: 1, 7, 31, 1,023; Cooldown: 1, 7, 31, 1,023 |

## Paths that end
| Item | Path | Last level | Total pieces |
|---|---|---|---|
| [Featherfall](Item-Featherfall.md) | Effect | 5 | 15 |
| [Featherfall](Item-Featherfall.md) | Duration | 11 | 2,047 |
| [Plating](Item-Plating.md) | Duration | 11 | 2,047 |
| [Hushed Steps](Item-Hushed-Steps.md) | Duration | 11 | 2,047 |
| [Low Profile](Item-Low-Profile.md) | Duration | 11 | 2,047 |
| [Headlamp](Item-Headlamp.md) | Duration | 11 | 2,047 |
| [Wayfinder](Item-Wayfinder.md) | Effect | 3 | 3 |
| [Wayfinder](Item-Wayfinder.md) | Duration | 11 | 2,047 |
| [Fog Vision](Item-Fog-Vision.md) | Duration | 11 | 2,047 |
| [Hoarding Exoskeleton](Item-Hoarding-Exoskeleton.md) | Duration | 11 | 2,047 |
| [Float Vest](Item-Float-Vest.md) | Duration | 11 | 2,047 |
| [Recall Beacon](Item-Recall-Beacon.md) | Effect | 2 | 1 |
| [Recall Beacon](Item-Recall-Beacon.md) | Duration | 11 | 2,047 |
| [Recall Beacon](Item-Recall-Beacon.md) | Cooldown | 7 | 127 |
| [Relay Beacon](Item-Relay-Beacon.md) | Effect | 2 | 1 |
| [Relay Beacon](Item-Relay-Beacon.md) | Duration | 11 | 2,047 |
| [Relay Beacon](Item-Relay-Beacon.md) | Cooldown | 9 | 511 |
| [LIDAR Pulse](Item-LIDAR-Pulse.md) | Duration | 11 | 2,047 |
| [LIDAR Pulse](Item-LIDAR-Pulse.md) | Cooldown | 8 | 255 |
| [Trap Jammer](Item-Trap-Jammer.md) | Duration | 11 | 2,047 |
| [Trap Jammer](Item-Trap-Jammer.md) | Cooldown | 7 | 127 |
| [Scare Horn](Item-Scare-Horn.md) | Duration | 11 | 2,047 |
| [Scare Horn](Item-Scare-Horn.md) | Cooldown | 7 | 127 |
| [Stim Shot](Item-Stim-Shot.md) | Duration | 11 | 2,047 |
| [Stim Shot](Item-Stim-Shot.md) | Cooldown | 7 | 127 |
| [Flare Pack](Item-Flare-Pack.md) | Duration | 11 | 2,047 |
| [Flare Pack](Item-Flare-Pack.md) | Cooldown | 7 | 127 |
| [Specimen Jar](Item-Specimen-Jar.md) | Duration | 11 | 2,047 |
| [Specimen Jar](Item-Specimen-Jar.md) | Cooldown | 2 | 3 |
| [Spore Bomb](Item-Spore-Bomb.md) | Duration | 11 | 2,047 |
| [Spore Bomb](Item-Spore-Bomb.md) | Cooldown | 9 | 511 |
| [Slime Trap](Item-Slime-Trap.md) | Duration | 11 | 2,047 |
| [Slime Trap](Item-Slime-Trap.md) | Cooldown | 7 | 127 |
| [Ceiling Hook](Item-Ceiling-Hook.md) | Duration | 11 | 2,047 |
| [Ceiling Hook](Item-Ceiling-Hook.md) | Cooldown | 5 | 31 |
| [Shade Cloak](Item-Shade-Cloak.md) | Duration | 11 | 2,047 |
| [Shade Cloak](Item-Shade-Cloak.md) | Cooldown | 10 | 1,023 |
| [Stasis Mine](Item-Stasis-Mine.md) | Duration | 11 | 2,047 |
| [Stasis Mine](Item-Stasis-Mine.md) | Cooldown | 5 | 31 |
| [Music Box Decoy](Item-Music-Box-Decoy.md) | Duration | 11 | 2,047 |
| [Music Box Decoy](Item-Music-Box-Decoy.md) | Cooldown | 9 | 511 |

Wearable gear becomes permanent at duration level 11, and usable gear gets unlimited uses at level 11. Any path in *Each item's costs* that isn't in this table goes on with no limit. Each step needs twice as many pieces as the last, up to 1,000,000 pieces.

### Levels where some numbers stay the same
**With the default settings, no level does nothing.** Sometimes, one number stays the same because of rounding or a limit, but another gets better. Damage examples depend on the size of the hit, so use the [item pages](All-Items.md) to see what changes. This table covers levels up to 10, or 11 where the duration ends:

| Item | Path | Number that doesn't change | Levels where it's the same as the level before |
|---|---|---|---|
| [Featherfall](Item-Featherfall.md) | Effect | 5 fall damage becomes | 4 |
| [Plating](Item-Plating.md) | Effect | 5 damage becomes | 2, 4, 6, 7, 9, 10 |
| [Plating](Item-Plating.md) | Effect | 20 damage becomes | 9 |
| [Headlamp](Item-Headlamp.md) | Effect | Beam angle | 6, 7, 8, 9, 10 |
| [Freeze Ray](Item-Freeze-Ray.md) | Effect | Hits to freeze | 4, 5, 6, 7, 8, 9, 10 |

If the host changes a Gain setting, some steps might do nothing by themselves. The bench says how many steps the next change takes. See [Settings](Settings.md).

## Use it or sell it
- **If you research it:** it's used up, and counts as one piece for one project. You don't get its scrap value, and it doesn't go towards your quota.
- **If you sell it:** you get what the game pays for it, but it doesn't help any research. The mod doesn't change how selling works.
- **If you change your mind on the same day:** you can take it off the bench before the ship leaves. It has the same scrap value. Then you can sell it.
- **If you keep it:** you can store it in the ship, or leave it outside at the Company. See [What you keep and lose](What-You-Keep-and-Lose.md).

Questions that can help you decide:
1. Do you need its value to meet your quota?
2. How many projects can use it, and which ones does your crew want?
3. Will a robot be free? Extra scrap can't be researched until one is.
4. How many more pieces does the next step need? Scrap for a half-finished step still counts, but won't improve anything until the step is finished.
5. How easy is it to find more? Each item page lists its best moons. An average isn't a promise.

### Scrap that can be used for the most things
This table shows all scrap that works for three or more items. "Projects altogether" counts unlocks and upgrade paths, even when some can't be started yet. **More projects doesn't make it a better choice.** It depends on what your crew wants.

| Scrap | Items it helps make or upgrade | Projects altogether | What they are |
|---|---|---|---|
| Fancy lamp | 5 | 15 | [Featherfall](Item-Featherfall.md), [Headlamp](Item-Headlamp.md), [Flare Pack](Item-Flare-Pack.md), [Flashlight](Item-Flashlight.md), [Pro-flashlight](Item-Pro-flashlight.md) |
| Old phone | 4 | 14 | [Trap Jammer](Item-Trap-Jammer.md), [Flare Pack](Item-Flare-Pack.md), [Walkie-talkie](Item-Walkie-talkie.md), [Turret SMG](Item-Turret-SMG.md) |
| Magnifying glass | 4 | 13 | [Fog Vision](Item-Fog-Vision.md), [LIDAR Pulse](Item-LIDAR-Pulse.md), [Pro-flashlight](Item-Pro-flashlight.md), [Shrink Ray](Item-Shrink-Ray.md) |
| Perfume bottle | 4 | 10 | [Stim Shot](Item-Stim-Shot.md), [TZP-Inhalant](Item-TZP-Inhalant.md), [Weed killer](Item-Weed-killer.md), [Freeze Ray](Item-Freeze-Ray.md) |
| Pill bottle | 4 | 10 | [Stim Shot](Item-Stim-Shot.md), [TZP-Inhalant](Item-TZP-Inhalant.md), [Weed killer](Item-Weed-killer.md), [Freeze Ray](Item-Freeze-Ray.md) |
| Apparatus | 3 | 9 | [Arc Rifle](Item-Arc-Rifle.md), [Shrink Ray](Item-Shrink-Ray.md), [Freeze Ray](Item-Freeze-Ray.md) |
| Bottles | 3 | 9 | [Stim Shot](Item-Stim-Shot.md), [Weed killer](Item-Weed-killer.md), [Freeze Ray](Item-Freeze-Ray.md) |
| Chemical jug | 3 | 9 | [Stim Shot](Item-Stim-Shot.md), [Weed killer](Item-Weed-killer.md), [Freeze Ray](Item-Freeze-Ray.md) |
| Remote | 3 | 8 | [Trap Jammer](Item-Trap-Jammer.md), [Radar-booster](Item-Radar-booster.md), [Turret SMG](Item-Turret-SMG.md) |
| Egg beater | 3 | 7 | [Kitchen knife](Item-Kitchen-knife.md), [Portable Mine](Item-Portable-Mine.md), [Frag Grenade](Item-Frag-Grenade.md) |
| [Shotgun](Item-Shotgun.md) | 3 | 7 | [Shotgun](Item-Shotgun.md), [Company Shotgun](Item-Company-Shotgun.md), [Turret SMG](Item-Turret-SMG.md) |
| Stop sign | 3 | 7 | [Plating](Item-Plating.md), [Shovel](Item-Shovel.md), [Breaching Hammer](Item-Breaching-Hammer.md) |
| Yield sign | 3 | 7 | [Plating](Item-Plating.md), [Shovel](Item-Shovel.md), [Breaching Hammer](Item-Breaching-Hammer.md) |
| Big bolt | 3 | 6 | [Plating](Item-Plating.md), [Lockpicker](Item-Lockpicker.md), [Breaching Hammer](Item-Breaching-Hammer.md) |
| Easter egg | 3 | 6 | [Stun grenade](Item-Stun-grenade.md), [Portable Mine](Item-Portable-Mine.md), [Frag Grenade](Item-Frag-Grenade.md) |
| Egg | 3 | 6 | [Stun grenade](Item-Stun-grenade.md), [Portable Mine](Item-Portable-Mine.md), [Frag Grenade](Item-Frag-Grenade.md) |
| Large axle | 3 | 6 | [Plating](Item-Plating.md), [Extension ladder](Item-Extension-ladder.md), [Breaching Hammer](Item-Breaching-Hammer.md) |
| Metal sheet | 3 | 6 | [Plating](Item-Plating.md), [Extension ladder](Item-Extension-ladder.md), [Breaching Hammer](Item-Breaching-Hammer.md) |

### Scrap that's only for one thing
| Scrap | The only thing it's for |
|---|---|
| Cash register | [Boombox](Item-Boombox.md) |
| Zed Dog | [Boombox](Item-Boombox.md) |
| Foot | [Extension ladder](Item-Extension-ladder.md) |
| Knee | [Extension ladder](Item-Extension-ladder.md) |
| Plastic fish | [Float Vest](Item-Float-Vest.md) |
| Rubber Ducky | [Float Vest](Item-Float-Vest.md) |
| Toilet paper | [Hushed Steps](Item-Hushed-Steps.md) |
| Whoopie cushion | [Hushed Steps](Item-Hushed-Steps.md) |
| Toy train | [Jetpack](Item-Jetpack.md) |
| V-type engine | [Jetpack](Item-Jetpack.md) |
| Bone | [Kitchen knife](Item-Kitchen-knife.md) |
| Cookie pan | [Kitchen knife](Item-Kitchen-knife.md) |
| Teeth | [Kitchen knife](Item-Kitchen-knife.md) |
| [Kitchen knife](Item-Kitchen-knife.md) | [Kitchen knife](Item-Kitchen-knife.md) |
| Gift | [Lockpicker](Item-Lockpicker.md) |
| Hand | [Lockpicker](Item-Lockpicker.md) |
| Toy cube | [Lockpicker](Item-Lockpicker.md) |
| Comedy | [Low Profile](Item-Low-Profile.md) |
| Tragedy | [Low Profile](Item-Low-Profile.md) |
| Clock | [Radar-booster](Item-Radar-booster.md) |
| Control pad | [Radar-booster](Item-Radar-booster.md) |
| [Broken robot](Item-Broken-robot.md) | [Robot repair](Robots.md) |
| Ribcage | [Shotgun](Item-Shotgun.md) |
| Dust pan | [Shovel](Item-Shovel.md) |
| Garbage lid | [Shovel](Item-Shovel.md) |
| Brush | [Spray paint](Item-Spray-paint.md) |
| Painting | [Spray paint](Item-Spray-paint.md) |
| Toothpaste | [Spray paint](Item-Spray-paint.md) |
| Soccer ball | [Stun grenade](Item-Stun-grenade.md) |
| Candy | [TZP-Inhalant](Item-TZP-Inhalant.md) |
| Heart | [TZP-Inhalant](Item-TZP-Inhalant.md) |
| Red soda | [TZP-Inhalant](Item-TZP-Inhalant.md) |
| Ear | [Walkie-talkie](Item-Walkie-talkie.md) |
| Tongue | [Walkie-talkie](Item-Walkie-talkie.md) |
| Mug | [Weed killer](Item-Weed-killer.md) |
| Plastic cup | [Weed killer](Item-Weed-killer.md) |
| Tea kettle | [Weed killer](Item-Weed-killer.md) |
| Gold bar | [Zap gun](Item-Zap-gun.md) |
| Hive | [Zap gun](Item-Zap-gun.md) |
| Ring | [Zap gun](Item-Zap-gun.md) |
| Toy robot | [Zap gun](Item-Zap-gun.md) |

**No scrap is only useful once.** Every piece of the game's and this mod's normal scrap works for at least one project that never runs out. You only need one piece if you just want to **unlock** something, and don't want to upgrade it. Look at the scrap on the bench and press **R** to see every project it can be used for. Before you leave the Company, you can take it back instead.

### Projects that never run out
You can always use more accepted scrap for these: [robot repair](Robots.md), [Plating](Item-Plating.md), [Hushed Steps](Item-Hushed-Steps.md), [Low Profile](Item-Low-Profile.md), [Headlamp](Item-Headlamp.md), [Fog Vision](Item-Fog-Vision.md), [Recall Beacon](Item-Recall-Beacon.md), [LIDAR Pulse](Item-LIDAR-Pulse.md), [Trap Jammer](Item-Trap-Jammer.md), [Scare Horn](Item-Scare-Horn.md), [Stim Shot](Item-Stim-Shot.md), [Flare Pack](Item-Flare-Pack.md), [Shovel](Item-Shovel.md), [Kitchen knife](Item-Kitchen-knife.md), [Flashlight](Item-Flashlight.md), [Pro-flashlight](Item-Pro-flashlight.md), [Walkie-talkie](Item-Walkie-talkie.md), [Boombox](Item-Boombox.md), [Jetpack](Item-Jetpack.md), [Extension ladder](Item-Extension-ladder.md), [Lockpicker](Item-Lockpicker.md), [TZP-Inhalant](Item-TZP-Inhalant.md), [Radar-booster](Item-Radar-booster.md), [Spray paint](Item-Spray-paint.md), [Weed killer](Item-Weed-killer.md), [Stun grenade](Item-Stun-grenade.md), [Zap gun](Item-Zap-gun.md), [Shotgun](Item-Shotgun.md), [Breaching Hammer](Item-Breaching-Hammer.md), [Portable Mine](Item-Portable-Mine.md), [Company Shotgun](Item-Company-Shotgun.md), [Turret SMG](Item-Turret-SMG.md), [Arc Rifle](Item-Arc-Rifle.md), [Hoarding Exoskeleton](Item-Hoarding-Exoskeleton.md), [Specimen Jar](Item-Specimen-Jar.md), [Spore Bomb](Item-Spore-Bomb.md), [Slime Trap](Item-Slime-Trap.md), [Ceiling Hook](Item-Ceiling-Hook.md), [Shade Cloak](Item-Shade-Cloak.md), [Stasis Mine](Item-Stasis-Mine.md), [Music Box Decoy](Item-Music-Box-Decoy.md) and [Float Vest](Item-Float-Vest.md).

For gear, unlock it first. Frag Grenade, Shrink Ray and Freeze Ray also have paths with no limit. The Relay Beacon's yield path has no limit either. They aren't in this list because they need other gear first.

## Suggestions for different aims
**These are only suggestions.** They're based on what the gear does, not on tests of how strong it is. Look at each item's page before choosing.

| Aim | You could look at | Why |
|---|---|---|
| Taking less damage, or being noticed less | [Plating](Item-Plating.md), [Featherfall](Item-Featherfall.md), [Hushed Steps](Item-Hushed-Steps.md), [Low Profile](Item-Low-Profile.md) | The first two reduce damage. The last two help with noise and some sight checks. |
| Carrying more | [Hoarding Exoskeleton](Item-Hoarding-Exoskeleton.md) | It makes items feel lighter. You need a Specimen Jar and a Hoarding bug. It doesn't give you more item slots. |
| Fighting | [Shovel](Item-Shovel.md), [Breaching Hammer](Item-Breaching-Hammer.md), [Arc Rifle](Item-Arc-Rifle.md) | Shovel upgrades don't need an unlock. The hammer starts at a hit strength of 2. The Arc Rifle's damage has no limit, but it only accepts Apparatuses. |
| Exploring | [Wayfinder](Item-Wayfinder.md), [Headlamp](Item-Headlamp.md), [LIDAR Pulse](Item-LIDAR-Pulse.md), [Fog Vision](Item-Fog-Vision.md) | They show doors, light the way, show nearby surfaces and make fog look thinner. |
| Getting back to the ship | [Recall Beacon](Item-Recall-Beacon.md) | It teleports you there. At effect level 2, you keep your items. |
| Playing solo | [Recall Beacon](Item-Recall-Beacon.md), and more [robots](Robots.md) | Nobody else has to operate the beacon for you. Robots can make gear for free, but a batch only starts at one item. Extra robots let you do more jobs at once. |

## What can be wasted
| What can go wrong | How to avoid it |
|---|---|
| Two benches start the same unlock, or the last piece of a path that ends | Use one bench for that piece. The mod only checks when a project starts. |
| You choose the wrong project and leave | Look at the project before the ship leaves the Company. After that, you can't change it or get the item back. |
| A robot-made `Individual` effect replaces a better one, or one that lasts longer | Press **J** to look at your effects first. The mod doesn't check this. See [Buying and making gear](Buying-and-Making-Gear.md). |
| You can't use a kit because your effect is at least as good | You keep the kit. Use it once your effect ends, or after an upgrade that makes the kit better. |
| You upgrade gear, but your effect or item doesn't change | Turn on a new wearable effect. For more uses, get a new usable item, or use one that hasn't been used yet. Effect and cooldown upgrades for usable gear apply straight away. |
| A one-quota effect ends sooner than you expected | It ends when a deadline day starts. Turning it on *on* a deadline day gives you until the next one. |
| Gear is left on the dropship | Take everything before the dropship leaves. At the Company, it opens by itself. On other moons, you open it. |
| You use a [Ceiling Hook](Item-Ceiling-Hook.md) with nothing in reach | Look at a surface within its reach before you use it. You still lose a use if there isn't one. |
| You use an old [Relay Beacon](Item-Relay-Beacon.md) on another moon | Use a new one. The old one keeps its first spot, even on a different moon. |
| Two players use Specimen Jars on the same creature | Agree who'll do it. If one player is slightly too late, they can still lose a use. |
| You buy gear just before upgrading its duration | The price goes up with duration, but a wearable kit uses your current levels when you turn it on. A usable item sets its uses when it's first used. If you don't need it yet, you can buy it before the upgrade and use it after. |
| Robots are idle | Start research or make gear before the deadline day. Making doesn't use scrap or credits. |
| A crash puts research and items out of step | See [What you keep and lose](What-You-Keep-and-Lose.md). |
