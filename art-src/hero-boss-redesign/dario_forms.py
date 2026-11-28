"""A3 Amodei monster form: "Maude" (goal decision D14).

A sad, purple, soft starburst creature: a plump core with drooping rays,
a frowning face with tears, Amodei's round glasses kept as the link to the
human form. Maude holds a yellow caution sign with a snail ("slow down").
Deliberately its own shape, not a copy of any real logo: eight rays of
equal length that hang down like wilted petals.
Satire: safety lament ahead of an IPO, "let the SI figure it out slowly".
"""
import importlib
import math
import sys

import bpy
from mathutils import Matrix, Vector

sys.path.insert(0, __import__("os").path.dirname(__file__))
import hero_kit as K  # noqa: E402

importlib.reload(K)


def _mats():
    return {
        "purple": K.mat("md_purple", K.hexrgb("#7a5aa8"), 0.85),
        "purple_dk": K.mat("md_purple_dark", K.hexrgb("#4e3a72"), 0.9),
        "white": K.mat("ceo_eyewhite", K.hexrgb("#f2efe8"), 0.5),
        "eye": K.mat("ceo_eye", K.hexrgb("#1c1a1a"), 0.4),
        "tear": K.mat("md_tear", K.hexrgb("#9fd8ff"), 0.1, 0.0, emit=K.hexrgb("#6ab8ff")),
        "frame": K.mat("da_frames", K.hexrgb("#1a1a1a"), 0.3, 0.6),
        "sign": K.mat("md_sign", K.hexrgb("#f2c230"), 0.6),
        "post": K.mat("md_post", K.hexrgb("#8a8a8a"), 0.4, 0.8),
        "snail": K.mat("md_snail", K.hexrgb("#1a1a1a"), 0.6),
    }


def maude(arm, P="MD_"):
    K.clear(P)
    m = _mats()
    core_z = 1.05
    # Plump core carried by spine and chest.
    K.ball(P + "Core", m["purple"], arm, ["chest"], (0, 0, core_z + 0.12), (0.5, 0.42, 0.42), segs=14, rings=10)
    K.ball(P + "Belly", m["purple"], arm, ["spine"], (0, 0, core_z - 0.22), (0.44, 0.38, 0.3), segs=12, rings=8)
    # Eight drooping rays around the core (wilted petals).
    for i in range(8):
        a = i * math.pi / 4
        dirx, dirz = math.sin(a), math.cos(a)
        droop = 0.35 if dirz > -0.5 else 0.0
        length = 0.42
        cx = dirx * (0.5 + length * 0.4)
        cz = core_z + 0.12 + dirz * (0.42 + length * 0.4) - droop * abs(dirx) * 0.4
        tilt = -a + droop * (1 if dirx > 0 else -1) * 0.6
        bone = "chest" if cz > 0.97 else "spine"
        if abs(dirx) > 0.6:
            bone = "upperarm.l" if dirx > 0 else "upperarm.r"
        K.box(P + f"Ray{i}", m["purple_dk"], arm, [bone], (cx, 0.02, cz), (0.16, 0.14, length), taper=0.35,
              rot=Matrix.Rotation(tilt, 3, "Y"), bevel=0.04)
    # Sad face on the core: big glossy eyes, brows tilted up inward, frown, tears.
    fz, fy = core_z + 0.2, -0.4
    for side, s in (("L", 1), ("R", -1)):
        K.ball(P + "EyeWhite" + side, m["white"], arm, ["chest"], (0.15 * s, fy, fz), (0.09, 0.04, 0.1), segs=8, rings=6)
        K.ball(P + "Pupil" + side, m["eye"], arm, ["chest"], (0.15 * s, fy - 0.03, fz - 0.02), (0.045, 0.02, 0.055), segs=8, rings=6)
        K.box(P + "Glint" + side, m["white"], arm, ["chest"], (0.16 * s, fy - 0.05, fz), (0.015, 0.01, 0.015), bevel=0.0)
        K.box(P + "Brow" + side, m["purple_dk"], arm, ["chest"], (0.15 * s, fy, fz + 0.14), (0.14, 0.04, 0.03), rot=Matrix.Rotation(-0.35 * s, 3, "Y"), bevel=0.0)
        K.ring(P + "Rim" + side, m["frame"], arm, ["chest"], (0.15 * s, fy - 0.05, fz), 0.11, 0.012)
        K.ball(P + "Tear" + side, m["tear"], arm, ["chest"], (0.2 * s, fy - 0.02, fz - 0.14), (0.03, 0.02, 0.05), segs=6, rings=4)
    K.box(P + "Bridge", m["frame"], arm, ["chest"], (0, fy - 0.05, fz + 0.01), (0.08, 0.015, 0.015), bevel=0.0)
    # Frown: two short segments angled downward at the corners.
    for side, s in (("L", 1), ("R", -1)):
        K.box(P + "Frown" + side, m["eye"], arm, ["chest"], (0.05 * s, fy + 0.01, fz - 0.2), (0.1, 0.02, 0.025), rot=Matrix.Rotation(0.35 * s, 3, "Y"), bevel=0.0)
    # Small arms and stubby legs.
    for side, s in (("L", 1), ("R", -1)):
        sd = side.lower()
        K.cyl(P + "LowerArm" + side, m["purple"], arm, ["lowerarm." + sd], (0.62 * s, 0, 1.11), 0.08, 0.24, axis="X", r2=0.07)
        K.ball(P + "Hand" + side, m["purple"], arm, ["hand." + sd], (0.8 * s, 0, 1.1), (0.08, 0.08, 0.08), segs=8, rings=6)
        K.cyl(P + "Leg" + side, m["purple_dk"], arm, ["upperleg." + sd], (0.16 * s, 0, 0.4), 0.11, 0.28)
        K.cyl(P + "Shin" + side, m["purple_dk"], arm, ["lowerleg." + sd], (0.17 * s, 0, 0.2), 0.1, 0.2, r2=0.08)
        K.ball(P + "Foot" + side, m["purple"], arm, ["foot." + sd], (0.17 * s, -0.06, 0.07), (0.12, 0.16, 0.08), segs=8, rings=6)
    # Caution sign with a snail in the left hand.
    K.cyl(P + "SignPost", m["post"], arm, ["hand.l"], (0.86, -0.06, 1.4), 0.02, 0.9, verts=6)
    K.box(P + "Sign", m["sign"], arm, ["hand.l"], (0.86, -0.08, 1.95), (0.34, 0.03, 0.34), rot=Matrix.Rotation(math.pi / 4, 3, "Y"), bevel=0.0)
    K.ball(P + "SnailBody", m["snail"], arm, ["hand.l"], (0.84, -0.1, 1.9), (0.08, 0.01, 0.03), segs=6, rings=4)
    K.ring(P + "SnailShell", m["snail"], arm, ["hand.l"], (0.88, -0.1, 1.97), 0.045, 0.014, segs=10)
    return len([o for o in bpy.data.objects if o.name.startswith(P)])


if __name__ == "__main__":
    bpy.context.window.scene = K.scene()
    rig = bpy.data.objects.get("Rig_Maude")
    if rig is None:
        path = __import__("os").path.expanduser("~/unity-sandbox/sandbox/Assets/ThirdParty/KayKit/Skeletons/Characters/Skeleton_Warrior.fbx")
        rig, meshes = K.import_base(path, "Rig_Maude", Vector((10.0, -8.0, 0)))
        K.hide_meshes(meshes)
    print("Maude", maude(rig))
