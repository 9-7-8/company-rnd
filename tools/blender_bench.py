"""Makes the research bench from a downloaded table (GLB): one mesh that keeps its materials (their textures can repeat),
standing on the floor, centred.

    blender -b --factory-startup --disable-autoexec -P blender_bench.py -- inspect <src.glb>
    blender -b --factory-startup --disable-autoexec -P blender_bench.py -- build <src.glb> <out folder> <height m> [sizes, like 1024,256]

Build writes Bench.fbx and each material's textures: Bench_<n>_BaseColor.png, Bench_<n>_Normal.png and Bench_<n>_MaskMap.png.
The materials are numbered in the mesh's own order, which is also their order in Unity.
"""
import bpy, sys, os, json
from mathutils import Vector
a = sys.argv[sys.argv.index("--") + 1:]
mode, src = a[0], a[1]
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.gltf(filepath=src)
meshes = [o for o in bpy.data.objects if o.type == "MESH"]
print("=== REPORT")


def image_of(sock):
    """The image behind a material input, looking through normal-map and separate-colour nodes."""
    seen = set()
    def look(s):
        for l in s.links:
            n = l.from_node
            if n in seen: continue
            seen.add(n)
            if n.type == "TEX_IMAGE": return n.image, l.from_socket.name
            for i in n.inputs:
                r = look(i)
                if r: return r[0], l.from_socket.name
        return None
    return look(sock)


def info(m):
    b = next((n for n in m.node_tree.nodes if n.type == "BSDF_PRINCIPLED"), None)
    out = {"name": m.name}
    for k, s in (("base", "Base Color"), ("normal", "Normal"), ("rough", "Roughness"), ("metal", "Metallic")):
        r = image_of(b.inputs[s])
        out[k] = r[0].name if r else None
        if k in ("base",) and not r: out["colour"] = list(b.inputs[s].default_value)
        if k in ("rough", "metal") and not r: out[k + "_value"] = b.inputs[s].default_value
    return out

for o in meshes:
    bpy.context.view_layer.update()
    pts = [o.matrix_world @ v.co for v in o.data.vertices]
    print("mesh", o.name, "tris", sum(len(p.vertices) - 2 for p in o.data.polygons), "materials", [m.name for m in o.data.materials],
          "box", [round(min(p[i] for p in pts), 3) for i in range(3)], [round(max(p[i] for p in pts), 3) for i in range(3)])
    uv = o.data.uv_layers.active.data
    for mi, m in enumerate(o.data.materials):
        us = [uv[l].uv for p in o.data.polygons if p.material_index == mi for l in p.loop_indices]
        if us: print("  UV for", m.name, "%.2f..%.2f, %.2f..%.2f" % (min(u[0] for u in us), max(u[0] for u in us), min(u[1] for u in us), max(u[1] for u in us)))
mats = []
for o in meshes:
    for m in o.data.materials:
        if m not in mats: mats.append(m)
infos = [info(m) for m in mats]
for i in infos: print("material", json.dumps(i))
for i in bpy.data.images: print("image", i.name, list(i.size), i.colorspace_settings.name)

if mode == "build":
    out, height = a[2], float(a[3])
    size = [int(x) for x in a[4].split(',')] if len(a) > 4 else None  # the largest texture size for each material
    os.makedirs(out, exist_ok=True)
    for o in meshes:
        for uvl in list(o.data.uv_layers)[1:]: o.data.uv_layers.remove(uvl)
        o.data.uv_layers[0].name = "UVMap"
    bpy.ops.object.select_all(action="DESELECT")
    for o in meshes: o.select_set(True)
    bpy.context.view_layer.objects.active = meshes[0]
    if len(meshes) > 1: bpy.ops.object.join()
    obj = bpy.context.view_layer.objects.active
    mw = obj.matrix_world.copy(); obj.parent = None; obj.matrix_world = mw
    obj.name = obj.data.name = "Bench"
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    xs = [v.co for v in obj.data.vertices]
    lo = Vector([min(v[i] for v in xs) for i in range(3)]); hi = Vector([max(v[i] for v in xs) for i in range(3)])
    k = height / (hi.z - lo.z); mid = Vector(((lo.x + hi.x) / 2, (lo.y + hi.y) / 2, lo.z))
    for v in obj.data.vertices: v.co = (v.co - mid) * k
    # Turn every part the right way out. Most of this table was inside out: Sketchfab draws both sides of each face, but
    # the game only draws the outside, so its top was invisible and things sank into it (found 2026-11-29).
    import bmesh
    if obj.data.has_custom_normals: bpy.ops.mesh.customdata_custom_splitnormals_clear()
    def parts(bm):
        left = set(bm.faces)
        while left:
            todo, part = [left.pop()], []
            while todo:
                f = todo.pop(); part.append(f)
                for v in f.verts:
                    for g in v.link_faces:
                        if g in left: left.remove(g); todo.append(g)
            yield part
    def volume(part):
        """Above 0 if the part's faces point outwards."""
        mid = sum((f.calc_center_median() for f in part), Vector()) / len(part)
        t = 0.0
        for f in part:
            vs = [l.vert.co - mid for l in f.loops]
            for i in range(1, len(vs) - 1): t += vs[0].dot(vs[i].cross(vs[i + 1])) / 6
        return t
    bm = bmesh.new(); bm.from_mesh(obj.data)
    # Join points in the same place first, so each part is one closed shape (each corner keeps its own place on the texture)
    bmesh.ops.remove_doubles(bm, verts=bm.verts[:], dist=1e-5)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:])
    turned = 0
    for part in parts(bm):
        if volume(part) < 0: bmesh.ops.reverse_faces(bm, faces=part); turned += 1
    bm.normal_update()
    vols = [volume(x) for x in parts(bm)]
    assert min(vols) > 0, ("a part is still inside out", vols)
    open_edges = sum(1 for e in bm.edges if len(e.link_faces) != 2)
    bm.to_mesh(obj.data); bm.free(); obj.data.update()
    bpy.ops.object.shade_smooth_by_angle(angle=0.6)
    print("parts: %d, all the right way out (%d turned at the end), %d open or shared edges" % (len(vols), turned, open_edges))
    from mathutils.bvhtree import BVHTree
    tree = BVHTree.FromObject(obj, bpy.context.evaluated_depsgraph_get())
    hit, n, _, _ = tree.ray_cast(Vector((0.0, 0.0, height + 1)), Vector((0, 0, -1)))
    assert hit and n.z > 0.9 and abs(hit.z - height) < 0.01, ("the tabletop is wrong", hit, n)
    print("tabletop: %.3f m, facing up" % hit.z)
    order = [m.name for m in obj.data.materials]
    assert sorted(order) == sorted(i["name"] for i in infos), order
    infos.sort(key=lambda i: order.index(i["name"]))
    for n, m in enumerate(obj.data.materials): m.name = "Bench_%d" % n
    for o in list(bpy.data.objects):
        if o != obj: bpy.data.objects.remove(o)
    for i, d in enumerate(infos):
        os.makedirs(os.path.join(out, "Textures"), exist_ok=True)
        for key, label in (("base", "BaseColor"), ("normal", "Normal")):
            im = bpy.data.images[d[key]]
            if size and max(im.size) > size[min(i, len(size) - 1)]:
                s = size[min(i, len(size) - 1)]; im.scale(s, s)
            im.filepath_raw = os.path.join(out, "Textures", "Bench_%d_%s.png" % (i, label)); im.file_format = "PNG"; im.save()
        # Unity's mask map: red = metal, green = shadow in creases, alpha = smoothness. This model only has one number for each.
        assert not d["rough"] and not d["metal"], "this model has roughness or metal textures, which this script doesn't use"
        mask = bpy.data.images.new("mask%d" % i, 16, 16, alpha=True, is_data=True)
        mask.alpha_mode = "CHANNEL_PACKED"
        mask.pixels = [d["metal_value"], 1.0, 1.0, 1.0 - d["rough_value"]] * 256
        mask.filepath_raw = os.path.join(out, "Textures", "Bench_%d_MaskMap.png" % i); mask.file_format = "PNG"; mask.save()
    for m in obj.data.materials: m.use_nodes = False   # Unity gets its textures separately, and links to them would put folder paths in the file
    for im in list(bpy.data.images): bpy.data.images.remove(im)
    obj.select_set(True)
    bpy.ops.export_scene.fbx(filepath=os.path.join(out, "Bench.fbx"), use_selection=True, object_types={"MESH"}, axis_forward="-Z", axis_up="Y",
                             apply_unit_scale=True, apply_scale_options="FBX_SCALE_ALL", bake_space_transform=False, mesh_smooth_type="FACE", path_mode="STRIP", add_leaf_bones=False)
    dims = (hi - lo) * k
    print("built: %d triangles, %.2f x %.2f x %.2f m (sideways, front to back, up), materials in order: %s" % (sum(len(p.vertices) - 2 for p in obj.data.polygons), dims.x, dims.y, dims.z, order))
print("=== END")
