"""blender -b --factory-startup -P blender_prop.py -- <src obj/fbx/glb> <basecolor png> <normal png> <mask png> <out fbx> <preview png> <target tris> <height m> [width m]

Generic static prop: import, decimate to a triangle budget, scale to height, feet on floor,
pivot centred, export a Unity FBX, and render a preview with the given textures.
"""
import bpy, sys, os, math, mathutils
a = sys.argv[sys.argv.index("--") + 1:]
src, base_png, nrm_png, mask_png, out_fbx, prev_png = a[:6]
target, height = int(a[6]), float(a[7])
width = float(a[8]) if len(a) > 8 else None  # squash X to this width (for narrow benches)

bpy.ops.wm.read_factory_settings(use_empty=True)
ext = os.path.splitext(src)[1].lower()
if ext == ".obj": bpy.ops.wm.obj_import(filepath=src)
elif ext == ".fbx": bpy.ops.import_scene.fbx(filepath=src)
else: bpy.ops.import_scene.gltf(filepath=src)

meshes = [o for o in bpy.data.objects if o.type == "MESH"]
bpy.ops.object.select_all(action="DESELECT")
for o in meshes: o.select_set(True)
bpy.context.view_layer.objects.active = meshes[0]
if len(meshes) > 1: bpy.ops.object.join()
obj = bpy.context.view_layer.objects.active
obj.name = obj.data.name = "Prop"
bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)

def tris(o): return sum(len(p.vertices) - 2 for p in o.data.polygons)
before = tris(obj)
if before > target:
    m = obj.modifiers.new("Decimate", "DECIMATE"); m.ratio = target / before; m.use_collapse_triangulate = True
    bpy.ops.object.modifier_apply(modifier=m.name)
print(f"TRIS {before} -> {tris(obj)}")

pts = [obj.matrix_world @ mathutils.Vector(c) for c in obj.bound_box]
size = [max(p[i] for p in pts) - min(p[i] for p in pts) for i in range(3)]
f = height / size[2]
fx = (width / size[0]) if width else f
obj.scale = (fx, f, f); bpy.ops.object.transform_apply(scale=True)
pts = [obj.matrix_world @ mathutils.Vector(c) for c in obj.bound_box]
obj.location -= mathutils.Vector(((min(p.x for p in pts) + max(p.x for p in pts)) / 2,
                                  (min(p.y for p in pts) + max(p.y for p in pts)) / 2, min(p.z for p in pts)))
bpy.ops.object.transform_apply(location=True)
pts = [obj.matrix_world @ mathutils.Vector(c) for c in obj.bound_box]
print("SIZE m", [round(max(p[i] for p in pts) - min(p[i] for p in pts), 3) for i in range(3)])

# material for preview (Unity gets its own material from the PNGs)
mat = bpy.data.materials.new("PropMaterial"); mat.use_nodes = True
obj.data.materials.clear(); obj.data.materials.append(mat)
nt = mat.node_tree; bsdf = nt.nodes["Principled BSDF"]
def img(p, color=True):
    n = nt.nodes.new("ShaderNodeTexImage"); n.image = bpy.data.images.load(p)
    if not color: n.image.colorspace_settings.name = "Non-Color"
    return n
nt.links.new(img(base_png).outputs["Color"], bsdf.inputs["Base Color"])
nm = nt.nodes.new("ShaderNodeNormalMap"); nt.links.new(img(nrm_png, False).outputs["Color"], nm.inputs["Color"]); nt.links.new(nm.outputs[0], bsdf.inputs["Normal"])
mk = img(mask_png, False); sep = nt.nodes.new("ShaderNodeSeparateColor"); nt.links.new(mk.outputs["Color"], sep.inputs[0])
nt.links.new(sep.outputs[0], bsdf.inputs["Metallic"])
inv = nt.nodes.new("ShaderNodeMath"); inv.operation = "SUBTRACT"; inv.inputs[0].default_value = 1
nt.links.new(mk.outputs["Alpha"], inv.inputs[1]); nt.links.new(inv.outputs[0], bsdf.inputs["Roughness"])

os.makedirs(os.path.dirname(out_fbx), exist_ok=True)
bpy.ops.object.select_all(action="DESELECT"); obj.select_set(True)
bpy.ops.export_scene.fbx(filepath=out_fbx, use_selection=True, object_types={"MESH"}, apply_unit_scale=True,
    apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", path_mode="STRIP", mesh_smooth_type="FACE")
print("EXPORTED", out_fbx)

sc = bpy.context.scene; sc.render.engine = "BLENDER_EEVEE_NEXT"
sc.render.resolution_x, sc.render.resolution_y = 640, 480
w = bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True
w.node_tree.nodes["Background"].inputs[0].default_value = (0.18, 0.18, 0.2, 1)
cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam")); sc.collection.objects.link(cam); sc.camera = cam
r = max(size) * f * 1.9 + 1
cam.location = (r * 0.7, -r * 0.75, height * 1.6)
tgt = mathutils.Vector((0, 0, height * 0.45)); cam.rotation_euler = (tgt - cam.location).to_track_quat("-Z", "Y").to_euler()
for loc, e in (((3, -4, 5), 700), ((-4, -2, 3), 300), ((0, 5, 4), 300)):
    l = bpy.data.lights.new("L", "AREA"); l.energy = e; l.size = 3
    lo = bpy.data.objects.new("L", l); lo.location = loc; sc.collection.objects.link(lo)
    lo.rotation_euler = (tgt - lo.location).to_track_quat("-Z", "Y").to_euler()
sc.render.filepath = prev_png; bpy.ops.render.render(write_still=True)
print("RENDERED", prev_png)
