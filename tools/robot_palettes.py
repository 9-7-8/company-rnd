"""Make Unity-ready robot textures and palette swaps.

Usage: python tools/robot_palettes.py <extracted textures dir> <out dir> [--masks]

The robot's base colour has three kinds of paint:
  body   = dark navy panels
  accent = orange trim and plates
  metal  = grey/silver frame and joints
Each palette can give a new colour to any of the three (None = keep the original).
A palette that recolours metal can also set how metallic it looks (e.g. gold), which
gets its own mask map. Shading, scratches and wear
are kept by scaling the new colour with each pixel's brightness relative to its group.
"""
import os, sys, json
import numpy as np
from PIL import Image

SIZE = 1024  # Lethal Company is low-res; 1024 keeps the mod small

PALETTES = [  # name, body hex, accent hex, [metal hex, metallic 0-1]
    ("factory",        None,      None),       # the original
    ("company-yellow", "#2b2b2e", "#f2c200"),
    ("mint-condition", "#7fc8a9", "#f3ead3"),
    ("rust-bucket",    "#5a3a26", "#b5502a"),
    ("bubblegum",      "#f08cb6", "#fafafa"),
    ("ghost",          "#e6e8ea", "#9cc8e8"),
    ("midnight",       "#141418", "#9b4dff"),
    ("coral-reef",     "#1f7a7a", "#ff7f66"),
    ("forest-ranger",  "#4b5a2a", "#c8b07a"),
    ("fire-engine",    "#b01e1e", "#e8e8e8"),
    ("lavender-haze",  "#9e8cc8", "#e0b040"),
    ("frog",           "#3f8f3a", "#f0d84a"),
    # paint swaps: original navy panels and silver metal, new paint on the orange parts
    ("blueprint",      None,      "#2f7fe0"),
    ("strawberry",     None,      "#f27ab0"),
    ("cherry",         None,      "#d0242a"),
    ("lime",           None,      "#8fd13a"),
    ("violet",         None,      "#8a4fe0"),
    # metal swaps: original navy panels and orange paint, new metal
    ("gilded",         None,      None,      "#e8b84a", 0.9),
    ("gunmetal",       None,      None,      "#2a2a2e", 0.7),
    ("porcelain",      None,      None,      "#f2f0ea", 0.1),
    ("copper",         None,      None,      "#c8744a", 0.9),
    ("chrome",         None,      None,      "#dfe4ea", 1.0),
    # special: near-black panels and dark metal, rainbow paint (hue sweeps across the texture)
    # DARK:x darkens the original (keeps its shading and wear) instead of painting a flat colour
    ("rainbow",        "DARK:0.35", "RAINBOW", "DARK:0.45", 0.7),
    # The user's palettes (new_robot_colors.txt, 2026-11-27); which colour goes where is my reading
    ("red-white",       "#c0c2cd", "#b9161a", "#797073", 0.7),
    ("blue-pink",       "#32396f", "#ca9cbc", "#9e6795", 0.6),
    ("blue-pink-green", "#dab6da", "#3b9fe8", "#c6d286", 0.6),
    ("green-grey",      "#3b3b3e", "#c6e32a", "#8b8d92", 0.8),
    ("green-grey-blue", "#5a5e63", "#53b4b5", "#7d9e3a", 0.7),
]

# more palettes imported from the user's colour lists (tools/import_palettes.py), oldest first
_extra = os.path.join(os.path.dirname(os.path.abspath(__file__)), "palettes_extra.json")
if os.path.exists(_extra):
    for e in json.load(open(_extra)):
        PALETTES.append((e["name"], e["body"], e["accent"], e["metal"], e["metallic"]) if e.get("metal")
                        else (e["name"], e["body"], e["accent"]))

def hex_rgb(h):
    h = h.lstrip("#"); return np.array([int(h[i:i+2], 16) for i in (0, 2, 4)], float) / 255.0

def rgb_to_hsv(rgb):
    r, g, b = rgb[..., 0], rgb[..., 1], rgb[..., 2]
    mx = rgb.max(-1); mn = rgb.min(-1); d = mx - mn
    h = np.zeros_like(mx)
    m = d > 1e-6
    rc = np.where(m, (mx - r) / np.where(m, d, 1), 0)
    gc = np.where(m, (mx - g) / np.where(m, d, 1), 0)
    bc = np.where(m, (mx - b) / np.where(m, d, 1), 0)
    h = np.where(r == mx, bc - gc, np.where(g == mx, 2.0 + rc - bc, 4.0 + gc - rc))
    h = np.where(m, (h / 6.0) % 1.0, 0) * 360
    s = np.where(mx > 1e-6, d / np.where(mx > 1e-6, mx, 1), 0)
    return h, s, mx

def hsv_to_rgb(h, s, v):
    """h: array 0..1; s, v: numbers. Returns h.shape + (3,)."""
    i = np.floor(h * 6).astype(int) % 6
    f = h * 6 - np.floor(h * 6)
    p = np.full(h.shape, v * (1 - s)); q = v * (1 - s * f); t = v * (1 - s * (1 - f)); vv = np.full(h.shape, float(v))
    r = np.choose(i, [vv, q, p, p, t, vv]); g = np.choose(i, [t, vv, vv, q, p, p]); b = np.choose(i, [p, p, t, vv, vv, q])
    return np.stack([r, g, b], -1)

def ramp(x, a, b):
    return np.clip((x - a) / (b - a), 0, 1)

def hue_near(h, centre, width, soft):
    dist = np.abs(((h - centre + 180) % 360) - 180)
    return 1 - ramp(dist, width, width + soft)

def masks(rgb):
    h, s, v = rgb_to_hsv(rgb)
    accent = hue_near(h, 32, 18, 10) * ramp(s, 0.30, 0.45) * ramp(v, 0.25, 0.35)
    body = hue_near(h, 228, 30, 15) * ramp(s, 0.12, 0.25) * (1 - accent)
    metal = np.clip(1 - body - accent, 0, 1)
    return body, accent, metal

def lum(rgb):
    return rgb @ np.array([0.2126, 0.7152, 0.0722])

def recolour(rgb, groups):
    """groups: list of (weight mask, hex or None)."""
    out = rgb.copy()
    L = lum(rgb)
    for w, hx in groups:
        if hx is None:
            continue
        sel = w > 0.5
        ref = np.median(L[sel]) if sel.any() else 0.5
        if hx.startswith("DARK:"):
            # an overlay, not a repaint: desaturate and darken the original so shading and scratches survive
            k = float(hx[5:])
            grey = np.repeat(L[..., None], 3, -1)
            new = np.clip((grey * 0.85 + rgb * 0.15) * k, 0, 1)
            out = out * (1 - w[..., None]) + new * w[..., None]
            continue
        if hx == "RAINBOW":
            hh, ww = rgb.shape[:2]
            yy, xx = np.mgrid[0:hh, 0:ww]
            hue = ((xx + yy) / float(ww + hh) * 2.0) % 1.0  # two full sweeps, diagonal
            tgt = hsv_to_rgb(hue, 0.85, 1.0)
        else:
            tgt = hex_rgb(hx)
        # compress: the navy is very dark, so raw ratios blow scratches out to white on light paints
        rel = np.clip((L / max(ref, 1e-3)) ** 0.5, 0.6, 1.35)[..., None]
        # keep detail: relative brightness drives the new colour; lift dark targets a little
        new = np.clip(tgt * rel, 0, 1)
        out = out * (1 - w[..., None]) + new * w[..., None]
    return out

def save(arr, path, mode="RGB"):
    Image.fromarray((np.clip(arr, 0, 1) * 255 + 0.5).astype(np.uint8), mode).save(path, optimize=True)

def main():
    src, out = sys.argv[1], sys.argv[2]
    os.makedirs(out, exist_ok=True)
    load = lambda n, m="RGB": np.asarray(Image.open(os.path.join(src, n)).convert(m).resize((SIZE, SIZE), Image.LANCZOS), float) / 255.0
    base = load("RobotMANUL_Base_color.png")
    body, accent, metal_w = masks(base)
    if "--masks" in sys.argv:
        dbg = np.stack([accent, body, metal_w], -1)
        save(dbg, os.path.join(out, "_mask-debug.png"))

    # shared maps
    normal = load("RobotMANUL_Normal_OpenGL.png")
    save(normal, os.path.join(out, "Robot_Normal.png"))
    metal = load("RobotMANUL_Metallic.png", "L"); ao = load("RobotMANUL_Mixed_AO.png", "L")
    rough = load("RobotMANUL_Roughness.png", "L")
    # HDRP mask map: R metallic, G ambient occlusion, B detail mask, A smoothness
    mask = np.stack([metal, ao, np.zeros_like(metal), 1 - rough], -1)
    save(mask, os.path.join(out, "Robot_MaskMap.png"), "RGBA")

    # what the game needs to paint colours itself (2026-11-27): which pixels are panels/trim/metal,
    # and each group's typical brightness (the same numbers recolour() uses)
    save(np.stack([body, accent, metal_w], -1), os.path.join(out, "Robot_PaintMask.png"))
    L = lum(base)
    refs = {k: float(np.median(L[w > 0.5])) if (w > 0.5).any() else 0.5
            for k, w in (("body", body), ("accent", accent), ("metal", metal_w))}
    with open(os.path.join(out, "paint_refs.json"), "w") as f:
        json.dump(refs, f, indent=2)

    made = []
    for name, b, a, *m in PALETTES:
        mh, mv = (m + [None, None])[:2]
        p = os.path.join(out, f"Robot_BaseColor_{name}.png")
        save(recolour(base, [(body, b), (accent, a), (metal_w, mh)]), p)
        entry = {"name": name, "body": b, "accent": a, "metal": mh, "metallic": mv, "file": os.path.basename(p),
                 "maskmap": "Robot_MaskMap.png"}
        if mv is not None:  # this palette's metal gets its own metallic/smoothness
            mm = mask.copy()
            mm[..., 0] = metal * (1 - metal_w) + mv * metal_w
            mm[..., 3] = mask[..., 3] * (1 - metal_w) + np.maximum(mask[..., 3], 0.55) * metal_w
            entry["maskmap"] = f"Robot_MaskMap_{name}.png"
            save(mm, os.path.join(out, entry["maskmap"]), "RGBA")
        made.append(entry)
    with open(os.path.join(out, "palettes.json"), "w") as f:
        json.dump(made, f, indent=2)
    print("made", len(made), "base colours in", out)

if __name__ == "__main__":
    main()
