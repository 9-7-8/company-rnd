# Changelog

## 0.20.13 (2026-12-25, code only, not run in the game yet)
- Code clean-up; no change in behaviour. Apart from the unused code taken out, the built mod is the same, instruction for instruction.
  - Unused code removed: an old grenade clean-up helper nothing called, an unused bench-menu parameter, 76 unused `using` lines, and a few unused values in the Debug-only self-tests.
  - The research track names (`unlock`, `effect`, `duration`, `yield`, `cooldown`, `repair`) are written once (`TrackId`) and used by name everywhere; the words themselves, which saves and other mods use, are unchanged.
  - Comments say why, not when: version numbers, dates and queue numbers are out of the code (they are in this changelog). Every Harmony patch has a line saying why that game method is patched, and every ignored error says why it is safe to ignore.
  - Formatting: `dotnet format whitespace` and an `.editorconfig`.

## 0.20.12 (2026-12-24, code only, not run in the game yet)
- **Less memory held all session.** The robot paint data (12 MB) used to be read when the game started and kept until it closed. It is now read when a robot colour is first needed and let go as soon as the colours are painted; one of the three paint pictures (6 MB) is only loaded for that moment. Colours come out the same.
- **Less work every frame and every two seconds.** Furniture left at the Company no longer has its parts worked out twice a frame on every moon (they are remembered for a second, and at once forgotten when you pick the piece up, place it or store it). The gear upgrade refresh walks the items once instead of six times. The robot paint check does nothing when there is nothing to paint.
- The per-item numbers the upgrade refresh remembers are cleared in the main menu (they only grew).

## 0.20.11 (2026-12-24, released as a pre-release; code only, not run in the game yet)
- **Self-test only: three config checks no longer fail in a pack with other mods** (pack run, 2026-12-24: 274 pass, 3 fail). Nothing changes in play.
  - "The defaults change nothing" no longer counts projects that other mods add and turn off through their own settings (Pegasus's two homing projects are off unless its FlyBackToShip / FlyToMainEntrance say CompanyRnD), or projects another mod turned off or hid. Company R&D's own settings still have to leave everything on.
  - "Flare price research stops at the floor" now unlocks the Flare Pack for the check (a locked one can't be researched at all, so on a save where it wasn't unlocked the check failed) and checks both sides: open at half price, closed at a third.
  - "Every description reads properly at odd gains" no longer tries to set gains on other mods' projects (Pegasus's Saddlebag has no per-item settings, like every project another mod adds); their descriptions are still checked.

## 0.20.10 (2026-12-23, released as a pre-release; code only, not run in the game yet)
- **Fixed: typing just "freeze" (or "freeze 2") opened the moons page instead of ordering the Freeze Ray** (pack D35). LethalLevelLoader adds a FILTER word for every moon tag (FREE, PAID, VALLEY, CANYON, ...), and the game takes such a word for any longer word that starts with it, so "freeze" became FILTER FREE. Such a cut-down match no longer beats a Company R&D name; typing the filter word itself (`free`, `fre`, `filter free`) still filters the moons. 0.20.7 already fixed the whole name ("freeze ray").

## 0.20.9 (2026-12-23, released as a pre-release; code only, not run in the game yet)
- **Carried weight stays true with Extermination Crew's drops.** Handing an item in at a research bench takes away the weight it really added: with Extermination Crew 0.4.38 or later installed, its `Api.WeightOf` (a monster's dropped scrap can weigh more or less than its Item says), found at run time; without it, the item's own weight, as before. The used-up safety net that adds up what's left in a player's hands uses the same weight.
- **Fixed: the Hoarding Exoskeleton could leave weight behind after everything was dropped.** If the game emptied a player's hands during its update (death, dropping everything), the lighter-feeling share was added back as weight nothing carried. Now an empty-handed player carries nothing; the weight is also kept between the game's own limits.

## 0.20.8 (2026-12-23, released as a pre-release; code only, not run in the game yet)
- **Storage Shelves: buy more of the ship's cupboards and arrange them around the Company** (the owner, 2026-12-23: "you should be able to buy more of those shelves you see on the ship and arrange them around gordion"). `BUY STORAGE SHELF` (or CRD STORE), $60 each (times `PriceMultiplier`), on the STORE under UTILITY. Each is a copy of the ship's cupboard that stands at the Company: it's put up straight away if you're there, otherwise on your next visit, in a row in front of the benches. Look at it with empty hands and press B to move it, like the benches (R turns it, B or a click places it, Tab cancels).
- Items left on a shelf stay there through takeoffs, landings and saves, with the rest of what's kept at the Company. Where each shelf stands and how many there are are in the R&D save.
- Up to 30 shelves (each is a networked object with its own shelves and doors; more could cost frame rate). Being fired removes them unless `KeepScrap` keeps what's at the Company.
- The ship's own cupboard, and the rule that the ship's chute stays inside the ship at the Company, are unchanged.

## 0.20.7 (2026-12-23, released as a pre-release; code only, not run in the game yet)
- **Fixed: typing "freeze ray" on the terminal didn't order the Freeze Ray** (pack D35: "I can't seem to buy a freeze ray?"). The research was there all along (it was on CRD STORE); the word was taken by a route filter's FREE, a terminal word that "freeze" starts with, so the order page never opened. The whole name of a CRD line now orders it with or without BUY, unless a game word is exactly its first word ("company knife" alone is still the Company moon). `BUY FREEZE RAY` and `CRD STORE FREEZE RAY` worked before and still do.
- A refused store order of CRD gear is logged with the reason (not researched on the host's save, turned off, the price changed, not enough credits), and so is a typed name the game's own word takes. After a save loads, the log lists the gear that's for sale (the "Research in force" line lists only passive upgrades, so the Arc Rifle and Freeze Ray were never on it).
- **Nothing CRD makes is ever used up** (the owner's design rule, 2026-12-23: "all items should either be reacharabale, or take ammo you buy from the store"). An empty item stays in your hand instead of disappearing:
  - **Recharge on the ship's charger:** Recall Beacon, Relay Beacon, LIDAR Pulse, Trap Jammer, Scare Horn, Ceiling Hook, Shade Cloak, Music Box Decoy (and, as before, the Turret SMG, Arc Rifle, Shrink Ray and Freeze Ray).
  - **Reload from store ammo:** Stim Shot (Stim Refill, $10), Flare Pack (Flare Cartridge, $5), Specimen Jar (Spare Specimen Jar, $15), Spore Bomb (Spore Canister, $20), Slime Trap (Slime Refill, $15), Stasis Mine (Stasis Charge, $25), Frag Grenade (Frag Refill, $15), Portable Mine (Mine Charge, $20). Carry the ammo and use the empty item to load it. Ammo is on the STORE (in its gear's section) and CRD STORE once the gear is researched.
  - **Grenades:** the Frag Grenade's and Portable Mine's casings stay after they go off; a Portable Mine now arms 1.5 m past where its casing lands, so you can pick the casing up without stepping on the mine. Empty casings stay empty through a save.
- **"More uses" research is now uses per charge or per refill.** Gear that recharges still reaches unlimited at the top. Gear that takes ammo stops at 21 a refill, so ammo keeps its point; a save already past that gets 21.
- Packed traps (Disarmed turret and landmine) were never used up: setting one down makes the trap, and packing it up gives the item back. Unchanged. The 0.20.2 safety net that frees stuck hands stays.

## 0.20.6 (2026-12-23, released as a pre-release; code only, not run in the game yet)
- **Keys can be researched into any project you've started** (the owner, 2026-12-23: "to make keys more useful"). Hold a key at a bench and it can go to any project with at least one level: gear that's unlocked, or a vanilla item with an upgrade researched. Pick the project with [R] as usual, or `CRD PICK`. Works for the game's Key and other mods' keys (any KeyItem).
- **One key is one sample**, like any other piece of scrap: research counts samples, not credits, so a key moves a track one step (or one copy toward a step that takes several copies), the same as the scrap that track normally takes. Its scrap value doesn't change that.
- Projects at level 0 still need their own scrap (a key can't unlock gear, but still feeds whatever it fed before). Tracks at their cap are left out, and a key **bought in a store can't be researched**, like any bought item.
- The "Research this!" pick-up tip for a key lists the started projects that aren't finished yet.
- Opening locked doors with a key is unchanged.

## 0.20.5 (2026-12-23, released as a pre-release; code only, not run in the game yet)
- **Safe traps spare the Masked, exactly as they spare players** (the owner's pick, 2026-12-23, with Extermination Crew 0.4.44 treating the Masked like players). A Safe Turret never aims at or hurts a Masked, a Safe Landmine doesn't go off under one and its blast spares it, a Safe Spike Trap neither slams for nor crushes one, and the safe modded traps (Big Bertha, Seamine, banana peels, corrosion) leave them alone. Fair AI's turrets and mines follow this at safe traps too. Traps nobody made safe still treat the Masked as players (Extermination Crew does that part).
- Needs Extermination Crew 0.4.44 or later with its `Masked like players` / `SafeTrapsSpareMasked` setting on (the default; the host's value counts). Without it, the Masked are monsters to the safe traps, as before.
## 0.20.4 (2026-12-23, released as a pre-release; code only, not run in the game yet)
- **Fixed: a Safe Turret could still shoot and kill a player.** With Fair AI installed (it's in the pack), Fair AI runs every turret with its own code and its own check for players, so the Safe Turrets research never got a say: a turret switched back on (for example with No Unfair Traps' hold-E switch) aimed at the player, and while it fired at a monster it also hit the player standing in its line of fire.
- **Safe Turrets now means: turrets never target, damage or kill a player, in any mode** (watching, charging, firing or berserk), whoever switched them on. They still shoot monsters. The guard runs on every player's game, since each game applies the damage to its own player: while a Safe Turret runs, its shots can't hurt the local player, and a turret drops any player it was tracking. With Fair AI, its turrets also see no players at all, so they don't wind up or fire at you.
- Before Safe Turrets is researched, turrets are as before (the game's, or Fair AI's).

## 0.20.3 (2026-12-23, released as a pre-release; code only, not run in the game yet)
- **The "more at a time" research lowers the price instead.** One purchase is always one item now, on the terminal's STORE, CRD STORE and Store Sections' headings alike, and the dropship brings exactly what was ordered. Each level of that track (now called **price**, `PRICE` in CRD PROJECTS) makes one item cheaper: level 1 costs half the list price, level 2 a third, and it never goes under a third, so the track stops there at the default settings (with a smaller `YieldGain` it takes more, smaller steps).
- **Saves keep what they researched.** A level is worth the same per item as before: at level 1 you used to get 2 for the price of one, now one costs half. Saves at level 3 or more (a quarter or less per item before) stop at a third, which keeps money worth something for gear ("money buys gear", 0.20.0). Nothing in the save changes; the level is read the new way.
- **The price shows where you choose and buy.** The bench and research text say e.g. "Stim Shot price: 30 -> 15 credits"; a store line says "Price: $30 (research: $60 -> $30)", and the order page shows the price each. The research notice says what it costs now.
- Gear with this track: Recall Beacon, Relay Beacon, LIDAR Pulse, Trap Jammer, Scare Horn, Stim Shot, Flare Pack, Specimen Jar, Spore Bomb, Slime Trap, Ceiling Hook, Shade Cloak, Stasis Mine, Music Box Decoy, Breaching Hammer, Portable Mine, Frag Grenade, Company Shotgun, Company Knife, Shotgun Shells, the weapons researched from other mods' items (Crowbar, Metal Pipe, Wooden Axe, Hand Grenade, Chef's Knife, Invincible Katana, Jailbird), the Elite Flashlight, and other mods' store gear (`Api.AddItemGear`, such as Company Armor's).
- **Robots make one per player.** The track no longer adds to a robot's batch: robot gear is free, so a lower price changes nothing there.
- For other mods: `Api.GetPrice` is the normal price of one, before the price research (like a store price before a sale), so Crew Expendable's draw is the same as before. `Api.GetStorePrice` is what CRD STORE charges now.
- The 0.20.2 fixes (used-up gear leaving the hand once, the stuck-hands safety net) are unchanged.

## 0.20.2 (2026-12-23, released as a pre-release; code only, not run in the game yet)
- **Fixed: using up gear could leave you unable to grab, drop, switch or use anything, even after dying, orbit and landing.** On the host, a piece of gear on its last use was taken out of the hand twice. The second time the game failed ("Object is not spawned") before it finished the throw, and the game never clears that, not even when you die or are revived. Used-up gear now leaves the hand exactly once, on every player's game, and if the game's own despawn fails or the item isn't spawned, the slot, the held item, the hand flags and the slot icon are cleared anyway.
- **A safety net for stuck hands.** On every player's game, a hand or slot that points at an item that's destroyed or not spawned, or a throw that never finished with nothing in hand, is cleared after 2 seconds, and again on revive and on landing. This also frees players who are already stuck.
- **Fixed: the host's gear used two uses per use.** The host's own uses were counted twice; now one use is one use for everyone.
- **The "Research this!" pick-up tip lists only what's left to research.** Projects already finished and tracks at their cap are left out, and so are projects a robot is researching right now. Repeatable ones (more at a time, robot repairs) stay. If nothing is left for that item, there's no tip.

## 0.20.1 (2026-12-23, released as a pre-release; code only, not run in the game yet)
- **Everything Company R&D sells is on the terminal's STORE, under the store's own headings.** With Store Sections, the Spore Bomb and Slime Trap are under EXPLOSIVES & TRAPS and the Shade Cloak and Music Box Decoy under UTILITY; there's no COMPANY R&D heading any more. Other mods' gear goes where Store Sections sorts it (Company Armor's under ARMOR, its Web cutters under TOOLS), or under OTHER if nothing fits. The "(stock)" copies (`BuyStockVersion`) are on STORE too. Gear isn't listed until it's researched.
- **`BUY` and an item's whole name always orders Company R&D's line** unless the game sells something with exactly that name ("buy shovel (stock)" now orders the stock copy, not the game's shovel).
- CRD STORE stays as a shortcut to the same items, and says so.
- For other mods: `Api.SetStoreSection(id, section)` picks the Store Sections heading for an `AddItemGear` project's STORE line (optional).

## 0.20.0 (2026-12-23, released as a pre-release; code only, not run in the game yet)
Money buys gear, scrap buys progression.
- **Nothing bought from a store can be researched.** Each bought item is marked by itself: a shovel from the store can't go on a bench, but a shovel found on a moon still can. That covers everything the dropship brings (the terminal's STORE, CRD STORE, other mods' store items, the Gold Store's scrap) and gear a robot made. Scrap bought with CRD SCRAP stays researchable, so one missing piece can't sink a run. The mark stays through saving and loading, at the Company, and in ShipInventoryUpdated's chute. The bench says "Bought items can't be researched". Items bought before this version aren't marked. `[Money and research] RefuseBoughtItems` (on) turns it off.
- **Money isn't research fuel.** Silver Bars' bars, gold nuggets and ore, the Credits Card and Lethal Casino's chip bags can never be researched, even when found. The list is `[Money and research] MoneyScrap`; other mods can add to it (`Api.AddMoneyScrap`).
- **The ship's upgrades are research projects.** The Teleporter, Inverse Teleporter, Signal Translator and Loud Horn aren't sold any more: research one at a bench and it's installed on the ship. One your ship already has counts as researched, and KeepUnlocks still works. `[Money and research] ShipUpgradesAreResearch` (on; restart to change).
- **The Gold Store's upgrades too** (with LCGoldScrapMod): Directory-LOG, Cat o' Gold and Safe Box are research projects and leave the Gold Store. Its tools, cosmetics and furniture stay. `[Money and research] GoldStoreUpgradesAreResearch` (on; restart to change).
- **ShipInventoryUpdated's chute stays inside the ship at the Company.** It can't be placed outside any more, and one that was goes back into the ship.
- **One Company R&D line on the terminal's menu.** HELP shows only `CRD`; the CRD page lists every command (STORE, SCRAP, PROJECTS and the rest), and they all still work when typed.
- For other mods: `Api.IsBought`, `Api.MarkBought`, `Api.AddMoneyScrap`, `Api.IsMoneyScrap`. The README explains how a mod moves a store unlock to research with `Api.AddUnlock` and `Api.IsResearched`.

## 0.19.14 (2026-12-23, released as a pre-release)
- **The "Research this!" tip shows only at the Company.** Picking up scrap on a moon no longer lists what it can be researched for; at the Company (Gordion) it does, as before. On a moon the pick-up skips the research lookup altogether. `[Interface] PickupTipOnlyAtCompany` (on by default) set to false shows it everywhere again. Research itself doesn't change.

## 0.19.13 (2026-12-20, released as a pre-release)
- The effects list on the left no longer says "permanent". Researched upgrades last the whole game, like most things, so each shows by its name alone; only effects that run out say how long they have left.
- For other mods: `Api.AddEffectLine(id, line, detail)` and `Api.RemoveEffectLine(id)` add a line of their own to the effects list (Company Armor 0.3.1 uses it for the armor you wear).

## 0.19.12 (2026-12-19, released as a pre-release)
- Loads faster in big packs. Looking up other mods' types no longer searches every type of every loaded mod each time.

## 0.19.11 (2026-12-19, not released; code only, not run in the game yet)
- **Other mods' things at the Company can be moved with B, like the benches.** A new API call, `Api.AddMovable`, lets another mod hand Company R&D an object (first user: Cosmetics As Scrap's re-roll machine). Look at it empty-handed and press B; it follows where you look, R rotates, B or a click places, Tab cancels. The host keeps the spot in the save and every player sees it there, on later visits too.

## 0.19.10 (2026-12-18, not released; code only, not run in the game yet)
- **Monster bodies left at the Company come back.** Extermination Crew's bodies each have a name of their own ("Urchin body"), which isn't in the game's item list, so Company storage skipped every one on the next visit ("no item called Urchin body any more") and they were gone. Stored items are now kept by the prefab they were made from as well as their name, and a body comes back as its own kind. Lists saved by older versions find bodies by Extermination Crew's body item.
- An item that can't be put back (its mod missing, say) now stays on the list for a later visit instead of being dropped.
- Lethal Casino's bar mugs ("Beer") aren't kept any more: they aren't in the game's item list and the casino puts four new ones on its bar every visit. The log says so once, and the mugs in older saved lists are taken off the list.

## 0.19.9 (2026-12-13)
- **One listing per item.** When another mod sells on the store an item that Company R&D also sells (a Jailbird, a Hand grenade, Buyable Shotgun Plus's shotgun and shells, a Kitchen knife, a Crowbar ...), only Company R&D's listing is kept: the other one is taken off the store page and can't be bought, so the item comes once it's researched. Typing its name orders Company R&D's if it's researched, or says to research it. The game's own store items are never affected. Each replaced listing is logged once.
- With Store Sections 0.3.0, the weapons go in its new MELEE, GUNS and EXPLOSIVES & TRAPS sections.

## 0.19.8 (2026-12-13)
- With Store Sections, all of Company Armor's gear goes in ARMOR (the Bracing harness and Gorget were in COMPANY R&D), except its tools: the Web cutters are under TOOLS (they were under WEAPONS).

## 0.19.7 (2026-12-13)
- With Store Sections, every piece of gear Company R&D can sell gets its store section as soon as the terminal starts, locked or not, and the log lists the plan once ("Store Sections plan: ... in ..."), so it can be checked on a fresh save. Nothing else changes.

## 0.19.6 (2026-12-13)
- **Store Sections puts our gear in the usual store sections.** With Store Sections 0.2.0 or later, the gear you've unlocked is listed under the store's own headings instead of below them: weapons (and what stuns or stops an enemy) under WEAPONS, the Flare Pack and Elite Flashlight under LIGHTS, the Ceiling Hook, Specimen Jar, Trap Jammer and Stim Shot under TOOLS, the beacons and the LIDAR Pulse under UTILITY. Only gear that fits none of them (Spore Bomb, Slime Trap, Shade Cloak, Music Box Decoy) gets a COMPANY R&D section; another mod's armor sold through Company R&D gets ARMOR. Without Store Sections nothing changes.

## 0.19.5 (2026-12-13)
- **Traps aren't monsters.** With Extermination Crew 0.4.20 or later, mobs that can't move at all (the Vile Vending Machine, Lethal Anomalies' Spark Tower and Tour Bus) count as traps: a safe turret never fires at them (a shot Tour Bus blows up), and they never set off a safe spike trap or mine.

## 0.19.4 (2026-12-12)
- **The terminal says CRD everywhere.** The main `CRD` page still told you to type `RND PICK`, and `CRD PICK` and `CRD PROJECTS` said `RND PROJECTS` in two of their lines. They say `CRD` now; typing `RND` still works as before. The wiki's command names say `CRD` too.
- No change to how anything plays. (For testers: the self-test's battery-gun checks now put the Hoarding bug where the gun can see it, and say so when they can't, instead of reporting "no effect"; the CRD check reads every terminal page.)

## 0.19.3 (2026-12-12)
- **The effects list shows again after loading a save or joining a game.** Researched upgrades kept working after a reload (they're read from the save every time they apply), but the list could stay empty. The ways that could happen are closed: its key (J) also fired while typing in other mods' text boxes or with the pause menu open, hiding the list without a word until the game was restarted; and a player who joined could miss the host's research if the first ask went unanswered. Now the key is ignored while you type elsewhere and says on screen when it hides the list, every load or join shows the list again, a joining player keeps asking the host until its research arrives, and researched upgrades no longer wait for the player's name to be known.
- **The log says what's in force** after a save loads (`Research in force after loading this save: ...`), and on each other player once the host's research arrives.
- **Robot names:** look at a research robot (within about 4 m) and its name fades in above its head, with what it's working on underneath. Only on your screen; it fades when you look away. `[Interface] RobotNames` turns it off.

## 0.19.2 (2026-12-12)
- **For other mods: `Api.HideProject(id, reason)` and `Api.ShowProject(id, reason)`.** A mod can hide a research project with its own reason; it stays hidden while any mod still has a reason, so two mods that both switch the same project can't undo each other (`TurnOff` is one switch for everyone). `Api.HiddenBecause(id)` lists the reasons. No Locked Doors uses it to hide the Lockpicker upgrades.

## 0.19.1 (2026-12-12)
- **The terminal word is now `CRD`** (for Company R&D), matching `CRD STORE` and `CRD SCRAP`. `CRD`, `CRD PROJECTS` (with every section, page and name), `CRD PICK`, `CRD STATUS`, `CRD UNLOCKED`, `CRD ITEMS`, `CRD MOONS`, `CRD CODEX` and `CRD COLLECTION` are what the help page, the page footers ("next page: `CRD PROJECTS OFFENSE 2`") and the tips show.
- **`RND` still works** as another name for every one of them, so nothing you're used to typing breaks.

## 0.19.0 (2026-12-12)
- **`RND PROJECTS` is one short screen.** A big modpack can have well over 100 research projects, which was a lot to scroll through. The first screen now shows only the three kinds (offense, defense, gear), with how many projects each has and how many your scrap can research right now.
- **Short lists, a page at a time.** `RND PROJECTS OFFENSE` (or `DEFENSE`, `GEAR`) lists one line per project: the name to type, its level and top level, `NOW` if your scrap can research it now, and `ACTIVE` if a robot is working on it. 12 to a page; `RND PROJECTS OFFENSE 2` is the next page, and the bottom of each page says so. `RND PROJECTS <name>` still shows that item's table of scrap and stats.
- **`RND PROJECTS NOW`:** only the projects the scrap you have right now can research (in the ship, in your hands or pockets, or on a bench today), checked the same way the bench checks it.
- **`RND PICK <name>`: change a bench's project from the terminal**, like **R** at the bench and with the same rules: only on the day the scrap goes on the bench (until you leave the Company), only projects that scrap can research, and only if you're allowed to manage research (`AnyoneCanUse`, else the host). Add a stat to pick it (`RND PICK SHOVEL SPEED`), or a robot's name when two benches could take it. `RND PICK` on its own shows each bench that can still change and what it could be. When it can't, it says why.
- `Spoilers` still applies: projects you haven't discovered stay hidden and are only counted.

## 0.18.2 (2026-12-12)
- **A repaired robot always gets a station you can see.** A new robot was put in the next spot along the row whatever was there, so it could end up inside a wall or off the floor at the Company. Now a spot needs floor and room to stand; if the next one along isn't clear, the robot goes further along the row, or to the other side of it.
- **Switching a research project is easier to find.** The day you put scrap on a bench, **R** changes which project it goes to. That key is now in the top-right tips while you look at the scrap, it also works while you look at the bench, the bench menu says so, and so do `RND` and `RND STATUS` on the terminal. Once you leave the Company, the project is locked in.
- **The log says what happened to research.** When you land at the Company, one line per robot says whether its research is finished and waiting, or when it's due. Finishing a robot repair, confirming it, and every reason a confirm does nothing (not finished yet, not at the Company) are logged too, as is a station that can't find a spot.

## 0.18.1 (2026-12-12)
- **`RND PROJECTS` follows the `Spoilers` setting**, like `RND ITEMS` and the bench. With Spoilers off (the default), only scrap your crew has held at a bench is named, and only projects that scrap feeds or that you've researched; the rest show as ??? with how many more there are to discover. With Spoilers on, it lists everything, as before. Each player's own setting counts.

## 0.18.0 (2026-12-12)
- **New terminal page: `RND PROJECTS`.** Every research project, in three sections by what it improves: offense, defense and gear. Each item has a table of the scrap that improves each of its stats (damage, speed, uses...), built from the scrap actually in your game, modded scrap included. `RND PROJECTS OFFENSE` (or `DEFENSE`, `GEAR`) shows one section, `RND PROJECTS SHOVEL` one item.
- **For other mods:** `Api.AtCompany`, `KeepsItemsAtCompany`, `KeepsStorageWhenFired`, and the events `StorageRestored` and `StorageFired`, so mods that keep their own things at the Company don't have to guess when Company R&D has put its items back; `Api.HasProject`, `ProjectsFedBy`, `SetLevel` and `SetSection`.

## 0.17.0 (2026-12-10)
- **Safe Landmines and Safe Turrets now cover every landmine and turret**, not only the ones your crew set down. Monsters set off safe landmines.
- **New research: Safe Spike Traps.** Spike roof traps never crush players. A laser-triggered one slams when a monster crosses its laser instead.
- **New: Safe research for other mods' traps, when they're installed** (setting `[Other mods] SafeModdedTraps`, on by default): Surfaced's Big Bertha and Old Seamine (monsters set them off, the blast spares players), Bozoros's banana peels (monsters slip instead of players) and gullible writing (does nothing to players), and SCP-106's corrosion traps (players pass through; other monsters get hurt).

## 0.16.0 (2026-12-10)
- **New research: Safe Landmines and Safe Turrets.** Once researched, a landmine or turret your crew packed up and set back down leaves players alone: the landmine doesn't go off under you and its blast doesn't hurt you, and the turret never aims at you and shoots monsters instead. The game's own traps stay as they are. Each has its usual `Enabled` setting.

## 0.15.0 (2026-12-09)
- **New: research for three other mods, when they're installed.** Each has its own setting in `[Other mods]`, on by default; the host's setting applies to everyone.
  - **SCPequipment:** the Jailbird is a weapon research project; once researched, CRD STORE sells it (priced like the other weapons, from its damage and swing speed). `SCPequipmentJailbird`.
  - **Elite Flashlight:** the Elite-flashlight is a research project once the Pro-flashlight has been upgraded, then sold in CRD STORE; the game's store stops selling it. `EliteFlashlight`.
  - **Reserved Item Slots:** each reserved slot (flashlight, walkie, weapon...) is a "Utility belt" research project for the whole crew; the slots start locked and the terminal's RESERVED page points to the research instead of selling them. `ReservedItemSlots`. Off = that mod's own settings decide, as before.
- A project that needs a vanilla item's upgrade first now counts any researched step of that upgrade.

## 0.14.1 (2026-12-09)
- Smaller: the setup at the start of a lobby is one game patch instead of three, and a part that fails no longer stops the others. No change in what you see.

## 0.14.0 (2026-12-09)
- **New for other mods:** `Api.AddLevels` with a cap of 0 has no cap (researched forever, like Company R&D's own passive gear); `Api.SetMaxLevel` changes the cap later; `Api.TurnOff` turns any project off (or back on) as if its setting were off, the host's call counting for everyone; `Api.IsOn` reads it. Made for Lategame Research, which turns Lategame Upgrades' upgrades into research.
- **Scrap spread:** a project another mod adds with no recipe at all gets its share of scrap too (the average number of kinds per project), from the scrap that feeds the fewest projects. With no such mod nothing changes.
## 0.13.0 (2026-12-09)
- **New for other mods:** research with levels. `Api.AddLevels` adds a crew project that can be researched further after it's unlocked, up to a cap; `Api.GetLevel` reads how far the crew got (on a client, the host's research). `Api.AddItemGear` takes an optional cap too, so an item's project can keep going after it's sold. Made for Company Armor's wards and Weighted boots.

## 0.12.0 (2026-12-09)
- **Fixed: works with Wider Ship and 2 Story Ship.** Setting things down outside at the Company stretches the ship's "inside" for a moment; when that ended, Company R&D put back the size the ship had when the game started, which undid a bigger ship's own size (people and items in the new parts could count as outside the ship). It now puts back the size the ship had just before.
- **New for other mods:** `Api.AddItemGear` adds a research project that unlocks one of their items in `CRD STORE`, optionally after another project. (For the coming armor mod.)

## 0.11.0 (2026-12-09)
- **New: your unlocked gear is in the game's own store too.** The `STORE` page lists it under the game's items, marked (Company R&D), and `BUY <name>` (or just its name) orders it, like the game's items. It's the same order as `CRD STORE`: same price, same dropship. When the game has an item or word that starts the same way, the game's wins; use `CRD STORE` then.
- **New: scrap is spread more evenly over the projects.** When the game starts, no project may take more than twice the average number of kinds of scrap. One that does lets go of scrap that only fits it by a tag (never scrap its recipe names), and that scrap keeps or gets another project that never runs out. It's worked out the same way on every PC with the same mods. Scrap keeps the projects it had the first time anyone researched it, in that save, even if you add mods later. With no other mods, only Weed killer changes: it no longer takes the Jar of pickles, Perfume bottle or Pill bottle.

## 0.10.0 (2026-12-09)
- **New: buy scrap at the terminal, for research.** `CRD SCRAP` lists scrap and `CRD SCRAP <name> <amount>` orders it. It comes by dropship the next time you land at the Company. It costs 10 times its highest normal value, so selling it back is never worth it (`[Scrap store] PriceTimes`). Which scrap is listed is a setting, `[Scrap store] Listed`: scrap anyone has picked up (default), sold, researched, sold or researched, all, or off.

## 0.9.0 (2026-12-09)
- **New: set a packed-up turret or landmine back down.** Hold it on a moon and hold the interact key: it goes down at your feet, facing where you look, stays off for a few seconds so everyone can clear out (`[Traps] SetDownDelay`, default 10), then switches on. A landmine you set also goes off under monsters. Packing it up again gives back the same item, worth the same.

## 0.8.0 (2026-12-09)
- **New: research the weapons, then buy as many as you like.** The Company Knife (the game's Kitchen knife) and Shotgun Shells are new research projects (the Company Shotgun already was). With WiseWeapons installed, its Crowbar, Metal Pipe, Wooden Axe and Hand Grenade are added too; with SCPWeapons, its Chef's Knife and Invincible Katana. Once researched, CRD STORE sells them with no limit.
- **Weapon prices follow their damage.** Each weapon's price comes from how much damage it does a second, on a curve through the shovel ($30) and Buyable Shotgun Plus's shotgun ($666, or its own setting if you changed it). Things that get used up (shells, grenades) cost what the shells cost per point of damage ($20 a shell). So the knife is $65, the WiseWeapons melee weapons $30 like the shovel, the Hand Grenade $24.
- **Change: the Company Shotgun costs $666 and comes loaded, without two extra shells** (it was $250 with two shells). Shells are their own research now.
- **Fix: in the mines, broken robots were always just inside the entrance.** The mines' first room is above the elevator, and the walk to anything below it couldn't be measured, so the robot moved near the entrance always landed in that first room. Now no broken robot is ever in the first room (one the game put there by chance is moved too): the one placed near the entrance is a short walk from where the elevator lets you out at the bottom.

## 0.7.0 (2026-12-08)
- **New for other mods:** `CompanyRnD.Api.AddUnlock` lets another mod add its own research project (for example, Trail Lines' lines as something you research), and `IsResearched` tells it when the crew has.
- **Change: the pick-up tip says what scrap is for.** Every time you pick up scrap, a tip titled "Research this!" says "This can be used for Plating, Featherfall" (two projects, then how many more), so you know whether to take it to a robot or sell it. Before, it showed once per kind of item and only for some. New settings: `PickupTip` (turn it off) and `PickupTipProjects` (only say it can be researched).
- **Change: the robot says what you're researching.** Holding scrap at an idle robot, the prompt reads "Research Plating with Magic 7 ball" instead of just "Research".
- **New setting: `StartingRobots`** (Balance, default 1, up to 50): how many research robots a new game starts with, so a modpack that sends a lot through research can start with more. A save that already exists keeps the robots it has. The host's setting applies to everyone.

## 0.6.2 (2026-12-07)
- **Fix (multiplayer):** Company R&D's items (the teleporter core, thruster, gear, kits, specimens, samples, trap parts and the broken robot) now leave parenting to each player's game, like the game's own items. Before, another player picking one up could log "Only the server can reparent NetworkObjects". No change to how they play.

## 0.6.1 (2026-12-07)
- **Fix:** ship furniture you placed outside at the Company stays hidden for other players while the ship is away. Before, a player who joined (or rejoined) the game could see it standing in the ship, though the host couldn't: joining reset where their game thought it was.
- **New: the effects list says what each effect means for you.** Under each effect's name and time left, a smaller line says what changes, with the numbers at your level (such as "Falls hurt you less (64% less fall damage)"), and what happens when it runs out. The new `ShowEffectDetails` setting hides those lines if you'd rather keep the list short.

## 0.6.0 (2026-12-06)
- **Change: upgrades are permanent.** Once you research Plating, Featherfall, Hushed Steps, Low Profile, the Headlamp, the Wayfinder, Fog Vision, the Float Vest or the Hoarding Exoskeleton at a robot, the whole crew has it for the rest of the game. Researching it again makes it stronger for everyone. There's nothing to buy or turn back on, so they're no longer in `CRD STORE` and robots don't make them. Gear you carry works as before. In an existing save, everything already researched becomes permanent, and effects already running keep going until they run out.
- **Removed settings:** each passive upgrade's `Scope`, `DurationGain` and `DurationCostCurve`, and `GlobalPriceMultiplier`. Nothing is bought any more, so they did nothing. Old lines for them in your settings file are simply ignored.
- **Change: a broken robot waits near the facility entrance.** On every moon, one broken robot is a short walk inside the main entrance, so you're much more likely to find one. Any others can be anywhere, as before. How many there are hasn't changed.
- **Fix:** the research robot is there as the ship lands at the Company, even on the very first visit with a new install or modpack. Before, it only appeared once the landing was over.
- **Change: walk up to the robot to see your finished research.** When research finishes, the robot stands and waves and everyone is told. At the Company, look at its bench and press **E**: the result is applied, you see what it made, and the robot celebrates for everyone. The robot starts its next job after that. When you land at the Company with a finished research waiting, a tip reminds you. If the crew is fired before a finished research is confirmed, it counts as research still in progress, so the `ResearchInProgress` setting decides what happens to it.
- **Fix:** research that should finish on the next deadline day no longer finishes right after the new quota starts, while you're in orbit with nobody at the robot.
- **Fix:** an item you hand to a robot (or a kit you use) disappears from your hand for everyone. Before, it could stay visible in the giver's hand, on their screen and on other players', until the ship went back to orbit.
- **Fix:** ship furniture you placed outside at the Company can't be used while it's hidden away from the Company. Before, another mod could switch part of it back on (for example SCP-2006's TV, while you held a VHS tape), so an invisible piece could be used on the ship.
- **Change: the bench menu looks like the game's terminal:** a solid black panel with an orange frame, so the HUD no longer shows through. Every Company R&D tip shows under a "Company R&D" header, and the Wayfinder always uses the terminal font.
- Removed the `KeepCosmetics` setting, which never did anything (the mod has nothing of that kind to keep). An old line for it in your settings file is simply ignored.

## 0.5.5
- Test code is no longer included in the release build. No changes to how the mod plays.

## 0.5.4
- **New: LethalConfig support.** With LethalConfig installed, every setting shows in its in-game menu with the right control (sliders, dropdowns, checkboxes) and its description. Nothing changes without it, and no setting was renamed, so your settings file keeps working.

## 0.5.3 (2026-11-29)
- **New: a wiki** that explains everything, with a page and pictures for every item. It's full of spoilers!
- **New: the research benches have a new model.**
- **Fix:** if the game crashes, or you quit, during a visit to the Company, the items stored there match your save when you load it again. Before, they could be lost or doubled. (A crash at the exact moment the game is saving could still cause problems.)
- **Fix:** after the crew is fired, research and gear being made finish on the right deadline. Before, they could take far too long. Nothing finishes during the firing itself.
- **Fix:** battery guns get exactly as many shots as their bench says, at every level we checked (0 to 10). At high levels, the Turret SMG's shots aren't free any more.
- **Fix:** the Turret SMG and Disarmed turret models aren't see-through any more.
- **Fix:** Flare Packs that spawn on the ground aren't partly buried any more.
- **Everyone in the lobby needs the same version.**

## 0.5.2 (2026-11-28)
- **For other mods:** a small public interface, `CompanyRnD.Api`, lists the gear you can carry, what it costs, and whether its battery bar shows real charge. It doesn't change how the mod plays.

## 0.5.1 (2026-11-28)
- **New: `CRD STORE` on the ship's terminal** sells all the gear you've unlocked, from anywhere. Type `CRD STORE` for the list, `CRD STORE <name> <amount>` to order (up to 10 at a time), then `CONFIRM`. Everything comes by **dropship**. As with normal orders, anything left on the dropship when it leaves is lost, and getting fired cancels orders that haven't arrived.
- **Robots no longer sell gear.** At their benches you can only have them make it, for free.
- **Passive gear you buy** (Featherfall, Plating, Headlamp and so on) comes as a **kit**. Pick it up and use it to turn the effect on for yourself. It won't let you waste one on an effect you already have that's at least as good. Passive gear made by a robot still turns on when you take it.
- **New: effects list** on the left of the screen, showing which of the mod's effects are on you and how long each has left, in seconds, moons or quotas. It includes the Stim Shot, Shade Cloak and spore cloud cover, and the LIDAR Pulse and Trap Jammer you used. Press **J** to hide or show it. In the config, `ShowEffects` turns it off for good and `EffectsKey` changes the key.
- If `BuyStockVersion` is on, the (stock) items are now sold in `CRD STORE` instead of the normal store. This changes where items sit in the game's item list, so with that setting on, modded items in an existing ship save may load as different items. Back up the save first.
- All the `RND` terminal pages also work with `CRD`.
- **New: individual or global upgrades.** Each of the 9 passive upgrades now has a `Scope` setting. `Individual` (the default) works as before, only for the player who turned it on, more like vanilla. `Global` gives it to the whole crew when one player turns it on, more like Lategame Upgrades. The host's setting applies to everyone, and you can switch at any time without losing effects. If the crew already has a Global upgrade that's at least as good, the mod won't let you waste another. The effects list marks Global upgrades with "(crew)".
- **New: `GlobalPriceMultiplier`** multiplies the price of Global upgrades. The default, `n`, is the number of players in the lobby, counted each time the ship lands or goes into orbit. You can also use a number, or a number times n such as `0.5n`.
- **Host prices:** the host's `PriceMultiplier` now applies to everyone. Before, each player saw prices from their own setting.
- **Every moon now has at least one broken robot** each time you land, including modded moons that spawn scrap the usual way (not the Company). If a moon's scrap doesn't include one, it's added on top. Turning off broken robots or robot repair in the config turns this off too.
- **New models:** the Arc Rifle, Music Box Decoy, Freeze Ray, Shrink Ray, Breaching Hammer, Frag Grenade, Portable Mine, Stasis Mine, Scare Horn, Flare Pack, Spore Bomb, Slime Trap, Shade Cloak, tissue samples and kits have their own models instead of recoloured ones. Credits are in CREDITS.md.
- **Fix:** catching a specimen, taking a tissue sample or packing up a trap no longer changes the moon's scrap total or resets its collected scrap counts, which could make the end-of-day results wrong.
- **Fix:** Breaching Hammers, Frag Grenades and Portable Mines can't be used for research any more. Robots make them for free, so they could be used for free research.
- **Everyone in the lobby needs the same version.**

## 0.5.0 (2026-11-28)
- **Every piece of scrap can be researched**, including modded scrap. Each one has at least one project that never runs out (unless the settings turn all of those off). Players' bodies don't count as scrap.
- **Vanilla gear can be researched with scrap**, so you don't have to keep buying shovels to upgrade shovels. All 16 upgradeable items have their own scrap: a dust pan for the Shovel, a V-type engine for the Jetpack, a painting for Spray paint, and so on. Researching the item itself still works.
- **Modded scrap** is matched by its tags and name. If that doesn't give it a project that never runs out, it also counts as the vanilla scrap it's closest to.
- **Bring back turrets and landmines:** switch one off with the Trap Jammer or its code at the ship's terminal, look at it up close and hold the interact key (E by default) to pack it up. It becomes a heavy scrap item that you can research into the Turret SMG or Portable Mine, or sell. Their old recipes still work. Portable Mines can't be packed up. You can turn this off for turrets, landmines or both in the config.
- **Fix: the game can now find the mod's items.** They were marked as hidden, so the game's own item searches skipped them. The game uses those searches to save the ship's items, clear items left behind after a round and add up scrap. That affected every item the mod adds: gear, weapons, broken robots, teleporter cores, thrusters, specimens, tissue samples and (stock) gear. It means they now follow the game's usual rules: the ones in the ship are saved, and ones left behind on a moon are lost.
- **Fix:** items left at the Company keep what they save about themselves, such as how many uses gear has left.
- **More reliable:** the Turret SMG's model and the Portable Mine now also use the game's newer trap list.
- **Made for popular scrap mods:** scrap from 16 of them now has hand-picked research uses: ImmersiveScrap, UsualScrap, LCGoldScrapMod, PremiumScraps, ChillaxScraps, FumoCompany, TerrasScrap, Tokucade_Scrap, Generic_Scraps, MoreScraps, VoidLeak, Boom_Scraps, HSRScrapLIB, YippeeScrap, Groan_Tube_Scrap and Maxwell_ScrapItem. Mod authors' own `CompanyRnD.json` files and your `ExtraTags` setting still come first.
- **Tips:** the "Research this!" tip now appears only for items that can go towards the mod's own gear or robots, and for upgradeable vanilla gear, because all scrap has a use now.
- Cleaned up the build: the DLL no longer includes debug information. Nothing changes in the game.

## 0.4.0 (2026-11-28)
- **Per-item settings for modpack makers.** The defaults play exactly as before.
  - Turn off any item the mod adds (gear, weapons, scrap, specimens, robot repair), or any vanilla item's upgrades. Research is kept in case you turn it back on.
  - For every upgrade path of every item, set how much each level gives (`Gain`, where 0 turns the path off) and how fast its scrap cost grows (`CostCurve`).
  - The host's settings apply to everyone in the lobby.
- **Fix:** switching projects with R could pick an upgrade that was already at its maximum.
- **Bench text:** if a step won't change anything by itself, the bench says how many steps the next change takes.

## 0.3.2 (2026-11-27)
- **Fix:** the Portable Mine had no scan node, so the game logged an error every time one appeared.
- **Tested by machine:** an automated in-game self-test now checks research, buying and making gear, robot repair, every weapon on a real enemy, the Specimen Jar, every gadget inside and outside the facility, the Relay and Recall Beacons, and that one-moon effects run out (47 checks, all passing).

## 0.3.1 (2026-11-27)
- **Store page:** rewritten for players. It says what the mod is (late-game progression: upgrade everything by hunting the right scrap), how it plays, and how it works with other mods.
- **Fix:** finishing a broken-robot repair could stop research from finishing that day (an error while the new robot was added). Found by the new automated self-test.
- **Settings file renamed** to `nine78.companyrnd.cfg`; your old settings are carried over automatically.

## 0.3.0 (2026-11-27): first public release
- **Research robots** at benches on the Company moon. Bring scrap home, put it on a bench, and research finishes on the next deadline day. You pick the project after placing the item, with R.
- **Research tracks:** stronger, lasts longer or more uses, more at a time, recharges faster. There's no cap; each step costs more copies of the item.
- **Passive gear:** Featherfall, Plating, Hushed Steps, Low Profile, Headlamp (H toggles it), Wayfinder, Fog Vision, Float Vest and Hoarding Exoskeleton.
- **Usable gear:** Recall Beacon, Relay Beacon, LIDAR Pulse, Trap Jammer, Scare Horn, Stim Shot and Flare Pack.
- **Weapons:** Breaching Hammer, Portable Mine (thrown), Frag Grenade, Company Shotgun, and the Turret SMG, Arc Rifle, Shrink Ray and Freeze Ray (the Freeze Ray chills, then freezes; frozen enemies take double damage).
- **Specimens:** the Specimen Jar, tissue samples from big creatures, and Spore Bomb, Slime Trap, Ceiling Hook, Shade Cloak, Stasis Mine and Music Box Decoy.
- **Upgrade paths for every piece of vanilla gear**, including the shovel, knife, flashlights, shotgun (more shells, more damage, faster reloads), zap gun, stun grenade and lockpicker.
- **The Company as a base:** items left there stay, ship furniture can be placed outside, the drop ship opens by itself, and broken robots found as scrap can be repaired into more robots.
- **164 robot colours**, plus your own.
- **Terminal pages:** `RND` (status, unlocked, items, moons, codex, collection).
- **Known rough edges:** the Turret SMG model may look see-through or sit at an odd angle. Most monster interactions were tested on the Company moon only.
