# Wiki images to collect

This is a planning list for the pages in `wiki/`. It isn't a wiki page, so don't publish it there. **Four pictures of the new bench are in the wiki** (`docs/wiki-images`), on Home, Getting-Started, Research and Robots. The rest are still needed. Pictures go in `docs/wiki-images` and need full https links, because Thunderstore doesn't show any other kind.

| Group | Images |
|---|---|
| (a) Already in the repo | 30 |
| (b) Could probably be captured automatically | 41 |
| (c) Needs a person | 31. Nine show the bench, and a script might be able to take those now (see below) |

## Read this first
- **The bench was replaced on 2026-11-29.** The new one is CC BY 4.0, with no NoAI tag or AI limits, so scripts and AI can be used on pictures of it. **The old bench is NoAI, and it's still in releases up to 0.5.2.** Only use pictures taken with a build that has the new bench. Never use a script or AI to open, describe, crop or edit one that shows the old bench. If you're not sure which bench is in a picture, a person has to look first.
- **Robots always stand at a bench in the game.** Nine pictures were put in group (c) only because of the old bench's rules. Now a self-test might be able to take some of them, once it's been run with the new bench. Each run needs the user's yes.
- **Don't reuse pictures from `BepInEx/CompanyRnD-looks` if they were taken before the new bench.** The self-test takes them at the Company, so the old bench could be in any of them. The test replaces that folder each time it runs. With the new bench, group (b) pictures can be taken at the Company too.
- **Don't use these files:**
  - Any of the old bench's files in this repo's history. They're NoAI.
  - `unity-assets/Robot/Previews/animations-sheet.png`. It was made before the new bench, and its script can add one, so it may show the old bench. Keep it away from scripts and AI unless a person has checked.
  - The `ShadeCloak` and `SampleVial` previews. They show the old colours. Group (b) has new shots to take.
- **The preview pictures weren't opened for this list.** Group (a) is based on file names, scripts and notes. If a row says a person has to check the picture, do that before using it.
- **Give credit.** The robot and all the CC BY models need a credit. Put the artist, a link to the model, the licence and any changes beside the picture, or in a credits section on the same page. `CREDITS.md` has the details for each model. CC0 models don't need a credit.
- **The Arc Rifle is noncommercial (CC BY-NC 4.0).** That covers A19 and C18. It's also why group (b) has no picture of it. Before publishing either one, decide whether the website you choose counts as noncommercial, especially if it has ads. The new bench doesn't have this limit.
- **Some models belong to the game's makers.** The Turret SMG, Disarmed turret, Disarmed landmine, placed mines, Shotgun, wrapped package and creatures use the game's models. Only use normal gameplay screenshots, and never take models or textures out of the game. Don't capture the game's own text, such as its `HELP` page.
- **Other limits:** on 2026-11-29, `tools/check_noai.py` checked all 18 Sketchfab models named in the credits and source notes, **including the robot**, using Sketchfab's API. None had a NoAI tag or AI wording in its description. Only the bench's full page has been read. The five models from other sites (CC0 in our notes) haven't been checked for AI rules.
- **Keep names out of pictures.** Before publishing, check for real names, usernames, Steam names and folder paths. Pictures with two players need the most care, so use made-up names.
- **How to set up:** commands that start with `crd` go in chat. The host needs `[Debug] Commands = true`. `RND` and `CRD STORE` go on the ship's terminal. Use a save you don't mind changing.

## Pictures of the new bench, from a test on 2026-11-29
Four of them are in `docs/wiki-images`; the rest are on the user's computer, outside this repo. The bench and robot show in all of them, and only the new bench was loaded. The best are `26-robot-working-lit.png` (research-in-progress, C5), `23-station-lit.png` (a single station), and `21-bench-lit.png`, `22-bench-above.png` and `24-scrap-on-bench.png`. The "lit" ones use an extra light. Check each one for names before using it. Credit: bench by Combinators (CC BY 4.0), robot by Andrei Milin (CC BY 4.0).

## The most useful pictures
1. **choose-project.png** (C3): shows how to choose what to research. *Use the new bench. A self-test might be able to take it.*
2. **place-scrap.png** (C2): shows how to start. *Use the new bench. A self-test might be able to take it.*
3. **terminal-store.png** (B1): shows how to buy gear.
4. **bench-menu.png** (C6): shows how to make gear for free. *Use the new bench. A self-test might be able to take it.*
5. **usable-gear-in-game.png** (B21): shows what all seven gadgets look like.
6. **specimens-row.png** (B19): shows the colours of all seven specimens.
7. **broken-robot-on-moon.png** (C27): shows what to look for on moons. *Needs a person.*
8. **pack-up-trap.png** (C30): shows how to bring back traps. *Needs a person.*

[Scrap-List](wiki/Scrap-List.md), [Modded-Scrap-List](wiki/Modded-Scrap-List.md) and [FAQ](wiki/FAQ.md) don't need pictures. The first two are tables, and the FAQ links to pages that have them.

## A picture for every item page
Every one of the 63 item pages has at least one picture listed below. Put it under *What it does*, even if its main row says a different page. The rows' credits, limits and checks still apply. **Use the first picture if you can, and the next one as a backup.** They can be used together if both help.

- **Wearable gear:** all nine kits use the same model, so A28 covers them all. Featherfall, Plating, Hushed Steps, Low Profile, the Hoarding Exoskeleton and the Float Vest don't show anything on their own, so they only have the kit. Headlamp, Wayfinder and Fog Vision also have a picture of their effect.
- **Specimens and tissue samples:** one picture covers all 7 specimens (B19), and another covers all 4 samples (B20). Name each one in the caption.
- **(Stock) versions:** these look like their normal items, so they don't need separate pictures.
- **The Arc Rifle's pictures (A19 and C18) are noncommercial.** Read the note above before publishing them.
- **New vanilla item pictures (B27 to B40), the Company Shotgun (B41) and other pictures of the game's models:** only use normal gameplay screenshots.
- **Planning, problems, settings and glossary pages** are mostly tables, so they don't need new pictures. *Keys and prompts* can use C2, C3 and C6. *Messages and tips* can use C4, and *The Company base*'s C28 also suits *What you keep and lose*. *Playing together* can use C1, if everyone's names are kept out of it.

| Item page | Pictures |
|---|---|
| Item-Arc-Rifle | C18 (`arc-rifle-beam.png`), A19 (`arc-rifle.png`) |
| Item-Boombox | B31 (`item-boombox.png`) |
| Item-Bracken-specimen | B19 (`specimens-row.png`) |
| Item-Breaching-Hammer | A16 (`breaching-hammer.png`) |
| Item-Broken-robot | B24 (`broken-robots-colours.png`), C27 (`broken-robot-on-moon.png`) |
| Item-Broken-teleporter-core | B23 (`mod-scrap-in-game.png`), A29 (`teleporter-core.png`) |
| Item-Ceiling-Hook | C23 (`ceiling-hook.png`), A25 (`grapple-hook.png`) |
| Item-Coil-head-specimen | B19 (`specimens-row.png`) |
| Item-Company-Shotgun | B41 (`item-company-shotgun.png`) |
| Item-Cracked-jetpack-thruster | B23 (`mod-scrap-in-game.png`), A30 (`jet-thruster.png`) |
| Item-Disarmed-landmine | C31 (`disarmed-traps.png`) |
| Item-Disarmed-turret | C31 (`disarmed-traps.png`) |
| Item-Earth-Leviathan-tissue-sample | B20 (`tissue-samples-row.png`) |
| Item-Extension-ladder | B33 (`item-extension-ladder.png`) |
| Item-Eyeless-dog-tissue-sample | B20 (`tissue-samples-row.png`) |
| Item-Featherfall | A28 (`gear-kit.png`) |
| Item-Flare-Pack | B13 (`flare-burning.png`), A15 (`flare-pack.png`) |
| Item-Flashlight | C9 (`flashlight-upgrade.png`) |
| Item-Float-Vest | A28 (`gear-kit.png`) |
| Item-Fog-Vision | C12 (`fog-vision.png`), A28 (`gear-kit.png`) |
| Item-Forest-Keeper-tissue-sample | B20 (`tissue-samples-row.png`) |
| Item-Frag-Grenade | A18 (`frag-grenade.png`) |
| Item-Freeze-Ray | C20 (`frozen-enemy.png`), B22 (`freeze-ray-in-game.png`) |
| Item-Headlamp | C11 (`headlamp.png`), A28 (`gear-kit.png`) |
| Item-Hoarding-bug-specimen | B19 (`specimens-row.png`) |
| Item-Hoarding-Exoskeleton | A28 (`gear-kit.png`) |
| Item-Hushed-Steps | A28 (`gear-kit.png`) |
| Item-Hygrodere-specimen | B19 (`specimens-row.png`) |
| Item-Jester-specimen | B19 (`specimens-row.png`) |
| Item-Jetpack | B32 (`item-jetpack.png`) |
| Item-Kitchen-knife | B28 (`item-kitchen-knife.png`) |
| Item-LIDAR-Pulse | B12 (`lidar-dots.png`), A11 (`lidar-device.png`) |
| Item-Lockpicker | B34 (`item-lockpicker.png`) |
| Item-Low-Profile | A28 (`gear-kit.png`) |
| Item-Music-Box-Decoy | B17 (`music-box-placed.png`), A27 (`music-box.png`) |
| Item-Old-Bird-tissue-sample | B20 (`tissue-samples-row.png`) |
| Item-Plating | A28 (`gear-kit.png`) |
| Item-Portable-Mine | A17 (`portable-mine.png`), C16 (`mine-placed.png`) |
| Item-Pro-flashlight | B29 (`item-pro-flashlight.png`) |
| Item-Radar-booster | B36 (`item-radar-booster.png`) |
| Item-Recall-Beacon | A9 (`recall-beacon.png`), B21 (`usable-gear-in-game.png`) |
| Item-Relay-Beacon | C14 (`relay-beacon-marked.png`), A10 (`relay-beacon.png`) |
| Item-Scare-Horn | A13 (`scare-horn.png`) |
| Item-Shade-Cloak | B18 (`shade-cloak-held.png`) |
| Item-Shotgun | C10 (`shotgun-shells.png`) |
| Item-Shovel | B27 (`item-shovel.png`) |
| Item-Shrink-Ray | C19 (`shrunk-enemy.png`), A20 (`shrink-ray.png`) |
| Item-Slime-Trap | B15 (`slime-trap-puddle.png`), A24 (`slime-trap.png`) |
| Item-Snare-flea-specimen | B19 (`specimens-row.png`) |
| Item-Specimen-Jar | A22 (`specimen-jar.png`), C21 (`catching-specimen.png`) |
| Item-Spore-Bomb | B14 (`spore-bomb-cloud.png`), A23 (`spore-bomb.png`) |
| Item-Spore-lizard-specimen | B19 (`specimens-row.png`) |
| Item-Spray-paint | B37 (`item-spray-paint.png`) |
| Item-Stasis-Mine | B16 (`stasis-mine-ring.png`), A26 (`stasis-mine.png`) |
| Item-Stim-Shot | C15 (`stim-sparks.png`), A14 (`stim-shot.png`) |
| Item-Stun-grenade | B39 (`item-stun-grenade.png`) |
| Item-Trap-Jammer | C13 (`jammed-trap.png`), A12 (`trap-jammer.png`) |
| Item-Turret-SMG | C17 (`turret-smg-firing.png`) |
| Item-TZP-Inhalant | B35 (`item-tzp-inhalant.png`) |
| Item-Walkie-talkie | B30 (`item-walkie-talkie.png`) |
| Item-Wayfinder | B9 (`wayfinder-bar.png`), A28 (`gear-kit.png`) |
| Item-Weed-killer | B38 (`item-weed-killer.png`) |
| Item-Zap-gun | B40 (`item-zap-gun.png`) |

## (a) Already in the repo
All paths start from the repo's main folder. None of these need any setup in the game. *File name* is the name to give the copy for the wiki. For item models, the preview should show just that model, but nobody has opened the previews to check.

| No. | Page | Heading | File name | What it should show | Where it is | Limits and checks |
|---|---|---|---|---|---|---|
| A1 | Home | Company R&D wiki | `robot-icon.png` | The mod's icon: a robot's head and shoulders | `release/icon.png` | Robot by Andrei Milin, CC BY 4.0: credit needed. `tools/blender_icon.py` only loads the robot. |
| A2 | Robots | Colours | `robot-colours-1.png` | Robot colours | `unity-assets/Robot/Previews/palettes-sheet.png` | Robot, CC BY 4.0: credit needed. The render script only loads the robot. It may not show all 164 colours. **A person should look at it before anything else does.** |
| A3 | Robots | Colours | `robot-colours-2.png` | More colours | `unity-assets/Robot/Previews/palettes-new-2026-11-27.png` | Robot, CC BY 4.0: credit needed. It isn't recorded how this sheet was put together. **It may show the old bench, so a person must check it before anything else opens it.** |
| A4 | Robots | Colours | `robot-colours-3.png` | More colours | `unity-assets/Robot/Previews/palettes-new-batch3.png` | Same as robot-colours-2.png. |
| A5 | Robots | Colours | `robot-colours-4.png` | More colours | `unity-assets/Robot/Previews/palettes-new-batch4.png` | Same as robot-colours-2.png. |
| A6 | Robots | Finding Broken robots | `broken-robot-model.png` | The Broken robot model | `unity-assets/BrokenRobot/preview.png` | Robot, CC BY 4.0: credit needed. The robot animation script can add a bench, and it isn't recorded how this preview was made. **It may show the old bench, so a person must check it before anything else opens it.** |
| A7 | Robots | Paint your own | `robot-paint-template.png` | The flat texture to paint over | `unity-assets/Robot/Textures/Robot_BaseColor_factory.png` | Robot, CC BY 4.0: credit needed. Keep it at full size, because players will paint over it. |
| A8 | Robots | Paint your own | `robot-paint-areas.png` | Which parts are panels, trim and metal (red, green and blue) | `unity-assets/Robot/Textures/Robot_PaintMask.png` | Robot, CC BY 4.0: credit needed. |
| A9 | Usable-Gear | Recall Beacon | `recall-beacon.png` | Recall Beacon, model only | `unity-assets/Props/RecallBeacon/RecallBeacon_preview.png` | CC0. The game tints this model and the preview may not, so check the colour. A group (b) shot would be more accurate. |
| A10 | Usable-Gear | Relay Beacon | `relay-beacon.png` | Relay Beacon, model only | `unity-assets/Props/RelayBeacon/RelayBeacon_preview.png` | CC0. The game tints this model and the preview may not, so check the colour. A group (b) shot would be more accurate. |
| A11 | Usable-Gear | LIDAR Pulse | `lidar-device.png` | LIDAR Pulse, model only | `unity-assets/Props/LidarDevice/LidarDevice_preview.png` | CC0. The game tints this model and the preview may not, so check the colour. A group (b) shot would be more accurate. |
| A12 | Usable-Gear | Trap Jammer | `trap-jammer.png` | Trap Jammer, model only | `unity-assets/Props/TrapJammer/TrapJammer_preview.png` | CC0. The game tints this model and the preview may not, so check the colour. A group (b) shot would be more accurate. |
| A13 | Usable-Gear | Scare Horn | `scare-horn.png` | Scare Horn, model only | `unity-assets/Props/ScareHorn/ScareHorn_preview.png` | CC BY 4.0: credit needed (ilin). |
| A14 | Usable-Gear | Stim Shot | `stim-shot.png` | Stim Shot, model only | `unity-assets/Props/StimShot/StimShot_preview.png` | CC0. The game tints this model and the preview may not, so check the colour. A group (b) shot would be more accurate. |
| A15 | Usable-Gear | Flare Pack | `flare-pack.png` | Flare Pack, model only | `unity-assets/Props/FlarePack/FlarePack_preview.png` | CC BY 4.0: credit needed (amt16). |
| A16 | Weapons | Breaching Hammer | `breaching-hammer.png` | Breaching Hammer, model only | `unity-assets/Props/BreachingHammer/BreachingHammer_preview.png` | CC BY 4.0: credit needed (MaX3Dd). |
| A17 | Weapons | Portable Mine | `portable-mine.png` | Portable Mine, model only | `unity-assets/Props/PortableMine/PortableMine_preview.png` | CC BY 4.0: credit needed (AJVFX). |
| A18 | Weapons | Frag Grenade | `frag-grenade.png` | Frag Grenade, model only | `unity-assets/Props/FragGrenade/FragGrenade_preview.png` | CC BY 4.0: credit needed (TastyTony). |
| A19 | Weapons | Arc Rifle | `arc-rifle.png` | Arc Rifle, model only | `unity-assets/Props/ArcRifle/ArcRifle_preview.png` | CC BY-NC 4.0: credit needed, **noncommercial use only** (viktorpramberg). |
| A20 | Weapons | Shrink Ray | `shrink-ray.png` | Shrink Ray, model only | `unity-assets/Props/ShrinkRay/ShrinkRay_preview.png` | CC BY 4.0: credit needed (Madeleinone). |
| A21 | Weapons | Freeze Ray | `freeze-ray.png` | Freeze Ray, model only | `unity-assets/Props/FreezeRay/FreezeRay_preview.png` | CC BY 4.0: credit needed (uriuck). The game tints this model and the preview may not, so check the colour. A group (b) shot would be more accurate. |
| A22 | Specimens | Getting the jar | `specimen-jar.png` | Specimen Jar, model only | `unity-assets/Props/SpecimenJar/SpecimenJar_preview.png` | CC0. |
| A23 | Specimens | How they work | `spore-bomb.png` | Spore Bomb, model only | `unity-assets/Props/SporeBomb/SporeBomb_preview.png` | CC BY 4.0: credit needed (Daniel Hudson). |
| A24 | Specimens | How they work | `slime-trap.png` | Slime Trap, model only | `unity-assets/Props/SlimeTrap/SlimeTrap_preview.png` | CC BY 4.0: credit needed (tamminen). |
| A25 | Specimens | How they work | `grapple-hook.png` | Ceiling Hook, model only | `unity-assets/Props/GrappleHook/GrappleHook_preview.png` | CC BY 4.0: credit needed (Shaz). |
| A26 | Specimens | How they work | `stasis-mine.png` | Stasis Mine, model only | `unity-assets/Props/StasisMine/StasisMine_preview.png` | CC BY 4.0: credit needed (clementvaugoyeau). |
| A27 | Specimens | How they work | `music-box.png` | Music Box Decoy, model only | `unity-assets/Props/MusicBox/MusicBox_preview.png` | CC BY 4.0: credit needed (Nabbakadnashr). |
| A28 | Buying-and-Making-Gear | Kits | `gear-kit.png` | Kit, model only | `unity-assets/Props/GearKit/GearKit_preview.png` | CC BY 4.0: credit needed (Марк). |
| A29 | Research | Scrap this mod adds to moons | `teleporter-core.png` | Broken teleporter core, model only | `unity-assets/Props/TeleporterCore/TeleporterCore_preview.png` | CC0. The game tints this model and the preview may not, so check the colour. A group (b) shot would be more accurate. |
| A30 | Research | Scrap this mod adds to moons | `jet-thruster.png` | Cracked jetpack thruster, model only | `unity-assets/Props/JetThruster/JetThruster_preview.png` | CC0. |

## (b) Could probably be captured automatically
**This isn't a promise that these will work.** The main session still needs to check each one. The test would need some new steps. Leave out anything that can't be kept away from stations.

| No. | Page | Heading | File name | What it should show | How to set it up | Why it could be automatic |
|---|---|---|---|---|---|---|
| B1 | Terminal-Commands | Ordering gear | `terminal-store.png` | The `CRD STORE` page with several items for sale | In orbit, at the ship terminal. Debug commands on, then `crd unlock` and `crd credits 5000`. Type `CRD STORE`. | A fixed screen that only needs typed text |
| B2 | Terminal-Commands | Ordering gear | `terminal-order.png` | The confirm or deny page for three Flare Packs | In orbit, at the ship terminal. Debug commands on, then `crd unlock` and `crd credits 5000`. Type `CRD STORE flare 3`, and stop before confirming. | A fixed screen that only needs typed text |
| B3 | Terminal-Commands | Terminal commands | `terminal-rnd.png` | The mod's list of pages. Don't capture the game's `HELP` page, because it contains the game's own text. | In orbit, at the ship terminal. Type `RND`. | A fixed screen that only needs typed text |
| B4 | Terminal-Commands | Discovering scrap | `terminal-items.png` | Part of `RND ITEMS`: scrap, where it is and what it makes | In orbit, at the ship terminal. Turn on `Spoilers`, then type `RND ITEMS`. | A fixed screen that only needs typed text |
| B5 | Terminal-Commands | Moon percentages | `terminal-moons.png` | `RND MOONS` with percentages | In orbit, at the ship terminal. Turn on `Spoilers`, then type `RND MOONS`. | A fixed screen that only needs typed text |
| B6 | Terminal-Commands | Terminal commands | `terminal-unlocked.png` | `RND UNLOCKED` with several entries | In orbit, at the ship terminal. Debug commands on, then `crd unlock` and `crd credits 5000`. Type `RND UNLOCKED`. | A fixed screen that only needs typed text |
| B7 | Specimens | Your collection | `terminal-collection.png` | `RND COLLECTION` with some creatures ticked | In orbit, at the ship terminal. Use a save with some specimens already put on benches. Their names need to be in the save's list of discovered items. | A fixed screen that only needs typed text, once the save is ready |
| B8 | Wearable-Gear | The effects list | `effects-list.png` | A close crop of the effects list, with both short and wearable effects | On Experimentation, away from stations. Use two kits, then a Stim Shot (`crd gear stim`). Press `J` if the list is hidden. | The self-test already captures this list, but at the Company. **It needs a new shot that doesn't show the old bench.** |
| B9 | Wearable-Gear | How each one works | `wayfinder-bar.png` | The bar with the main entrance and a fire exit, both with distances | Outside on Experimentation, facing the building. Have Wayfinder at effect level 3 turned on. Find an angle that shows both. | It can be captured from a fixed place and angle, if both doors are within 90 degrees |
| B10 | Usable-Gear | Number of uses | `uses-left.png` | A close crop of *Uses left*, at the top right | In orbit, `crd gear flare`. Pick it up and hold it. If it says *unlimited*, use `crd limited`. | One item or effect that can be spawned and framed without aiming at anything that moves |
| B11 | Usable-Gear | Waiting between uses | `cooldown-bar.png` | A held Trap Jammer with its battery bar about half full | On Experimentation, `crd gear jammer`. Use `crd limited` if needed. Have at least 3 uses. Use it once, then capture it after 5 seconds (cooldown level 0). | The wait is a known length, so the capture can be timed |
| B12 | Usable-Gear | LIDAR Pulse | `lidar-dots.png` | Dots showing the shape of a room | Inside the facility on Experimentation, `crd gear lidar`. Use it in a medium-sized room, and capture it about 1 second later. | The dots stay for at least 6 seconds. The room can be different each time. |
| B13 | Usable-Gear | Flare Pack | `flare-burning.png` | A flare's red light in a dark place | Inside the facility on Experimentation, `crd gear flare`. Use it, then step back. | It burns for at least 90 seconds. It needs somewhere dark enough. |
| B14 | Specimens | How they work | `spore-bomb-cloud.png` | The cloud from outside | Outside on Experimentation, `crd gear sporebomb`. Use it, then step back about 10 m. | It lasts at least 15 seconds and stays still |
| B15 | Specimens | How they work | `slime-trap-puddle.png` | The puddle on flat ground, with no creatures | Outside on Experimentation, `crd gear slimetrap`. Use it, step back and look down. | It lasts at least 30 seconds and stays still |
| B16 | Specimens | How they work | `stasis-mine-ring.png` | The rings of a Stasis Mine that has been placed | Outside on Experimentation, `crd gear stasis`. Use it, step back and look down. | It can stay for 10 minutes if no enemies go near it |
| B17 | Specimens | How they work | `music-box-placed.png` | The ring of a placed Music Box Decoy. Once placed, it has no music box model. | Outside on Experimentation, `crd gear decoy`. Use it, step back and look down. | It lasts at least 20 seconds and stays still |
| B18 | Specimens | How they work | `shade-cloak-held.png` | The held Shade Cloak, in its game colours. Don't use the repo preview, because it shows its old colours. | In orbit, `crd gear cloak`. Pick it up and hold it. | One item or effect that can be spawned and framed without aiming at anything that moves |
| B19 | Specimens | What you can collect | `specimens-row.png` | All 7 specimens in a row, showing their different colours | In orbit. A test needs to spawn each one by name, because `crd` can't. Put them down with names below. | A test can place still items by name |
| B20 | Specimens | What you can collect | `tissue-samples-row.png` | All 4 tissue samples in a row, in their game colours | In orbit. A test needs to spawn each one by name, because `crd` can't. Don't use the old SampleVial preview. | A test can place still items by name |
| B21 | Usable-Gear | Recipes | `usable-gear-in-game.png` | All seven gadgets in a row, in their game colours. This could replace the tinted models in group (a). | In orbit, `crd gear` with `recall`, `relay`, `lidar`, `jammer`, `scare`, `stim` and `flare`. Put them in a row. | One item or effect that can be spawned and framed without aiming at anything that moves |
| B22 | Weapons | Battery guns | `freeze-ray-in-game.png` | The Freeze Ray on the floor, in its game colours | In orbit, `crd gear freeze`. Put it on a clear part of the floor. | One item or effect that can be spawned and framed without aiming at anything that moves |
| B23 | Research | Scrap this mod adds to moons | `mod-scrap-in-game.png` | A teleporter core, thruster and Broken robot in a row, in their game colours | In orbit. `crd scrap` includes the teleporter core. Use `crd brokenbot` for the Broken robot. A test needs to spawn the thruster by name, because `crd scrap` doesn't include it. | One item or effect that can be spawned and framed without aiming at anything that moves |
| B24 | Robots | Repairing one | `broken-robots-colours.png` | Several Broken robots in different colours | In orbit, `crd brokenbot 6`. Arrange them after their colours load. **Keep them away from stations.** | They stay still, but each colour depends on its network ID and is hard to predict |
| B25 | Settings | Every gear and vanilla section | `settings-file.png` | One gear section and its explanations, in a plain text editor | Start the game once to make the settings file, then open `nine78.companyrnd.cfg`. Crop the picture so no folder path or username shows. | It's plain text, so it doesn't need to be captured in game |
| B26 | Other-Mods | For mod authors: CompanyRnD.json | `example-mod-tags.png` | A `CompanyRnD.json` file in an example plugin folder. This is optional, because the page already has the text. | Use an example folder, and crop the picture so no username shows. | It's plain text, so it doesn't need to be captured in game |
| B27 | Item-Shovel | What it does | `item-shovel.png` | The Shovel being held in the ship | `crd test` puts one in the ship, then lands at the Company. Pick up the Shovel and hold it in the ship. | One still item that can be picked up and held. **The model belongs to the game's makers,** so only use a normal gameplay screenshot. Don't take the model or textures out of the game. |
| B28 | Item-Kitchen-knife | What it does | `item-kitchen-knife.png` | The Kitchen knife being held in the ship | `crd test` puts one in the ship, then lands at the Company. Pick up the Kitchen knife and hold it in the ship. | One still item that can be picked up and held. **The model belongs to the game's makers,** so only use a normal gameplay screenshot. Don't take the model or textures out of the game. |
| B29 | Item-Pro-flashlight | What it does | `item-pro-flashlight.png` | The Pro-flashlight being held in the ship | `crd test` puts one in the ship, then lands at the Company. Pick up the Pro-flashlight and hold it in the ship. | One still item that can be picked up and held. **The model belongs to the game's makers,** so only use a normal gameplay screenshot. Don't take the model or textures out of the game. |
| B30 | Item-Walkie-talkie | What it does | `item-walkie-talkie.png` | The Walkie-talkie being held in the ship | `crd test` puts one in the ship, then lands at the Company. Pick up the Walkie-talkie and hold it in the ship. | One still item that can be picked up and held. **The model belongs to the game's makers,** so only use a normal gameplay screenshot. Don't take the model or textures out of the game. |
| B31 | Item-Boombox | What it does | `item-boombox.png` | The Boombox being held in the ship | In orbit, use `crd credits 5000` and buy one from the game's store if it's on sale. Otherwise, a test needs to spawn one by name. Pick it up in the ship after it's been delivered. Hold it where the background is plain. | One still item that can be picked up and held. **The model belongs to the game's makers,** so only use a normal gameplay screenshot. Don't take the model or textures out of the game. |
| B32 | Item-Jetpack | What it does | `item-jetpack.png` | The Jetpack being held in the ship | `crd test` puts one in the ship, then lands at the Company. Pick up the Jetpack and hold it in the ship. | One still item that can be picked up and held. **The model belongs to the game's makers,** so only use a normal gameplay screenshot. Don't take the model or textures out of the game. |
| B33 | Item-Extension-ladder | What it does | `item-extension-ladder.png` | The Extension ladder being held in the ship | In orbit, use `crd credits 5000` and buy one from the game's store if it's on sale. Otherwise, a test needs to spawn one by name. Pick it up in the ship after it's been delivered. Hold it where the background is plain. | One still item that can be picked up and held. **The model belongs to the game's makers,** so only use a normal gameplay screenshot. Don't take the model or textures out of the game. |
| B34 | Item-Lockpicker | What it does | `item-lockpicker.png` | The Lockpicker being held in the ship | `crd test` puts one in the ship, then lands at the Company. Pick up the Lockpicker and hold it in the ship. | One still item that can be picked up and held. **The model belongs to the game's makers,** so only use a normal gameplay screenshot. Don't take the model or textures out of the game. |
| B35 | Item-TZP-Inhalant | What it does | `item-tzp-inhalant.png` | The TZP-Inhalant being held in the ship | In orbit, use `crd credits 5000` and buy one from the game's store if it's on sale. Otherwise, a test needs to spawn one by name. Pick it up in the ship after it's been delivered. Hold it where the background is plain. | One still item that can be picked up and held. **The model belongs to the game's makers,** so only use a normal gameplay screenshot. Don't take the model or textures out of the game. |
| B36 | Item-Radar-booster | What it does | `item-radar-booster.png` | The Radar-booster being held in the ship | `crd test` puts one in the ship, then lands at the Company. Pick up the Radar-booster and hold it in the ship. | One still item that can be picked up and held. **The model belongs to the game's makers,** so only use a normal gameplay screenshot. Don't take the model or textures out of the game. |
| B37 | Item-Spray-paint | What it does | `item-spray-paint.png` | The Spray paint being held in the ship | In orbit, use `crd credits 5000` and buy one from the game's store if it's on sale. Otherwise, a test needs to spawn one by name. Pick it up in the ship after it's been delivered. Hold it where the background is plain. | One still item that can be picked up and held. **The model belongs to the game's makers,** so only use a normal gameplay screenshot. Don't take the model or textures out of the game. |
| B38 | Item-Weed-killer | What it does | `item-weed-killer.png` | The Weed killer being held in the ship | In orbit, use `crd credits 5000` and buy one from the game's store if it's on sale. Otherwise, a test needs to spawn one by name. Pick it up in the ship after it's been delivered. Hold it where the background is plain. | One still item that can be picked up and held. **The model belongs to the game's makers,** so only use a normal gameplay screenshot. Don't take the model or textures out of the game. |
| B39 | Item-Stun-grenade | What it does | `item-stun-grenade.png` | The Stun grenade being held in the ship | `crd test` puts one in the ship, then lands at the Company. Pick up the Stun grenade and hold it in the ship. | One still item that can be picked up and held. **The model belongs to the game's makers,** so only use a normal gameplay screenshot. Don't take the model or textures out of the game. |
| B40 | Item-Zap-gun | What it does | `item-zap-gun.png` | The Zap gun being held in the ship | `crd test` puts one in the ship, then lands at the Company. Pick up the Zap gun and hold it in the ship. | One still item that can be picked up and held. **The model belongs to the game's makers,** so only use a normal gameplay screenshot. Don't take the model or textures out of the game. |
| B41 | Item-Company-Shotgun | What it does | `item-company-shotgun.png` | A Shotgun and two Ammo side by side on the ship floor | In orbit, `crd gear shotgun`. Put them next to each other, then move back. | The items stay still. **The model belongs to the game's makers,** so only use a normal gameplay screenshot. Don't take the model or textures out of the game. |

## (c) Needs a person
| No. | Page | Heading | File name | What it should show | How to set it up | Why it needs a person, and limits |
|---|---|---|---|---|---|---|
| C1 | Home | Company R&D wiki | `home-base.png` | Two or three robots at their benches, in different colours | At the Company. `crd robot` adds robots. Give some of them jobs. | **Only use a build with the new bench.** A self-test might be able to take this one. Bench by Combinators, CC BY 4.0, and robot by Andrei Milin, CC BY 4.0: credit both if they show. |
| C2 | Getting-Started | Your first research | `place-scrap.png` | Holding a Dust pan at an idle bench, with the prompt showing | At the Company, with an idle robot. Hold a Dust pan and look at the bench, but don't press E. | **Only use a build with the new bench.** A self-test might be able to take this one. Bench by Combinators, CC BY 4.0, and robot by Andrei Milin, CC BY 4.0: credit both if they show. |
| C3 | Getting-Started | An example | `choose-project.png` | The Dust pan on the bench, with its project and the R prompt showing | Press E to place it. Look at the Dust pan on the bench, and use R to choose *Shovel: stronger*. | **Only use a build with the new bench.** A self-test might be able to take this one. Bench by Combinators, CC BY 4.0, and robot by Andrei Milin, CC BY 4.0: credit both if they show. |
| C4 | Getting-Started | The "Research this!" tip | `research-tip.png` | The tip after picking up useful scrap | On a moon, pick up a Hairdryer. Nobody can have put one on a bench in this save, and you can't have seen its tip since starting the game. | **Don't show the old bench.** The tip disappears quickly, so timing matters. A test might be able to take this one later. |
| C5 | Research | What you can improve | `research-in-progress.png` | A robot working on scrap | At the Company, start any project and look from the side. | **Only use a build with the new bench.** A self-test might be able to take this one. Bench by Combinators, CC BY 4.0, and robot by Andrei Milin, CC BY 4.0: credit both if they show. |
| C6 | Buying-and-Making-Gear | Making | `bench-menu.png` | The bench menu with gear to make. The bench may show behind it. | `crd unlock`. At the Company, look at an idle bench with empty hands and press E. | **Only use a build with the new bench.** A self-test might be able to take this one. Bench by Combinators, CC BY 4.0, and robot by Andrei Milin, CC BY 4.0: credit both if they show. |
| C7 | Buying-and-Making-Gear | Making | `finished-gear.png` | Finished gear wrapped on the bench, with the take prompt | Have a robot make gear, then visit the Company on the deadline day. `crd finish` only finishes research. Look at the package. | **Only use a build with the new bench.** A self-test might be able to take this one. Bench by Combinators, CC BY 4.0, and robot by Andrei Milin, CC BY 4.0: credit both if they show. |
| C8 | Buying-and-Making-Gear | The dropship | `dropship-delivery.png` | An open dropship with the mod's gear beside it | Order several different items with `CRD STORE`. Wait for the dropship at the Company. | **Don't show the old bench.** It needs good timing and composition. It also shows the game's own model. |
| C9 | Upgrading-Vanilla-Items | What each upgrade does | `flashlight-upgrade.png` | A normal Flashlight beside an upgraded one, in the same dark place | Use the same spot and brightness for both. Take one at level 1. Take the other after several effect upgrades, then label both levels. | **Don't show the old bench.** Both shots need to match. They include the game's own assets. |
| C10 | Upgrading-Vanilla-Items | Details | `shotgun-shells.png` | An upgraded Shotgun with more than two shells loaded | Research Shotgun duration at least once, then use Ammo to load three shells or more. Show the shell count. | **Don't show the old bench.** It needs several reloads. It includes the game's own model. |
| C11 | Wearable-Gear | How each one works | `headlamp.png` | Another player's Headlamp lighting a dark corridor | Inside the facility, with two players. One turns on their Headlamp and the other takes the picture. | **Don't show the old bench.** It needs two players. |
| C12 | Wearable-Gear | How each one works | `fog-vision.png` | The same foggy view with and without Fog Vision | Use a foggy moon, with the same place, angle and time of day for both. | **Don't show the old bench.** The weather and view need to match. |
| C13 | Usable-Gear | Trap Jammer | `jammed-trap.png` | A turret or landmine with a yellow ring | Find a trap inside a facility, then use the jammer in range. | **Don't show the old bench.** It needs a nearby trap and a safe angle. It includes the game's own model. |
| C14 | Usable-Gear | Relay Beacon | `relay-beacon-marked.png` | The message after marking a spot | `crd gear relay`, then use it once on a moon. | **Don't show the old bench.** The message disappears quickly, so timing matters. A test might be able to take this one later. |
| C15 | Usable-Gear | Stim Shot | `stim-sparks.png` | Green sparks around another player | Two players. One uses a Stim Shot, and the other takes the picture straight away. | **Don't show the old bench.** It needs two players, and the sparks only last 0.6 seconds. |
| C16 | Weapons | Portable Mine | `mine-placed.png` | A thrown Portable Mine that has become a landmine | `crd gear mine`. Throw it more than 2 m away on flat ground, then wait for it to land and appear. | **Don't show the old bench.** It's dangerous and needs good aim. The placed mine is the game's own model. |
| C17 | Weapons | Turret SMG | `turret-smg-firing.png` | The gun and its yellow flash | `crd gear smg`. Hold it somewhere dark and fire. | **Don't show the old bench.** The flash only lasts 0.06 seconds. **The gun's model is copied from the game.** Use normal gameplay shots only, and never take the model out of the game. |
| C18 | Weapons | Arc Rifle | `arc-rifle-beam.png` | The green beam hitting an enemy | `crd gear arc` and `crd enemy hoarding bug`. Aim and fire. | **Don't show the old bench.** It needs a moving target, and the beam only lasts 0.25 seconds. **The Arc Rifle is CC BY-NC 4.0: credit needed, noncommercial use only.** |
| C19 | Weapons | Shrink Ray | `shrunk-enemy.png` | A shrunk enemy beside a normal one of the same kind | `crd gear shrink`, then `crd enemy hoarding bug` twice. Hit one of them and find an angle that shows both. | **Don't show the old bench.** It needs fighting and a good angle. It includes the game's own creatures. |
| C20 | Weapons | Freeze Ray | `frozen-enemy.png` | A blue, frozen enemy with icy dots | `crd gear freeze` and `crd enemy hoarding bug`. Keep hitting it, with less than 6 seconds between hits, until it freezes. That takes 4 hits at effect level 1. | **Don't show the old bench.** It needs fighting, aim and timing. It includes one of the game's own creatures. |
| C21 | Specimens | Small creatures | `catching-specimen.png` | Using a Specimen Jar on a shrunk Hoarding bug | `crd gear jar` and `crd gear shrink`, then `crd enemy hoarding bug`. Shrink the bug, then get close with the jar. | **Don't show the old bench.** It needs fighting and timing. It includes one of the game's own creatures. |
| C22 | Specimens | Big creatures | `taking-sample.png` | The message after taking a sample from a living big creature | `crd gear jar` and `crd enemy mouthdog`. Get close enough to take a sample. Do this on a save you don't mind losing. | **Don't show the old bench.** It's dangerous and needs good timing. It includes one of the game's own creatures. |
| C23 | Specimens | How they work | `ceiling-hook.png` | A player being pulled up, with the rope and claw showing | `crd gear hook`. Aim at a ledge and fire. A second player should take the picture. | **Don't show the old bench.** It needs two players, and only lasts a moment. |
| C24 | Robots | What robots do | `robot-sleeping.png` | A sleeping robot that has no job | At the Company, with an idle robot. To keep its head from turning, stand more than 25 m away or behind it. | **Only use a build with the new bench.** A self-test might be able to take this one. Bench by Combinators, CC BY 4.0, and robot by Andrei Milin, CC BY 4.0: credit both if they show. |
| C25 | Robots | What robots do | `robot-celebrating.png` | A robot celebrating | At the Company, with research in progress. Face the robot and type `crd finish`. | **Only use a build with the new bench.** A self-test might be able to take this one. Bench by Combinators, CC BY 4.0, and robot by Andrei Milin, CC BY 4.0: credit both if they show. |
| C26 | Robots | Moving a station | `moving-station.png` | A station snapping into place beside another one | At the Company with at least two stations. Press B at one with empty hands, then move it close to a free space beside another. | **Only use a build with the new bench.** A self-test might be able to take this one. Bench by Combinators, CC BY 4.0, and robot by Andrei Milin, CC BY 4.0: credit both if they show. |
| C27 | Robots | Finding Broken robots | `broken-robot-on-moon.png` | A Broken robot where it spawned inside a facility | Land on any moon that spawns scrap. Find one that hasn't been moved. | **Don't show the old bench.** Its place is random, so you have to look for it. Robot, CC BY 4.0: credit needed. |
| C28 | The-Company-Base | Storage | `company-storage.png` | Items on the ground at the Company after coming back | Leave several items in a tidy group outside the ship. Go to another moon, then come back. | **Don't show the old bench.** It needs a return trip and a good composition. |
| C29 | The-Company-Base | Ship furniture | `company-furniture.png` | Furniture arranged outside the ship | Land at the Company and press B at pieces of ship furniture to place them outside. | **Don't show the old bench.** It needs a good composition. It includes the game's own furniture. |
| C30 | The-Company-Base | Packing up turrets and landmines | `pack-up-trap.png` | The prompt or progress while packing up a turret | Inside a facility, switch off a turret with a Trap Jammer or its terminal code. Get within 3 m, then hold the interact key. | **Don't show the old bench.** It needs a safe angle and good timing. It includes the game's own model. |
| C31 | The-Company-Base | Packing up turrets and landmines | `disarmed-traps.png` | A Disarmed turret and a Disarmed landmine side by side | Pack up one of each and put them together in the ship. | **Don't show the old bench.** You have to find both traps first. **Both models are copied from the game.** Use normal gameplay shots only, and never take the models out of the game. |
