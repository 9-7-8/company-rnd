import bpy, sys
fbx = sys.argv[sys.argv.index("--") + 1]
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=fbx)
arm = next(o for o in bpy.data.objects if o.type == "ARMATURE")
for b in arm.data.bones:
    h = b.head_local; t = b.tail_local
    print(f"BONE {b.name:14s} parent={b.parent.name if b.parent else '-':14s} head=({h.x:6.2f},{h.y:6.2f},{h.z:6.2f}) tail=({t.x:6.2f},{t.y:6.2f},{t.z:6.2f})")
