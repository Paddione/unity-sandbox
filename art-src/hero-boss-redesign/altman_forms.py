"""A2 Altman monster form: RAM Altman (goal decision D13).

A ram (male sheep) whose curled horns are spirals of memory modules: green
PCB segments with black chips and gold contact edges. The fleece is grey
sweater wool (callback to the human form's crewneck), DIMM sticks are
strapped on as chest and back armour, the head keeps Altman's wide blue
eyes and a tousled forelock. Satire target: AI hoarding hardware and
inflating prices.
"""
import importlib
import math
import sys

import bpy
from mathutils import Matrix, Vector

sys.path.insert(0, __import__("os").path.dirname(__file__))
import hero_kit as K  # noqa: E402

importlib.reload(K)

TORSO = [(0.60, "hips"), (0.97, "spine"), (9.0, "chest")]


def _mats():
    return {
        "wool": K.mat("ra_wool", K.hexrgb("#8a8d91"), 1.0),
        "wool_dk": K.mat("ra_wool_dark", K.hexrgb("#5e6165"), 1.0),
        "pcb": K.mat("ra_pcb", K.hexrgb("#1f6b3a"), 0.5),
        "chip": K.mat("ra_chip", K.hexrgb("#151515"), 0.4),
        "gold": K.mat("ra_gold", K.hexrgb("#d4a83a"), 0.25, 1.0),
        "hoof": K.mat("ra_hoof", K.hexrgb("#2a2420"), 0.6),
        "snout": K.mat("ra_snout", K.hexrgb("#c9a690"), 0.8),
        "white": K.mat("ceo_eyewhite", K.hexrgb("#f2efe8"), 0.5),
        "eye": K.mat("ceo_eye", K.hexrgb("#1c1a1a"), 0.4),
        "iris": K.mat("sa_iris", K.hexrgb("#4f7a9a"), 0.3),
        "hair": K.mat("sa_hair", K.hexrgb("#8a6a4a"), 0.7),
        "led": K.mat("ra_led", K.hexrgb("#7cff9a"), 0.2, 0.0, emit=K.hexrgb("#3aff6a")),
    }


def _dimm(P, name, m, arm, bones, center, size, rot=None, chips=4):
    """One memory module: PCB board, row of chips, gold contact edge."""
    w, d, h = size
    rot = rot or Matrix.Identity(3)
    c = Vector(center)
    K.box(P + name, m["pcb"], arm, bones, tuple(c), size, rot=rot, bevel=0.0)
    K.box(P + name + "Gold", m["gold"], arm, bones, tuple(c + rot @ Vector((0, 0, -h * 0.42))), (w * 0.95, d * 1.1, h * 0.14), rot=rot, bevel=0.0)
    for i in range(chips):
        x = (i - (chips - 1) / 2) * w / chips
        K.box(P + f"{name}Chip{i}", m["chip"], arm, bones, tuple(c + rot @ Vector((x, -d * 0.6, h * 0.08))), (w / chips * 0.7, d * 0.5, h * 0.42), rot=rot, bevel=0.0)


def _horn(P, side, m, arm, s):
    """Curled horn: DIMM segments laid end to end along a shrinking spiral
    beside the head, each oriented along the spiral tangent."""
    turns, n = 1.1, 16
    for i in range(n):
        t = i / (n - 1)
        a = math.pi * 0.35 + t * turns * 2 * math.pi
        r = 0.24 * (1 - 0.55 * t)
        y = 0.06 + r * math.cos(a)
        z = 1.8 + r * math.sin(a)
        x = s * (0.36 + 0.1 * t)
        seg = 2 * math.pi * r * turns / n * 1.15
        rot = Matrix.Rotation(a, 3, "X")
        _dimm(P, f"Horn{side}{i}", m, arm, ["head"], (x, y, z), (0.09, 0.04, seg), rot=rot, chips=1)


def ram_altman(arm, P="RA_"):
    K.clear(P)
    m = _mats()
    # Fleece body: grey sweater wool in lumpy layers.
    K.box(P + "Body", m["wool"], arm, ["hips", "spine", "chest"], (0, 0, 0.86), (0.82, 0.62, 0.8), taper=1.1, split=TORSO, bevel=0.08)
    for i, (x, y, z) in enumerate(((0.3, -0.24, 1.1), (-0.3, -0.24, 1.1), (0.32, 0.2, 0.8), (-0.32, 0.2, 0.8), (0, 0.3, 1.05), (0, -0.3, 0.64))):
        bone = "chest" if z > 0.97 else "spine"
        K.ball(P + f"Fleece{i}", m["wool"], arm, [bone], (x, y, z), (0.22, 0.2, 0.2), segs=8, rings=6)
    # DIMM armour: three sticks across the chest, two on the back, LED strip.
    for i, z in enumerate((0.76, 0.92, 1.08)):
        _dimm(P, f"ChestDimm{i}", m, arm, ["spine" if z < 0.97 else "chest"], (0, -0.36, z), (0.56, 0.04, 0.12), chips=6)
    for i, x in enumerate((-0.18, 0.18)):
        _dimm(P, f"BackDimm{i}", m, arm, ["chest"], (x, 0.36, 1.0), (0.1, 0.04, 0.5), rot=Matrix.Rotation(math.pi / 2, 3, "Y"), chips=4)
    K.box(P + "Led", m["led"], arm, ["chest"], (0, -0.39, 1.18), (0.5, 0.02, 0.025), bevel=0.0)
    # Limbs: wool sleeves, dark hooves.
    for side, s in (("L", 1), ("R", -1)):
        sd = side.lower()
        K.cyl(P + "UpperArm" + side, m["wool"], arm, ["upperarm." + sd], (0.38 * s, 0, 1.11), 0.13, 0.26, axis="X")
        K.cyl(P + "LowerArm" + side, m["wool_dk"], arm, ["lowerarm." + sd], (0.6 * s, 0, 1.11), 0.11, 0.26, axis="X", r2=0.09)
        K.box(P + "Hoof" + side, m["hoof"], arm, ["hand." + sd], (0.8 * s, 0, 1.1), (0.14, 0.16, 0.16), taper=0.8, bevel=0.02)
        K.cyl(P + "Thigh" + side, m["wool"], arm, ["upperleg." + sd], (0.18 * s, 0, 0.4), 0.15, 0.26)
        K.cyl(P + "Shin" + side, m["wool_dk"], arm, ["lowerleg." + sd], (0.18 * s, 0, 0.21), 0.09, 0.2, r2=0.07)
        K.box(P + "Foot" + side, m["hoof"], arm, ["foot." + sd], (0.18 * s, -0.04, 0.06), (0.18, 0.26, 0.12), taper=0.8, bevel=0.02)
    # Head: ram skull with a long snout, Altman's wide blue eyes, forelock.
    K.ball(P + "Head", m["wool"], arm, ["head"], (0, 0.0, 1.66), (0.34, 0.36, 0.34), segs=12, rings=8)
    K.box(P + "Snout", m["snout"], arm, ["head"], (0, -0.3, 1.52), (0.3, 0.36, 0.24), taper=0.8, bevel=0.06)
    K.box(P + "Nostrils", m["hoof"], arm, ["head"], (0, -0.49, 1.56), (0.14, 0.02, 0.04), bevel=0.0)
    K.box(P + "Mouth", m["hoof"], arm, ["head"], (0, -0.48, 1.45), (0.16, 0.02, 0.02), bevel=0.0)
    for side, s in (("L", 1), ("R", -1)):
        K.box(P + "EyeWhite" + side, m["white"], arm, ["head"], (0.16 * s, -0.3, 1.74), (0.13, 0.03, 0.13), bevel=0.0)
        K.box(P + "Iris" + side, m["iris"], arm, ["head"], (0.16 * s, -0.315, 1.74), (0.08, 0.02, 0.08), bevel=0.0)
        K.box(P + "Pupil" + side, m["eye"], arm, ["head"], (0.16 * s, -0.325, 1.74), (0.04, 0.02, 0.05), bevel=0.0)
        K.box(P + "Glint" + side, m["white"], arm, ["head"], (0.18 * s, -0.333, 1.76), (0.015, 0.01, 0.015), bevel=0.0)
        K.box(P + "Ear" + side, m["wool_dk"], arm, ["head"], (0.36 * s, 0.0, 1.66), (0.16, 0.06, 0.08), rot=Matrix.Rotation(-0.4 * s, 3, "Y"), bevel=0.02)
        _horn(P, side, m, arm, s)
    for i, (x, y) in enumerate(((-0.1, -0.22), (0.04, -0.26), (0.14, -0.2))):
        K.ball(P + f"Forelock{i}", m["hair"], arm, ["head"], (x, y, 1.92), (0.09, 0.08, 0.07), segs=6, rings=4)
    return len([o for o in bpy.data.objects if o.name.startswith(P)])


if __name__ == "__main__":
    bpy.context.window.scene = K.scene()
    rig = bpy.data.objects.get("Rig_RamAltman")
    if rig is None:
        path = __import__("os").path.expanduser("~/unity-sandbox/sandbox/Assets/ThirdParty/KayKit/Skeletons/Characters/Skeleton_Warrior.fbx")
        rig, meshes = K.import_base(path, "Rig_RamAltman", Vector((6.5, -8.0, 0)))
        K.hide_meshes(meshes)
    print("RAM Altman", ram_altman(rig))
