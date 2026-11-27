"""Make Unity-ready robot textures and palette swaps.

Usage: python tools/robot_palettes.py <extracted textures dir> <out dir> [--masks]

The robot's base colour has three kinds of paint:
  body   = dark navy panels
  accent = orange trim and plates
  metal  = grey frame (left alone)
Each palette gives a new colour for body and accent. Shading, scratches and wear
are kept by scaling the new colour with each pixel's brightness relative to its group.
"""
import os, sys, json
import numpy as np
from PIL import Image

SIZE = 1024  # Lethal Company is low-res; 1024 keeps the mod small

PALETTES = [  # name, body hex, accent hex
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
]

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

def ramp(x, a, b):
    return np.clip((x - a) / (b - a), 0, 1)

def hue_near(h, centre, width, soft):
    dist = np.abs(((h - centre + 180) % 360) - 180)
    return 1 - ramp(dist, width, width + soft)

def masks(rgb):
    h, s, v = rgb_to_hsv(rgb)
    accent = hue_near(h, 32, 18, 10) * ramp(s, 0.30, 0.45) * ramp(v, 0.25, 0.35)
    body = hue_near(h, 228, 30, 15) * ramp(s, 0.12, 0.25) * (1 - accent)
    return body, accent

def lum(rgb):
    return rgb @ np.array([0.2126, 0.7152, 0.0722])

def recolour(rgb, body, accent, body_hex, accent_hex):
    out = rgb.copy()
    L = lum(rgb)
    for w, hx in ((body, body_hex), (accent, accent_hex)):
        if hx is None:
            continue
        sel = w > 0.5
        ref = np.median(L[sel]) if sel.any() else 0.5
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
    body, accent = masks(base)
    if "--masks" in sys.argv:
        dbg = np.stack([accent, body, np.zeros_like(body)], -1)
        save(dbg, os.path.join(out, "_mask-debug.png"))

    # shared maps
    normal = load("RobotMANUL_Normal_OpenGL.png")
    save(normal, os.path.join(out, "Robot_Normal.png"))
    metal = load("RobotMANUL_Metallic.png", "L"); ao = load("RobotMANUL_Mixed_AO.png", "L")
    rough = load("RobotMANUL_Roughness.png", "L")
    # HDRP mask map: R metallic, G ambient occlusion, B detail mask, A smoothness
    mask = np.stack([metal, ao, np.zeros_like(metal), 1 - rough], -1)
    save(mask, os.path.join(out, "Robot_MaskMap.png"), "RGBA")

    made = []
    for name, b, a in PALETTES:
        p = os.path.join(out, f"Robot_BaseColor_{name}.png")
        save(recolour(base, body, accent, b, a), p)
        made.append({"name": name, "body": b, "accent": a, "file": os.path.basename(p)})
    with open(os.path.join(out, "palettes.json"), "w") as f:
        json.dump(made, f, indent=2)
    print("made", len(made), "base colours in", out)

if __name__ == "__main__":
    main()
