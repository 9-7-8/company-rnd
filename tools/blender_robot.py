"""blender -b --factory-startup -P blender_robot.py -- <src fbx> <textures dir> <out fbx> <preview dir> [height_m]

Imports the robot, scales it to height_m metres, exports a Unity-ready FBX, and renders
one preview per palette (Robot_BaseColor_*.png in the textures dir).
"""
import bpy, sys, os, glob, math, mathutils
a = sys.argv[sys.argv.index("--") + 1:]
src, tex_dir, out_fbx, prev_dir = a[:4]
height = float(a[4]) if len(a) > 4 else 1.6

bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=src)
arm = next(o for o in bpy.data.objects if o.type == "ARMATURE")
mesh = next(o for o in bpy.data.objects if o.type == "MESH")
arm.name, mesh.name, arm.data.name = "Robot", "RobotMesh", "RobotRig"

# scale to target height and sit on the floor
bpy.context.view_layer.update()
zs = [(mesh.matrix_world @ mathutils.Vector(c)).z for c in mesh.bound_box]
f = height / (max(zs) - min(zs))
arm.scale = [s * f for s in arm.scale]
bpy.context.view_layer.update()
pts = [mesh.matrix_world @ mathutils.Vector(c) for c in mesh.bound_box]
arm.location.z -= min(p.z for p in pts)  # feet on the floor
arm.location.x -= (min(p.x for p in pts) + max(p.x for p in pts)) / 2  # pivot centred
arm.location.y -= (min(p.y for p in pts) + max(p.y for p in pts)) / 2
bpy.ops.object.select_all(action="DESELECT")
for o in (arm, mesh):
    o.select_set(True)
bpy.context.view_layer.objects.active = arm
bpy.ops.object.transform_apply(location=True, rotation=False, scale=True)

# material
mat = mesh.data.materials[0]; mat.name = "RobotMaterial"
mat.use_nodes = True
nt = mat.node_tree; nt.nodes.clear()
outn = nt.nodes.new("ShaderNodeOutputMaterial"); bsdf = nt.nodes.new("ShaderNodeBsdfPrincipled")
nt.links.new(bsdf.outputs[0], outn.inputs[0])
base = nt.nodes.new("ShaderNodeTexImage")
nt.links.new(base.outputs["Color"], bsdf.inputs["Base Color"])
nrm_img = nt.nodes.new("ShaderNodeTexImage"); nrm_img.image = bpy.data.images.load(os.path.join(tex_dir, "Robot_Normal.png"))
nrm_img.image.colorspace_settings.name = "Non-Color"
nmap = nt.nodes.new("ShaderNodeNormalMap")
nt.links.new(nrm_img.outputs["Color"], nmap.inputs["Color"]); nt.links.new(nmap.outputs[0], bsdf.inputs["Normal"])
mm = nt.nodes.new("ShaderNodeTexImage"); mm.image = bpy.data.images.load(os.path.join(tex_dir, "Robot_MaskMap.png"))
mm.image.colorspace_settings.name = "Non-Color"
sep = nt.nodes.new("ShaderNodeSeparateColor"); nt.links.new(mm.outputs["Color"], sep.inputs[0])
nt.links.new(sep.outputs[0], bsdf.inputs["Metallic"])
inv = nt.nodes.new("ShaderNodeMath"); inv.operation = "SUBTRACT"; inv.inputs[0].default_value = 1
nt.links.new(mm.outputs["Alpha"], inv.inputs[1]); nt.links.new(inv.outputs[0], bsdf.inputs["Roughness"])

files = sorted(glob.glob(os.path.join(tex_dir, "Robot_BaseColor_*.png")))
base.image = bpy.data.images.load(next(p for p in files if p.endswith("_factory.png")))

# export for Unity (textures not embedded; Unity material is set up from Textures/)
os.makedirs(os.path.dirname(out_fbx), exist_ok=True)
bpy.ops.export_scene.fbx(filepath=out_fbx, use_selection=True, object_types={"ARMATURE", "MESH"},
    apply_unit_scale=True, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y",
    add_leaf_bones=False, bake_anim=False, path_mode="STRIP", mesh_smooth_type="FACE")
print("EXPORTED", out_fbx)

# preview scene
sc = bpy.context.scene
sc.render.engine = "BLENDER_EEVEE_NEXT"
sc.render.resolution_x, sc.render.resolution_y = 512, 640
sc.render.film_transparent = False
world = bpy.data.worlds.new("W"); sc.world = world; world.use_nodes = True
world.node_tree.nodes["Background"].inputs[0].default_value = (0.18, 0.18, 0.2, 1)
world.node_tree.nodes["Background"].inputs[1].default_value = 0.6
cam_data = bpy.data.cameras.new("Cam"); cam = bpy.data.objects.new("Cam", cam_data); sc.collection.objects.link(cam); sc.camera = cam
view = a[5] if len(a) > 5 else "front"
ang = {"front": -90, "back": 90, "side": 0}[view] if view in ("front", "back", "side") else float(view)
r = height * 2.4
cam.location = (r * math.cos(math.radians(ang + 25)), r * math.sin(math.radians(ang + 25)), height * 0.75)
target = mathutils.Vector((0, 0, height * 0.5))
cam.rotation_euler = (target - cam.location).to_track_quat("-Z", "Y").to_euler()
cam_data.lens = 50
for loc, e in (((3, -4, 5), 600), ((-4, -2, 3), 250), ((0, 5, 4), 300)):
    l = bpy.data.lights.new("L", "AREA"); l.energy = e; l.size = 3
    lo = bpy.data.objects.new("L", l); lo.location = loc; sc.collection.objects.link(lo)
    lo.rotation_euler = (target - lo.location).to_track_quat("-Z", "Y").to_euler()

os.makedirs(prev_dir, exist_ok=True)
only = os.environ.get("ONLY")
for p in files:
    name = os.path.basename(p)[len("Robot_BaseColor_"):-4]
    if only and name != only:
        continue
    base.image = bpy.data.images.load(p)
    own_mm = os.path.join(tex_dir, f"Robot_MaskMap_{name}.png")
    mm.image = bpy.data.images.load(own_mm if os.path.exists(own_mm) else os.path.join(tex_dir, "Robot_MaskMap.png"))
    mm.image.colorspace_settings.name = "Non-Color"
    sc.render.filepath = os.path.join(prev_dir, f"{name}.png")
    bpy.ops.render.render(write_still=True)
    print("RENDERED", name)
