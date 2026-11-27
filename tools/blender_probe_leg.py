"""blender -b -P blender_probe_leg.py -- <Robot.fbx>
Rotates the left thigh by +/-90 degrees about each armature axis and prints where the knee and foot end up,
to find which rotation brings the knee forward (toward the robot's front, -Y) and up."""
import bpy, sys, math
from mathutils import Quaternion, Vector
fbx = sys.argv[sys.argv.index("--") + 1]
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=fbx)
arm = next(o for o in bpy.data.objects if o.type == "ARMATURE")
bpy.context.view_layer.objects.active = arm
bpy.ops.object.mode_set(mode="POSE")
pb = arm.pose.bones["leg2_l"]; pb.rotation_mode = "QUATERNION"
rest = arm.data.bones["leg2_l"].matrix_local.to_3x3()
def where():
    bpy.context.view_layer.update()
    k = arm.matrix_world @ arm.pose.bones["leg3_l"].head
    f = arm.matrix_world @ arm.pose.bones["Foot_l"].head
    return tuple(round(x, 2) for x in k), tuple(round(x, 2) for x in f)
print("REST knee/foot", where(), "hip", tuple(round(x, 2) for x in arm.matrix_world @ pb.head))
for ax_name, ax in (("X", Vector((1, 0, 0))), ("Y", Vector((0, 1, 0))), ("Z", Vector((0, 0, 1)))):
    for deg in (90, -90):
        local_axis = (rest.inverted() @ ax).normalized()
        pb.rotation_quaternion = Quaternion(local_axis, math.radians(deg))
        print("ROT", ax_name, deg, "knee/foot", where())
pb.rotation_quaternion = Quaternion()

# thigh forward-up, then try shin folds
pb.rotation_quaternion = Quaternion((rest.inverted() @ Vector((1, 0, 0))).normalized(), math.radians(-115))
sb = arm.pose.bones["leg3_l"]; sb.rotation_mode = "QUATERNION"
srest = arm.data.bones["leg3_l"].matrix_local.to_3x3()
for deg in (60, 90, 120, 150, -60, -90, -120, -150):
    sb.rotation_quaternion = Quaternion((srest.inverted() @ Vector((1, 0, 0))).normalized(), math.radians(deg))
    print("SHIN", deg, "knee/foot", where())
