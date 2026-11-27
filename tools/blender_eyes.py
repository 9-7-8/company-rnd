"""blender -b -P blender_eyes.py -- <fbx> <base png> <out png>
Finds the vertices driven by the robot's eye bones and renders a head close-up with them highlighted,
plus prints their UV area, so the eye dots can be given an emission mask."""
import bpy, sys, mathutils, math
a = sys.argv[sys.argv.index("--") + 1:]
fbx, base, out = a[:3]
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=fbx)
mesh = next(o for o in bpy.data.objects if o.type == "MESH")
groups = {g.index: g.name for g in mesh.vertex_groups}
counts = {}
eye_verts = set()
for v in mesh.data.vertices:
    for g in v.groups:
        n = groups[g.group]
        if g.weight > 0.5: counts[n] = counts.get(n, 0) + 1
        if n.startswith("Eye") and g.weight > 0.5: eye_verts.add(v.index)
print("GROUPS", sorted(counts.items(), key=lambda x: -x[1])[:12])
print("EYE VERTS", len(eye_verts))
uv = mesh.data.uv_layers.active.data
us = [uv[li].uv for p in mesh.data.polygons for li in p.loop_indices if mesh.data.loops[li].vertex_index in eye_verts]
if us:
    print("EYE UV BOX", min(u.x for u in us), min(u.y for u in us), max(u.x for u in us), max(u.y for u in us))
    pts = [mesh.matrix_world @ mesh.data.vertices[i].co for i in eye_verts]
    c = sum(pts, mathutils.Vector()) / len(pts)
    print("EYE CENTRE", tuple(round(x, 3) for x in c))

# close-up render of the face, eye-bone parts tinted green, to spot the two eye dots
mat = bpy.data.materials.new("M"); mat.use_nodes = True
nt = mat.node_tree; bsdf = nt.nodes["Principled BSDF"]
tex = nt.nodes.new("ShaderNodeTexImage"); tex.image = bpy.data.images.load(base)
nt.links.new(tex.outputs["Color"], bsdf.inputs["Base Color"])
mesh.data.materials.clear(); mesh.data.materials.append(mat)
sc = bpy.context.scene; sc.render.engine = "BLENDER_EEVEE_NEXT"
sc.render.resolution_x = sc.render.resolution_y = 600
w = bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True
w.node_tree.nodes["Background"].inputs[1].default_value = 1.5
cam = bpy.data.objects.new("C", bpy.data.cameras.new("C")); sc.collection.objects.link(cam); sc.camera = cam
cam.data.lens = 85
for name, pos in (("front", (-0.022, -0.75, 1.52)),):
    cam.location = pos
    cam.rotation_euler = (mathutils.Vector((-0.022, 0.12, 1.50)) - cam.location).to_track_quat("-Z", "Y").to_euler()
    sc.render.filepath = out.replace(".png", f"_{name}.png"); bpy.ops.render.render(write_still=True)
print("RENDERED")
