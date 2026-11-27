"""blender -b --factory-startup -P blender_thumbs.py -- <out dir> <model> [<model> ...]
Renders a 256 px thumbnail of each model (any of fbx/glb/dae/obj), with its own materials, and prints its triangle count.
For picking models; not part of the build."""
import bpy, sys, os, math, mathutils
a = sys.argv[sys.argv.index("--") + 1:]
out, models = a[0], a[1:]
os.makedirs(out, exist_ok=True)

def load(src):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    ext = os.path.splitext(src)[1].lower()
    if ext == ".fbx": bpy.ops.import_scene.fbx(filepath=src)
    elif ext == ".dae": bpy.ops.wm.collada_import(filepath=src)
    elif ext == ".obj": bpy.ops.wm.obj_import(filepath=src)
    else: bpy.ops.import_scene.gltf(filepath=src)

for i, src in enumerate(models):
    load(src)
    meshes = [o for o in bpy.data.objects if o.type == "MESH"]
    if not meshes: print("THUMB", i, 0, src); continue
    dg = bpy.context.evaluated_depsgraph_get()
    tris = 0; lo = mathutils.Vector((1e9,) * 3); hi = -lo
    for o in meshes:
        e = o.evaluated_get(dg); m = e.to_mesh(); m.calc_loop_triangles(); tris += len(m.loop_triangles)
        for v in m.vertices:
            w = o.matrix_world @ v.co; lo = mathutils.Vector(map(min, lo, w)); hi = mathutils.Vector(map(max, hi, w))
        e.to_mesh_clear()
    c = (lo + hi) / 2; r = max((hi - lo).length / 2, 1e-4)
    sc = bpy.context.scene
    sc.render.engine = "BLENDER_WORKBENCH"; sc.display.shading.light = "STUDIO"; sc.display.shading.color_type = "TEXTURE"
    sc.render.resolution_x = sc.render.resolution_y = 256; sc.render.film_transparent = False
    w = bpy.data.worlds.new("w"); sc.world = w
    cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); sc.collection.objects.link(cam); sc.camera = cam
    d = mathutils.Vector((1.0, -1.4, 0.8)).normalized()
    cam.location = c + d * r * 3.2
    cam.rotation_euler = (c - cam.location).to_track_quat("-Z", "Y").to_euler()
    cam.data.clip_end = r * 20; cam.data.clip_start = r * 0.01
    sc.render.filepath = os.path.join(out, f"{i:02d}.png")
    bpy.ops.render.render(write_still=True)
    print("THUMB", i, tris, f"{(hi-lo).x:.2f}x{(hi-lo).y:.2f}x{(hi-lo).z:.2f}", src)
