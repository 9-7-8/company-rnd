"""python tools/recolour_prop.py <baked png> grey|greens
Makes a baked prop texture pale, so the mod can tint it in game (a tint can only darken a colour).
grey: the whole texture, keeping light and dark. greens: only the green parts."""
import sys
from PIL import Image

path, mode = sys.argv[1:3]
assert mode in ("grey", "greens")
im = Image.open(path).convert("RGB")
px = [(r, g, b) for r, g, b in im.getdata()]
picked = [mode == "grey" or g > max(r, b) for r, g, b in px]
top = max((max(p) for p, k in zip(px, picked) if k), default=255) or 255
im.putdata([(round(max(p) * 230 / top),) * 3 if k else p for p, k in zip(px, picked)])
im.save(path)
print("recoloured", path, mode, sum(picked), "pixels")
