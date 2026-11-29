# Planning your research

> **Spoilers:** this page explains how everything works.

This page is about planning over several quotas. The numbers use the default settings and the game's own scrap, with no other mods. [Research](Research.md) covers the basics, and [Glossary](Glossary.md) explains the words.

## What opens what
Most gear doesn't need anything else first. This table only shows gear that does. Its counts assume you can get every item when you need it.

{{OPENS}}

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

{{TOTALS}}

- **Add 1 piece and 1 deadline day for an unlock,** plus the same for each item you need to unlock first. Extra robots can't make this part faster, because each unlock has to finish before the next can start.
- If you upgrade several paths at once, add their pieces together before you divide by the number of robots, then round up.
- A path with a limit might not have all these levels.

### Each item's costs
"Unlock" is the number of pieces it takes to unlock that item itself. In the last column, a dash means the path ends before that level.

{{ITEMS}}

## Paths that end
{{CAPS}}

Wearable gear becomes permanent at duration level 11, and usable gear gets unlimited uses at level 11. Any path in *Each item's costs* that isn't in this table goes on with no limit. Each step needs twice as many pieces as the last, up to 1,000,000 pieces.

### Levels where some numbers stay the same
**With the default settings, no level does nothing.** Sometimes, one number stays the same because of rounding or a limit, but another gets better. Damage examples depend on the size of the hit, so use the [item pages](All-Items.md) to see what changes. This table covers levels up to 10, or 11 where the duration ends:

{{SAME}}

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

{{WANTED}}

### Scrap that's only for one thing
{{ONLYONE}}

**No scrap is only useful once.** Every piece of the game's and this mod's normal scrap works for at least one project that never runs out. You only need one piece if you just want to **unlock** something, and don't want to upgrade it. Look at the scrap on the bench and press **R** to see every project it can be used for. Before you leave the Company, you can take it back instead.

### Projects that never run out
You can always use more accepted scrap for these: {{ENDLESS}}.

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
