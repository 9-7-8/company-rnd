"""python -I tools/glb_old_colours.py <in.glb> <out.glb> [material=r,g,b ...]
Some older .glb files keep their colours in KHR_materials_pbrSpecularGlossiness, which Blender 4 can't read (everything
comes out black or white). This copies each material's colour and colour texture to where Blender looks for them.
material=r,g,b (0 to 1) gives a material one solid colour instead, for glass that can't be see-through in game."""
import json, struct, sys

src, out = sys.argv[1:3]
solid = {k: [float(x) for x in v.split(",")] + [1.0] for k, v in (a.split("=") for a in sys.argv[3:])}
EXT = "KHR_materials_pbrSpecularGlossiness"
data = open(src, "rb").read()
assert data[:4] == b"glTF"
size = struct.unpack("<I", data[12:16])[0]
doc, rest = json.loads(data[20:20 + size]), data[20 + size:]
for m in doc.get("materials", []):
    old = m.get("extensions", {}).pop(EXT, None)
    if old is None: continue
    new = {"metallicFactor": 0, "roughnessFactor": 1}
    if "diffuseFactor" in old: new["baseColorFactor"] = old["diffuseFactor"]
    if "diffuseTexture" in old: new["baseColorTexture"] = old["diffuseTexture"]
    if m.get("name") in solid:
        new = {"metallicFactor": 0, "roughnessFactor": 1, "baseColorFactor": solid[m["name"]]}
        m["alphaMode"] = "OPAQUE"
    m["pbrMetallicRoughness"] = new
    print(m.get("name"), m.get("alphaMode", "OPAQUE"), new)
for key in ("extensionsUsed", "extensionsRequired"):
    if EXT in doc.get(key, []):
        doc[key].remove(EXT)
        if not doc[key]: del doc[key]
text = json.dumps(doc).encode()
text += b" " * (-len(text) % 4)
with open(out, "wb") as f:
    f.write(struct.pack("<4sII", b"glTF", 2, 20 + len(text) + len(rest)) + struct.pack("<I4s", len(text), b"JSON") + text + rest)
