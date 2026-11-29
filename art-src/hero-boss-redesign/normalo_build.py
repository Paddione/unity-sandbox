"""Live driver: Normalo boy + girl for owner approval (P5-K1)."""
import importlib
import os
import sys

import bpy
from mathutils import Vector

HERE = os.path.dirname(__file__)
sys.path.insert(0, HERE)
import hero_kit as K  # noqa: E402
import normalo  # noqa: E402

for m in (K, normalo):
    importlib.reload(m)

CHARS = os.path.expanduser("~/unity-sandbox/sandbox/Assets/ThirdParty/KayKit/Adventurers/Characters/")
OUT = os.path.expanduser("~/unity-sandbox/docs/hero-boss-redesign/")

bpy.context.window.scene = K.scene()

# factory cubes/lights out — the default Cube sits exactly on the boy rig
for _o in list(bpy.data.objects):
    if _o.name.startswith("Cube") or _o.name.startswith("Light"):
        bpy.data.objects.remove(_o, do_unlink=True)

# Boy on Knight rig, girl on Rogue_Hooded rig (matches ClassAppearance bases)
rig_boy = bpy.data.objects.get("Rig_NormaloBoy")
if rig_boy is None:
    rig_boy, base = K.import_base(CHARS + "Knight.fbx", "Rig_NormaloBoy", Vector((0, 0, 0)))
    K.hide_meshes(base)
rig_girl = bpy.data.objects.get("Rig_NormaloGirl")
if rig_girl is None:
    rig_girl, base = K.import_base(CHARS + "Rogue_Hooded.fbx", "Rig_NormaloGirl", Vector((2.2, 0, 0)))
    K.hide_meshes(base)

nb = normalo.build(rig_boy, "NM Boy ", female=False)
ng = normalo.build(rig_girl, "NM Girl ", female=True)
print(f"normalo: boy parts + girl parts built")

K.render_turn("Rig_NormaloBoy", OUT + "22_normalo_boy_v1.png")
K.render_turn("Rig_NormaloGirl", OUT + "23_normalo_girl_v1.png")

# back view of the girl to show ponytail (white-box check from behind)
import bpy as _bpy
from mathutils import Vector as _V
scn = K.scene()
rig = _bpy.data.objects["Rig_NormaloGirl"]
cam = scn.camera
base = rig.matrix_world.translation
cam.location = base + _V((-3.2, 4.4, 2.6))
look = (base + _V((0, 0, 1.0))) - cam.location
cam.rotation_euler = look.to_track_quat("-Z", "Y").to_euler()
scn.render.filepath = OUT + "23_normalo_girl_back_v1.png"
_bpy.ops.render.render(write_still=True, scene=scn.name)

bpy.ops.wm.save_as_mainfile(filepath="/tmp/normalo.blend")
print("normalo: saved /tmp/normalo.blend + renders 22/23")
