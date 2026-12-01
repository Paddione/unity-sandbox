"""Render the field medic's sealed trauma cartridge for the inventory."""
from pathlib import Path
import bpy
from mathutils import Vector

root = Path(__file__).resolve().parents[2]
target = root / "sandbox/Assets/AddressableAssets/MenuArt/HealingPotion.png"
old = bpy.data.images.load(str(target))
width, height = old.size
bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene

def block(name, center, size, color, bevel):
    bpy.ops.mesh.primitive_cube_add(size=1, location=center)
    part = bpy.context.object
    part.name = name
    part.dimensions = size
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    edge = part.modifiers.new("Machined edges", 'BEVEL')
    edge.width = bevel
    edge.segments = 3
    part.modifiers.new("Panel normals", 'WEIGHTED_NORMAL')
    part.color = (*color, 1)

steel = (.12, .17, .20)
ivory = (.70, .75, .70)
red = (.85, .045, .04)
block("Sterile pressure vessel", (0,0,0), (1.15,.62,1.58), ivory,.12)
for z in (-.77,.77):
    block("Shock bumper", (0,0,z), (1.22,.7,.22), steel,.07)
block("Injector socket", (.24,0,.98), (.39,.40,.25), red,.05)
block("Tamper seal", (-.29,0,.91), (.32,.39,.11), steel,.025)
block("Medical cross vertical", (0,-.325,.12), (.17,.05,.57), red,.02)
block("Medical cross horizontal", (0,-.33,.12), (.53,.06,.17), red,.02)
for i in range(4):
    block("Dose indicator", (-.32+i*.18,-.328,-.40), (.12,.05,.10), (.02,.72,.72),.015)
bpy.ops.object.camera_add(location=(2,-6,2.4))
camera = bpy.context.object
camera.rotation_euler = (Vector((0,0,.08))-camera.location).to_track_quat('-Z','Y').to_euler()
camera.data.type = 'ORTHO'
camera.data.ortho_scale = 2.45
scene.camera = camera
scene.render.engine = 'BLENDER_WORKBENCH'
scene.display.shading.color_type = 'OBJECT'
scene.display.shading.show_cavity = True
scene.display.shading.show_shadows = True
scene.render.film_transparent = True
scene.render.resolution_x = width
scene.render.resolution_y = height
scene.render.resolution_percentage = 100
scene.render.filepath = str(target)
bpy.ops.render.render(write_still=True)
