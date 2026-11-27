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
One folder per model under `C:\Users\xxxxx\Claude\lethal-company\assets-source\`, named after what it's for:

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
- **Not fine either: NonCommercial (NC).** The mod is meant for Thunderstore later (the user, 2026-11-27), so only use licences that already allow publishing.
- **Not fine:** NoDerivatives (ND), because we have to change the model. Also avoid Sketchfab Store purchases ("Standard" or "Editorial" licence), because their terms limit redistribution. Mod files can be unpacked, so treat them as redistributed.

## Models the plan currently needs
| Folder | What | Notes |
|---|---|---|
| `robot` | The research robot (and the broken versions, made by recolouring) | the user is choosing this one; it doesn't need to walk, since robots stay at their benches. Idle animations are a bonus. |
| `research-bench` | The bench or workstation the robot stands at | |
| `broken-teleporter-core` | New scrap | Small, sci-fi part |
| `cracked-jetpack-thruster` | New scrap | |
| `lamp` | Base lamp, like the ones on some vanilla moons | |
| `shelf` | Stackable shelf | Should look stackable: flat top and bottom |
| `terrarium`, `tank-tall`, `cage-giant`, `restraint-frame` | Specimen displays | |
| `specimen-jar` | The capture jar | |

New gear items (Recall Beacon, Arc Rifle and so on) will need models too. That list comes once the open questions are answered.
