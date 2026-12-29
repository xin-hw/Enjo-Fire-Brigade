"""Run from the project root with Blender 5.1 -b --disable-autoexec -P Tools/Art/export_first_level_furniture.py -- <extracted folder>."""
import bpy, bmesh, pathlib, mathutils, struct
root = pathlib.Path.cwd()
out = root / 'Assets/StreamingAssets/Furniture'
out.mkdir(exist_ok=True)
names = {
    '主機': 'Tower',
    '雕像': 'Statue',
    '酒櫃': 'Wine',
    'MAN': 'Man',
    '草': 'Grass',
    '草叢': 'Bush',
    '除草機': 'Mower',
    '玫瑰花裝飾': 'Rose',
    '柵欄': 'Fence',
    '冰箱': 'Fridge',
    '垃圾桶': 'Bin',
    '流理臺': 'Kitchen',
    '單人沙發': 'Chair',
    '室內盆栽': 'Plant',
    '電視跟電視櫃': 'TV',
    '鞋櫃': 'Shoes',
    '洗手台': 'Sink',
    '洗衣機': 'Washer',
    '淋浴間 (修改)': 'Shower',
    '馬桶': 'Toilet',
    '2電腦': 'Computer',
    '書': 'Book',
    '書櫃': 'Bookshelf',
    '老闆椅': 'Office',
    '超大雙人床': 'Bed',
    '鍵盤': 'Keyboard',
    '電腦桌': 'Desk'
}
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=str(root / 'Assets/FireRescue/Art/UserProvided/BookRescue1125/Man.fbx'))
bones = 'Hips Chest Head R_UpperArm R_Forearm R_Hand L_UpperArm L_Forearm L_Hand R_Thigh R_Shin R_Foot L_Thigh L_Shin L_Foot'.split()

# Map the artist’s unrigged mesh to the original NPC bind pose.
weights = {}
for obj in bpy.data.objects:
    if obj.name not in ('Jacket', 'Trousers'):
        continue
    for vertex in obj.data.vertices:
        pairs = sorted([(g.weight, bones.index(obj.vertex_groups[g.group].name)) for g in vertex.groups], reverse=True)
        weights[tuple((round(x, 3) for x in obj.matrix_world @ vertex.co))] = pairs
tree = mathutils.kdtree.KDTree(len(weights))
points = list(weights)
for i, v in enumerate(points):
    tree.insert(v, i)
tree.balance()
import sys
source = pathlib.Path(sys.argv[sys.argv.index('--') + 1])

def repair_desk(mesh):
    # The mirrored drawer banks include two doubled end panels and two loose
    # underside strips. Work on the evaluated copy, keeping the artist's UVs.
    bm = bmesh.new()
    try:
        bm.from_mesh(mesh)
        bmesh.ops.remove_doubles(bm, verts=list(bm.verts), dist=1e-5)
        strips = [face for face in bm.faces if len(face.edges) == 4
                  and sum(edge.is_boundary for edge in face.edges) == 3
                  and abs(face.normal.z) > .999]
        if len(strips) == 2:
            bmesh.ops.delete(bm, geom=strips, context='FACES')
        bmesh.ops.recalc_face_normals(bm, faces=list(bm.faces))
        if any(not edge.is_contiguous for edge in bm.edges) or bm.calc_volume(signed=True) <= 0:
            raise ValueError('Desk needs a closed, outward-facing mesh')
        bm.to_mesh(mesh)
        mesh.update()
    finally:
        bm.free()


# Each material block contains linear RGBA, optional packed texture and triangle corners.
for f in source.rglob('*.blend'):
    if f.stem not in names:
        continue
    name = names[f.stem]
    bpy.ops.wm.open_mainfile(filepath=str(f), load_ui=False, use_scripts=False)
    groups = {}
    graph = bpy.context.evaluated_depsgraph_get()
    for obj in bpy.context.scene.objects:
        if obj.type != 'MESH' or obj.hide_render:
            continue
        if name == 'Bush' and obj.name != 'Bush':
            continue
        if name == 'Fence' and obj.name != '欄杆柱左':
            continue
        o = obj.evaluated_get(graph)
        m = o.to_mesh()
        if name == 'Desk':
            repair_desk(m)
        m.calc_loop_triangles()
        mat = o.matrix_world
        normal = mat.to_3x3().inverted_safe().transposed()
        uv = m.uv_layers.active
        for t in m.loop_triangles:
            key = m.materials[t.material_index] if m.materials else None
            data = groups.setdefault(key, bytearray())
            for l in reversed(t.loops) if mat.to_3x3().determinant() > 0 else t.loops:
                v = mat @ m.vertices[m.loops[l].vertex_index].co
                n = (normal @ m.corner_normals[l].vector).normalized()
                if name == 'Man':
                    v = (v + mathutils.Vector((0, 0, 3.3))) * 0.255
                    pairs = [(1, 2)] if obj.name in ('球体.006', '球体.011') else weights[points[tree.find(v)[1]]]
                    pairs = (pairs + [(0, 0)] * 4)[:4]
                    data.extend(struct.pack('<4B4f', *[p[1] for p in pairs], *[p[0] for p in pairs]))
                    v = mathutils.Vector((-v.x, v.z, v.y)) * 0.01
                    n = mathutils.Vector((-n.x, n.z, n.y))
                data.extend(struct.pack('<8f', v.x, v.z, v.y, n.x, n.z, n.y, *(uv.data[l].uv if uv else (0, 0))))
        o.to_mesh_clear()
    with (out / (name + '.bytes')).open('wb') as stream:
        stream.write(struct.pack('<i', len(groups)))
        for material, data in groups.items():
            color = (0.55, 0.55, 0.55, 1)
            img = b''
            if material:
                color = material.diffuse_color[:]
                nodes = material.node_tree.nodes if material.node_tree else []
                for node in nodes:
                    if node.type == 'BSDF_PRINCIPLED':
                        base = node.inputs['Base Color']
                        color = base.default_value[:]
                        if base.links:
                            im = getattr(base.links[0].from_node, 'image', None)
                            if im and im.packed_file:
                                img = im.packed_file.data
                                color = (1, 1, 1, 1)
                            elif im:
                                print('MISSING', name, im.name, im.filepath, flush=True)
            if name == 'Computer' and (not img):
                color = (0.055, 0.08, 0.1, 1) if len(data) > 2000 else (0.15, 0.16, 0.18, 1)
            if name == 'Rose' and len(groups) > 2 and (material == list(groups)[2]):
                color = (0.7, 0.9, 1, 0.15)
            stream.write(struct.pack('<4fi', *color, len(img)))
            stream.write(img)
            stream.write(struct.pack('<i', len(data) // (52 if name == 'Man' else 32)))
            stream.write(data)
