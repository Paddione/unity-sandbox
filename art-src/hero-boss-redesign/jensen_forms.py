"""A4 Huang monster form: the Leather Jacket Leviathan (goal decision D15).

A huge muscular beast squeezed into a far too tight, glossy black leather
jacket (zip strained, seams bulging), a row of graphics cards strapped along
the back with green glowing fans (rotatable fan objects, one per card, so the
game can spin them and raise their glow as he heats up on every hit).
The head keeps Huang's swept silver hair and wide grin, now with fangs.
Generic cards without brand logos or lettering.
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
        "hide": K.mat("jl_hide", K.hexrgb("#6b5a4a"), 0.8),
        "muscle": K.mat("jl_muscle", K.hexrgb("#8a6a52"), 0.7),
        "leather": K.mat("jh_leather", K.hexrgb("#0e0e0f"), 0.2, 0.1),
        "zip": K.mat("jh_zip", K.hexrgb("#9a9a9a"), 0.3, 1.0),
        "card": K.mat("jl_card", K.hexrgb("#2a2c30"), 0.45, 0.7),
        "shroud": K.mat("jl_shroud", K.hexrgb("#4a4d52"), 0.35, 0.9),
        "fan": K.mat("jl_fan", K.hexrgb("#7dff5a"), 0.2, 0.0, emit=K.hexrgb("#4cff20")),
        "hair": K.mat("jh_hair", K.hexrgb("#b8b8b6"), 0.5),
        "white": K.mat("ceo_eyewhite", K.hexrgb("#f2efe8"), 0.5),
        "eye": K.mat("jl_eye", K.hexrgb("#7dff5a"), 0.2, 0.0, emit=K.hexrgb("#4cff20")),
        "mouth": K.mat("ceo_mouth", K.hexrgb("#7a3a34"), 0.6),
        "claw": K.mat("jl_claw", K.hexrgb("#e8e2d0"), 0.5),
    }


def leviathan(arm, P="JL_"):
    K.clear(P)
    m = _mats()
    # Massive torso; the jacket is a slightly larger leather shell split in two
    # halves with a strained zip and bulging muscle showing in the gap.
    K.box(P + "Torso", m["muscle"], arm, ["hips", "spine", "chest"], (0, 0, 0.88), (1.0, 0.7, 0.86), taper=1.35, split=TORSO, bevel=0.08)
    for side, s in (("L", 1), ("R", -1)):
        K.box(P + "Jacket" + side, m["leather"], arm, ["hips", "spine", "chest"], (0.28 * s, 0.01, 0.9), (0.5, 0.74, 0.84), taper=1.33, split=TORSO, bevel=0.06)
        K.box(P + "Collar" + side, m["leather"], arm, ["chest"], (0.22 * s, -0.22, 1.33), (0.26, 0.24, 0.08), rot=Matrix.Rotation(-0.55 * s, 3, "Y"), bevel=0.02)
        K.box(P + "Seam" + side, m["zip"], arm, ["chest"], (0.62 * s, -0.1, 1.05), (0.02, 0.5, 0.02), bevel=0.0)
    K.box(P + "ZipL", m["zip"], arm, ["spine", "chest"], (0.04, -0.37, 0.9), (0.015, 0.01, 0.62), split=[(0.97, "spine"), (9, "chest")], bevel=0.0)
    K.box(P + "ZipR", m["zip"], arm, ["spine", "chest"], (-0.04, -0.37, 0.9), (0.015, 0.01, 0.62), split=[(0.97, "spine"), (9, "chest")], bevel=0.0)
    K.box(P + "Abs", m["hide"], arm, ["spine"], (0, -0.36, 0.8), (0.06, 0.02, 0.36), bevel=0.0)
    # Graphics cards on the back: four cards in a row, each with a fan.
    for i in range(4):
        x = (i - 1.5) * 0.24
        K.box(P + f"Card{i}", m["card"], arm, ["chest"], (x, 0.44, 1.02), (0.06, 0.2, 0.62), bevel=0.01)
        K.box(P + f"Shroud{i}", m["shroud"], arm, ["chest"], (x, 0.53, 1.02), (0.2, 0.04, 0.6), bevel=0.01)
        for j, z in enumerate((0.86, 1.18)):
            K.ring(P + f"FanRing{i}{j}", m["fan"], arm, ["chest"], (x, 0.56, z), 0.075, 0.012, segs=12)
            # Fan blades: a separate object per fan so the game can spin it.
            for b in range(5):
                a = b * 2 * math.pi / 5
                K.box(P + f"Fan{i}{j}Blade{b}", m["fan"], arm, ["chest"], (x + 0.035 * math.cos(a), 0.555, z + 0.035 * math.sin(a)),
                      (0.065, 0.006, 0.022), rot=Matrix.Rotation(-a, 3, "Y"), bevel=0.0)
    # Huge arms in leather sleeves, bare clawed hands.
    for side, s in (("L", 1), ("R", -1)):
        sd = side.lower()
        K.cyl(P + "Shoulder" + side, m["leather"], arm, ["upperarm." + sd], (0.46 * s, 0, 1.12), 0.2, 0.3, axis="X")
        K.cyl(P + "Forearm" + side, m["leather"], arm, ["lowerarm." + sd], (0.66 * s, 0, 1.11), 0.17, 0.26, axis="X", r2=0.2)
        K.box(P + "Fist" + side, m["muscle"], arm, ["hand." + sd], (0.86 * s, 0, 1.1), (0.22, 0.24, 0.24), bevel=0.04)
        for k, dz in enumerate((-0.08, 0.0, 0.08)):
            K.box(P + f"Claw{side}{k}", m["claw"], arm, ["hand." + sd], (0.99 * s, -0.06, 1.1 + dz), (0.1, 0.03, 0.03), taper=0.3, bevel=0.0)
        K.cyl(P + "Thigh" + side, m["leather"], arm, ["upperleg." + sd], (0.2 * s, 0, 0.4), 0.18, 0.28)
        K.cyl(P + "Shin" + side, m["hide"], arm, ["lowerleg." + sd], (0.2 * s, 0, 0.2), 0.15, 0.2, r2=0.12)
        K.box(P + "Foot" + side, m["leather"], arm, ["foot." + sd], (0.2 * s, -0.08, 0.07), (0.3, 0.42, 0.14), taper=0.9, bevel=0.03)
    # Head: wide beast skull, swept silver hair, glowing eyes, toothy grin with fangs.
    K.ball(P + "Head", m["hide"], arm, ["head"], (0, -0.02, 1.62), (0.42, 0.38, 0.36), segs=12, rings=8)
    K.box(P + "Jaw", m["hide"], arm, ["head"], (0, -0.1, 1.45), (0.64, 0.5, 0.2), taper=1.1, bevel=0.05)
    K.dome(P + "Hair", m["hair"], arm, ["head"], (0, 0.04, 1.7), (0.43, 0.4, 0.3), segs=12)
    K.box(P + "HairWave", m["hair"], arm, ["head"], (0.04, -0.12, 1.92), (0.6, 0.34, 0.14), taper=0.75, rot=Matrix.Rotation(0.2, 3, "X"), bevel=0.04)
    for side, s in (("L", 1), ("R", -1)):
        K.box(P + "Eye" + side, m["eye"], arm, ["head"], (0.15 * s, -0.38, 1.65), (0.11, 0.03, 0.05), rot=Matrix.Rotation(0.18 * s, 3, "Y"), bevel=0.0)
        K.box(P + "Fang" + side, m["claw"], arm, ["head"], (0.17 * s, -0.36, 1.4), (0.04, 0.03, 0.09), taper=0.2, rot=Matrix.Rotation(math.pi, 3, "Y"), bevel=0.0)
    K.box(P + "Grin", m["mouth"], arm, ["head"], (0, -0.36, 1.46), (0.42, 0.03, 0.08), bevel=0.0)
    K.box(P + "Teeth", m["white"], arm, ["head"], (0, -0.375, 1.47), (0.36, 0.02, 0.04), bevel=0.0)
    return len([o for o in bpy.data.objects if o.name.startswith(P)])


if __name__ == "__main__":
    bpy.context.window.scene = K.scene()
    rig = bpy.data.objects.get("Rig_JensenMonster")
    if rig is None:
        path = __import__("os").path.expanduser("~/unity-sandbox/sandbox/Assets/ThirdParty/KayKit/Skeletons/Characters/Skeleton_Warrior.fbx")
        rig, meshes = K.import_base(path, "Rig_JensenMonster", Vector((13.5, -8.0, 0)))
        K.hide_meshes(meshes)
    print("Leviathan", leviathan(rig))
