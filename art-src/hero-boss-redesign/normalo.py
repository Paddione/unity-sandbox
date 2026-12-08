"""Normalo boy/girl — everyday kid who sees through the AI circus (P5-K1).

Plain hoodie + jeans + sneakers, no class gear. Weighted on the KayKit
Adventurers rig (same as heroes) so animations, hair/build proportions keep
working. Boy: short brown hair. Girl: ponytail. Both carry a paper shopping
bag with a 5070 Ti box (the oath from the intro).
"""
import importlib
import sys

import bpy
import bmesh
from math import cos, sin, tau
from mathutils import Matrix

sys.path.insert(0, __import__("os").path.dirname(__file__))
import hero_kit as K  # noqa: E402

importlib.reload(K)

TORSO = [(0.60, "hips"), (0.97, "spine"), (9.0, "chest")]


def section_mesh(name, material, arm, bones, sections, sides=8, split=None):
    """Connect elliptical cross sections given as (x, y, z, radius_x, radius_y)."""
    bm = bmesh.new()
    rings = []
    for x, y, z, rx, ry in sections:
        rings.append([bm.verts.new((x + rx * cos(tau * i / sides),
                                    y + ry * sin(tau * i / sides), z))
                      for i in range(sides)])
    bm.faces.new(tuple(reversed(rings[0])))
    for lower, upper in zip(rings, rings[1:]):
        for i in range(sides):
            j = (i + 1) % sides
            bm.faces.new((lower[i], lower[j], upper[j], upper[i]))
    bm.faces.new(rings[-1])
    return K._finish(name, bm, material, arm, bones, split)


def build(arm, P, female=False):
    K.clear(P)
    suf = "_f" if female else "_m"
    skin = K.mat("nm_skin" + suf, K.hexrgb("#d9a37e"), 0.8)
    hair_m = K.mat("nm_hair" + suf, K.hexrgb("#4a2f22" if not female else "#7a3a1e"), 0.75)
    hoodie = K.mat("nm_hoodie" + suf, K.hexrgb("#3a5a8c" if not female else "#8c3a5a"), 0.9)
    sleeve = K.mat("nm_sleeve" + suf, K.hexrgb("#334e7a" if not female else "#7a3350"), 0.9)
    jeans = K.mat("nm_jeans" + suf, K.hexrgb("#2e3a4e"), 0.95)
    shoe = K.mat("nm_shoe" + suf, K.hexrgb("#e8e6e0"), 0.7)
    sole = K.mat("nm_sole" + suf, K.hexrgb("#222222"), 0.9)
    bag = K.mat("nm_bag" + suf, K.hexrgb("#c8a86a"), 0.95)
    box = K.mat("nm_box" + suf, K.hexrgb("#1a8c3a"), 0.6)

    # torso: plain hoodie + front pocket
    shoulder = 0.30 if female else 0.34
    section_mesh(P + "Hoodie", hoodie, arm, ["hips", "spine", "chest"], [
        (0, 0, .49, .24, .18), (0, .015, .57, .29, .22),
        (0, .02, .87, .28, .23), (0, .015, 1.10, shoulder, .22),
        (0, .01, 1.22, .22, .17)], split=TORSO)
    K.box(P + "Pocket", sleeve, arm, ["hips"], (0, -.19, .65), (.33, .09, .16), taper=.71, bevel=.025)
    section_mesh(P + "Hood", sleeve, arm, ["chest"], [
        (0, .19, .90, .07, .06), (0, .23, 1.06, .23, .14),
        (0, .14, 1.22, .30, .20), (0, .10, 1.28, .24, .18)])
    for side, s in (("L", 1), ("R", -1)):
        sd = side.lower()
        K.cyl(P + "Sleeve" + side, sleeve, arm, ["upperarm." + sd], (0.34 * s, 0, 1.11), 0.09, 0.26, axis="X")
        K.cyl(P + "Cuff" + side, hoodie, arm, ["lowerarm." + sd], (0.6 * s, 0, 1.11), 0.08, 0.1, axis="X", verts=6)
        K.ball(P + "Hand" + side, skin, arm, ["hand." + sd], (0.78 * s, 0, 1.1), (0.09, 0.09, 0.1), segs=6, rings=4)
        K.cyl(P + "Jeans" + side, jeans, arm, ["upperleg." + sd], (0.15 * s, 0, 0.4), 0.12, 0.26)
        K.cyl(P + "JeansLow" + side, jeans, arm, ["lowerleg." + sd], (0.16 * s, 0, 0.21), 0.11, 0.2, r2=0.1, verts=6)
        K.box(P + "Shoe" + side, shoe, arm, ["foot." + sd], (0.17 * s, -0.06, 0.06), (0.18, 0.32, 0.12), taper=0.85, bevel=0.03)
        K.box(P + "Sole" + side, sole, arm, ["foot." + sd], (0.17 * s, -0.06, 0.015), (0.19, 0.33, 0.04), bevel=0.01)

    # head: plain kid face, big eyes
    K.ball(P + "Face", skin, arm, ["head"], (0, -0.02, 1.6), (0.34, 0.32, 0.34), segs=12, rings=8)
    for side, s in (("L", 1), ("R", -1)):
        K.ball(P + "Eye" + side, K.mat("nm_eye", K.hexrgb("#201a16"), 0.4), arm, ["head"], (0.11 * s, -0.32, 1.64), (0.05, 0.03, 0.06), segs=6, rings=4)
        K.ball(P + "Ear" + side, skin, arm, ["head"], (0.33 * s, -0.02, 1.6), (0.05, 0.07, 0.08), segs=6, rings=4)
    K.box(P + "Mouth", K.mat("nm_mouth", K.hexrgb("#8a4a40"), 0.6), arm, ["head"], (0, -0.33, 1.52), (0.1, 0.02, 0.03), bevel=0.0)

    if female:
        # shoulder-length hair + ponytail out the back
        K.ball(P + "Hair", hair_m, arm, ["head"], (0, 0.04, 1.68), (0.37, 0.36, 0.36), segs=10, rings=6)
        section_mesh(P + "Tail", hair_m, arm, ["head"], [
            (.09, .48, 1.23, .035, .04), (.06, .49, 1.38, .11, .13),
            (.025, .43, 1.56, .13, .12), (0, .34, 1.70, .065, .07)])
        K.ball(P + "Tie", K.mat("nm_tie", K.hexrgb("#d84a6a"), 0.6), arm, ["head"], (0, 0.3, 1.64), (0.08, 0.05, 0.06), segs=6, rings=4)
    else:
        # short tousled boy hair
        K.ball(P + "Hair", hair_m, arm, ["head"], (0, 0.0, 1.7), (0.36, 0.35, 0.3), segs=10, rings=6)
        K.box(P + "Fringe", hair_m, arm, ["head"], (-.09, -.275, 1.76), (.41, .15, .16), taper=.78, rot=Matrix.Rotation(-.26, 3, "Y"), bevel=.032)

    # shopping bag with 5070 Ti box in the left hand
    hand = ["hand.l"]
    K.box(P + "Bag", bag, arm, hand, (.83, -.075, .78), (.33, .22, .36), taper=1.13, bevel=.018)
    K.box(P + "TiBox", box, arm, hand, (.85, -.065, .92), (.28, .145, .23),
          rot=Matrix.Rotation(.17, 3, "Y"), bevel=.012)
    for face, y in (("Front", -.17), ("Back", .025)):
        for side, sign in (("L", 1), ("R", -1)):
            K.box(P + face + "Handle" + side, bag, arm, hand,
                  (.81 + sign * .07, y, 1.005), (.022, .023, .16),
                  rot=Matrix.Rotation(-sign * .37, 3, "Y"), bevel=.006)
        K.box(P + face + "Grip", bag, arm, hand, (.81, y, 1.076),
              (.095, .026, .025), bevel=.006)



def render_pair(outdir="/tmp"):
    """Build both on the default Adventurers rig if present, render PNGs."""
    arm = None
    for o in bpy.data.objects:
        if o.type == "ARMATURE":
            arm = o
            break
    if arm is None:
        print("normalo: no armature in scene, meshes only")
        return
    import os
    build(arm, "NormaloBoy", female=False)
    K.render(outdir + "/normalo_boy_v1.png")
    build(arm, "NormaloGirl", female=True)
    K.render(outdir + "/normalo_girl_v1.png")
    print("normalo: renders in " + outdir)


if __name__ == "__main__":
    render_pair("/tmp")
