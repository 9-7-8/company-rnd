"""blender -b -P blender_eye_mask.py -- <fbx> <out mask png> <size> <cam x y z> <target x y z> <render w> <px1 x y> <px2 x y> ...
Casts rays from a camera through chosen pixels of a front render, collects the mesh faces around each hit
(the robot's eye dots) and paints their UV area white in a mask: the emission map for glowing eyes."""
import bpy, sys, mathutils
from mathutils import Vector
a = sys.argv[sys.argv.index("--") + 1:]
fbx, out, size = a[0], a[1], int(a[2])
cam_pos = Vector(map(float, a[3:6])); target = Vector(map(float, a[6:9])); res = int(a[9])
pix = [(float(a[i]), float(a[i + 1])) for i in range(10, len(a), 2)]

bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=fbx)
mesh = next(o for o in bpy.data.objects if o.type == "MESH")
sc = bpy.context.scene
sc.render.resolution_x = sc.render.resolution_y = res
cam = bpy.data.objects.new("C", bpy.data.cameras.new("C")); sc.collection.objects.link(cam); sc.camera = cam
cam.data.lens = 85
cam.location = cam_pos
cam.rotation_euler = (target - cam_pos).to_track_quat("-Z", "Y").to_euler()
bpy.context.view_layer.update()

frame = [cam.matrix_world @ v for v in cam.data.view_frame(scene=sc)]  # tr, br, bl, tl
tr, br, bl, tl = frame
inv = mesh.matrix_world.inverted()
me = mesh.data
uv = me.uv_layers.active.data
faces = set()
for px, py in pix:
    u, v = px / res, py / res
    top = tl.lerp(tr, u); bottom = bl.lerp(br, u)
    p = top.lerp(bottom, v)
    d = (p - cam.location).normalized()
    ok, loc, nrm, idx = mesh.ray_cast(inv @ cam.location, (inv.to_3x3() @ d).normalized())
    print("HIT", px, py, ok, tuple(round(x, 3) for x in (mesh.matrix_world @ loc)) if ok else None, idx)
    if not ok: continue
    # the dot: faces with a vertex within 1.5 cm of the hit
    hw = mesh.matrix_world @ loc
    faces.add(idx)
    for f in me.polygons:
        if any((mesh.matrix_world @ me.vertices[vi].co - hw).length < 0.015 for vi in f.vertices): faces.add(f.index)
print("FACES", len(faces))

# Blender's Python has no PIL: write the UV polygons out; tools/draw_uv_mask.py paints them
import json
polys = [[[uv[li].uv.x, uv[li].uv.y] for li in me.polygons[f].loop_indices] for f in faces]
json.dump({"size": size, "polys": polys}, open(out + ".json", "w"))
print("WROTE", out + ".json")
