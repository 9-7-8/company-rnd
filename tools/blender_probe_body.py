"""blender -b -P blender_probe_body.py -- <Robot.fbx>
Measures which rotation signs tip the torso forward (head toward -Y) and bring the arms forward and in,
in the same armature-axis convention as blender_robot_anim.py's local_q (before its fix_facing flip)."""
import bpy, sys, math
from mathutils import Quaternion, Vector
fbx = sys.argv[sys.argv.index("--") + 1]
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=fbx)
arm = next(o for o in bpy.data.objects if o.type == "ARMATURE")
bpy.context.view_layer.objects.active = arm
bpy.ops.object.mode_set(mode="POSE")
for pb in arm.pose.bones: pb.rotation_mode = "QUATERNION"
AX = {"X": Vector((1, 0, 0)), "Y": Vector((0, 1, 0)), "Z": Vector((0, 0, 1))}
def q(bone, axis, deg):
    m = arm.data.bones[bone].matrix_local.to_3x3()
    return Quaternion((m.inverted() @ AX[axis]).normalized(), math.radians(deg))
def pos(bone):
    bpy.context.view_layer.update()
    return tuple(round(x, 2) for x in arm.matrix_world @ arm.pose.bones[bone].head)
def reset():
    for pb in arm.pose.bones: pb.rotation_quaternion = Quaternion()
reset(); print("REST head", pos("Head"), "hand_l", pos("Hand1_l"))
for deg in (30, -30):
    reset(); arm.pose.bones["Torso1"].rotation_quaternion = q("Torso1", "X", deg)
    print("TORSO X", deg, "head", pos("Head"))
for deg in (75, -75):
    reset()
    arm.pose.bones["arm2_l"].rotation_quaternion = q("arm2_l", "X", deg) @ q("arm2_l", "Y", 72)
    print("ARM2 Y72 then X", deg, "elbow", pos("arm3_l"), "hand", pos("Hand1_l"))
    for ez in (40, -40):
        arm.pose.bones["arm3_l"].rotation_quaternion = q("arm3_l", "Z", ez)
        print("   + ARM3 Z", ez, "hand", pos("Hand1_l"))
    for ex in (60, -60):
        arm.pose.bones["arm3_l"].rotation_quaternion = q("arm3_l", "X", ex)
        print("   + ARM3 X", ex, "hand", pos("Hand1_l"))
