"""python tools/draw_uv_mask.py <polys json> <out png> — paints UV polygons white on black (an emission mask)."""
import json, sys
from PIL import Image, ImageDraw, ImageFilter
d = json.load(open(sys.argv[1]))
n = d["size"]
img = Image.new("L", (n, n), 0)
dr = ImageDraw.Draw(img)
for poly in d["polys"]:
    dr.polygon([(u * n, (1 - v) * n) for u, v in poly], fill=255)  # UV v=0 is the bottom of the image
img = img.filter(ImageFilter.MaxFilter(3)).filter(ImageFilter.GaussianBlur(1))
img.convert("RGB").save(sys.argv[2])
print("mask pixels lit:", sum(1 for p in img.getdata() if p > 128))
