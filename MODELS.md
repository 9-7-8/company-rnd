---
title: How to grab 3D models for the mod
by: claude
reviewed: no
date: 2026-11-27
---

# Grabbing Sketchfab models (Claude's draft)

## What to download
1. On the model's Sketchfab page, click **Download 3D Model**.
2. Pick, in this order:
   1. **Original format**, if it's **.fbx** or **.blend**. This is the best option.
   2. Otherwise, **glTF** (the zip version, not USDZ).
   3. Avoid **.obj**-only models if you can, because they often lose their textures.
3. **Keep the zip exactly as downloaded.** Don't unzip it or rename what's inside, since textures are linked by file name.

Blender 4.4 is on the laptop, so I can convert anything to the format Unity needs myself. Unity itself isn't installed yet. We'll need Unity 2022.3.62 before models go into the game.

## Where to put it
One folder per model under `assets-source\\`, named after what it's for:

```
assets-source\
  robot\
    model.zip            ← the download, untouched
    source.txt           ← 3 lines, see below
  broken-teleporter-core\
    model.zip
    source.txt
```

`source.txt` holds:
```
url: <the Sketchfab page link>
author: <the artist's name as shown on the page>
licence: <exactly as shown, e.g. CC Attribution>
```

## What makes a good pick
- **Low poly**, to match Lethal Company's look. The triangle count is on the page, under "Triangles":
  - scrap item: under about **5,000**
  - robot: under about **20,000**
  - display cages and shelves: under about **10,000**
- **Simple textures.** A model with a colour texture (a "base color" or "albedo" map) is enough. Painted or flat-coloured models suit the game best. Photo-scanned models look out of place.
- **The robot needs a rig** (a skeleton) if it's going to move. On Sketchfab, tick **Animated** or **Rigged** in the search filters. One model is enough for the palette swaps, because I recolour its texture.
- One model per item. Variants come from recolouring.

## Licences: check before downloading
- **Fine:** CC0, CC Attribution (CC-BY). CC-BY means crediting the artist; I'll keep a credits file from the `source.txt` files.
- **Fine: NonCommercial (NC) and ShareAlike (SA)** (corrected 2026-11-27, the user). The mod is free, with its source public, so it counts as noncommercial. It must never be sold or paywalled. With SA, our changed version of the model stays under the same licence; note that in CREDITS.md.
- **Originals go in the repo (the user, 2026-11-28: "Include the models in the repo if their license allows it, in the spirit of gpl"):** put each used model's untouched files in `model-sources/<Prop>/` with a `source.txt`. Leave out models we don't use.
- **The bench was replaced on 2026-11-29,** at the user's request. The old one was tagged NoAI. The new one (Metal Table by Combinators, CC BY 4.0) has no NoAI tag or AI limits; its full Sketchfab page and API data were both checked that day. The old one is still in this repo's history and in releases up to 0.5.2, so **don't open, convert or preview it with AI, or use AI on pictures of it** (including older screenshots of the game).
- **Also skip (Claude's choice, 2026-11-28):** anything tagged **NoAI** (Claude does the conversion), and anything made on commission for someone else, because the client may own some of the rights.
- **Not fine:** NoDerivatives (ND), because we have to change the model. Also avoid Sketchfab Store purchases ("Standard" or "Editorial" licence), because their terms limit redistribution. Mod files can be unpacked, so treat them as redistributed.

## Recoloured game items (2026-11-28)
**Done: every item below has its own model**, found by Claude on the main PC. All are CC BY 4.0 except the Arc Rifle (CC BY-NC 4.0). The first Arc Rifle model (tagged NoAI) and the first music box (made on commission for another game) weren't used. "Looks like" is the game item each one used to borrow.

| Item | Looks like | Folder |
|---|---|---|
| Arc Rifle | Pro-flashlight | `arc-rifle` |
| Freeze Ray | Pro-flashlight | `freeze-ray` |
| Shrink Ray | Pro-flashlight | `shrink-ray` |
| Breaching Hammer | Shovel | `breaching-hammer` |
| Frag Grenade | Stun grenade | `frag-grenade` |
| Portable Mine | Stun grenade | `portable-mine` |
| Stasis Mine | Stun grenade | `stasis-mine` |
| Kits for passive gear (9, new in 0.5.1; one model for all) | Gift box, not recoloured | `gear-kit` |
| Scare Horn | Airhorn | `scare-horn` |
| Flare Pack | Old phone | `flare-pack` |
| Spore Bomb | Easter egg | `spore-bomb` |
| Slime Trap | Jar of pickles | `slime-trap` |
| Shade Cloak | Tragedy mask | `shade-cloak` |
| Music Box Decoy | Toy robot | `music-box-decoy` |

**Recolours of our own models:** the 7 specimens share the Specimen Jar's model, and the 4 tissue samples share a vial. **Copied from the game on purpose:** the Turret SMG, Disarmed turret, Disarmed landmine, Company Shotgun and (stock) items.

## Models still needed (2026-11-27, replaced by the list above)
Usable gear currently borrows recoloured vanilla models (remote, laser pointer, air horn, flask, old phone, Magic 7 ball). A real model replaces each one when found. Also not needed: a shelf (ship furniture moved outside does that job).
Not needed after all: an upgrade-module model, because passive gear (Featherfall, Plating, Hushed Steps and so on) is bought at the bench as an effect, not carried. The research bench and the robot (and the broken robot, made from it) are done.

Ordered by when they're needed. Where a vanilla model would work, I'll **reuse the game's own model** instead, so you don't need to find those (marked *reuse*).

**Version 2 (base and first gear)**
| Folder | What | Look for |
|---|---|---|
| `research-bench` | The workstation each robot stands at | **Replaced 2026-11-29:** Metal Table by Combinators (CC BY 4.0), 732 triangles. See `unity-assets/Bench/README.md`. |
| `broken-teleporter-core` | New scrap | Small glowing sci-fi core or capsule |
| `recall-beacon` | Recall Beacon I and II and the Relay Beacon (recoloured) | Handheld beacon, puck or remote with an antenna |
| `stim-shot` | Stim Shot | Syringe or auto-injector |

**Later**
| Folder | What | Look for |
|---|---|---|
| `cracked-jetpack-thruster` | New scrap | Thruster or nozzle part |
| `lidar-device` | LIDAR Pulse | Handheld scanner |
| `breaching-hammer` | Weapon | Sledgehammer or industrial hammer |
| `arc-rifle` | Weapon | Sci-fi rifle with coils |
| `shrink-ray`, `freeze-ray` | Weapons | Chunky retro ray guns (one model could do both, recoloured) |
| `frag-grenade` | Weapon | Grenade |
| `turret-smg` | Weapon | Compact SMG, ideally boxy and industrial |
| `terrarium`, `tank-tall`, `cage-giant`, `restraint-frame` | Specimen displays | Glass tank, tall cylinder tank, large cage, restraint frame |

*Reuse (no search needed):* Specimen Jar (the game's pickle jar), Scare Horn (air horn), Trap Jammer (remote), Flare Pack, Portable Mine (landmine), Stun Grenade+ (stun grenade), Company Shotgun (shotgun), Headlamp (flashlight parts). The robot is done.

## Original list (2026-11-27, superseded)

| Folder | What | Notes |
|---|---|---|
| `robot` | The research robot | **Done 2026-11-27:** Robot M.A.N.U.L., with 12 palettes. See `unity-assets/Robot/README.md`. |
| `research-bench` | The bench or workstation the robot stands at | |
| `broken-teleporter-core` | New scrap | Small, sci-fi part |
| `cracked-jetpack-thruster` | New scrap | |
| `shelf` | Stackable shelf | Should look stackable: flat top and bottom |
| `terrarium`, `tank-tall`, `cage-giant`, `restraint-frame` | Specimen displays | |
| `specimen-jar` | The capture jar | |

New gear items (Recall Beacon, Arc Rifle and so on) will need models too. That list comes once the open questions are answered.
