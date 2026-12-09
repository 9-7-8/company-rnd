"""python -I tools/wiki_pictures.py <folder from the wiki test> <folder from the wikiplay test>
Makes the item pages' pictures (docs/wiki-images/items) and tools/wiki_pictures.json, which tools/wiki_items.py reads.
Look at every picture first. "a" and "b" are the two sides the test takes. All the kits look the same, so they share one.
Each model's credit has to match CREDITS.md or unity-assets/Props/LICENSE.md, or this stops."""
import json, os, sys
from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT = os.path.join(ROOT, "docs", "wiki-images", "items")
BY, NC = "[CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)", "[CC BY-NC 4.0](https://creativecommons.org/licenses/by-nc/4.0/), noncommercial use only"
SK = "https://sketchfab.com/3d-models/"
# model: (its name, link, who made it, licence)
MODELS = {
    "GearKit": ("Old Tool Box", SK + "old-tool-box-31b3d48ddc8f4b40a4099647fa016305", "Марк", BY),
    "ScareHorn": ("Bullhorn", SK + "bullhorn-be73464ac679416ca30aefa1087050c2", "ilin", BY),
    "FlarePack": ("Road Flare", SK + "road-flare-6feaf4983671498fb8bedaa7c8a9708e", "amt16", BY),
    "BreachingHammer": ("Sledgehammer", SK + "sledgehammer-47cd51a364154d10aaf794fa03ec4b5a", "MaX3Dd", BY),
    "FragGrenade": ("Low-Poly M67", SK + "low-poly-m67-c233d27d001d4d19aab9f35bf171f1a5", "TastyTony", BY),
    "PortableMine": ("Little Explosives - C4", SK + "little-explosives-c4-81c7ab09410046f09fac6e660f2816b9", "AJVFX", BY),
    "StasisMine": ("Proximity Mine", SK + "proximity-mine-2a3a5874cf8748de82b4af863d9a2e00", "clementvaugoyeau", BY),
    "ArcRifle": ("Tesla Coil Gun", SK + "tesla-coil-gun-58edac47feff4743aa274935ea8d9b1f", "viktorpramberg", NC),
    "ShrinkRay": ("Toy blaster", SK + "toy-blaster-a45bd2a5b2c04fbb9bc3c479ba8e8b19", "Madeleinone", BY),
    "FreezeRay": ("Low Poly Freeze Ray", SK + "low-poly-freeze-ray-f4858d8ce737435e9723343f54e24166", "uriuck", BY),
    "SporeBomb": ("Grobbo Alien Egg", SK + "grobbo-alien-egg-9380040594d646d781675ae664673db7", "Daniel Hudson", BY),
    "SlimeTrap": ("Jar of slime", SK + "jar-of-slime-b3750119a1bd4c808924c1028191c5f4", "tamminen", BY),
    "GrappleHook": ("Grapple Gun Low Poly / Claw", "https://skfb.ly/orEIO", "Shaz", BY),
    "ShadeCloak": ("Red Hood - Arabian Knight", SK + "red-hood-arabian-knight-2d1f57965b934a4eb9b83f9579183d68", "Ricky Paul Club", BY),
    "MusicBox": ("Music Box Prop", SK + "none-d93e0f676d9d41c1a7e33930befc366f", "Nabbakadnashr", BY),
    "SampleVial": ("Vial", SK + "vial-a2b74d30bacb448b9d9ee8667fb22b66", "Burnt_Squib", BY),
    "Robot": ("Robot M.A.N.U.L.", SK + "robot-manul-9e95bc80bfa643d8b890cfa4f83e8b3d", "Andrei Milin", BY),
}
CC0 = {"RecallBeacon": "FlakDeau", "RelayBeacon": "FlakDeau", "LidarDevice": "FlakDeau", "TrapJammer": "FlakDeau", "StimShot": "GualtierisGG",
       "SpecimenJar": "CreativeTrio", "TeleporterCore": "Quaternius", "JetThruster": "Kenney"}
OWN = {"Recall Beacon": "RecallBeacon", "Relay Beacon": "RelayBeacon", "LIDAR Pulse": "LidarDevice", "Trap Jammer": "TrapJammer", "Scare Horn": "ScareHorn",
       "Stim Shot": "StimShot", "Flare Pack": "FlarePack", "Breaching Hammer": "BreachingHammer", "Portable Mine": "PortableMine", "Frag Grenade": "FragGrenade",
       "Arc Rifle": "ArcRifle", "Shrink Ray": "ShrinkRay", "Freeze Ray": "FreezeRay", "Specimen Jar": "SpecimenJar", "Spore Bomb": "SporeBomb",
       "Slime Trap": "SlimeTrap", "Ceiling Hook": "GrappleHook", "Shade Cloak": "ShadeCloak", "Stasis Mine": "StasisMine", "Music Box Decoy": "MusicBox",
       "Broken teleporter core": "TeleporterCore", "Cracked jetpack thruster": "JetThruster", "Broken robot": "Robot"}
# the clearer side of each item ("a" if it isn't here)
SIDE_B = {"Recall Beacon", "Stim Shot", "Trap Jammer", "Scare Horn", "Walkie-talkie", "Extension ladder", "TZP-Inhalant", "Spray paint", "Stun grenade", "Zap gun",
          "Shotgun", "Company Shotgun", "Portable Mine", "Frag Grenade", "Arc Rifle", "Specimen Jar", "Ceiling Hook", "Jetpack", "Broken teleporter core"}
FROM_PLAY = {"Flare Pack": "flare-pack-dropped-a.png"}   # from the second folder: dropped by a player
# more pictures, of gear being used (from the second folder): file name, description, caption
IN_USE = {
    "Flare Pack": ("use-flare.png", "A flare giving off red light beside some plants", "A burning flare."),
    "Spore Bomb": ("use-sporebomb.png", "Yellow-green dots floating in a wide cloud", "A Spore Bomb's cloud."),
    "Slime Trap": ("use-slimetrap.png", "Green dots spread over the ground, with a Slime Trap at the edge", "A Slime Trap's puddle. The jar is the item the test used. You won't normally see it there."),
    "Stasis Mine": ("use-stasis.png", "Three pale blue rings of dots on the ground, with a Stasis Mine beside them", "A Stasis Mine's rings once it's placed. The mine beside them is the item the test used. You won't normally see it there."),
    "Music Box Decoy": ("use-decoy.png", "Part of a ring of pink dots on the ground, with a music box beside it", "A Music Box Decoy's ring. Part of it is hidden by the ground. The music box is the item the test used. You won't normally see it there."),
    "LIDAR Pulse": ("use-lidar.png", "Pale blue dots on the walls and floor of a dark corridor", "A LIDAR Pulse in a dark building, seen by the player who used it."),
    "Freeze Ray": ("enemy-freeze.png", "A Hoarding bug that has turned blue", "A frozen Hoarding bug."),
    "Shrink Ray": ("enemy-shrink.png", "A small Hoarding bug beside one of normal size", "A shrunk Hoarding bug beside a normal one."),
}


def slug(s): return "".join(c.lower() if c.isalnum() else "-" for c in s)


def credit(model):
    if model in CC0: return f"The model is by {CC0[model]} (CC0)."
    name, url, who, licence = MODELS[model]
    return f"The model is [{name}]({url}) by {who}, {licence}, changed for this mod (see [CREDITS.md](https://github.com/9-7-8/company-rnd/blob/master/CREDITS.md))."


# Items that show another item's picture: (the item whose picture it is, the caption). The Company Knife is the game's own
# Kitchen knife; there's no picture of a single shotgun shell yet (0.11.0), so Shotgun Shells shows the Shotgun.
BORROW = {"Company Knife": ("Kitchen knife", "It's the game's own Kitchen knife, so this is its picture."),
          "Shotgun Shells": ("Shotgun", "The game's Shotgun, which the shells go into. We don't have a picture of a shell yet.")}


def main():
    src, play = sys.argv[1:3]
    items = json.load(open(os.path.join(ROOT, "tools", "wiki_items.json"), encoding="utf-8"))["items"]
    credits = open(os.path.join(ROOT, "CREDITS.md"), encoding="utf-8").read()
    licence = open(os.path.join(ROOT, "unity-assets", "Props", "LICENSE.md"), encoding="utf-8").read()
    for m, (name, url, who, _) in MODELS.items():
        assert url in credits and who in credits and name in credits, f"{m}'s credit doesn't match CREDITS.md"
    for m, who in CC0.items():
        assert any(m in l and who in l and "CC0" in l for l in licence.splitlines()), f"{m}: LICENSE.md doesn't say it's {who}'s, under CC0"
    taken = {l.split("|")[0]: l.split("|") for l in open(os.path.join(src, "pictures.txt"), encoding="utf-8-sig").read().splitlines() if l}
    os.makedirs(OUT, exist_ok=True)
    out, made = {}, {}
    first_kit = next(p for p, l in taken.items() if l[1].endswith(" kit") and not l[2].startswith("same"))
    for name, item in items.items():
        if name in BORROW: continue
        if name not in taken: raise SystemExit(f"{name}: the test didn't take a picture of it")
        kind, note = item["type"], "Taken in the game (v81) with an extra light."
        if name in FROM_PLAY:
            file, path = slug(name), os.path.join(play, FROM_PLAY[name])
            alt = f"{name}, on the ground"
        else:
            kit = kind == "wearable"
            shown = first_kit if kit else name
            file = "kit" if kit else slug(name)
            path = os.path.join(src, "".join(c if c.isalnum() else "-" for c in shown) + ("-b" if shown in SIDE_B else "-a") + ".png")
            alt = "A kit: a red toolbox with worn paint" if kit else f"{name}, on the ground at the Company"
        if kind == "wearable": who = "All wearable gear comes in a kit that looks like this. " + credit("GearKit")
        elif kind == "specimen": who = credit("SpecimenJar")
        elif kind == "sample": who = credit("SampleVial")
        elif name in OWN: who = credit(OWN[name])
        elif kind in ("vanilla", "trap") or name in ("Company Shotgun", "Turret SMG"): who = "It uses the game's own model."
        else: raise SystemExit(f"{name}: whose model is it?")
        if file not in made:
            im = Image.open(path).convert("RGB")
            if im.width > 800: im = im.resize((800, 600), Image.LANCZOS)
            im.save(os.path.join(OUT, file + ".jpg"), quality=85, optimize=True)   # a new file, so nothing hidden in the original comes with it
            made[file] = path
        out[name] = dict(file=f"docs/wiki-images/items/{file}.jpg", alt=alt, caption=f"{note} {who}")
        if name in IN_USE:
            pic, alt2, says = IN_USE[name]
            used = slug(name) + "-in-use"
            im = Image.open(os.path.join(play, pic)).convert("RGB")
            im.thumbnail((1000, 750), Image.LANCZOS)
            im.save(os.path.join(OUT, used + ".jpg"), quality=85, optimize=True)
            made[used] = pic
            light = "Taken in the game (v81)." if name == "LIDAR Pulse" else note
            out[name]["in_use"] = dict(file=f"docs/wiki-images/items/{used}.jpg", alt=alt2, caption=f"{says} {light}")
    for old in os.listdir(OUT):
        if old[:-4] not in made: os.remove(os.path.join(OUT, old)); print("removed", old)
    with open(os.path.join(ROOT, "tools", "wiki_pictures.json"), "w", encoding="utf-8", newline="\n") as f:
        for name, (other, says) in BORROW.items():
            if name in items: out[name] = dict(file=out[other]["file"], alt=out[other]["alt"].replace(other, name, 1), caption=says)
        json.dump(out, f, indent=1, ensure_ascii=False); f.write("\n")
    print(f"{len(out)} items, {len(made)} pictures, {sum(os.path.getsize(os.path.join(OUT, m + '.jpg')) for m in made) // 1024} KB")


if __name__ == "__main__":
    main()
