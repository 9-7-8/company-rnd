# FAQ

> **Spoilers:** this page explains how everything works.

## Research
**Where do I research things?**
At a robot's bench at the Company. See [Getting started](Getting-Started.md).

**Does research cost credits?**
No. It only costs the item you put on the bench.

**When does research finish?**
As soon as the next deadline day starts. If you start on a deadline day, it finishes on the one after. See [Research](Research.md).

**Can I get my scrap back?**
Yes, until the ship leaves that day.

**Why won't a bench take my item?**
- The robot might be busy.
- Everything the item can be used for might be finished, turned off, or need other gear first.
- Players' bodies, kits and most of this mod's own gear can't be researched. See [Research](Research.md) for the full list.
- `AnyoneCanUse` might be off, so only the host can start research.
- If you've changed your interact key, you still need to press **E** at benches.

**Do all the pieces for an upgrade have to be the same?**
No. You can use anything that feeds that gear.

**Why did I only get one upgrade from two benches?**
The next step might need more pieces. If both benches were doing the same unlock, or the last piece of a path with a limit, the second piece was wasted. See [Research](Research.md).

**Do I need to use up a Shovel to upgrade Shovels?**
No. You can use scrap from its recipe instead. See [Upgrading vanilla items](Upgrading-Vanilla-Items.md).

## Gear
**I've unlocked some gear. Where is it?**
You need to buy it with `CRD STORE`, or have a robot make it for free. See [Buying and making gear](Buying-and-Making-Gear.md).

**Why won't robots sell me gear?**
Since version 0.5.1, only `CRD STORE` sells gear. Robots make it for free.

**Why can't I use my kit?**
Your current effect might be at least as strong and last at least as long. If the gear is Global, someone else in the crew might have turned that effect on. The host might also have turned that gear off.

**I upgraded some wearable gear. Why hasn't my effect changed?**
Effects keep the level they had when you turned them on. Turn on a new one to get the upgrade. See [Wearable gear](Wearable-Gear.md).

**Why did my one-quota effect end so soon?**
It ends when the next deadline day starts, even if you only turned it on the day before. If you turn it on *on* a deadline day, it lasts until the one after. See [Wearable gear](Wearable-Gear.md).

**Does charging usable gear help?**
No. Its battery bar shows how long you have to wait before using it again. Only battery guns need charging. See [Usable gear](Usable-Gear.md) and [Weapons](Weapons.md).

**Why can't I mark a new spot with my Relay Beacon?**
It keeps its first spot until the game loads that beacon again. Use a new one, especially if you've changed moons. See [Usable gear](Usable-Gear.md).

**Can my own weapons hurt me?**
Yes. Frag Grenades can hurt any player, and any player can set off a Portable Mine. See [Weapons](Weapons.md).

**Why can't I catch a creature?**
Small creatures must be dead, stunned or shrunk, unless your jar is at effect level 3 or above. Big creatures must be alive, and each one only gives one sample. The jar only checks the closest creature, and it doesn't work on every kind. See [Specimens](Specimens.md).

**Why can't I pack up a trap?**
It has to be switched off, and you need to be close with a clear view of it. You can't pack up Portable Mines. See [The Company base](The-Company-Base.md).

## Scrap and robots
**How do I get more robots?**
Repair Broken robots. Moons that spawn scrap the usual way have at least one each time you land. See [Robots](Robots.md).

**Why did my Broken robot change colour?**
Its colour depends on an ID the game gives it. It can get a new one if it's loaded again or you take it back off a bench.

**Where can I find a certain piece of scrap?**
Type `RND ITEMS` or `RND MOONS` on the terminal. By default, someone has to have put it on a bench first. See [Terminal commands](Terminal-Commands.md).

**What's modded scrap used for?**
That depends on its name and tags. If those don't give it a project that never runs out, it also gets its closest vanilla match's uses. See [Other mods](Other-Mods.md).

**Will I lose items I leave at the Company?**
They're there again on your next visit. If the game closes before it saves, recent changes are lost. See [The Company base](The-Company-Base.md).

## Playing with others
**Does everyone need the mod?**
Yes, and everyone needs the same version. You should all use the same values for `AnyoneCanUse` and `BuyStockVersion`, and the same scrap tags and robot colour files. See [Settings](Settings.md).

**Has multiplayer been fully tested?**
No. Please report any problems.

**Does my gear work for the whole crew?**
Wearable gear only works for the player who turned it on, unless the host makes it `Global`. Usable gear and weapons work for whoever is holding them. Vanilla upgrades work for everyone.

**Why has the price of Global gear changed?**
By default, it's multiplied by the number of players. They're counted each time the ship lands or goes into orbit.

**Whose settings count?**
Mostly the host's, but the `Interface` settings are your own. See [Settings](Settings.md) for the exceptions.

**What happens if we get fired?**
By default, you keep your research, projects in progress, wearable effects and stored items. Orders that haven't arrived are cancelled. Some jobs and effects can end **much later than you'd expect**. See [Settings](Settings.md).

**Where is my research saved?**
On the host's computer. There's one file for each save slot, in a `CompanyRnD` folder where the game keeps its saves. If you delete a save in the game's menu, its research is deleted too.
