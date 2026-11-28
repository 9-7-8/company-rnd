"""blender -b --factory-startup -P blender_icon.py -- <Robot.fbx> <base colour png> <out png>
Renders the mod icon: the robot, head and shoulders, three-quarter view, on a dark background (512 px; scaled to
256 for Thunderstore afterwards)."""
import bpy, sys, mathutils
a = sys.argv[sys.argv.index("--") + 1:]
src, tex, out = a
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=src)
img = bpy.data.images.load(tex)
mat = bpy.data.materials.new("robot"); mat.use_nodes = True
bsdf = next(n for n in mat.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
t = mat.node_tree.nodes.new("ShaderNodeTexImage"); t.image = img
mat.node_tree.links.new(t.outputs["Color"], bsdf.inputs["Base Color"])
meshes = [o for o in bpy.data.objects if o.type == "MESH"]
for o in meshes:
    o.data.materials.clear(); o.data.materials.append(mat)
dg = bpy.context.evaluated_depsgraph_get()
ws = []
for o in meshes:
    e = o.evaluated_get(dg); m = e.to_mesh()
    ws += [o.matrix_world @ v.co for v in m.vertices]
    e.to_mesh_clear()
lo = mathutils.Vector([min(w[i] for w in ws) for i in range(3)]); hi = mathutils.Vector([max(w[i] for w in ws) for i in range(3)])
h = hi.z - lo.z
target = mathutils.Vector(((lo.x + hi.x) / 2, (lo.y + hi.y) / 2, lo.z + h * 0.72))   # chest and head
sc = bpy.context.scene
sc.render.engine = "BLENDER_WORKBENCH"
sc.display.shading.light = "STUDIO"; sc.display.shading.color_type = "TEXTURE"
sc.display.shading.show_cavity = True
sc.render.resolution_x = sc.render.resolution_y = 512
sc.render.film_transparent = True
cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); sc.collection.objects.link(cam); sc.camera = cam
cam.data.lens = 60
d = mathutils.Vector((0.55, -1.0, 0.12)).normalized()   # the robot's front is -Y
cam.location = target + d * h * 1.05
cam.rotation_euler = (target - cam.location).to_track_quat("-Z", "Y").to_euler()
cam.data.clip_start = 0.01; cam.data.clip_end = h * 20
sc.render.filepath = out
bpy.ops.render.render(write_still=True)
print("ICON", out)
