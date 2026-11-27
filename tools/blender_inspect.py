"""Run: blender -b -P blender_inspect.py -- <fbx>  — print what's inside an FBX."""
import bpy, sys
fbx = sys.argv[sys.argv.index("--") + 1]
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=fbx)
for o in bpy.data.objects:
    extra = ""
    if o.type == "MESH":
        extra = f"tris~{sum(len(p.vertices)-2 for p in o.data.polygons)} mats={[m.name for m in o.data.materials if m]} uvs={[u.name for u in o.data.uv_layers]} groups={len(o.vertex_groups)}"
    if o.type == "ARMATURE":
        extra = f"bones={len(o.data.bones)} first={[b.name for b in o.data.bones][:8]}"
    print(f"OBJ {o.name} type={o.type} parent={o.parent.name if o.parent else None} dims={tuple(round(d,3) for d in o.dimensions)} scale={tuple(round(s,3) for s in o.scale)} rot={tuple(round(r,3) for r in o.rotation_euler)} {extra}")
print("actions:", [a.name for a in bpy.data.actions])
