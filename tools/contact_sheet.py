"""python tools/contact_sheet.py <preview dir> <palettes.json> <out png> — grid of palette renders with names."""
import json, sys
from PIL import Image, ImageDraw
prev, pal, out = sys.argv[1:4]
P = json.load(open(pal))
w, h, cols = 256, 320, 6
rows = (len(P) + cols - 1) // cols
sheet = Image.new("RGB", (w * cols, (h + 28) * rows), (30, 30, 34)); d = ImageDraw.Draw(sheet)
for i, p in enumerate(P):
    im = Image.open(f"{prev}/{p['name']}.png").convert("RGB").resize((w, h))
    x, y = (i % cols) * w, (i // cols) * (h + 28)
    sheet.paste(im, (x, y)); d.text((x + 8, y + h + 7), p["name"], fill=(235, 235, 235))
sheet.save(out); print("sheet", out)
