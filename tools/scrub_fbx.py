"""python tools/scrub_fbx.py [folder]   (default: unity-assets)
Blender writes the PC's folder path, with the Windows username in it, into every .fbx it exports. This replaces the
username with x's. Binary .fbx files store the length of each piece of text, so the length must stay the same.
build_all.sh runs it; also run it after making a model, before committing."""
import os, re, sys

root = sys.argv[1] if len(sys.argv) > 1 else os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), "unity-assets")
user = re.compile(rb"(?i)(Users(?:\\|/)+)([^\\/\x00\r\n\"]{1,64})(?=[\\/])")
files = changed = 0
for folder, _, names in os.walk(root):
    for n in names:
        if not n.lower().endswith(".fbx"): continue
        files += 1
        p = os.path.join(folder, n)
        data = open(p, "rb").read()
        clean = user.sub(lambda m: m.group(1) + b"x" * len(m.group(2)), data)
        if clean == data: continue
        assert len(clean) == len(data)
        open(p, "wb").write(clean)
        changed += 1
print(f"scrub_fbx: {changed} of {files} .fbx files changed")
