"""Rebuild the Sloplike scene dressing inside its existing FBX bounds."""
from pathlib import Path
import math

import bpy
from mathutils import Vector
import sys

sys.path.insert(0, str(Path(__file__).resolve().parent))
from source_model import baseline_files, source_model

models = Path(__file__).resolve().parents[2] / "sandbox/Assets/Art/BloodMoor/Models"


def plate(x, y, z, width, depth, height, slot=0, angle=0):
    bpy.ops.mesh.primitive_cube_add(size=1, location=(x,y,z))
    obj = bpy.context.object
    obj.dimensions = (width,depth,height)
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    obj.rotation_euler.z = angle
    obj.data.materials.append(slots[slot])
    bevel = obj.modifiers.new("Pressed edges", "BEVEL")
    bevel.width = min(width, depth, height, .16)*.16
    bevel.segments = 1
    bpy.ops.object.modifier_apply(modifier=bevel.name)


def round_part(x, y, z, radius, height, slot=0, tilt=0):
    bpy.ops.mesh.primitive_cylinder_add(vertices=12, radius=radius, depth=height,
                                        location=(x,y,z), rotation=(tilt,0,0))
    bpy.context.object.data.materials.append(slots[slot])


def antenna(variant):
    round_part(0,0,.07,.29,.14)
    round_part(0,0,.45,.085,.80)
    for z in (.30,.57,.72):
        round_part(0,0,z,.12,.07)
    if variant:
        # Sector antenna with two rectangular radio panels.
        plate(0,0,.68,.77,.10,.08)
        for x in (-.34,.34):
            plate(x,0,.75,.17,.13,.48)
            for z in (.61,.72,.83):
                plate(x,-.073,z,.13,.025,.02)
    else:
        # Microwave dish: offset feed and concentric receiver on the mast.
        round_part(0,-.04,.78,.28,.10,tilt=math.radians(65))
        plate(0,-.15,.66,.035,.23,.04)
        round_part(0,-.22,.71,.055,.09)


def signal_tower(variant):
    plate(0,0,.09,.96,.96,.18)
    plate(0,0,.49,.32,.38,.80)
    for i in range(3):
        plate(0,0,.28+.16*i,.44,.49,.045)
    plate(.14,0,.85,.70,.70,.21, min(1,len(slots)-1))
    plate(.22,-.37,.85,.40,.05,.085,len(slots)-1)
    if variant == 1:
        plate(-.22,.12,.87,.055,.055,.26)
    elif variant == 2:
        round_part(.15,-.36,.86,.12,.11,len(slots)-1,math.pi/2)


def terminal(variant):
    plate(0,0,.07,1,.95,.14)
    plate(0,.06,.36,.33,.31,.52)
    plate(0,0,.73,.92,.59,.53)
    plate(0,-.31,.76,.72,.035,.28,len(slots)-1)
    if variant:
        round_part(.29,-.32,.81,.095,.07,0,math.pi/2)
        plate(-.20,0,.99,.31,.43,.09)
    for x in (-.26,-.12,.02):
        plate(x,-.33,.55,.09,.04,.045)


def heat_exchanger():
    plate(0,0,.12,.91,.92,.24)
    plate(0,0,.49,.53,.58,.72)
    for z in (.38,.51,.64,.77):
        plate(0,0,z,.80,.83,.07)
    plate(0,0,.94,.64,.67,.12)
    for x in (-.18,0,.18):
        plate(x,-.31,.46,.06,.10,.46,len(slots)-1)


def cargo(variant):
    plate(0,0,.45,.94,.89,.76)
    for x in (-.35,.35):
        plate(x,0,.47,.12,1,.88,len(slots)-1)
    plate(.10,-.46,.60,.27,.09,.19)
    for x in (-.33,.33):
        plate(x,0,.08,.23,.95,.16)
    if variant == 1:
        plate(-.18,0,.91,.45,.56,.18)
    elif variant == 2:
        for x in (-.20,.20):
            round_part(x,0,.91,.15,.13)
    for y in (-.27,.27):
        plate(-.48,y,.52,.06,.10,.40)


def conduit(variant):
    plate(0,0,.10,.96,.90,.20)
    for i in range(3+variant):
        x=-.35+i*(.70/(2+variant))
        h=.36+.14*((i+variant)%3)
        plate(x,.05,.18+h/2,.12,.19,h)
        plate(x,.05,.20+h,.17,.24,.09,len(slots)-1)


def construct(family, variant):
    if family == "DeadTree":
        antenna(variant)
    elif family == "Banner":
        plate(-.35,0,.44,.10,.36,.88)
        plate(0,0,.74,.94,.46,.39)
        for x in (-.24,0,.24):
            plate(x,-.25,.74,.13,.08,.19,2)
        plate(0,0,.07,1,.90,.14)
    elif family == "BrokenPillar":
        for x in (-.24,.24):
            round_part(x,0,.46,.20,.89)
            round_part(x,0,.81,.24,.08)
        plate(0,0,.11,1,.8,.18)
        plate(0,0,.52,.92,.35,.08)
    elif family == "Stake":
        signal_tower(variant)
    elif family == "Gravestone":
        terminal(variant)
    elif family in ("Campfire","Brazier"):
        heat_exchanger()
    elif family in ("Rock","BonePile"):
        cargo(variant)
    elif family in ("Grass","Heather"):
        conduit(variant)
    elif family == "CryptSeal":
        plate(0,0,.25,1,1,.50)
        for side in (-.35,.35):
            plate(side,0,.64,.10,.80,.30,1)
        plate(0,0,.75,.32,.32,.5,2,math.pi/4)
    elif family == "StoneStep":
        for i in range(3):
            plate(0,i/3,(i+1)/6,1,.35,(i+1)/3)
    elif family == "StoneWall":
        plate(0,0,.43,1,.56,.82)
        for x in (-.43,-.14,.14,.43):
            plate(x,0,.5,.09,.9,1,1)
        plate(0,0,.90,1,.72,.14)
    else:
        raise ValueError(family)


for path in baseline_files(models, ".fbx"):
    # Blood decals are combat feedback independent of the setting.
    if path.stem.startswith("BloodSplat"):
        if not path.exists():
            with source_model(path) as source:
                path.write_bytes(Path(source).read_bytes())
        continue
    bpy.ops.wm.read_factory_settings(use_empty=True)
    with source_model(path) as source:
        bpy.ops.import_scene.fbx(filepath=source)
    original, = bpy.context.scene.objects
    corners = [original.matrix_world @ Vector(p) for p in original.bound_box]
    low, high = [Vector([fn(p[i] for p in corners) for i in range(3)]) for fn in (min,max)]
    family, _, variant = path.stem.partition("_")
    palette = {
        "Banner": ("DarkWood","Gold","BloodCloth"), "Gravestone": ("Stone","Moss"),
        "Stake": ("Bark","DarkWood","Iron"), "DeadTree": ("Bark",),
        "BrokenPillar": ("Stone",), "Campfire": ("Stone","DarkWood","Coal","Flame"),
        "Brazier": ("Iron","Coal","Flame"), "Rock": ("Stone","Moss"),
        "BonePile": ("Bone",), "Grass": ("Grass",), "Heather": ("Heather","HeatherBloom"),
        "CryptSeal": ("Stone","Rune","Iron","Moss"), "StoneStep": ("Stone",),
        "StoneWall": ("Stone","Moss"),
    }
    slots = [bpy.data.materials.get(name) or bpy.data.materials.new(name) for name in palette[family]]
    bpy.data.objects.remove(original, do_unlink=True)
    construct(family, int(variant or 0))
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.join()
    prop = bpy.context.object
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    bounds = [Vector(p) for p in prop.bound_box]
    mesh_min, mesh_max = [Vector([fn(p[i] for p in bounds) for i in range(3)]) for fn in (min,max)]
    for vertex in prop.data.vertices:
        for i in range(3):
            t = (vertex.co[i]-mesh_min[i])/(mesh_max[i]-mesh_min[i])
            vertex.co[i] = low[i]+t*(high[i]-low[i])
    # Embedded renderers can override materials by submesh index. Give each
    # original material its own faces and keep the original slot ordering.
    original_faces = [prop.data.materials[f.material_index] for f in prop.data.polygons]
    prop.data.materials.clear()
    for material in slots:
        prop.data.materials.append(material)
    for face, material in zip(prop.data.polygons, original_faces):
        face.material_index = slots.index(material)
    missing = [i for i in range(len(slots)) if i not in {f.material_index for f in prop.data.polygons}]
    # Bevel facets provide contrasting exposed metal along the machined edges.
    trim = sorted((f for f in prop.data.polygons if f.material_index == 0), key=lambda f: f.area)
    for i, index in enumerate(missing):
        for face in trim[3*i:3*i+3]:
            face.material_index = index
    # Unity scene subassets resolve by object/mesh name.
    bpy.data.orphans_purge(do_recursive=True)
    prop.name = prop.data.name = path.stem
    bpy.ops.export_scene.fbx(filepath=str(path), use_selection=True, bake_anim=False,
                             add_leaf_bones=False, mesh_smooth_type="FACE",
                                 apply_unit_scale=True, apply_scale_options="FBX_SCALE_ALL",
                                 axis_forward="-Z", axis_up="Y", bake_space_transform=True)
