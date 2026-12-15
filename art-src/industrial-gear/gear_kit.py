"""Kit for the modelled boss unique gear (sloplike-boss-unique-models).

Modelling space is Blender world with the Normalo boy as the game shows him
(faces -Y, his right hand at -X, Z up, T pose). Unity root space is x right,
y up, z forward; B_FROM_U converts. hero-body-probe.txt is a dump of the
in-game hero (KayKit rig re-skinned with the Normalo boy and girl, Athletic
build): baked body meshes and every gear mount as a root-space matrix.

Export writes one GearMeshes/<Icon>.bytes per item: each part in its mount's
local Unity space, one sub-mesh per surface (see GearMeshAsset.cs).
"""
import math
import struct
from pathlib import Path

import bmesh
import bpy
from mathutils import Matrix, Vector

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
PROBE = HERE / "hero-body-probe.txt"
OUT = ROOT / "sandbox/Assets/AddressableAssets/GearMeshes"
MAGIC = b"BUG1"

B_FROM_U = Matrix(((-1, 0, 0, 0), (0, 0, -1, 0), (0, 1, 0, 0), (0, 0, 0, 1)))
U_FROM_B = B_FROM_U.inverted()
# HeroGearModels.Create puts every helmet root at this offset inside the head mount.
HELMET_ROOT = Matrix.Translation((0, .47, 0)) @ Matrix.Diagonal((1.85, 1, 1.85, 1))

SLOT_MOUNTS = {
    "weapon": {"main": "Right hand art"},
    "bow": {"main": "Left hand art"},
    "armor": {"main": "Chest art"},
    "helmet": {"main": "Head art"},
    "gloves": {"glove.l": "Left wrist art", "glove.r": "Right wrist art"},
    "boots": {"shaft.l": "Left shin art", "shoe.l": "Left foot art",
              "shaft.r": "Right shin art", "shoe.r": "Right foot art"},
    "belt": {"belt": "Hips art"},
}

# ---------------------------------------------------------------- hero probe

class Hero:
    def __init__(self, kind, mounts, meshes):
        self.kind, self.mounts, self.meshes = kind, mounts, meshes

    def mount_u(self, part, slot):
        """Unity root-space matrix of the space a part is authored in."""
        m = self.mounts[SLOT_MOUNTS[slot][part]]
        return m @ HELMET_ROOT if slot == "helmet" else m

    def at(self, mount):
        """Blender position of a mount origin."""
        return (B_FROM_U @ self.mounts[mount]).to_translation()

    def scale(self, mount):
        return self.mounts[mount].to_scale().x


_HEROES = None


def heroes():
    global _HEROES
    if _HEROES is None:
        blocks, cur, obj = [], None, None
        for line in PROBE.read_text().splitlines():
            p = line.split()
            if not p:
                continue
            if p[0] == "H":
                cur = {"mounts": {}, "meshes": {}}
                blocks.append(cur)
            elif p[0] == "M":
                v = [float(x) for x in p[-16:]]
                cur["mounts"][" ".join(p[1:-16])] = Matrix([[v[c * 4 + r] for c in range(4)] for r in range(4)])
            elif p[0] == "O":
                obj = p[1]
                cur["meshes"][obj] = ([], [])
            elif p[0] == "v":
                cur["meshes"][obj][0].append((B_FROM_U @ Vector([float(x) for x in p[1:4]])))
            elif p[0] == "f":
                a, b, c = (int(x) for x in p[1:4])
                cur["meshes"][obj][1].append((a, c, b))  # reflection flips the winding
        _HEROES = {}
        for b in blocks:
            kind = "girl" if any("Girl" in n for n in b["meshes"]) else "boy"
            _HEROES[kind] = Hero(kind, b["mounts"], b["meshes"])
    return _HEROES


def boy():
    return heroes()["boy"]

# ---------------------------------------------------------------- surfaces

PALETTE = {}


def surface(name, rgb, metal=0.0, smooth=.3, emit=0.0):
    """Register a surface: sRGB colour (0..1), URP metallic/smoothness, emission strength."""
    PALETTE[name] = (tuple(rgb), metal, smooth, emit)
    return name


def hexrgb(h):
    h = h.lstrip("#")
    return tuple(int(h[i:i + 2], 16) / 255 for i in (0, 2, 4))


def lin(c):
    return tuple(x / 12.92 if x <= .04045 else ((x + .055) / 1.055) ** 2.4 for x in c)


def material(name):
    m = bpy.data.materials.get(name)
    if m is None:
        rgb, metal, smooth, emit = PALETTE[name]
        m = bpy.data.materials.new(name)
        shown = tuple(min(1, x * (1 + .35 * emit)) for x in rgb)
        m.diffuse_color = (*lin(shown), 1)
        m.metallic = metal
        m.roughness = 1 - smooth
    return m

# ---------------------------------------------------------------- building

CUR = {"part": "main"}


def part(name):
    CUR["part"] = name


def gear_collection():
    c = bpy.data.collections.get("Gear")
    if c is None:
        c = bpy.data.collections.new("Gear")
        bpy.context.scene.collection.children.link(c)
    return c


def _finish(bm, name, surf, bevel=0.0, segments=2, smooth_angle=34, recalc=True):
    if recalc:
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    me = bpy.data.meshes.new(name)
    bm.to_mesh(me)
    bm.free()
    obj = bpy.data.objects.new(name, me)
    gear_collection().objects.link(obj)
    me.materials.append(material(surf))
    obj.color = material(surf).diffuse_color
    obj["part"] = CUR["part"]
    for p in me.polygons:
        p.use_smooth = True
    me.use_auto_smooth = True
    me.auto_smooth_angle = math.radians(smooth_angle)
    if bevel > 0:
        mod = obj.modifiers.new("Bevel", "BEVEL")
        mod.width = bevel
        mod.segments = segments
        mod.limit_method = "ANGLE"
        mod.angle_limit = math.radians(40)
    return obj


def _rot(rot):
    if rot is None:
        return Matrix.Identity(4)
    if isinstance(rot, Matrix):
        return rot.to_4x4()
    from mathutils import Euler
    return Euler([math.radians(a) for a in rot], "XYZ").to_matrix().to_4x4()


def box(name, c, size, surf, bevel=.008, rot=None):
    bm = bmesh.new()
    bmesh.ops.create_cube(bm, size=1)
    m = Matrix.Translation(c) @ _rot(rot) @ Matrix.Diagonal((*size, 1))
    bmesh.ops.transform(bm, matrix=m, verts=bm.verts)
    return _finish(bm, name, surf, bevel)


def frame_to(a, b):
    """Matrix with +Z along a->b, origin at a."""
    d = Vector(b) - Vector(a)
    q = Vector((0, 0, 1)).rotation_difference(d.normalized())
    return Matrix.Translation(a) @ q.to_matrix().to_4x4()


def cyl(name, a, b, r, surf, r2=None, seg=16, bevel=.004, rot_z=0.0):
    a, b = Vector(a), Vector(b)
    bm = bmesh.new()
    depth = (b - a).length
    bmesh.ops.create_cone(bm, cap_ends=True, cap_tris=False, segments=seg, radius1=r,
                          radius2=r if r2 is None else r2, depth=depth)
    m = frame_to(a, b) @ Matrix.Translation((0, 0, depth / 2)) @ Matrix.Rotation(math.radians(rot_z), 4, "Z")
    bmesh.ops.transform(bm, matrix=m, verts=bm.verts)
    return _finish(bm, name, surf, bevel)


def sphere(name, c, radii, surf, seg=18, rings=10, rot=None):
    bm = bmesh.new()
    bmesh.ops.create_uvsphere(bm, u_segments=seg, v_segments=rings, radius=1)
    m = Matrix.Translation(c) @ _rot(rot) @ Matrix.Diagonal((*radii, 1))
    bmesh.ops.transform(bm, matrix=m, verts=bm.verts)
    return _finish(bm, name, surf, 0, smooth_angle=80)


def plane_matrix(origin, normal, up=(0, 0, 1)):
    """Local XY plane -> world: local Z = normal, local Y towards up."""
    z = Vector(normal).normalized()
    y = Vector(up) - z * Vector(up).dot(z)
    if y.length < 1e-6:
        y = Vector((0, 1, 0)) - z * z.y
    y.normalize()
    x = y.cross(z)
    m = Matrix((x, y, z)).transposed().to_4x4()
    m.translation = Vector(origin)
    return m


def prism(name, outline, depth, surf, m, bevel=.006, taper=1.0):
    """Extrude a 2D outline (local XY) by depth along local Z (centred), place with m."""
    bm = bmesh.new()
    front = [bm.verts.new((x, y, depth / 2)) for x, y in outline]
    back = [bm.verts.new((x * taper, y * taper, -depth / 2)) for x, y in outline]
    n = len(outline)
    bm.faces.new(front)
    bm.faces.new(list(reversed(back)))
    for i in range(n):
        j = (i + 1) % n
        bm.faces.new((front[i], back[i], back[j], front[j]))
    bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 4])
    bmesh.ops.transform(bm, matrix=m, verts=bm.verts)
    return _finish(bm, name, surf, bevel, smooth_angle=30)


def torus(name, c, R, r, surf, normal=(0, 0, 1), seg=28, tseg=8, arc=None, up=None, squash=1.0):
    """Ring around `normal`; arc=(a0, a1) degrees gives an open, capped segment."""
    bm = bmesh.new()
    a0, a1 = (0, 360) if arc is None else arc
    closed = arc is None
    count = seg if closed else seg + 1
    rings = []
    for i in range(count):
        t = math.radians(a0 + (a1 - a0) * i / seg)
        ring = []
        for k in range(tseg):
            u = 2 * math.pi * k / tseg
            rr = R + r * math.cos(u)
            ring.append(bm.verts.new((rr * math.cos(t), rr * math.sin(t) * squash, r * math.sin(u))))
        rings.append(ring)
    for i in range(count if closed else count - 1):
        A, B = rings[i], rings[(i + 1) % count]
        for k in range(tseg):
            l = (k + 1) % tseg
            bm.faces.new((A[k], B[k], B[l], A[l]))
    if not closed:
        bm.faces.new(rings[0])
        bm.faces.new(list(reversed(rings[-1])))
    m = plane_matrix(c, normal, up or ((0, 1, 0) if abs(Vector(normal).z) > .9 else (0, 0, 1)))
    bmesh.ops.transform(bm, matrix=m, verts=bm.verts)
    return _finish(bm, name, surf, 0, smooth_angle=60)


def _frames(points):
    pts = [Vector(p) for p in points]
    tangents = []
    for i in range(len(pts)):
        a = pts[max(0, i - 1)]
        b = pts[min(len(pts) - 1, i + 1)]
        tangents.append((b - a).normalized())
    ref = Vector((0, 0, 1)) if abs(tangents[0].z) < .9 else Vector((1, 0, 0))
    n = (ref - tangents[0] * ref.dot(tangents[0])).normalized()
    frames = []
    for t in tangents:
        n = (n - t * n.dot(t)).normalized()
        frames.append((t, n, t.cross(n)))
    return pts, frames


def tube(name, points, r, surf, seg=10, radii=None, closed=False):
    """Swept circle along a polyline; radii gives a radius per point."""
    pts, frames = _frames(points + ([points[0]] if closed else []))
    if closed:
        pts, frames = pts[:-1], frames[:-1]
    bm = bmesh.new()
    rings = []
    for i, (p, (t, n, b)) in enumerate(zip(pts, frames)):
        rr = radii[i] if radii else r
        rings.append([bm.verts.new(p + (n * math.cos(2 * math.pi * k / seg) + b * math.sin(2 * math.pi * k / seg)) * rr)
                      for k in range(seg)])
    count = len(rings)
    for i in range(count if closed else count - 1):
        A, B = rings[i], rings[(i + 1) % count]
        for k in range(seg):
            l = (k + 1) % seg
            bm.faces.new((A[k], A[l], B[l], B[k]))
    if not closed:
        bm.faces.new(list(reversed(rings[0])))
        bm.faces.new(rings[-1])
    return _finish(bm, name, surf, 0, smooth_angle=60)


def superellipse(cx, cy, rx, ry, n=2.4, count=28, a0=0.0, a1=360.0, closed=True):
    pts = []
    steps = count if closed else count + 1
    for i in range(steps):
        t = math.radians(a0 + (a1 - a0) * i / count)
        c, s = math.cos(t), math.sin(t)
        x = rx * math.copysign(abs(c) ** (2 / n), c)
        y = ry * math.copysign(abs(s) ** (2 / n), s)
        pts.append((cx + x, cy + y))
    return pts


def shell(name, sections, thickness, surf, count=32, arc=None, bevel=0.0):
    """Thick lofted shell. sections: (z, cx, cy, rx, ry[, n]) superellipse rings,
    bottom to top; arc=(a0, a1) leaves an opening (degrees, 0 = +X, 90 = +Y/back)."""
    closed = arc is None
    a0, a1 = (0, 360) if closed else arc
    bm = bmesh.new()
    outer, inner = [], []
    for sec in sections:
        z, cx, cy, rx, ry = sec[:5]
        n = sec[5] if len(sec) > 5 else 2.4
        o = superellipse(cx, cy, rx, ry, n, count, a0, a1, closed)
        i = superellipse(cx, cy, max(.01, rx - thickness), max(.01, ry - thickness), n, count, a0, a1, closed)
        outer.append([bm.verts.new((x, y, z)) for x, y in o])
        inner.append([bm.verts.new((x, y, z)) for x, y in i])
    width = len(outer[0])
    span = width if closed else width - 1
    for s in range(len(sections) - 1):
        for k in range(span):
            l = (k + 1) % width
            bm.faces.new((outer[s][k], outer[s][l], outer[s + 1][l], outer[s + 1][k]))
            bm.faces.new((inner[s][k], inner[s + 1][k], inner[s + 1][l], inner[s][l]))
    for s in (0, len(sections) - 1):
        for k in range(span):
            l = (k + 1) % width
            bm.faces.new((outer[s][k], inner[s][k], inner[s][l], outer[s][l]))
    if not closed:
        for k in (0, width - 1):
            for s in range(len(sections) - 1):
                bm.faces.new((outer[s][k], outer[s + 1][k], inner[s + 1][k], inner[s][k]))
    return _finish(bm, name, surf, bevel, smooth_angle=50)


TEXTS = {}


def text(name, s, m, size, depth, surf):
    cu = bpy.data.curves.new(name, "FONT")
    cu.body = s
    cu.size = size
    cu.extrude = depth / 2
    cu.align_x = "CENTER"
    cu.align_y = "CENTER"
    tmp = bpy.data.objects.new(name, cu)
    bpy.context.scene.collection.objects.link(tmp)
    dg = bpy.context.evaluated_depsgraph_get()
    me = bpy.data.meshes.new_from_object(tmp.evaluated_get(dg))
    bpy.data.objects.remove(tmp)
    bpy.data.curves.remove(cu)
    bm = bmesh.new()
    bm.from_mesh(me)
    bpy.data.meshes.remove(me)
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5)
    bmesh.ops.triangulate(bm, faces=bm.faces)
    bmesh.ops.transform(bm, matrix=m, verts=bm.verts)
    obj = _finish(bm, name, surf, 0, smooth_angle=20)
    TEXTS[obj.name] = (s, m.copy(), size, depth, surf)
    return obj


def mirror_x(objs, part_name):
    """Copies of objs mirrored across x = 0 into another part."""
    out = []
    flip = Matrix.Diagonal((-1, 1, 1, 1))
    for o in objs:
        if o.name in TEXTS:
            # Text is rebuilt on the mirrored plane so it still reads left to right.
            s, m, size, depth, surf = TEXTS[o.name]
            prev = CUR["part"]
            CUR["part"] = part_name
            out.append(text(o.name, s, flip @ m @ flip, size, depth, surf))
            CUR["part"] = prev
            continue
        bm = bmesh.new()
        bm.from_mesh(o.data)
        bmesh.ops.transform(bm, matrix=Matrix.Diagonal((-1, 1, 1, 1)), verts=bm.verts)
        bmesh.ops.reverse_faces(bm, faces=bm.faces)
        prev = CUR["part"]
        CUR["part"] = part_name
        surf = o.data.materials[0].name
        n = _finish(bm, o.name, surf, 0, recalc=False)
        for mod in o.modifiers:
            if mod.type == "BEVEL":
                b = n.modifiers.new("Bevel", "BEVEL")
                b.width, b.segments, b.limit_method, b.angle_limit = mod.width, mod.segments, mod.limit_method, mod.angle_limit
        n.data.auto_smooth_angle = o.data.auto_smooth_angle
        CUR["part"] = prev
        out.append(n)
    return out


def objects_of(part_name):
    return [o for o in gear_collection().objects if o.get("part") == part_name]


def clear_gear():
    c = gear_collection()
    for o in list(c.objects):
        me = o.data
        bpy.data.objects.remove(o)
        if me is not None and me.users == 0:
            bpy.data.meshes.remove(me)

# ---------------------------------------------------------------- export

def export(icon, slot, out_dir=OUT):
    """Write <icon>.bytes: the gear collection split into slot parts, each in its mount space."""
    hero = boy()
    dg = bpy.context.evaluated_depsgraph_get()
    parts = []
    for part_name in SLOT_MOUNTS[slot]:
        objs = objects_of(part_name)
        if not objs:
            raise ValueError(f"{icon}: no geometry for part {part_name}")
        mount = hero.mount_u(part_name, slot)
        to_local = mount.inverted() @ U_FROM_B
        normal_local = mount.to_3x3().transposed() @ U_FROM_B.to_3x3()
        subs = {}
        for o in objs:
            ev = o.evaluated_get(dg)
            me = ev.to_mesh()
            me.calc_loop_triangles()
            me.calc_normals_split()
            mw = o.matrix_world
            nw = mw.to_3x3().inverted().transposed()
            for tri in me.loop_triangles:
                surf = o.data.materials[min(tri.material_index, len(o.data.materials) - 1)].name
                verts, index, lookup = subs.setdefault(surf, ([], [], {}))
                for li in reversed(tri.loops):
                    loop = me.loops[li]
                    p = to_local @ (mw @ me.vertices[loop.vertex_index].co)
                    n = (normal_local @ (nw @ loop.normal)).normalized()
                    key = (round(p.x, 5), round(p.y, 5), round(p.z, 5), round(n.x, 3), round(n.y, 3), round(n.z, 3))
                    at = lookup.get(key)
                    if at is None:
                        at = lookup[key] = len(verts)
                        verts.append((p.x, p.y, p.z, n.x, n.y, n.z))
                    index.append(at)
            ev.to_mesh_clear()
        parts.append((part_name, subs))
    out_dir.mkdir(parents=True, exist_ok=True)
    blob = bytearray(MAGIC)
    blob += struct.pack("<i", len(parts))
    total = 0
    for part_name, subs in parts:
        name = part_name.encode()
        blob += struct.pack("<B", len(name)) + name
        blob += struct.pack("<i", len(subs))
        for surf in sorted(subs):
            verts, index, _ = subs[surf]
            rgb, metal, smooth, emit = PALETTE[surf]
            blob += struct.pack("<7f", *rgb, 1.0, metal, smooth, emit)
            blob += struct.pack("<i", len(verts))
            for v in verts:
                blob += struct.pack("<6f", *v)
            blob += struct.pack("<i", len(index))
            blob += struct.pack(f"<{len(index)}i", *index)
            total += len(verts)
    path = out_dir / f"{icon}.bytes"
    path.write_bytes(bytes(blob))
    print(f"gear export: {path.name} parts={len(parts)} verts={total}")
    return total


def read_bytes(path):
    """Parse a .bytes file: [(part, [(rgb, metal, smooth, emit, verts, index)])]."""
    data = Path(path).read_bytes()
    assert data[:4] == MAGIC, path
    at = 4

    def take(fmt):
        nonlocal at
        size = struct.calcsize(fmt)
        v = struct.unpack_from(fmt, data, at)
        at += size
        return v

    parts = []
    for _ in range(take("<i")[0]):
        ln = take("<B")[0]
        name = data[at:at + ln].decode()
        at += ln
        subs = []
        for _ in range(take("<i")[0]):
            r, g, b, a, metal, smooth, emit = take("<7f")
            nv = take("<i")[0]
            verts = [take("<6f") for _ in range(nv)]
            ni = take("<i")[0]
            index = list(take(f"<{ni}i"))
            subs.append(((r, g, b), metal, smooth, emit, verts, index))
        parts.append((name, subs))
    return parts

# ---------------------------------------------------------------- preview

BODY_COLOURS = {"Hoodie": "#5b6f7c", "Hood": "#5b6f7c", "Sleeve": "#5b6f7c", "Cuff": "#3e4c56",
                "Jeans": "#3d5a85", "Shoe": "#e8e2d6", "Sole": "#8a8378", "Hair": "#5a3a22",
                "Fringe": "#5a3a22", "Tail": "#5a3a22", "Eye": "#151515", "Mouth": "#7a3030",
                "Pocket": "#4e606b", "Bag": "#6b4a2a", "Tie": "#b03030"}


def spawn_body(hero, offset=Vector()):
    coll = bpy.data.collections.get("Body") or bpy.data.collections.new("Body")
    if coll.name not in bpy.context.scene.collection.children:
        bpy.context.scene.collection.children.link(coll)
    for name, (verts, faces) in hero.meshes.items():
        me = bpy.data.meshes.new(name)
        me.from_pydata([v + offset for v in verts], [], faces)
        me.update()
        for p in me.polygons:
            p.use_smooth = True
        me.use_auto_smooth = True
        o = bpy.data.objects.new(name, me)
        coll.objects.link(o)
        key = next((k for k in BODY_COLOURS if k in name), None)
        col = lin(hexrgb(BODY_COLOURS[key])) if key else lin(hexrgb("#f0c8a8"))
        o.color = (*col, 1)


def spawn_bytes(path, hero, slot, offset=Vector(), only=None):
    """Place a .bytes model on a probe hero (round trip of the export)."""
    coll = bpy.data.collections.get("Worn") or bpy.data.collections.new("Worn")
    if coll.name not in bpy.context.scene.collection.children:
        bpy.context.scene.collection.children.link(coll)
    made = []
    for part_name, subs in read_bytes(path):
        if only and part_name not in only:
            continue
        mount = B_FROM_U @ hero.mount_u(part_name, slot)
        for k, (rgb, metal, smooth, emit, verts, index) in enumerate(subs):
            me = bpy.data.meshes.new(part_name)
            pts = [(mount @ Vector(v[:3])) + offset for v in verts]
            faces = [(index[i], index[i + 2], index[i + 1]) for i in range(0, len(index), 3)]
            me.from_pydata(pts, [], faces)
            me.update()
            me.normals_split_custom_set_from_vertices(
                [(B_FROM_U.to_3x3() @ hero.mount_u(part_name, slot).to_3x3().inverted().transposed() @ Vector(v[3:])).normalized()
                 for v in verts])
            me.use_auto_smooth = True
            o = bpy.data.objects.new(f"{part_name}.{k}", me)
            coll.objects.link(o)
            shown = tuple(min(1, x * (1 + .35 * emit)) for x in rgb)
            o.color = (*lin(shown), 1)
            made.append(o)
    return made


def setup_render(res=(900, 900), transparent=False):
    scene = bpy.context.scene
    scene.render.engine = "BLENDER_WORKBENCH"
    scene.display.shading.light = "STUDIO"
    scene.display.shading.color_type = "OBJECT"
    scene.display.shading.show_cavity = True
    scene.display.shading.show_shadows = True
    scene.display.shading.show_specular_highlight = True
    scene.render.film_transparent = transparent
    scene.render.resolution_x, scene.render.resolution_y = res
    scene.render.resolution_percentage = 100
    scene.view_settings.view_transform = "Standard"


def camera(location, target, ortho=None, lens=50):
    cam = bpy.data.objects.get("PreviewCam")
    if cam is None:
        cam = bpy.data.objects.new("PreviewCam", bpy.data.cameras.new("PreviewCam"))
        bpy.context.scene.collection.objects.link(cam)
    cam.location = Vector(location)
    cam.rotation_euler = (Vector(target) - cam.location).to_track_quat("-Z", "Y").to_euler()
    if ortho:
        cam.data.type = "ORTHO"
        cam.data.ortho_scale = ortho
    else:
        cam.data.type = "PERSP"
        cam.data.lens = lens
    bpy.context.scene.camera = cam
    return cam


def render(path):
    bpy.context.scene.render.filepath = str(path)
    bpy.ops.render.render(write_still=True)


def reset_scene():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    TEXTS.clear()
    PALETTE_KEEP = dict(PALETTE)
    PALETTE.clear()
    PALETTE.update(PALETTE_KEEP)

# ---------------------------------------------------------------- body fitting

def _body(hero, names):
    return [hero.meshes[n] for n in hero.meshes if any(k in n for k in names)]


def section(hero, names, frame, t, band=.03):
    """2D points (frame-local XY) of the body cut at local z = t (plus nearby vertices)."""
    inv = frame.inverted()
    pts = []
    for verts, faces in _body(hero, names):
        loc = [inv @ v for v in verts]
        for v in loc:
            if abs(v.z - t) <= band:
                pts.append((v.x, v.y))
        for f in faces:
            for a, b in ((f[0], f[1]), (f[1], f[2]), (f[2], f[0])):
                A, B = loc[a], loc[b]
                if (A.z - t) * (B.z - t) < 0:
                    P = A.lerp(B, (t - A.z) / (B.z - A.z))
                    pts.append((P.x, P.y))
    return pts


def _ray(poly, c, a):
    dx, dy = math.cos(a), math.sin(a)
    best = 0.0
    for i in range(len(poly)):
        px, py = poly[i]
        qx, qy = poly[(i + 1) % len(poly)]
        ex, ey = qx - px, qy - py
        den = dx * ey - dy * ex
        if abs(den) < 1e-9:
            continue
        s = ((px - c[0]) * ey - (py - c[1]) * ex) / den
        u = ((px - c[0]) * dy - (py - c[1]) * dx) / den
        if s >= 0 and -1e-6 <= u <= 1 + 1e-6:
            best = max(best, s)
    return best


class Ring:
    """Closed or open loop of world points around a centre (for lofts)."""

    def __init__(self, pts, center):
        self.pts, self.center = pts, Vector(center)

    def grow(self, d):
        return Ring([p + (p - self.center).normalized() * d for p in self.pts], self.center)

    def scaled(self, k, kz=None):
        return Ring([self.center + (p - self.center) * k for p in self.pts], self.center)

    def moved(self, v):
        v = Vector(v)
        return Ring([p + v for p in self.pts], self.center + v)


def fit(hero, names, frame, t, count=32, clear=.03, band=.03, center=None, arc=None, smooth=1, minr=.04):
    """Ring hugging the body's convex section at local z = t with `clear` gap.
    Angles: 0 = local +X, 90 = local +Y. arc=(a0, a1) gives an open ring."""
    from mathutils.geometry import convex_hull_2d
    pts = section(hero, names, frame, t, band)
    if len(pts) < 3:
        raise ValueError(f"no body section for {names} at {t}")
    poly = [pts[i] for i in convex_hull_2d(pts)]
    if center is None:
        xs, ys = [p[0] for p in poly], [p[1] for p in poly]
        center = ((min(xs) + max(xs)) / 2, (min(ys) + max(ys)) / 2)
    a0, a1 = (0, 360) if arc is None else arc
    steps = count if arc is None else count + 1
    angles = [math.radians(a0 + (a1 - a0) * i / count) for i in range(steps)]
    rs = [max(minr, _ray(poly, center, a)) for a in angles]
    for _ in range(smooth):
        n = len(rs)
        if arc is None:
            rs = [max(rs[i], (rs[i - 1] + 2 * rs[i] + rs[(i + 1) % n]) / 4) for i in range(n)]
        else:
            rs = [rs[0]] + [max(rs[i], (rs[i - 1] + 2 * rs[i] + rs[i + 1]) / 4) for i in range(1, n - 1)] + [rs[-1]]
    world = [frame @ Vector((center[0] + (r + clear) * math.cos(a), center[1] + (r + clear) * math.sin(a), t))
             for r, a in zip(rs, angles)]
    return Ring(world, frame @ Vector((center[0], center[1], t)))


def loft(name, rings, thickness, surf, closed=True, bevel=0.0, smooth_angle=50):
    """Thick shell through rings (outer surface), inner surface `thickness` inward."""
    bm = bmesh.new()
    outer = [[bm.verts.new(p) for p in r.pts] for r in rings]
    inner = [[bm.verts.new(p + (r.center - p).normalized() * thickness) for p in r.pts] for r in rings]
    width = len(rings[0].pts)
    span = width if closed else width - 1
    for s in range(len(rings) - 1):
        for k in range(span):
            l = (k + 1) % width
            bm.faces.new((outer[s][k], outer[s][l], outer[s + 1][l], outer[s + 1][k]))
            bm.faces.new((inner[s][k], inner[s + 1][k], inner[s + 1][l], inner[s][l]))
    for s in (0, len(rings) - 1):
        for k in range(span):
            l = (k + 1) % width
            bm.faces.new((outer[s][k], inner[s][k], inner[s][l], outer[s][l]))
    if not closed:
        for k in (0, width - 1):
            for s in range(len(rings) - 1):
                bm.faces.new((outer[s][k], outer[s + 1][k], inner[s + 1][k], inner[s][k]))
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-6)
    return _finish(bm, name, surf, bevel, smooth_angle=smooth_angle)


def slab(name, ring, z0, z1, surf, bevel=.01):
    """Horizontal outline (ring points' XY) extruded from z0 to z1."""
    bm = bmesh.new()
    lo = [bm.verts.new((p.x, p.y, z0)) for p in ring.pts]
    hi = [bm.verts.new((p.x, p.y, z1)) for p in ring.pts]
    bm.faces.new(list(reversed(lo)))
    bm.faces.new(hi)
    n = len(lo)
    for i in range(n):
        j = (i + 1) % n
        bm.faces.new((lo[i], lo[j], hi[j], hi[i]))
    bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 4])
    return _finish(bm, name, surf, bevel, smooth_angle=30)


GIRL_REGIONS = (
    (("Face", "Hair", "Ear", "Fringe", "Eye", "Mouth"), "Head art"),
    (("Hoodie", "Hood", "Pocket"), "Chest art"),
    (("HandL", "CuffL"), "Left wrist art"),
    (("HandR", "CuffR"), "Right wrist art"),
    (("Jeans", "Shoe", "Sole"), None),
)
_FIT = None


def fit_hero():
    """The boy plus the girl's body carried into the boy's mount spaces, so every
    fitted ring clears both (gear rides the mounts, which scale per hero)."""
    global _FIT
    if _FIT is None:
        b, g = boy(), heroes()["girl"]
        meshes = dict(b.meshes)
        for name, (verts, faces) in g.meshes.items():
            for keys, mount in GIRL_REGIONS:
                if any(k in name for k in keys):
                    m = Matrix.Identity(4) if mount is None else \
                        B_FROM_U @ b.mounts[mount] @ g.mounts[mount].inverted() @ U_FROM_B
                    meshes["girl " + name] = ([m @ v for v in verts], faces)
                    break
        _FIT = Hero("fit", b.mounts, meshes)
    return _FIT
