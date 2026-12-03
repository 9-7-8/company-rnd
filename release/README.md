# Company R&D

![Lethal Company: tested on v81](https://img.shields.io/badge/Lethal%20Company-tested%20on%20v81-e07a1f?style=flat-square&labelColor=1d1f24)
[![needs: BepInEx 5](https://img.shields.io/badge/needs-BepInEx%205-e07a1f?style=flat-square&labelColor=1d1f24)](https://thunderstore.io/c/lethal-company/p/BepInEx/BepInExPack/)
[![needs: LethalLib](https://img.shields.io/badge/needs-LethalLib-e07a1f?style=flat-square&labelColor=1d1f24)](https://thunderstore.io/c/lethal-company/p/Evaisa/LethalLib/)
![who needs it: everyone](https://img.shields.io/badge/who%20needs%20it-everyone-e07a1f?style=flat-square&labelColor=1d1f24)
[![licence: GPL-3.0](https://img.shields.io/badge/licence-GPL--3.0-e07a1f?style=flat-square&labelColor=1d1f24)](https://github.com/9-7-8/company-rnd/blob/HEAD/LICENSE)

**A late-game progression mod: upgrade every item in the game by hunting down the right scrap.**

The Company moon becomes your research base. Robots stand at benches outside the ship. Bring them the right scrap and they research it into upgrades, new gear and weapons. That makes scrap you'd normally sell worth chasing, and gives you a reason to revisit moons: the one you skipped might have exactly what you need.

**Every piece of scrap can be researched, including modded scrap.** Modded moons are picked up automatically too. See below for how it all works with other mods.

**Stuck? [The wiki](https://github.com/9-7-8/company-rnd/blob/master/wiki/Home.md) explains everything (spoilers!).**

---

## How it works
1. **Find the scrap you want.** Every recipe asks for particular scrap, such as a hairdryer, a magnifying glass, the apparatus or road signs, or for a kind of scrap ("anything metal", "anything that makes light"). The terminal shows which moons each one turns up on.
2. **Put it on a research bench.** At the Company, hold the scrap and look at an idle bench: **E** puts it down, then **R** picks what it goes towards. Giving up the scrap is the cost; there's no credit fee. Changed your mind? Take it back the same day.
3. **It's done on deadline day.** Research finishes on the next 100% buying day, so every quota becomes a checkpoint.
4. **Then get the gear**, two ways: **buy** it with ship credits (type `CRD STORE` on the terminal) and it comes by **dropship**, or let a robot **make** it for free, ready by the next deadline.

**Research again to make it better.** Each piece of gear can be made stronger, longer-lasting, faster to recharge, or come several at a time. There's no cap: each step just needs more of the scrap (1, then 2, then 4, then 8…). Go on long enough and your shovel hits absurdly hard and swings absurdly fast.

## What you can research
**Every vanilla item:** shovel, kitchen knife, flashlights, shotgun (more shells, more damage, faster reloads), zap gun, stun grenade, jetpack, walkie-talkie, boombox, extension ladder, lockpicker, TZP-Inhalant, spray paint, weed killer and radar booster. Put the item itself on a bench, **or scrap that goes with it**: a dust pan for the shovel, a V-type engine for the jetpack, a painting for spray paint. No more buying shovels just to upgrade shovels.

**Gear you wear:**
- **Featherfall:** less fall damage, down to none.
- **Plating:** less damage taken.
- **Hushed Steps:** enemies hear you from less far away.
- **Low Profile:** enemies see you from less far away.
- **Headlamp:** a hands-free light; **H** turns it on and off.
- **Wayfinder:** a compass bar that points to the exits.
- **Fog Vision:** see further in fog.
- **Float Vest:** you sink more slowly.
- **Hoarding Exoskeleton:** what you carry feels lighter.

**Gear you use:**
- **Recall Beacon:** teleports you to the ship.
- **Relay Beacon:** mark a spot, then teleport back to it.
- **LIDAR Pulse:** lights up every wall around you.
- **Trap Jammer:** shuts off turrets and mines for a while.
- **Scare Horn:** stuns everything nearby.
- **Stim Shot:** full stamina and a burst of speed.
- **Flare Pack:** a red light that burns for a long time.

**Weapons:**
- **Breaching Hammer:** a heavy shovel that breaks locked doors open.
- **Portable Mine:** thrown; enemies set it off too. You can research it from a real landmine.
- **Frag Grenade.**
- **Turret SMG:** bring back a real turret, and a robot can reprogram it. Other scrap works too.
- **Arc Rifle.**
- **Shrink Ray:** shrunk enemies are easier to catch.
- **Freeze Ray:** enough hits freeze an enemy solid, and frozen enemies take double damage.

**Specimens:** research the **Specimen Jar** to catch small creatures and take tissue samples from big ones. They research into:
- **Spore Bomb:** enemies can't see anyone inside its cloud.
- **Slime Trap.**
- **Ceiling Hook:** a grapple.
- **Shade Cloak:** enemies can't see you for a while.
- **Stasis Mine.**
- **Music Box Decoy.**

**Bring back turrets and landmines:** switch one off with the Trap Jammer or at the ship's terminal, look at it up close and hold your interact key (E by default). It becomes heavy scrap you can carry back to research or sell.

## Your base
- **Robots have personality:** they watch you, work at their benches, sleep when idle and celebrate when they finish. There are 164 colours, and you can add your own.
- **More robots:** **every moon has at least one broken robot** to find; repair one to get another robot.
- **Storage:** items you leave at the Company stay there between visits.
- **Furniture:** ship furniture can be placed outside at the Company (build mode, **B**).
- **Deliveries:** the drop ship opens by itself when you land at the Company.
- **Store:** type `CRD STORE` on the terminal to buy gear you've unlocked. Passive gear comes as a kit you pick up and use.
- **Effects list:** see which of the mod's effects are on you and how many seconds, moons or quotas each has left. Press **J** to hide or show it; the config can turn it off or change the key.
- **Terminal:** type `RND` for your robots, unlocked gear, which scrap researches into what and where it's found, a codex, and your specimen collection.

## Playing with other mods
- **Popular scrap mods have hand-picked research uses:** ImmersiveScrap, UsualScrap, LCGoldScrapMod, PremiumScraps, ChillaxScraps, FumoCompany, TerrasScrap, Tokucade_Scrap, Generic_Scraps, MoreScraps, VoidLeak, Boom_Scraps, HSRScrapLIB, YippeeScrap, Groan_Tube_Scrap and Maxwell_ScrapItem. Most plushies share one use.
- **All other modded scrap works too.** Its uses come from its name. If that doesn't give it a project that never runs out, it also counts as the vanilla scrap it's most like. These guesses won't always be right.
- **Modded moons** show up in the terminal's moon listing on their own.
- **For mod authors:** a `CompanyRnD.json` in your mod's folder can say exactly what your scrap researches into (format on GitHub).
- **For players:** you can add or fix scrap tags yourself in the config.
- **Tested alongside** More Company and Lategame Upgrades. Similar effects stack.
- **Large modpacks** may have rough edges. Please report them.

## Good to know
- **Everyone in the lobby needs the mod.** The host's save holds the research.
- **Getting fired:** by default you keep your research. What you keep is set in the config.
- **Settings:** config file `BepInEx/config/nine78.companyrnd.cfg`.
- **Individual or global upgrades:** each passive upgrade, such as Hushed Steps or Featherfall, can work only for the player who turned it on (`Individual`, the default) or for the whole crew (`Global`). By default, a `Global` upgrade's price is multiplied by the number of players, and you can change that in the config. It's each upgrade's `Scope` setting in the config.
- **For modpack makers:** every item, specimen and vanilla upgrade can be turned off. For each upgrade path, you can also set how much scrap it costs and how much each level gives. The host's settings apply to everyone, and the defaults change nothing. Details are on GitHub.
- **Known rough edges:**
  - Most creature interactions have only been tested lightly.

## Testing
- **Played by hand:** early builds, by one player.
- **Our automated checks:** an in-game self-test, with one player on Lethal Company v81, runs every gear item, weapon, research, the shop, storage, robot repair, saving and loading, and being fired. The last full run was on 0.5.3 (160 of 160). 0.5.4 only adds LethalConfig support. 0.5.5 only takes the test code out of the release build, and that build hasn't been run in the game.
- **Multiplayer hasn't been tested yet.** No one has played it with a second player.

Every run is listed in [TESTING.md on GitHub](https://github.com/9-7-8/company-rnd/blob/master/TESTING.md).

## Links
- **Source, full documentation and bug reports:** [github.com/9-7-8/company-rnd](https://github.com/9-7-8/company-rnd)
- **Credits:** 3D models by Andrei Milin (robot, CC BY 4.0), Combinators (bench, CC BY 4.0), Shaz (grapple gun, CC BY 4.0), uriuck, Madeleinone, MaX3Dd, TastyTony, AJVFX, clementvaugoyeau, Марк, ilin, amt16, Daniel Hudson, tamminen, Ricky Paul Club, Burnt_Squib, Nabbakadnashr (gear and item models, CC BY 4.0), viktorpramberg (Arc Rifle, CC BY-NC 4.0), and CC0 models by Quaternius, FlakDeau, GualtierisGG, Kenney and CreativeTrio. Full list in CREDITS.md.
- **Licence:** code GPL-3.0. Free, and it will stay free.

## Making a video?

**We'd love to see our mods in YouTube videos!** If you use one, please [open an issue on GitHub](https://github.com/9-7-8/company-rnd/issues/new) and leave us a comment with the link, so we can watch it.
