---
by: claude
reviewed: no
date: 2026-11-28
---
# Original models

The original downloaded files for every downloaded model in the mod, so anyone can change them and build their own version, in the spirit of the GPL. The versions used in the game are in `unity-assets/`. Only the files we used are here, not whole asset packs. They're unchanged; some were taken out of their download's zip.

**These models are not under the GPL.** Each keeps its artist's own licence. Each folder's `source.txt` has the artist, link and licence, and [CREDITS.md](../CREDITS.md) has the credits and what we changed. If you share them, changed or not, follow that licence:
- **CC0:** no conditions.
- **CC BY 4.0:** credit the artist, link the licence and say what you changed.
- **CC BY-NC 4.0 (`ArcRifle` only):** the same as CC BY, plus noncommercial use only.
- **CC BY-NC-SA 4.0 (`Bench` only):** the same as CC BY, plus noncommercial use only, and share changed versions under the same licence. Its artist also tagged it **NoAI**: please don't use it with generative AI or to train AI.

**Not here:** models copied from the game while it's running (such as the turret and landmine), which belong to the game's makers and are never in this repo, and downloaded models the mod doesn't use.

## Rebuilding
- **The 15 props added on 2026-11-28:** `sh tools/bake_props.sh`
- **Robot and bench:** see the READMEs in `unity-assets/Robot` and `unity-assets/Bench`. `Robot` and `Bench` here are their originals.
- **The other props:** made with `tools/blender_bake_prop.py`. The exact sizes and triangle limits used weren't written down.
- **Then:** `sh tools/build_all.sh` packs everything for the game and builds the mod.
