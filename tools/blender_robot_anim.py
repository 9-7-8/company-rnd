"""blender -b --factory-startup -P blender_robot_anim.py -- <Robot.fbx> <textures dir> <out fbx> <preview dir> [test]

Adds simple hand-keyed animations to the robot and exports an FBX with every clip.
Rotations are written in armature space (Z up, robot faces -Y, its left is +X) and
converted to each bone's local space, so 'rot("arm2_l", "Y", 70)' means "swing the
left upper arm 70 degrees about the front-back axis" (positive lowers the left arm).
"""
import bpy, sys, os, math, mathutils
from mathutils import Quaternion, Vector, Matrix

a = sys.argv[sys.argv.index("--") + 1:]
src, tex_dir, out_fbx, prev_dir = a[:4]
TEST = len(a) > 4 and a[4] == "test"
FPS = 30

bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=src)
arm = next(o for o in bpy.data.objects if o.type == "ARMATURE")
mesh = next(o for o in bpy.data.objects if o.type == "MESH")
sc = bpy.context.scene
sc.render.fps = FPS
bpy.context.view_layer.objects.active = arm
bpy.ops.object.mode_set(mode="POSE")
for pb in arm.pose.bones:
    pb.rotation_mode = "QUATERNION"

AX = {"X": Vector((1, 0, 0)), "Y": Vector((0, 1, 0)), "Z": Vector((0, 0, 1))}

def local_q(bone, axis, deg):
    """Rotation about an armature-space axis, expressed in the bone's rest frame."""
    m = arm.data.bones[bone].matrix_local.to_3x3()
    ax = (m.inverted() @ AX[axis]).normalized()
    return Quaternion(ax, math.radians(deg))

def fix_facing(spec):
    """2026-11-27: the robot's real front (chest plate, feet) is -Y. The poses below were written for +Y,
    so flip every X rotation except the legs'. (The head needs no turn: the user checked in game.)"""
    out = {}
    for b, rots in spec.items():
        if b == "_lift":
            out[b] = rots; continue
        flip = not (b.startswith("leg") or b.startswith("Foot"))
        out[b] = [(ax, -deg if (ax == "X" and flip) else deg) for ax, deg in rots]
    return out

def pose(spec):
    """spec: {bone: [(axis, deg), ...]} -> sets rotations (relative to rest)."""
    spec = fix_facing(spec)
    for pb in arm.pose.bones:
        pb.rotation_quaternion = Quaternion()
        pb.location = Vector()
    for bone, rots in spec.items():
        if bone == "_lift":  # move whole robot up/down (metres)
            arm.pose.bones["Torso1"].location = arm.data.bones["Torso1"].matrix_local.to_3x3().inverted() @ Vector((0, 0, rots))
            continue
        q = Quaternion()
        for axis, deg in rots:
            q = local_q(bone, axis, deg) @ q
        arm.pose.bones[bone].rotation_quaternion = arm.pose.bones[bone].rotation_quaternion @ q

def mirror(spec):
    """Copy _l rotations to _r with the side flipped (X axis kept, Y/Z negated)."""
    out = dict(spec)
    for b, rots in spec.items():
        if b.endswith("_l"):
            out[b[:-2] + "_r"] = [(ax, deg if ax == "X" else -deg) for ax, deg in rots]
    return out

def fingers(side, curl):
    return {f"f{c}{i}_{side}": [("Y" if c != "a" else "X", curl * (1 if side == "l" else -1))]
            for c in "bcde" for i in (2, 3)}

def lean(deg):
    """Bend at the waist. Robot faces +Y; negative = forward."""
    return {"Torso1": [("X", deg)], "Torso2": [("X", -deg)]}

# Poses are written as if the robot faced +Y (+X on arms = forward, negative X on Head = nod down);
# fix_facing() converts them, since the real front is -Y.
# ---------- base stance: arms down by the sides, slight elbow bend ----------
REST_ARMS = mirror({"arm2_l": [("Y", 72), ("Z", -8)], "arm3_l": [("Z", -15)]})

def key(frame):
    for pb in arm.pose.bones:
        pb.keyframe_insert("rotation_quaternion", frame=frame)
        pb.keyframe_insert("location", frame=frame)

def clip(name, frames, loop=True):
    """frames: list of (frame, spec). Makes one action."""
    act = bpy.data.actions.new(name)
    arm.animation_data_create(); arm.animation_data.action = act
    for f, spec in frames:
        pose(spec); key(f)
    if loop:
        pose(frames[0][1]); key(frames[-1][0] + (frames[1][0] - frames[0][0]))
    act.use_fake_user = True
    return act

def merge(*specs):
    out = {}
    for s in specs:
        for k, v in s.items():
            out[k] = v if k == "_lift" else out.get(k, []) + list(v)
    return out

# 2026-11-27: checked by measuring joint positions (tools/blender_probe_*.py): knees up at the chest, head over the knees, hands round the knees.
CURLED = merge(
    # torso left alone so the legs' parent frames stay put (that broke earlier tries); legs are written in
    # the real-front frame (fix_facing leaves legs alone): thighs forward and up, shins folded back
    mirror({"leg2_l": [("X", -115)], "leg3_l": [("X", 150)], "Foot_l": [("X", -20)],
            # arms (written +Y-front, flipped by fix_facing): down, forward round the knees, forearms in
            "arm2_l": [("Y", 72), ("X", 135)], "arm3_l": [("Z", 85)]}),
    lean(-65), {"Head": [("X", -35)], "_lift": -0.45},
    fingers("l", 80), fingers("r", 80))

if TEST:
    tests = {
        "t0-rest": {},
        "t1-arms-down": REST_ARMS,
        "t2-head-turn": merge(REST_ARMS, {"Head": [("Z", 30)], "Torso1": [("X", 10)]}),
        "t3-elbow-forward": merge(REST_ARMS, mirror({"arm3_l": [("X", 60)]})),
        "t4-work": merge(REST_ARMS, mirror({"arm2_l": [("X", 50), ("Z", -25)], "arm3_l": [("X", 50), ("Z", -25)], "Hand1_l": [("X", 90)]}), lean(-15), {"Head": [("X", -20)]}),
        "t5-work-low": merge(REST_ARMS, mirror({"arm2_l": [("X", 40)], "arm3_l": [("X", 70)]}), lean(-20), {"Head": [("X", -25)]}),
        "t6-sleep": merge(REST_ARMS, lean(-18), {"Head": [("X", -30)], "_lift": -0.03}),
        "t7-curled": CURLED,
        "p0": merge(REST_ARMS, mirror({"arm2_l": [("X", 50), ("Z", -25)], "arm3_l": [("X", 50), ("Z", -25)]}), lean(-15), fingers("l", 30), fingers("r", 30)),
        "p1": merge(REST_ARMS, mirror({"arm2_l": [("X", 50), ("Z", -25)], "arm3_l": [("X", 50), ("Z", -25)], "Hand1_l": [("X", 90)]}), lean(-15), fingers("l", 30), fingers("r", 30)),
        "p2": merge(REST_ARMS, mirror({"arm2_l": [("X", 50), ("Z", -25)], "arm3_l": [("X", 50), ("Z", -25)], "Hand1_l": [("X", -90)]}), lean(-15), fingers("l", 30), fingers("r", 30)),
        "p3": merge(REST_ARMS, mirror({"arm2_l": [("X", 50), ("Z", -25)], "arm3_l": [("X", 50), ("Z", -25)], "Hand1_l": [("X", 180)]}), lean(-15), fingers("l", 30), fingers("r", 30)),
        "w0-now": merge(REST_ARMS, mirror({"arm2_l": [("X", 50)], "arm3_l": [("X", 50)]}), lean(-15)),
        "w1-in": merge(REST_ARMS, mirror({"arm2_l": [("X", 50), ("Z", 25)], "arm3_l": [("X", 50), ("Z", 25)]}), lean(-15)),
        "w2-in": merge(REST_ARMS, mirror({"arm2_l": [("X", 50), ("Z", -25)], "arm3_l": [("X", 50), ("Z", -25)]}), lean(-15)),
        "w3-in": merge(REST_ARMS, mirror({"arm2_l": [("X", 50), ("Z", 40)], "arm3_l": [("X", 50), ("Z", 40)]}), lean(-15)),
        "w4-in": merge(REST_ARMS, mirror({"arm2_l": [("X", 50), ("Z", -40)], "arm3_l": [("X", 50), ("Z", -40)]}), lean(-15)),
        "t8-armA": merge(CURLED, mirror({"arm2_l": [("X", 40)]})),
        "t9-armB": merge(CURLED, mirror({"arm2_l": [("X", 60)], "arm3_l": [("Z", 30)]})),
        "t10-armC": merge(CURLED, mirror({"arm2_l": [("X", 40)], "arm3_l": [("Z", -40)]})),
    }
    os.makedirs(prev_dir, exist_ok=True)

ACTIONS = {
    # Idle: breathing bob, small sway, head glances around
    "Idle": [
        (0,  merge(REST_ARMS, {"Head": [("Z", 0)], "_lift": 0.0})),
        (30, merge(REST_ARMS, {"Head": [("Z", 18)], "Torso1": [("Y", 2)], "_lift": -0.01})),
        (60, merge(REST_ARMS, {"Head": [("Z", 0), ("X", 6)], "_lift": 0.0})),
        (90, merge(REST_ARMS, {"Head": [("Z", -20)], "Torso1": [("Y", -2)], "_lift": -0.01})),
    ],
    # Working: leans in, both forearms forward, hands bob alternately like tinkering/typing
    "Working": [
        (0,  merge(REST_ARMS, mirror({"arm2_l": [("X", 50), ("Z", -25)], "arm3_l": [("X", 50), ("Z", -25)], "Hand1_l": [("X", -90)]}), lean(-15), {"Head": [("X", -20)]}, fingers("l", 20), fingers("r", 20))),
        (8,  merge(REST_ARMS, mirror({"arm2_l": [("X", 50), ("Z", -25)], "arm3_l": [("X", 50), ("Z", -25)], "Hand1_l": [("X", -90)]}), {"arm3_l": [("X", -10)]}, lean(-15), {"Head": [("X", -20), ("Z", 5)]}, fingers("l", 45), fingers("r", 20))),
        (16, merge(REST_ARMS, mirror({"arm2_l": [("X", 50), ("Z", -25)], "arm3_l": [("X", 50), ("Z", -25)], "Hand1_l": [("X", -90)]}), lean(-15), {"Head": [("X", -20)]}, fingers("l", 20), fingers("r", 20))),
        (24, merge(REST_ARMS, mirror({"arm2_l": [("X", 50), ("Z", -25)], "arm3_l": [("X", 50), ("Z", -25)], "Hand1_l": [("X", -90)]}), {"arm3_r": [("X", -10)]}, lean(-15), {"Head": [("X", -20), ("Z", -5)]}, fingers("l", 20), fingers("r", 45))),
    ],
    # Wave: right arm up and waving, head tilt
    "Wave": [
        (0,  REST_ARMS),
        (8,  merge(REST_ARMS, {"arm2_r": [("Y", 130)], "arm3_r": [("Z", -70)], "Head": [("Y", 8)]})),
        (16, merge(REST_ARMS, {"arm2_r": [("Y", 130)], "arm3_r": [("Z", -70), ("X", 25)], "Head": [("Y", 8)]})),
        (24, merge(REST_ARMS, {"arm2_r": [("Y", 130)], "arm3_r": [("Z", -70), ("X", -25)], "Head": [("Y", 8)]})),
        (32, merge(REST_ARMS, {"arm2_r": [("Y", 130)], "arm3_r": [("Z", -70), ("X", 25)], "Head": [("Y", 8)]})),
        (40, merge(REST_ARMS, {"arm2_r": [("Y", 130)], "arm3_r": [("Z", -70)], "Head": [("Y", 8)]})),
        (52, REST_ARMS),
    ],
    # Celebrate (research done): crouch, hop, both arms up
    "Celebrate": [
        (0,  REST_ARMS),
        (8,  merge(REST_ARMS, mirror({"leg2_l": [("X", -25)], "leg3_l": [("X", 40)]}), {"_lift": -0.08})),
        (14, merge(mirror({"arm2_l": [("Y", -40)], "arm3_l": [("Z", 20)]}), {"Head": [("X", 15)], "_lift": 0.12})),
        (20, merge(mirror({"arm2_l": [("Y", -45)], "arm3_l": [("Z", 25)]}), {"Head": [("X", 15)], "_lift": 0.0})),
        (26, merge(mirror({"arm2_l": [("Y", -40)], "arm3_l": [("Z", 20)]}), {"Head": [("X", 10)], "_lift": 0.06})),
        (32, merge(mirror({"arm2_l": [("Y", -45)], "arm3_l": [("Z", 25)]}), {"_lift": 0.0})),
        (46, REST_ARMS),
    ],
    # Sleep (no job): slumps forward, head drops, slow bob
    "Sleep": [
        (0,  merge(REST_ARMS, lean(-18), {"Head": [("X", -30)], "_lift": -0.03})),
        (45, merge(REST_ARMS, lean(-22), {"Head": [("X", -36)], "_lift": -0.04})),
    ],
    # "Curled" (broken robot found as scrap) is still being posed: see CURLED and the t7-curled test render.
}
LOOPS = {"Idle", "Working", "Sleep", "Curled"}  # Curled not exported yet

# ---------- preview scene ----------
H = 1.6
sc.render.engine = "BLENDER_EEVEE_NEXT"
sc.render.resolution_x, sc.render.resolution_y = 320, 400
world = bpy.data.worlds.new("W"); sc.world = world; world.use_nodes = True
world.node_tree.nodes["Background"].inputs[0].default_value = (0.18, 0.18, 0.2, 1)
cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam")); sc.collection.objects.link(cam); sc.camera = cam
VIEW = float(os.environ.get("VIEW", "-65"))
CLOSE = os.environ.get("CLOSE") == "1"
cam.location = (3.6 * math.cos(math.radians(VIEW)), 3.6 * math.sin(math.radians(VIEW)), 1.3)
tgt = Vector((0, 0, 0.8))
if CLOSE:  # hands close-up: in front of the robot, a little above the hands, looking down at them
    cam.location = (0.55, -1.0, 1.35); tgt = Vector((0, -0.25, 0.92))
cam.rotation_euler = (tgt - cam.location).to_track_quat("-Z", "Y").to_euler()
for loc, e in (((3, -4, 5), 600), ((-4, -2, 3), 250), ((0, 5, 4), 300)):
    l = bpy.data.lights.new("L", "AREA"); l.energy = e; l.size = 3
    lo = bpy.data.objects.new("L", l); lo.location = loc; sc.collection.objects.link(lo)
    lo.rotation_euler = (tgt - lo.location).to_track_quat("-Z", "Y").to_euler()
mat = mesh.data.materials[0]; mat.use_nodes = True
img = mat.node_tree.nodes.new("ShaderNodeTexImage")
img.image = bpy.data.images.load(os.path.join(tex_dir, "Robot_BaseColor_factory.png"))
bsdf = next(n for n in mat.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
mat.node_tree.links.new(img.outputs["Color"], bsdf.inputs["Base Color"])

TABLE = os.environ.get("TABLE_FBX")
if TABLE:  # preview only: the bench in front of the robot (robot faces -Y)
    before = set(bpy.data.objects)
    bpy.ops.object.mode_set(mode="OBJECT")
    bpy.ops.import_scene.fbx(filepath=TABLE)
    for o in set(bpy.data.objects) - before:
        if o.type == "MESH": o.location = (0, float(os.environ.get("TABLE_Y", "-0.72")), 0)
    bpy.context.view_layer.objects.active = arm
    bpy.ops.object.mode_set(mode="POSE")

def render(path):
    sc.render.filepath = path; bpy.ops.render.render(write_still=True)

os.makedirs(prev_dir, exist_ok=True)
BAKE = os.environ.get("BAKE_CURLED")
if BAKE:
    pose(CURLED); bpy.context.view_layer.update()
    bpy.ops.object.mode_set(mode="OBJECT")
    bpy.ops.object.select_all(action="DESELECT"); mesh.select_set(True); bpy.context.view_layer.objects.active = mesh
    bpy.ops.object.convert(target="MESH")  # applies the armature: the pose becomes the shape
    mesh.parent = None
    bpy.data.objects.remove(arm)
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    pts = [mesh.matrix_world @ Vector(c) for c in mesh.bound_box]
    mesh.location -= Vector(((min(p.x for p in pts) + max(p.x for p in pts)) / 2, (min(p.y for p in pts) + max(p.y for p in pts)) / 2, min(p.z for p in pts)))
    bpy.ops.object.transform_apply(location=True)
    mesh.name = mesh.data.name = "BrokenRobot"
    bpy.ops.export_scene.fbx(filepath=BAKE, use_selection=True, object_types={"MESH"}, apply_unit_scale=True,
        apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", path_mode="STRIP", mesh_smooth_type="FACE")
    pts = [mesh.matrix_world @ Vector(c) for c in mesh.bound_box]
    print("BAKED", BAKE, "size", [round(max(p[i] for p in pts) - min(p[i] for p in pts), 2) for i in range(3)])
    sys.exit(0)

if TEST:
    for n, spec in tests.items():
        pose(spec); bpy.context.view_layer.update(); render(os.path.join(prev_dir, n + ".png"))
        if n.startswith("w"):
            print("HAND", n, tuple(round(x, 2) for x in arm.matrix_world @ arm.pose.bones["Hand1_l"].head),
                  tuple(round(x, 2) for x in arm.matrix_world @ arm.pose.bones["Hand1_r"].head))
        if n.startswith("t7") or n.startswith("t8") or n.startswith("t9") or n.startswith("t10"):
            for b in ("Head", "leg3_l", "Foot_l", "Hand1_l", "Torso2"):
                print("POS", n, b, tuple(round(x, 2) for x in arm.matrix_world @ arm.pose.bones[b].head))
    sys.exit(0)

made = []
for name, frames in ACTIONS.items():
    act = clip(name, frames, loop=name in LOOPS)
    made.append(act)
    # preview strip: 4 evenly spaced frames
    end = int(act.frame_range[1])
    for i, f in enumerate([0, end // 4, end // 2, 3 * end // 4]):
        sc.frame_set(f); render(os.path.join(prev_dir, f"{name}_{i}.png"))
    print("CLIP", name, "frames", end)

# export: one FBX, every action becomes its own clip in Unity
arm.animation_data.action = made[0]
bpy.ops.object.mode_set(mode="OBJECT")
bpy.ops.object.select_all(action="DESELECT"); arm.select_set(True); mesh.select_set(True)
bpy.ops.export_scene.fbx(filepath=out_fbx, use_selection=True, object_types={"ARMATURE", "MESH"},
    apply_unit_scale=True, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y",
    add_leaf_bones=False, bake_anim=True, bake_anim_use_all_actions=True,
    bake_anim_use_nla_strips=False, bake_anim_force_startend_keying=True, path_mode="STRIP")
print("EXPORTED", out_fbx)
