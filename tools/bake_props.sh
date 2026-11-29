#!/bin/sh
# Makes the 15 props added on 2026-11-28 again, from model-sources/ into unity-assets/Props/. Needs Blender 4.4, and
# Python with Pillow. Usage (Git Bash, from anywhere): sh tools/bake_props.sh
R="$(cd "$(dirname "$0")/.." && pwd -W 2>/dev/null || pwd)"
BLENDER="${BLENDER:-/c/Program Files/Blender Foundation/Blender 4.4/blender.exe}"
TMP_DIR="$(mktemp -d)"
one() { # <source .glb> <name> <longest side, m> <most triangles> <texture px>
  "$BLENDER" -b --factory-startup --disable-autoexec -P "$R/tools/blender_bake_prop.py" -- "$1" "$R/unity-assets/Props/$2" "$2" "$3" "$4" - "$5" 2>&1 </dev/null | grep -E "^PROP|^BAKE|Error"
}
S="$R/model-sources"
one "$S/FreezeRay/freeze-ray.glb" FreezeRay 0.5 900 256
one "$S/ShrinkRay/shrink-ray.glb" ShrinkRay 0.45 1500 256
one "$S/BreachingHammer/breaching-hammer.glb" BreachingHammer 1.0 700 256
one "$S/FragGrenade/frag-grenade.glb" FragGrenade 0.16 1046 256
one "$S/PortableMine/portable-mine.glb" PortableMine 0.25 900 256
one "$S/StasisMine/stasis-mine.glb" StasisMine 0.35 1200 256
one "$S/GearKit/gear-kit.glb" GearKit 0.45 900 256
one "$S/ScareHorn/scare-horn.glb" ScareHorn 0.35 1200 128
one "$S/FlarePack/flare-pack.glb" FlarePack 0.3 656 256
one "$S/SporeBomb/spore-bomb.glb" SporeBomb 0.3 474 256
one "$S/ArcRifle/arc-rifle.glb" ArcRifle 0.65 1516 256
one "$S/MusicBox/music-box-decoy.glb" MusicBox 0.24 464 256
one "$S/ShadeCloak/shade-cloak.glb" ShadeCloak 0.5 1500 128
one "$S/SampleVial/sample-vial.glb" SampleVial 0.26 300 128
SLIME="$(cygpath -m "$TMP_DIR" 2>/dev/null || echo "$TMP_DIR")/slime.glb"
python -I "$R/tools/glb_old_colours.py" "$S/SlimeTrap/slime-trap.glb" "$SLIME" glass=0.05,0.45,0.16
one "$SLIME" SlimeTrap 0.25 1200 128
python "$R/tools/recolour_prop.py" "$R/unity-assets/Props/ShadeCloak/ShadeCloak.png" grey
python "$R/tools/recolour_prop.py" "$R/unity-assets/Props/SampleVial/SampleVial.png" greens
python "$R/tools/scrub_fbx.py"
rm -rf "$TMP_DIR"
