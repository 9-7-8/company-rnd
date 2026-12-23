# Getting started

> **Spoilers:** this page explains how everything works.

## Your first research
![A Dust pan lying on a research bench, with a robot behind it](https://raw.githubusercontent.com/9-7-8/company-rnd/master/docs/wiki-images/scrap-on-bench.jpg)

*Bench: [Metal Table](https://sketchfab.com/3d-models/metal-table-fbx-1k-10mb-f14cee677b8449dabb1b3cdd887afed1) by Combinators. Robot: [Robot M.A.N.U.L.](https://sketchfab.com/3d-models/robot-manul-9e95bc80bfa643d8b890cfa4f83e8b3d) by Andrei Milin. Both are [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), and were changed for this mod.*

You start with one robot and one bench at the Company.

1. **Collect some scrap.** Every kind of scrap can be researched, except players' bodies. See [Scrap list](Scrap-List.md) for what each one does.
2. **Land at the Company** and find the robot and its bench. [Robots](Robots.md) explains where they stand.
3. **Hold the scrap and look at the bench.** You need to be within 3 m, and the robot must be idle.
4. **Press E.** The scrap goes onto the bench. That's the whole cost, so you don't pay any credits.
5. **Look at the scrap on the bench.** The middle of the screen shows the project and what it changes.
6. **Press R** to switch project, if there's more than one. Unlocks come first.
7. **Changed your mind?** Look at the scrap and press **E** to take it back. You have until the ship leaves that day. You need a free slot, and you can't be holding a two-handed item.
8. **Wait for the deadline day.** The research finishes as soon as that day starts, wherever the ship is. If you start *on* a deadline day, it finishes on the next one.
9. **Confirm it at the robot.** A finished research waits at its robot. Next time you land at the Company, a tip reminds you. Walk up to the robot and press **E** to see the result. It's applied then, and the robot is free for a new job.

## An example
1. Put a Dust pan on a bench.
2. It can make the Shovel **stronger** or **faster**. Press **R** to choose.
3. Choose *stronger*. The first step needs one piece of scrap.
4. When the research finishes and someone confirms it at the robot, every normal Shovel has a hit strength of 2 instead of 1.
5. The next step needs two pieces, and the one after needs four.

Anything that feeds Shovel upgrades counts. You could use a Garbage lid for one piece and a Stop sign for the next.

## If you unlocked new gear
Unlocking gear doesn't give you a copy. There are two ways to get one:
- **Buy it.** Type `CRD STORE` on the ship's terminal.
- **Have a robot make it for free.** Press **E** at an idle robot's bench with nothing in your hands, then choose the gear.

See [Buying and making gear](Buying-and-Making-Gear.md).

## The "Research this!" tip
**Every time you pick up scrap at the Company,** a tip titled *Research this!* says what it can be used for: *This can be used for Plating, Featherfall* (two projects, then how many more). So you know at once whether to take it to a robot or sell it.
- Switching to it in your hands doesn't show it again; picking it up again does.
- On moons it doesn't show (so it never gets in the way while you're looting). Turn `PickupTipOnlyAtCompany` off to see it there too.
- Turn it off with `PickupTip`, or make it say only *This can be researched.* with `PickupTipProjects`. See [Settings](Settings.md).
- Holding scrap at an idle robot, the prompt says the same: *Research Plating with Magic 7 ball : (E)*.

## Keys
| Key | What it does |
|---|---|
| **E** | Place scrap, take it back, open the bench menu or take finished gear |
| **R** | Switch project, or rotate a station you're moving |
| **B** (build mode) | Move a station, if your hands are empty. Press it again to place it. |
| **Left click** | Use gear, or place a station you're moving |
| **Tab** or **Esc** | Close the bench menu, or stop moving a station |
| **H** | Turn your Headlamp on or off (you can change this key) |
| **J** | Hide or show the effects list (you can change this key) |
| **Interact**, held (**E** by default) | Pack up a trap that's switched off |

**If you've changed your interact key:** benches still use **E**, even though the prompt shows your own key. Packing up traps uses your own interact key, and moving stations uses your own build mode key.

See [Keys and prompts](Keys-and-Prompts.md) for every key, and [Glossary](Glossary.md) for any new words.

Next: [Research](Research.md), then [Planning your research](Planning-Your-Research.md)
