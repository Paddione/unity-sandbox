"""Fit machined shells to the animated transform tracks of both patrol units."""
from pathlib import Path
import math
import sys
import bpy
from mathutils import Vector

sys.path.insert(0, str(Path(__file__).resolve().parent))
from source_model import source_model

assets = Path(__file__).resolve().parents[2] / "sandbox/Assets/Art/Moorbrut"
finishes = {
    "Torf": (.08,.13,.16), "Schiefer": (.25,.32,.34), "Patina": (.58,.67,.67),
    "Flechte": (.15,.79,.72), "Bernstein": (1,.44,.055),
}


def replace_shell(part):
    original = part.data
    original_name = original.name
    bounds = [Vector(point) for point in part.bound_box]
    low, high = [Vector([fn(v[i] for v in bounds) for i in range(3)]) for fn in (min,max)]
    # Boots and chassis have pressed rectangular corners. Limbs have a narrow
    # piston shaft between wide collars. Both profiles reuse the authored pivots.
    kind = part.name.split('.')[0]
    rings = [(0,.78),(.10,1),(.26,1),(.28,.92),(.76,.92),(.78,1),(.9,1),(1,.76)]
    piston = kind in {"Stemmbein","Schenkel","Laufdorn","Stoßzahn","Sichelkiefer"}
    if piston:
        rings = [(0,.65),(.07,1),(.20,1),(.23,.48),(.60,.48),(.64,.83),(.92,.83),(1,.62)]
    if kind in {"Glutauge","Facettenauge","Leuchtbalg"}:
        rings = [(0,.58),(.10,.89),(.27,.89),(.30,.73),(.73,.73),(.77,1),(.87,1),(1,.58)]
    outline = [(-.68,-1),(.68,-1),(1,-.68),(1,.68),(.68,1),(-.68,1),(-1,.68),(-1,-.68)]
    vertices=[]
    for z,scale in rings:
        for i,(x,y) in enumerate(outline):
            if piston:
                x,y = math.cos(i*math.tau/8),math.sin(i*math.tau/8)
            unit = ((1+x*scale)/2,(1+y*scale)/2,z)
            vertices.append(tuple(low[j]+unit[j]*(high[j]-low[j]) for j in range(3)))
    faces=[tuple(reversed(range(8)))]
    for row in range(len(rings)-1):
        for i in range(8):
            a=row*8+i; b=row*8+(i+1)%8
            faces.append((a,b,b+8,a+8))
    faces.append(tuple(range(len(vertices)-8,len(vertices))))
    mesh=bpy.data.meshes.new("Shell")
    mesh.from_pydata(vertices,[],faces)
    mesh.materials.append(original.materials[0])
    part.data=mesh
    if not original.users:
        bpy.data.meshes.remove(original)
    mesh.name=original_name


for path in sorted(assets.glob("*.fbx")):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    with source_model(path) as src:
        bpy.ops.import_scene.fbx(filepath=src, anim_offset=0)
    for material in bpy.data.materials:
        finish = finishes.get(material.name.split(" • ")[-1])
        if finish:
            material.diffuse_color = (*finish,1)
            surface = material.node_tree.nodes.get("Principled BSDF")
            surface.inputs["Base Color"].default_value = (*finish,1)
            surface.inputs["Metallic"].default_value = .58
    for part in bpy.context.scene.objects:
        if part.type == "MESH":
            replace_shell(part)
    keys = [a.frame_range for a in bpy.data.actions]
    scene = bpy.context.scene
    scene.frame_start = round(min(k[0] for k in keys))
    scene.frame_end = round(max(k[1] for k in keys))
    bpy.ops.export_scene.fbx(filepath=str(path), bake_anim_use_nla_strips=False,
                             bake_anim_use_all_actions=False, bake_anim_simplify_factor=0,
                             add_leaf_bones=False, apply_scale_options='FBX_SCALE_ALL')
