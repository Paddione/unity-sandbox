"""A1 Musk monster forms (goal decision D12).

Robot form: an original car-robot (no Transformers designs). Car panels
become armour: a long hood as the chest plate with a headlight pair and the
windscreen above it, tail lights and a rear spoiler on the back, wheels on shoulders and shins, door wings on the back, a light-bar
visor head with a small face screen showing the smirk.
Car form: an original wedge-shaped electric car without logos or lettering,
a free prop the fight swaps in after the first hit (chase phase).
Palette: brushed steel, black glass, white light bar, red tail light.
"""
import importlib
import sys

import bpy
from mathutils import Matrix, Vector

sys.path.insert(0, __import__("os").path.dirname(__file__))
import hero_kit as K  # noqa: E402

importlib.reload(K)

TORSO = [(0.60, "hips"), (0.97, "spine"), (9.0, "chest")]


def _mats():
    return {
        "steel": K.mat("em_steel", K.hexrgb("#a9adb3"), 0.35, 0.9),
        "dark": K.mat("em_dark", K.hexrgb("#2a2c30"), 0.5, 0.7),
        "glass": K.mat("em_glass", K.hexrgb("#0c0f14"), 0.1, 0.2),
        "light": K.mat("em_light", K.hexrgb("#f4f8ff"), 0.2, 0.0, emit=K.hexrgb("#dfeaff")),
        "tail": K.mat("em_tail", K.hexrgb("#ff2a2a"), 0.2, 0.0, emit=K.hexrgb("#ff1010")),
        "tyre": K.mat("em_tyre", K.hexrgb("#141414"), 0.9),
        "rim": K.mat("em_rim", K.hexrgb("#5a5e64"), 0.4, 0.9),
        "screen": K.mat("em_screen", K.hexrgb("#7ab8ff"), 0.2, 0.0, emit=K.hexrgb("#3a8aff")),
    }


def _wheel(P, name, m, arm, bones, center, r=0.16, w=0.1, axis="X"):
    K.cyl(P + name, m["tyre"], arm, bones, center, r, w, verts=12, axis=axis)
    off = Vector((w * 0.55, 0, 0)) if axis == "X" else Vector((0, w * 0.55, 0))
    K.cyl(P + name + "Rim", m["rim"], arm, bones, tuple(Vector(center) + off), r * 0.55, 0.02, verts=8, axis=axis)


def robot(arm, P="EMR_"):
    K.clear(P)
    m = _mats()
    # Torso: steel chassis, hood plates, windscreen chest visor, light bar.
    K.box(P + "Chassis", m["steel"], arm, ["hips", "spine", "chest"], (0, 0, 0.86), (0.78, 0.5, 0.8), taper=1.25, split=TORSO, bevel=0.04)
    # Long hood as the chest plate, running from the windscreen down to the
    # belt, with a headlight pair at its front edge (reads as a car front).
    K.box(P + "Hood", m["steel"], arm, ["spine", "chest"], (0, -0.29, 0.9), (0.72, 0.08, 0.62), taper=0.82, rot=Matrix.Rotation(0.12, 3, "X"), split=[(0.97, "spine"), (9, "chest")], bevel=0.02)
    K.box(P + "HoodCrease", m["dark"], arm, ["spine", "chest"], (0, -0.34, 0.9), (0.04, 0.02, 0.56), rot=Matrix.Rotation(0.12, 3, "X"), split=[(0.97, "spine"), (9, "chest")], bevel=0.0)
    K.box(P + "Windscreen", m["glass"], arm, ["chest"], (0, -0.26, 1.23), (0.6, 0.04, 0.14), taper=0.8, bevel=0.0)
    for side, s in (("L", 1), ("R", -1)):
        K.box(P + "HeadLight" + side, m["light"], arm, ["spine"], (0.22 * s, -0.33, 0.66), (0.2, 0.03, 0.06), rot=Matrix.Rotation(0.18 * s, 3, "Y"), bevel=0.0)
        K.box(P + "TailLight" + side, m["tail"], arm, ["hips"], (0.26 * s, 0.26, 0.58), (0.14, 0.03, 0.05), bevel=0.0)
    K.box(P + "Grille", m["dark"], arm, ["hips"], (0, -0.26, 0.55), (0.46, 0.05, 0.1), bevel=0.01)
    # Rear spoiler on the back.
    K.box(P + "Spoiler", m["dark"], arm, ["chest"], (0, 0.42, 1.28), (0.8, 0.16, 0.04), bevel=0.0)
    for side, s in (("L", 1), ("R", -1)):
        K.box(P + "SpoilerPost" + side, m["dark"], arm, ["chest"], (0.28 * s, 0.36, 1.2), (0.04, 0.04, 0.14), bevel=0.0)
    # Door wings folded on the back.
    for side, s in (("L", 1), ("R", -1)):
        K.box(P + "Door" + side, m["steel"], arm, ["chest"], (0.32 * s, 0.34, 1.1), (0.08, 0.44, 0.5), rot=Matrix.Rotation(0.5 * s, 3, "Z"), bevel=0.02)
        K.box(P + "DoorWin" + side, m["glass"], arm, ["chest"], (0.36 * s, 0.36, 1.22), (0.03, 0.3, 0.16), rot=Matrix.Rotation(0.5 * s, 3, "Z"), bevel=0.0)
    # Limbs: blocky steel with wheels on shoulders and shins.
    for side, s in (("L", 1), ("R", -1)):
        sd = side.lower()
        K.box(P + "UpperArm" + side, m["dark"], arm, ["upperarm." + sd], (0.38 * s, 0, 1.11), (0.26, 0.2, 0.2), bevel=0.02)
        K.box(P + "LowerArm" + side, m["steel"], arm, ["lowerarm." + sd], (0.6 * s, 0, 1.11), (0.26, 0.22, 0.22), bevel=0.02)
        K.box(P + "Fist" + side, m["dark"], arm, ["hand." + sd], (0.82 * s, 0, 1.1), (0.17, 0.19, 0.19), bevel=0.03)
        _wheel(P, "ShoulderWheel" + side, m, arm, ["upperarm." + sd], (0.4 * s, 0, 1.32), r=0.17, w=0.1, axis="Y")
        K.box(P + "Thigh" + side, m["dark"], arm, ["upperleg." + sd], (0.18 * s, 0, 0.4), (0.2, 0.22, 0.26), bevel=0.02)
        K.box(P + "Shin" + side, m["steel"], arm, ["lowerleg." + sd], (0.18 * s, 0, 0.2), (0.22, 0.26, 0.2), bevel=0.02)
        _wheel(P, "ShinWheel" + side, m, arm, ["lowerleg." + sd], (0.3 * s, 0, 0.22), r=0.13, w=0.08, axis="X")
        K.box(P + "Foot" + side, m["dark"], arm, ["foot." + sd], (0.18 * s, -0.08, 0.06), (0.26, 0.4, 0.12), taper=0.9, bevel=0.02)
    # Head: helmet with light-bar visor and a face screen showing the smirk.
    K.box(P + "Helmet", m["steel"], arm, ["head"], (0, 0, 1.58), (0.56, 0.5, 0.5), taper=0.8, bevel=0.06)
    K.box(P + "Visor", m["light"], arm, ["head"], (0, -0.26, 1.66), (0.46, 0.03, 0.06), bevel=0.0)
    K.box(P + "FaceScreen", m["screen"], arm, ["head"], (0, -0.26, 1.48), (0.32, 0.03, 0.16), bevel=0.0)
    K.box(P + "ScreenSmirk", m["dark"], arm, ["head"], (0.03, -0.28, 1.46), (0.14, 0.01, 0.025), rot=Matrix.Rotation(-0.2, 3, "Y"), bevel=0.0)
    K.box(P + "Antenna", m["dark"], arm, ["head"], (0.18, 0.1, 1.9), (0.02, 0.02, 0.22), bevel=0.0)
    return len([o for o in bpy.data.objects if o.name.startswith(P)])


def car(origin, P="EMC_"):
    """Wedge EV prop at origin (front points -Y). No logos, no lettering."""
    K.clear(P)
    m = _mats()
    o = Vector(origin)

    def at(x, y, z):
        return tuple(o + Vector((x, y, z)))

    # Body: low wedge rising from a sharp nose to a flat roof line.
    K.box(P + "Body", m["steel"], None, [], at(0, 0, 0.42), (1.1, 2.6, 0.38), taper=1.0, bevel=0.03)
    K.box(P + "Wedge", m["steel"], None, [], at(0, 0.2, 0.78), (1.04, 1.9, 0.34), taper=0.8, rot=Matrix.Rotation(-0.08, 3, "X"), bevel=0.02)
    K.box(P + "Glass", m["glass"], None, [], at(0, 0.0, 0.8), (1.06, 1.4, 0.22), taper=0.82, rot=Matrix.Rotation(-0.08, 3, "X"), bevel=0.0)
    K.box(P + "HeadLight", m["light"], None, [], at(0, -1.31, 0.5), (0.98, 0.03, 0.05), bevel=0.0)
    K.box(P + "TailLight", m["tail"], None, [], at(0, 1.31, 0.56), (1.0, 0.03, 0.05), bevel=0.0)
    for i, (x, y) in enumerate(((0.55, -0.85), (-0.55, -0.85), (0.55, 0.85), (-0.55, 0.85))):
        _wheel(P, f"Wheel{i}", m, None, [], at(x, y, 0.22), r=0.24, w=0.16, axis="X")
    return len([o for o in bpy.data.objects if o.name.startswith(P)])


if __name__ == "__main__":
    bpy.context.window.scene = K.scene()
    rig = bpy.data.objects.get("Rig_MuskBot")
    if rig is None:
        path = __import__("os").path.expanduser("~/unity-sandbox/sandbox/Assets/ThirdParty/KayKit/Skeletons/Characters/Skeleton_Warrior.fbx")
        rig, meshes = K.import_base(path, "Rig_MuskBot", Vector((0.0, -8.0, 0)))
        K.hide_meshes(meshes)
    print("robot", robot(rig))
    print("car", car((3.0, -8.0, 0)))
