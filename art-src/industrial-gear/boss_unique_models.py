"""Modelled boss unique gear (sloplike-boss-unique-models).

blender -b -P boss_unique_models.py -- export [Unique_X ...]   write GearMeshes/*.bytes
blender -b -P boss_unique_models.py -- preview <dir> [boss ...] boy+girl wearing each boss set
blender -b -P boss_unique_models.py -- icons [Unique_X ...]    MenuArt/Unique_*.png from the models

Every model is authored around the Normalo boy from hero-body-probe.txt
(gear_kit.py): armour, helmets, gloves, boots and belts are lofted from rings
fitted to his body, weapons sit at his hand mount.
"""
import math
import sys
from pathlib import Path

import bpy
from mathutils import Matrix, Vector

sys.path.insert(0, str(Path(__file__).resolve().parent))
import gear_kit as K  # noqa: E402
from gear_kit import (box, cyl, fit, frame_to, loft, mirror_x, part, plane_matrix,  # noqa: E402
                      prism, sphere, surface, text, torus, tube, hexrgb, Ring, slab)

H = K.fit_hero()
RH = H.at("Right hand art")
LH = H.at("Left hand art")
UP = Vector((0, 0, 1))
FRONT = Vector((0, -1, 0))
TORSO = ("Hoodie", "Hood", "Pocket")
HEAD = ("Face", "Hair", "Ear", "Fringe")
IDENT = Matrix.Identity(4)

# ---------------------------------------------------------------- surfaces
GHOST = surface("ghost", hexrgb("8c68d6"), 0, .45)
GHOSTLIGHT = surface("ghost glow", hexrgb("c9a6ff"), 0, .7, 1.0)
GHOSTDARK = surface("ghost dark", hexrgb("2c2742"), .2, .4)
PEARL = surface("pearl", hexrgb("e6e0f5"), 0, .55)
LED = surface("led", hexrgb("39ff88"), 0, .6, 1.0)

STEEL = surface("steel", hexrgb("b9c3cc"), .85, .72)
GUN = surface("gunmetal", hexrgb("3b4048"), .7, .5)
MARS = surface("mars", hexrgb("c1440e"), 0, .3)
SIGNAL = surface("signal", hexrgb("ff2b2b"), 0, .6, 1.0)
WHITE = surface("white", hexrgb("eef0f2"), 0, .6)
BLACK = surface("black", hexrgb("17191c"), .1, .45)
FLAME = surface("flame", hexrgb("ff9a2e"), 0, .4, 1.0)
GLASS = surface("glass", hexrgb("8fdcff"), .1, .9, .6)

PCB = surface("pcb", hexrgb("1f8f4e"), 0, .45)
COPPER = surface("copper", hexrgb("c87b2e"), .8, .6)
CHIP = surface("chip", hexrgb("1b1e21"), .2, .5)
CYAN = surface("cyan", hexrgb("6fe6ff"), 0, .8, 1.0)
GREENGLOW = surface("leak", hexrgb("5cff9a"), 0, .8, 1.0)
CHROME = surface("chrome", hexrgb("d8dde2"), 1.0, .85)

CLAY = surface("clay", hexrgb("cc785c"), 0, .35)
CREAM = surface("cream", hexrgb("f0e6d2"), 0, .4)
UMBER = surface("umber", hexrgb("6b4a36"), 0, .35)
GOLD = surface("gold", hexrgb("d9a441"), .9, .65)
WARM = surface("warm glow", hexrgb("ffd59a"), 0, .7, 1.0)
IRON = surface("iron", hexrgb("5e6670"), .75, .45)

LEATHER = surface("leather", hexrgb("141414"), 0, .62)
NV = surface("nv", hexrgb("76b900"), 0, .55, 1.0)
DARKSTEEL = surface("dark steel", hexrgb("2b2e33"), .8, .6)
CASH = surface("cash", hexrgb("8fc46a"), 0, .3)


def side_glove(build):
    """Build the left glove with build(s=+1), mirror it into the right one."""
    part("glove.l")
    build()
    mirror_x(K.objects_of("glove.l"), "glove.r")


def side_boot(build):
    build()
    mirror_x(K.objects_of("shaft.l"), "shaft.r")
    mirror_x(K.objects_of("shoe.l"), "shoe.r")


# Hand frame: local Z runs from the wrist out along the left hand (+X).
HAND = frame_to(Vector((.70, 0, 1.131)), Vector((1.0, 0, 1.131)))
HANDS = ("HandL", "CuffL")
# Shoe frame: local Z runs from the left heel to the toe (-Y).
SHOE = frame_to(Vector((.17, .13, .055)), Vector((.17, -.25, .055)))
SHIN = IDENT
LEG = ("JeansLowL",)
FEET = ("ShoeL", "SoleL")


def glove_shell(name, surf, t0=.03, t1=.27, clear=.022, thick=.035, steps=6, count=20, flare=0.0):
    rings = []
    for i in range(steps):
        t = t0 + (t1 - t0) * i / (steps - 1)
        r = fit(H, HANDS, HAND, t, count, clear, band=.03)
        if i == 0 and flare:
            r = r.grow(flare)
        rings.append(r)
    return loft(name, rings, thick, surf)


def shoe_shell(name, surf, t0=-.01, t1=.37, clear=.02, thick=.03, steps=7, count=22, top=None):
    rings = []
    for i in range(steps):
        t = t0 + (t1 - t0) * i / (steps - 1)
        rings.append(fit(H, FEET, SHOE, t, count, clear, band=.04))
    return loft(name, rings, thick, surf)


def shaft_shell(name, surf, z0=.12, z1=.31, clear=.022, thick=.03, steps=4, count=20, flare=0.0):
    rings = []
    for i in range(steps):
        z = z0 + (z1 - z0) * i / (steps - 1)
        r = fit(H, LEG, SHIN, z, count, clear, band=.03)
        if i == steps - 1 and flare:
            r = r.grow(flare)
        rings.append(r)
    return loft(name, rings, thick, surf)


def sole(name, surf, z0=-.012, z1=.035, clear=.03):
    r = fit(H, FEET, IDENT, .02, 24, clear, band=.025)
    return slab(name, r, z0, z1, surf)


def torso_rings(zs, clear=.035, count=32, arc=None, top_shrink=None):
    rings = [fit(H, TORSO, IDENT, z, count, clear, band=.05, center=(0, .03), arc=arc) for z in zs]
    if top_shrink:
        z, k = top_shrink
        last = rings[-1]
        rings.append(Ring([Vector((last.center.x + (p.x - last.center.x) * k, last.center.y + (p.y - last.center.y) * k, z))
                           for p in last.pts], Vector((last.center.x, last.center.y, z))))
    return rings


def belt_rings(z0=.47, z1=.57, clear=.022, count=32):
    names = ("Hoodie", "Pocket", "JeansL", "JeansR")
    return [fit(H, names, IDENT, z, count, clear, band=.03, center=(0, .015)) for z in (z0, (z0 + z1) / 2, z1)]


def head_rings(zs, clear=.03, count=32, arc=None):
    return [fit(H, HEAD, IDENT, z, count, clear, band=.04, center=(0, 0), arc=arc) for z in zs]


def dome(rings, heights):
    """Close a helmet upward: extra rings shrinking to the crown."""
    last = rings[-1]
    out = list(rings)
    for z, k in heights:
        out.append(Ring([Vector((p.x * k, p.y * k, z)) for p in last.pts], Vector((0, 0, z))))
    return out


def front_point(ring, angle=270):
    """Ring point closest to the given heading (270 = front)."""
    a = math.radians(angle)
    d = Vector((math.cos(a), math.sin(a), 0))
    return max(ring.pts, key=lambda p: (p - ring.center).normalized().dot(d))


def on_surface(ring, angle, out=0.0):
    p = front_point(ring, angle)
    return p + (p - ring.center).normalized() * out


def facing(p, ring, up=UP):
    """Plane matrix at p facing away from the ring centre."""
    n = (p - ring.center)
    n.z = 0
    return plane_matrix(p, n.normalized(), up)


def starburst(name, m, r, surf, spokes=8, depth=.012):
    pts = []
    for i in range(spokes * 2):
        a = math.pi * i / spokes
        rr = r if i % 2 == 0 else r * .38
        pts.append((rr * math.cos(a), rr * math.sin(a)))
    return prism(name, pts, depth, surf, m, bevel=.002)


def chevron(name, m, w, h, t, surf, depth=.02):
    pts = [(-w, 0), (0, h), (w, 0), (w, -t), (0, h - t * 1.2), (-w, -t)]
    return prism(name, pts, depth, surf, m, bevel=.002)

# ================================================================ Geister-Pilot


def afk_farmer():
    """Ghost bow on a bot: violet wisp limbs, a macro console that clicks the string."""
    part("main")
    c = LH
    for s in (1, -1):
        pts = [c + Vector((-.03, 0, s * z)) + Vector((x, 0, 0)) for x, z in
               ((0, .05), (-.08, .2), (-.12, .36), (-.08, .52), (.02, .63), (.07, .66))]
        tube("Ghost limb", pts, .035, GHOST, seg=10, radii=[.042, .04, .034, .027, .02, .016])
        torus("Wisp curl", c + Vector((.07, 0, s * .69)), .035, .011, GHOSTLIGHT, normal=(0, 1, 0), arc=(0, 250) if s > 0 else (110, 360))
        sphere("Ghost wisp", c + Vector((-.17, 0, s * .32)), (.03, .03, .05), GHOSTLIGHT)
    cyl("String", c + Vector((.07, 0, -.66)), c + Vector((.07, 0, .66)), .006, PEARL, seg=6)
    box("Riser grip", c + Vector((-.03, 0, 0)), (.07, .07, .2), GHOSTDARK, bevel=.012)
    con = c + Vector((-.05, -.085, .02))
    box("Macro console", con, (.13, .06, .16), GHOSTDARK, bevel=.012)
    box("Console screen", con + Vector((0, -.032, .025)), (.1, .008, .07), LED, bevel=.002)
    text("AFK", "AFK", plane_matrix(con + Vector((0, -.038, .025)), FRONT), .045, .006, GHOSTDARK)
    sphere("Status LED", con + Vector((.04, -.03, -.05)), (.012, .012, .012), LED)
    cyl("Clicker arm", con + Vector((.05, 0, -.04)), c + Vector((.07, -.01, -.04)), .012, PEARL, seg=8)
    box("Clicker tip", c + Vector((.06, -.01, -.04)), (.03, .03, .03), GHOSTLIGHT)
    for i, z in enumerate((-.09, 0, .09)):
        sphere("Bot pip", c + Vector((-.065, -.01, z * .6 - .1)), (.014, .014, .014), LED if i == 2 else PEARL)


def boosted_account():
    """E-sports jersey vest with a ranked shield badge, wings and a #1 on the back."""
    part("main")
    rings = torso_rings((.66, .82, .98, 1.12, 1.23), clear=.03)
    loft("Jersey vest", rings, .035, GHOSTDARK, bevel=.006)
    collar = rings[-1].grow(.012).moved((0, 0, .015))
    loft("Rank collar", [rings[-1].grow(.008), collar], .03, GHOST)
    hem = rings[0].grow(.01)
    loft("Jersey hem", [hem, hem.moved((0, 0, .05))], .03, GHOST)
    mid = rings[2]
    p = on_surface(mid, 270, .015)
    m = facing(p, mid)
    prism("Rank shield", [(-.13, .1), (.13, .1), (.13, -.03), (0, -.16), (-.13, -.03)], .03, GHOST, m, bevel=.008)
    for i in range(3):
        chevron("Rank chevron", m @ Matrix.Translation((0, .045 - i * .06, .02)), .09, .05, .022, GHOSTLIGHT)
    for s in (1, -1):
        wing = [(s * .13, .08), (s * .30, .15), (s * .26, .07), (s * .31, .03), (s * .22, .0), (s * .25, -.05), (s * .13, -.02)]
        prism("Rank wing", wing if s > 0 else list(reversed(wing)), .02, PEARL, m @ Matrix.Translation((0, 0, .005)), bevel=.004)
    for s in (1, -1):
        sh = on_surface(rings[-1], 90 - s * 90, .0)
        sphere("Shoulder pad", sh + Vector((0, 0, .03)), (.11, .13, .06), GHOST)
        prism("Shoulder star", [(.05 * math.cos(math.pi * i / 5 + math.pi / 2) * (1 if i % 2 == 0 else .45),
                                 .05 * math.sin(math.pi * i / 5 + math.pi / 2) * (1 if i % 2 == 0 else .45)) for i in range(10)],
              .015, GHOSTLIGHT, plane_matrix(sh + Vector((0, 0, .09)), UP, (0, -1, 0)))
    back = on_surface(rings[2], 90, .012)
    text("Back number", "#1", facing(back, rings[2]), .2, .02, GHOSTLIGHT)
    for s in (1, -1):
        arrow_at = on_surface(rings[1], 90 - s * 90, .01)
        chevron("Boost arrow", facing(arrow_at, rings[1]), .05, .05, .02, LED)


def pilot_visor():
    """Ghost pilot's flight helmet: wraparound violet visor, headset cups, antenna, wisp tail."""
    part("main")
    rings = head_rings((1.84, 1.95, 2.06, 2.12), clear=.03)
    shell = dome(rings, ((2.17, .82), (2.2, .55), (2.215, .2)))
    loft("Flight shell", shell, .04, GHOST, smooth_angle=70)
    skirt = head_rings((1.58, 1.7, 1.84), clear=.035, arc=(-40, 220))
    loft("Neck guard", skirt, .035, GHOSTDARK)
    vis = head_rings((1.80, 1.86, 1.92), clear=.05, arc=(205, 335))
    loft("Visor glass", vis, .025, GHOSTLIGHT, smooth_angle=70)
    for s in (1, -1):
        ear = Vector((s * .43, 0, 1.69))
        cyl("Headset cup", ear - Vector((s * .03, 0, 0)), ear + Vector((s * .05, 0, 0)), .1, GHOSTDARK, seg=18, bevel=.01)
        cyl("Cup ring", ear + Vector((s * .04, 0, 0)), ear + Vector((s * .065, 0, 0)), .06, GHOSTLIGHT, seg=18)
    tube("Mic boom", [Vector((-.46, -.02, 1.66)), Vector((-.44, -.22, 1.6)), Vector((-.3, -.38, 1.56))], .013, PEARL)
    sphere("Mic", Vector((-.27, -.4, 1.56)), (.035, .035, .035), GHOSTDARK)
    cyl("Antenna", Vector((.18, .1, 2.15)), Vector((.26, .18, 2.42)), .01, PEARL, seg=6)
    sphere("Antenna bead", Vector((.265, .185, 2.44)), (.03, .03, .03), LED)
    tube("Wisp tail", [Vector((0, .36, 2.0)), Vector((0, .5, 1.95)), Vector((.05, .6, 1.82)), Vector((.12, .6, 1.72))], .05, GHOSTLIGHT,
         radii=[.07, .055, .035, .012])


def macro_gloves():
    """Fingerless gamer gloves with a macro keypad on the back and a coiled cable."""
    def build():
        glove_shell("Glove", GHOSTDARK, t0=.0, t1=.22, steps=5, flare=.02)
        cuff = fit(H, HANDS, HAND, .02, 20, .045, band=.03)
        loft("Cuff band", [cuff, cuff.moved((.04, 0, 0))], .03, GHOST)
        top = HAND @ Vector((0, 0, .15))
        base = Vector((top.x, top.y, 1.25))
        box("Keypad", base, (.13, .15, .025), GHOST, bevel=.006)
        for i, (dx, dy) in enumerate(((-.03, -.035), (.03, -.035), (-.03, .035), (.03, .035))):
            box("Macro key", base + Vector((dx, dy, .025)), (.045, .045, .03), LED if i == 0 else PEARL, bevel=.007)
        tube("Macro cable", [base + Vector((-.07, 0, 0)), Vector((top.x - .12, .07, 1.24)), Vector((top.x - .16, .02, 1.22)),
                             Vector((top.x - .2, -.04, 1.23))], .011, PEARL)
    side_glove(build)


def alt_tab_treads():
    """Ghost sneakers: ALT and TAB keycaps on the strap, afterimage fins at the heel."""
    def build():
        part("shoe.l")
        shoe_shell("Sneaker", PEARL, t1=.36)
        sole("Tread sole", GHOSTDARK)
        top = Vector((.17, -.09, .15))
        box("Key strap", top + Vector((0, .02, -.02)), (.2, .07, .03), GHOST, bevel=.01, rot=(-25, 0, 0))
        for k, (label, dx) in enumerate((("ALT", -.045), ("TAB", .045))):
            at = top + Vector((dx, .0, .01))
            box("Keycap", at, (.075, .05, .04), GHOSTDARK, bevel=.008, rot=(-25, 0, 0))
            text(label, label, plane_matrix(at + Vector((0, -.01, .022)), Vector((0, -.42, .9)), (0, -1, 0)), .025, .004, LED)
        for i in range(3):
            sphere("Afterimage", Vector((.17, .13 + i * .055, .08 + i * .015)), (.075 - i * .015, .03, .05 - i * .008), GHOSTLIGHT)
        part("shaft.l")
        shaft_shell("Sock cuff", GHOST, z0=.12, z1=.27, flare=.015)
        torus("Cuff ring", Vector((.16, 0, .27)), .13, .014, GHOSTLIGHT)
    side_boot(build)

# ================================================================ Musk


def mars_ping():
    """Rocket-hafted axe: Starship body, grid fins, a steel crescent and Mars on the back."""
    part("main")
    c = RH
    cyl("Rocket body", c + Vector((0, 0, -.2)), c + Vector((0, 0, .78)), .045, STEEL, seg=18)
    for z in (-.05, .15, .55):
        cyl("Body band", c + Vector((0, 0, z)), c + Vector((0, 0, z + .03)), .048, BLACK, seg=18)
    cyl("Nose cone", c + Vector((0, 0, .78)), c + Vector((0, 0, .95)), .045, STEEL, r2=.004, seg=18)
    cyl("Engine bell", c + Vector((0, 0, -.2)), c + Vector((0, 0, -.28)), .03, GUN, r2=.05, seg=16)
    cyl("Exhaust", c + Vector((0, 0, -.28)), c + Vector((0, 0, -.42)), .04, FLAME, r2=.005, seg=12)
    for a in range(4):
        d = Vector((math.cos(a * math.pi / 2 + .78), math.sin(a * math.pi / 2 + .78), 0))
        box("Grid fin", c + d * .075 + Vector((0, 0, -.13)), (.06, .01, .08), GUN, rot=(0, 0, math.degrees(a * math.pi / 2 + .78)))
    head = c + Vector((0, 0, .6))
    blade = [(0, .1), (-.12, .16), (-.25, .2), (-.33, .1), (-.35, -.05), (-.3, -.17), (-.22, -.2), (-.12, -.13), (0, -.08)]
    prism("Crescent blade", blade, .03, STEEL, plane_matrix(head + Vector((-.03, 0, 0)), FRONT), bevel=.006, taper=.98)
    prism("Blade edge", [(x * 1.04 - .01, y * 1.04) for x, y in blade[2:7]] + [(-.25, -.05)], .012, SIGNAL,
          plane_matrix(head + Vector((-.03, 0, 0)), FRONT), bevel=.002)
    sphere("Mars", head + Vector((.1, 0, .0)), (.085, .085, .085), MARS)
    sphere("Crater", head + Vector((.13, -.06, .03)), (.025, .015, .025), GUN)
    for k in (1, 2):
        torus("Ping wave", head + Vector((.1 + .05 * k, 0, 0)), .06 * k + .04, .008, SIGNAL, normal=(0, 1, 0), arc=(-50, 50))


def cybertruck_plating():
    """Faceted stainless cuirass with an armoured-glass window, a light bar and wedge pauldrons."""
    part("main")
    rings = torso_rings((.66, .86, 1.04, 1.2, 1.27), clear=.045, count=8)
    loft("Stainless shell", rings, .04, STEEL, smooth_angle=10)
    mid = rings[2]
    p = on_surface(mid, 270, .01)
    m = facing(p, mid)
    win = [(-.2, .12), (.2, .12), (.15, -.1), (-.15, -.1)]
    prism("Armour glass", win, .02, BLACK, m, bevel=.004)
    for (x0, y0), (x1, y1) in (((-.05, .02), (.12, .1)), ((-.05, .02), (-.16, -.06)), ((-.05, .02), (.08, -.09)), ((-.05, .02), (-.14, .1))):
        a, b = m @ Vector((x0, y0, .014)), m @ Vector((x1, y1, .014))
        cyl("Glass crack", a, b, .005, WHITE, seg=5)
    top = rings[3]
    bar = facing(on_surface(top, 270, .015), top)
    prism("Light bar", [(-.3, .012), (.3, .012), (.3, -.012), (-.3, -.012)], .02, SIGNAL, bar, bevel=.004)
    for s in (1, -1):
        sh = on_surface(rings[-1], 90 - s * 90)
        wedge = [(0, 0), (.24, 0), (.2, .1), (.02, .14)]
        prism("Wedge pauldron", wedge if s > 0 else [(-x, y) for x, y in reversed(wedge)], .3, STEEL,
              plane_matrix(sh + Vector((-s * .08, 0, -.04)), (0, 1, 0), UP), bevel=.004)
    tail = facing(on_surface(rings[1], 90, .01), rings[1])
    prism("Tonneau plate", [(-.22, .14), (.22, .14), (.2, -.1), (-.2, -.1)], .02, GUN, tail, bevel=.004)
    text("Tailgate", "X", tail @ Matrix.Translation((0, .02, .012)), .14, .008, SIGNAL)


def timeline_crown():
    """Steel circlet of launch-tower spires around a clock that is always late."""
    part("main")
    band = head_rings((1.86, 1.94), clear=.035)
    loft("Crown band", band, .03, STEEL, bevel=.004)
    for i in (0, 1, 2, 4, 5, 6):
        a = 270 + (i - 3) * 30
        p = on_surface(band[1], a, .0)
        h = .11 + .02 * (i % 2)
        cyl("Rocket spire", p, p + Vector((0, 0, h)), .022, WHITE, seg=10)
        cyl("Spire tip", p + Vector((0, 0, h)), p + Vector((0, 0, h + .05)), .022, BLACK, r2=.002, seg=10)
        cyl("Spire flame", p - Vector((0, 0, .005)), p - Vector((0, 0, .03)), .014, FLAME, r2=.002, seg=8)
    f = on_surface(band[1], 270, .02)
    m = facing(f + Vector((0, 0, .08)), band[1])
    cyl("Clock bezel", m @ Vector((0, 0, -.01)), m @ Vector((0, 0, .02)), .085, STEEL, seg=24)
    cyl("Clock face", m @ Vector((0, 0, .02)), m @ Vector((0, 0, .026)), .072, WHITE, seg=24)
    cyl("Hour hand", m @ Vector((0, 0, .028)), m @ Vector((-.035, .03, .028)), .007, BLACK, seg=5)
    cyl("Minute hand", m @ Vector((0, 0, .03)), m @ Vector((.0, .06, .03)), .006, SIGNAL, seg=5)
    for k in range(12):
        a = k * math.pi / 6
        sphere("Tick", m @ Vector((.06 * math.cos(a), .06 * math.sin(a), .027)), (.006, .006, .004), BLACK)
    text("X sigil", "X", m @ Matrix.Translation((0, .13, 0)), .09, .02, SIGNAL)


def fsd_beta_boots():
    """White self-driving boots: red sensor strip, toe and side cameras, a heel wheel."""
    def build():
        part("shoe.l")
        shoe_shell("Boot shell", WHITE, t1=.37)
        sole("Tyre sole", BLACK)
        for t, ang in ((.36, 270), (.2, 0), (.2, 180)):
            r = fit(H, FEET, SHOE, t, 22, .03, band=.04)
            p = on_surface(r, ang if t < .3 else 90, 0)
            if t > .3:
                p = SHOE @ Vector((0, 0, .39))
                n = FRONT
            else:
                n = (p - r.center).normalized()
            cyl("Camera", p - n * .01, p + n * .02, .022, BLACK, seg=12)
            cyl("Lens", p + n * .02, p + n * .026, .014, GLASS, seg=12)
        strip = fit(H, FEET, IDENT, .075, 24, .035, band=.03)
        loft("Sensor strip", [strip, strip.moved((0, 0, .018))], .01, SIGNAL)
        cyl("Heel wheel", Vector((.13, .15, .035)), Vector((.21, .15, .035)), .04, BLACK, seg=16)
        cyl("Hub", Vector((.21, .15, .035)), Vector((.215, .15, .035)), .02, STEEL, seg=12)
        part("shaft.l")
        shaft_shell("Boot shaft", WHITE, z0=.11, z1=.31, flare=.01)
        top = fit(H, LEG, SHIN, .31, 20, .045, band=.03)
        loft("Beta ring", [top, top.moved((0, 0, .025))], .015, SIGNAL)
        f = on_surface(fit(H, LEG, SHIN, .22, 20, .05, band=.03), 270)
        text("Beta", "BETA", plane_matrix(f, FRONT), .04, .006, BLACK)
    side_boot(build)


def hyperloop_belt():
    """Gunmetal belt wrapped by a glass vacuum tube with a red pod inside."""
    part("belt")
    rings = belt_rings()
    loft("Belt band", rings, .03, GUN)
    tube_ring = rings[1].grow(.035)
    tube("Vacuum tube", tube_ring.pts, .03, GLASS, closed=True, seg=12)
    for ang in (0, 90, 180):
        p = on_surface(rings[1], ang, .02)
        box("Tube clamp", p, (.05, .05, .08), STEEL, rot=(0, 0, ang))
    pod_at = on_surface(tube_ring, 300)
    cyl("Pod", pod_at + Vector((-.05, .03, 0)), pod_at + Vector((.06, -.03, 0)), .02, SIGNAL, seg=12)
    f = on_surface(rings[1], 270, .02)
    m = facing(f, rings[1])
    prism("Loop buckle", [(-.07, .05), (.07, .05), (.07, -.05), (-.07, -.05)], .03, STEEL, m, bevel=.01)
    torus("Loop mark", m @ Vector((0, 0, .02)), .03, .008, SIGNAL, normal=m.to_3x3() @ Vector((0, 0, 1)))

# ================================================================ RAM Altman


def compute_censer():
    """A graphics card swung as a censer: three fans, copper heatsink, green compute smoke."""
    part("main")
    c = RH
    top = c + Vector((0, 0, -.05))
    body = c + Vector((0, 0, -.42))
    for s in (1, -1):
        tube("Censer chain", [top, top + Vector((s * .08, 0, -.15)), body + Vector((s * .13, 0, .1))], .009, COPPER, seg=6)
    torus("Chain ring", top, .03, .008, COPPER, normal=(0, 1, 0))
    box("GPU shroud", body, (.32, .13, .17), CHIP, bevel=.015)
    box("Backplate", body + Vector((0, .07, 0)), (.3, .015, .15), COPPER, bevel=.004)
    for i in (-1, 0, 1):
        f = body + Vector((i * .1, -.07, 0))
        torus("Fan ring", f, .04, .008, PCB, normal=(0, -1, 0))
        for b in range(5):
            a = b * 2 * math.pi / 5
            box("Fan blade", f + Vector((.022 * math.cos(a), -.003, .022 * math.sin(a))), (.03, .006, .012), GREENGLOW,
                rot=(0, -math.degrees(a) - 30, 0))
        cyl("Fan hub", f, f + Vector((0, -.01, 0)), .012, CHIP, seg=10)
    for i in range(6):
        box("Heatsink fin", body + Vector((-.13 + i * .052, 0, .1)), (.012, .1, .05), COPPER, bevel=.002)
    box("PCIe edge", body + Vector((0, 0, -.1)), (.2, .02, .03), GOLD, bevel=.002)
    for k, (dx, dz, r) in enumerate(((.05, -.2, .05), (-.04, -.28, .04), (.02, -.35, .03))):
        sphere("Compute smoke", body + Vector((dx, 0, dz)), (r, r, r), GREENGLOW)


def memory_leak_vest():
    """PCB vest with RAM sticks as ribs and glowing leak drops along the hem."""
    part("main")
    rings = torso_rings((.66, .82, .98, 1.12, 1.24), clear=.03)
    loft("PCB vest", rings, .035, PCB)
    mid = rings[2]
    for i, ang in enumerate((246, 258, 270, 282, 294)):
        p = on_surface(mid, ang, .015)
        m = facing(p, mid)
        prism("RAM stick", [(-.025, .14), (.025, .14), (.025, -.12), (-.025, -.12)], .02, CHIP, m, bevel=.003)
        prism("Gold contacts", [(-.027, -.1), (.027, -.1), (.027, -.13), (-.027, -.13)], .024, GOLD, m, bevel=.002)
        for k in range(3):
            box("RAM chip", m @ Vector((0, .1 - k * .07, .012)), (.035, .045, .01), GUN)
    for a in range(0, 360, 30):
        p = on_surface(rings[0], a, .01)
        L = .06 + .04 * ((a // 30) % 3)
        sphere("Leak drop", p + Vector((0, 0, -L)), (.022, .022, .03), GREENGLOW)
        cyl("Leak trail", p, p + Vector((0, 0, -L + .02)), .01, GREENGLOW, r2=.016, seg=8)
    for ang in (60, 120, 300, 240):
        p = on_surface(rings[3], ang, .01)
        m = facing(p, rings[3])
        prism("Trace pad", [(-.04, .04), (.04, .04), (.04, -.04), (-.04, -.04)], .012, COPPER, m, bevel=.003)


def agi_soon_helm():
    """White dome helm: a loading ring and orb on top, a progress-bar visor stuck at 90%."""
    part("main")
    rings = head_rings((1.8, 1.92, 2.04, 2.12), clear=.036)
    loft("Clean shell", dome(rings, ((2.17, .8), (2.2, .5), (2.215, .15))), .04, WHITE, smooth_angle=70)
    skirt = head_rings((1.6, 1.72, 1.8), clear=.035, arc=(-35, 215))
    loft("Side guard", skirt, .03, WHITE)
    bar = head_rings((1.86, 1.91), clear=.055, arc=(215, 325))
    loft("Progress track", bar, .02, CHIP)
    fill = [Ring(r.pts[:15], r.center) for r in head_rings((1.872, 1.898), clear=.06, arc=(218, 310))]
    loft("Progress fill", fill, .012, CYAN, closed=False)
    torus("Loading ring", Vector((0, 0, 2.33)), .11, .018, CYAN, normal=FRONT, arc=(-200, 70))
    sphere("Orb", Vector((0, 0, 2.33)), (.06, .06, .06), CHROME)
    cyl("Orb stem", Vector((0, 0, 2.2)), Vector((0, 0, 2.28)), .015, WHITE, seg=8)
    f = on_surface(head_rings((2.0,), clear=.03)[0], 270, .015)
    text("AGI", "AGI", plane_matrix(f, FRONT, (0, .25, 1)), .07, .012, CHIP)


def scarcity_sash():
    """Black sash loaded with hoarded GPUs, locked with a copper padlock."""
    part("belt")
    rings = belt_rings(.47, .56)
    loft("Sash", rings, .03, CHIP)
    mid = rings[1]
    for ang in (205, 235, 305, 335, 25, 155):
        p = on_surface(mid, ang, .03)
        m = facing(p, mid)
        prism("Hoarded GPU", [(-.06, .045), (.06, .045), (.06, -.045), (-.06, -.045)], .05, CHIP, m, bevel=.006)
        torus("GPU fan", m @ Vector((-.025, 0, .027)), .02, .005, PCB, normal=m.to_3x3() @ Vector((0, 0, 1)))
        torus("GPU fan", m @ Vector((.025, 0, .027)), .02, .005, PCB, normal=m.to_3x3() @ Vector((0, 0, 1)))
        prism("PCB edge", [(-.062, -.04), (.062, -.04), (.062, -.055), (-.062, -.055)], .052, PCB, m, bevel=.002)
    f = on_surface(mid, 270, .03)
    m = facing(f, mid)
    prism("Padlock body", [(-.05, .02), (.05, .02), (.05, -.07), (-.05, -.07)], .04, COPPER, m, bevel=.01)
    torus("Padlock shackle", m @ Vector((0, .03, .0)), .035, .01, CHROME, normal=m.to_3x3() @ Vector((0, 0, 1)), arc=(0, 180))
    sphere("Keyhole", m @ Vector((0, -.025, .022)), (.01, .01, .004), CHIP)


def orb_scanner_grips():
    """White grips with a chrome iris-scanning orb on the back of each hand."""
    def build():
        glove_shell("Grip shell", WHITE, t0=.0, t1=.29, steps=6, flare=.015)
        cuff = fit(H, HANDS, HAND, .01, 20, .05, band=.03)
        loft("Copper cuff", [cuff, cuff.moved((.035, 0, 0))], .03, COPPER)
        top = HAND @ Vector((0, 0, .16))
        orb = Vector((top.x, top.y, 1.3))
        sphere("Scanner orb", orb, (.07, .07, .07), CHROME)
        torus("Orb rim", orb, .07, .01, CHIP, normal=(0, -1, 0))
        cyl("Iris", orb + Vector((0, -.06, 0)), orb + Vector((0, -.072, 0)), .035, CHIP, seg=16)
        cyl("Pupil", orb + Vector((0, -.072, 0)), orb + Vector((0, -.078, 0)), .018, CYAN, seg=16)
        box("Orb mount", Vector((top.x, top.y, 1.245)), (.09, .09, .03), COPPER, bevel=.006)
    side_glove(build)

# ================================================================ Maude


def constitution_lantern():
    """Hexagonal clay lantern; inside the glass glows a rolled-up constitution."""
    part("main")
    c = RH
    top = c + Vector((0, 0, -.03))
    torus("Lantern bail", top + Vector((0, 0, -.04)), .06, .01, GOLD, normal=(0, 1, 0), arc=(0, 180))
    body = c + Vector((0, 0, -.36))
    cyl("Roof", body + Vector((0, 0, .13)), body + Vector((0, 0, .25)), .14, CLAY, r2=.03, seg=6)
    cyl("Finial", body + Vector((0, 0, .25)), body + Vector((0, 0, .3)), .02, GOLD, seg=8)
    starburst("Maude mark", plane_matrix(body + Vector((0, 0, .34)), FRONT), .05, GOLD)
    cyl("Glass", body + Vector((0, 0, -.12)), body + Vector((0, 0, .13)), .1, WARM, seg=6)
    for k in range(6):
        a = k * math.pi / 3
        p = body + Vector((.11 * math.cos(a), .11 * math.sin(a), 0))
        cyl("Post", p + Vector((0, 0, -.13)), p + Vector((0, 0, .14)), .012, GOLD, seg=6)
    cyl("Base", body + Vector((0, 0, -.17)), body + Vector((0, 0, -.12)), .13, CLAY, seg=6)
    cyl("Foot", body + Vector((0, 0, -.2)), body + Vector((0, 0, -.17)), .09, UMBER, seg=6)
    cyl("Scroll", body + Vector((-.06, -.07, 0)), body + Vector((.06, -.07, .0)), .03, CREAM, seg=12)
    for s in (1, -1):
        cyl("Scroll knob", body + Vector((s * .06, -.07, 0)), body + Vector((s * .08, -.07, 0)), .018, GOLD, seg=8)


def rlhf_robe():
    """Cream robe with a clay tabard: thumbs up on the front, thumbs down on the back."""
    part("main")
    rings = torso_rings((.62, .8, .98, 1.12, 1.24), clear=.03)
    loft("Robe", rings, .035, CREAM)
    for ang, sign, thumb_up in ((270, -1, True), (90, 1, False)):
        # Hang the tabard in front of the robe's widest point so the hem never pokes through.
        ys = [front_point(r, ang).y for r in rings]
        y = (min(ys) if sign < 0 else max(ys)) + sign * .022
        top_z = rings[3].center.z
        m = plane_matrix(Vector((0, y, top_z)), Vector((0, sign, 0)), UP)
        length = top_z - .40
        prism("Tabard", [(-.15, .03), (.15, .03), (.14, -length), (0, -length - .06), (-.14, -length)], .02, CLAY, m, bevel=.004)
        mm = m @ Matrix.Translation((0, -.31, .014)) @ Matrix.Diagonal((1.7, 1.7, 1, 1))
        if not thumb_up:
            mm = mm @ Matrix.Rotation(math.pi, 4, "Z")
        prism("Thumb fist", [(-.06, -.05), (.05, -.05), (.06, .02), (-.06, .02)], .02, CREAM, mm, bevel=.006)
        prism("Thumb", [(-.04, .02), (-.01, .02), (0, .1), (-.03, .11)], .02, CREAM, mm, bevel=.006)
        starburst("Robe star", m @ Matrix.Translation((0, -.04, .014)), .045, GOLD)
    mantle = [rings[3].grow(.03).moved((0, 0, -.02)), rings[4].grow(.02), rings[4].grow(-.01).moved((0, 0, .03))]
    loft("Clay mantle", mantle, .03, CLAY)
    for s in (1, -1):
        p = on_surface(rings[4], 270 + s * 35, .025)
        starburst("Mantle clasp", facing(p, rings[4]), .035, GOLD)


def refusal_circlet():
    """Clay circlet with a glowing prohibition sign and a halo that says no."""
    part("main")
    band = head_rings((1.88, 1.95), clear=.035)
    loft("Circlet", band, .025, CLAY, bevel=.004)
    f = on_surface(band[1], 270, .02)
    m = facing(f + Vector((0, 0, .06)), band[1])
    n = m.to_3x3() @ Vector((0, 0, 1))
    cyl("Sign disc", m @ Vector((0, 0, -.01)), m @ Vector((0, 0, .01)), .075, CREAM, seg=24)
    torus("No ring", m @ Vector((0, 0, .015)), .06, .013, SIGNAL, normal=n)
    cyl("No bar", m @ Vector((-.045, .045, .015)), m @ Vector((.045, -.045, .015)), .012, SIGNAL, seg=8)
    for s in (1, -1):
        p = on_surface(band[1], 270 + s * 55, .01)
        starburst("Side star", facing(p, band[1]), .035, GOLD)
    torus("Halo", Vector((0, .04, 2.32)), .26, .018, WARM)


def scaling_gauntlets():
    """Heavy gauntlets whose back plates grow like a scaling law, with a limiter dial."""
    def build():
        glove_shell("Gauntlet", CREAM, t0=.0, t1=.29, steps=6, flare=.035, thick=.04)
        for i in range(4):
            t = .07 + i * .055
            w = .06 + .025 * i
            top = HAND @ Vector((0, 0, t))
            box("Scale plate", Vector((top.x, top.y, 1.25 + .006 * i)), (.06, .1 + .04 * i, .025), CLAY, bevel=.01, rot=(0, -12, 0))
        dial_at = HAND @ Vector((0, 0, .02))
        cyl("Limiter dial", Vector((dial_at.x, -.15, 1.13)), Vector((dial_at.x, -.19, 1.13)), .045, GOLD, seg=16)
        cyl("Dial cap", Vector((dial_at.x, -.19, 1.13)), Vector((dial_at.x, -.2, 1.13)), .03, UMBER, seg=16)
        box("Dial needle", Vector((dial_at.x, -.205, 1.145)), (.008, .004, .03), SIGNAL)
    side_glove(build)


def slow_down_sabatons():
    """Iron sabatons with layered toe plates, heavy heel weights and a speed-limit plate."""
    def build():
        part("shoe.l")
        shoe_shell("Sabaton", IRON, t1=.38, clear=.025, thick=.035)
        sole("Brake sole", UMBER, z1=.045)
        for i in range(3):
            t = .26 + i * .045
            r = fit(H, FEET, SHOE, t, 22, .045 + .004 * i, band=.04, arc=(-20, 200))
            loft("Toe lame", [r, r.moved((0, -.025, 0))], .02, CLAY)
        box("Heel weight", Vector((.17, .14, .06)), (.16, .05, .09), IRON, bevel=.012)
        part("shaft.l")
        shaft_shell("Greave", IRON, z0=.11, z1=.31, flare=.02, thick=.035)
        f = on_surface(fit(H, LEG, SHIN, .22, 20, .06, band=.03), 270)
        m = plane_matrix(f, FRONT)
        cyl("Limit plate", m @ Vector((0, 0, -.005)), m @ Vector((0, 0, .012)), .06, CREAM, seg=24)
        torus("Limit ring", m @ Vector((0, 0, .012)), .05, .01, SIGNAL, normal=FRONT)
        text("Limit", "10", m @ Matrix.Translation((0, 0, .015)), .05, .006, UMBER)
    side_boot(build)

# ================================================================ Jensen


def keynote_blade():
    """Black blade with an NV-green edge, a GPU die as guard and a clicker for a pommel."""
    part("main")
    c = RH
    m = plane_matrix(c, FRONT)
    edge = [(-.06, .2), (.06, .2), (.055, .82), (0, .96), (-.055, .82)]
    prism("Glow edge", edge, .014, NV, m, bevel=.002)
    core = [(-.045, .2), (.045, .2), (.04, .8), (0, .9), (-.04, .8)]
    prism("Blade core", core, .03, DARKSTEEL, m, bevel=.004, taper=.96)
    box("Guard die", c + Vector((0, 0, .18)), (.13, .06, .07), CHIP, bevel=.008)
    box("Die core", c + Vector((0, -.032, .18)), (.06, .006, .04), NV, bevel=.002)
    for s in (1, -1):
        box("Crossbar", c + Vector((s * .12, 0, .18)), (.12, .04, .035), DARKSTEEL, bevel=.008)
    cyl("Leather grip", c + Vector((0, 0, -.12)), c + Vector((0, 0, .15)), .03, LEATHER, seg=12)
    for z in (-.05, .03, .1):
        torus("Grip wrap", c + Vector((0, 0, z)), .031, .006, DARKSTEEL)
    box("Clicker pommel", c + Vector((0, 0, -.17)), (.06, .05, .09), DARKSTEEL, bevel=.018)
    sphere("Laser dot", c + Vector((0, -.027, -.15)), (.012, .006, .012), SIGNAL)
    box("Clicker key", c + Vector((0, -.027, -.19)), (.03, .006, .012), NV)


def leather_jacket():
    """The jacket: open-front black leather, popped collar, lapels and a chrome zip."""
    part("main")
    rings = torso_rings((.62, .8, .98, 1.12, 1.25), clear=.03, arc=(-75, 255))
    loft("Leather jacket", rings, .035, LEATHER, closed=False)
    hi = rings[-1]
    collar = Ring([p + (p - hi.center).normalized() * .02 + Vector((0, 0, .1)) for p in hi.pts], hi.center + Vector((0, 0, .1)))
    loft("Popped collar", [hi, collar], .03, LEATHER, closed=False)
    for idx, s in ((0, 1), (-1, -1)):
        tops = [r.pts[idx] for r in rings]
        for k in range(len(tops) - 1):
            a, b = tops[k], tops[k + 1]
            cyl("Zip", a + Vector((0, -.01, 0)), b + Vector((0, -.01, 0)), .008, CHROME, seg=6)
        p = rings[3].pts[idx + (2 * s if idx == 0 else -2)]
        m = plane_matrix(p + Vector((0, -.012, 0)), FRONT)
        prism("Lapel", [(0, .12), (s * .1, .05), (s * .06, -.12), (0, -.14)] if s > 0 else
              [(0, .12), (0, -.14), (s * .06, -.12), (s * .1, .05)], .015, LEATHER, m, bevel=.004)
    for s in (1, -1):
        sh = on_surface(rings[-1], 90 - s * 90)
        tube("Shoulder seam", [sh + Vector((0, -.15, -.02)), sh + Vector((0, 0, .02)), sh + Vector((0, .15, -.02))], .012, DARKSTEEL)
        p = on_surface(rings[1], 270 + s * 50, .01)
        m = facing(p, rings[1])
        prism("Pocket zip", [(-.06, .006), (.06, .006), (.06, -.006), (-.06, -.006)], .012, CHROME, m @ Matrix.Rotation(s * .5, 4, "Z"))
    back = on_surface(rings[2], 90, .01)
    m = facing(back, rings[2])
    prism("NV eye", [(-.1, 0), (-.05, .06), (.05, .07), (.12, 0), (.05, -.07), (-.05, -.06)], .015, NV, m, bevel=.004)
    cyl("NV pupil", m @ Vector((0, 0, .005)), m @ Vector((0, 0, .012)), .035, LEATHER, seg=16)


def cuda_moat_crown():
    """Black crown of green-lit towers around a glowing moat, with a lowered drawbridge."""
    part("main")
    band = head_rings((1.9, 1.97), clear=.035)
    loft("Crown wall", band, .03, LEATHER, bevel=.004)
    moat = band[0].grow(.05).moved((0, 0, -.01))
    tube("Moat", moat.pts, .022, NV, closed=True, seg=10)
    for i, a in enumerate(range(0, 360, 45)):
        p = on_surface(band[1], a, -.01)
        h = .14 if a == 270 else .1
        cyl("Tower", p, p + Vector((0, 0, h)), .045, DARKSTEEL, seg=10)
        for k in range(4):
            q = a * 0 + k * 90
            d = Vector((math.cos(math.radians(q)), math.sin(math.radians(q)), 0))
            box("Merlon", p + Vector((0, 0, h + .015)) + d * .035, (.025, .025, .03), DARKSTEEL)
        box("Arrow slit", p + Vector((0, 0, h * .6)) + (p - band[1].center).normalized() * .042, (.012, .012, .04), NV)
    f = on_surface(band[0], 270, .04)
    box("Drawbridge", f + Vector((0, -.04, -.02)), (.09, .08, .012), UMBER, rot=(-20, 0, 0))
    text("CUDA", "CUDA", plane_matrix(on_surface(band[1], 270, .015) + Vector((0, 0, -.035)), FRONT), .035, .006, NV)


def buy_more_belt():
    """Leather belt with a GPU-die buckle, price tags and a pouch of coins: the more you buy."""
    part("belt")
    rings = belt_rings(.47, .56)
    loft("Belt", rings, .03, LEATHER)
    mid = rings[1]
    f = on_surface(mid, 270, .02)
    m = facing(f, mid)
    prism("Die buckle", [(-.08, .06), (.08, .06), (.08, -.06), (-.08, -.06)], .03, CHROME, m, bevel=.01)
    prism("Die", [(-.045, .035), (.045, .035), (.045, -.035), (-.045, -.035)], .04, NV, m, bevel=.004)
    for ang in (230, 310):
        p = on_surface(mid, ang, .02)
        mm = facing(p, mid) @ Matrix.Translation((0, -.1, 0)) @ Matrix.Rotation(.2 if ang < 270 else -.2, 4, "Z")
        cyl("Tag string", facing(p, mid) @ Vector((0, 0, 0)), mm @ Vector((0, .05, 0)), .004, WHITE, seg=5)
        prism("Price tag", [(-.035, .05), (.035, .05), (.035, -.04), (-.035, -.04)], .008, WHITE, mm, bevel=.002)
        text("Price", "$", mm @ Matrix.Translation((0, 0, .006)), .05, .004, NV)
    p = on_surface(mid, 20, .04)
    m = facing(p, mid)
    sphere("Coin pouch", m @ Vector((0, -.06, .02)), (.08, .07, .08), LEATHER)
    for k in range(4):
        cyl("Coin", m @ Vector((-.03 + .02 * k, .0, .07 + .006 * k)), m @ Vector((-.03 + .02 * k, .0, .08 + .006 * k)),
            .025, GOLD, seg=14)
    p = on_surface(mid, 160, .03)
    sphere("Shopping bag", p + Vector((0, 0, -.06)), (.05, .07, .08), CASH)


def tensor_core_gauntlets():
    """Black gauntlets with a 3x3 grid of glowing tensor cores in a chrome frame."""
    def build():
        glove_shell("Gauntlet", LEATHER, t0=.0, t1=.29, steps=6, flare=.03, thick=.04)
        top = HAND @ Vector((0, 0, .16))
        base = Vector((top.x, top.y, 1.25))
        box("Core frame", base, (.15, .17, .025), CHROME, bevel=.006)
        for i in range(3):
            for j in range(3):
                box("Tensor core", base + Vector((-.045 + .045 * i, -.05 + .05 * j, .022)), (.035, .035, .025), NV, bevel=.004)
        for k in range(4):
            box("Knuckle trace", Vector(((HAND @ Vector((0, 0, .265))).x, -.06 + .04 * k, 1.24)), (.05, .012, .02), NV)
        cuff = fit(H, HANDS, HAND, .0, 20, .06, band=.03)
        loft("Chrome cuff", [cuff, cuff.moved((.03, 0, 0))], .02, CHROME)
    side_glove(build)


ITEMS = {
    "Unique_AfkFarmer": ("bow", afk_farmer, "ghost"),
    "Unique_BoostedAccount": ("armor", boosted_account, "ghost"),
    "Unique_PilotVisor": ("helmet", pilot_visor, "ghost"),
    "Unique_MacroGloves": ("gloves", macro_gloves, "ghost"),
    "Unique_AltTabTreads": ("boots", alt_tab_treads, "ghost"),
    "Unique_MarsPing": ("weapon", mars_ping, "musk"),
    "Unique_CybertruckPlating": ("armor", cybertruck_plating, "musk"),
    "Unique_TimelineCrown": ("helmet", timeline_crown, "musk"),
    "Unique_FsdBetaBoots": ("boots", fsd_beta_boots, "musk"),
    "Unique_HyperloopBelt": ("belt", hyperloop_belt, "musk"),
    "Unique_ComputeCenser": ("weapon", compute_censer, "altman"),
    "Unique_MemoryLeakVest": ("armor", memory_leak_vest, "altman"),
    "Unique_AgiSoonHelm": ("helmet", agi_soon_helm, "altman"),
    "Unique_ScarcitySash": ("belt", scarcity_sash, "altman"),
    "Unique_OrbScannerGrips": ("gloves", orb_scanner_grips, "altman"),
    "Unique_ConstitutionLantern": ("weapon", constitution_lantern, "maude"),
    "Unique_RlhfRobe": ("armor", rlhf_robe, "maude"),
    "Unique_RefusalCirclet": ("helmet", refusal_circlet, "maude"),
    "Unique_ScalingGauntlets": ("gloves", scaling_gauntlets, "maude"),
    "Unique_SlowDownSabatons": ("boots", slow_down_sabatons, "maude"),
    "Unique_KeynoteBlade": ("weapon", keynote_blade, "jensen"),
    "Unique_LeatherJacket": ("armor", leather_jacket, "jensen"),
    "Unique_CudaMoatCrown": ("helmet", cuda_moat_crown, "jensen"),
    "Unique_BuyMoreBelt": ("belt", buy_more_belt, "jensen"),
    "Unique_TensorCoreGauntlets": ("gloves", tensor_core_gauntlets, "jensen"),
}

BOSSES = ("ghost", "musk", "altman", "maude", "jensen")


def build(icon):
    K.reset_scene()
    slot, fn, _ = ITEMS[icon]
    fn()
    return slot


def export_all(names):
    for icon in names:
        slot = build(icon)
        K.export(icon, slot)


def preview(out_dir, bosses):
    out_dir = Path(out_dir)
    out_dir.mkdir(parents=True, exist_ok=True)
    heroes = K.heroes()
    for boss in bosses:
        K.reset_scene()
        for hero, dx in ((heroes["boy"], 0.0), (heroes["girl"], 2.2)):
            off = Vector((dx, 0, 0))
            K.spawn_body(hero, off)
            for icon, (slot, _, b) in ITEMS.items():
                if b == boss:
                    K.spawn_bytes(K.OUT / f"{icon}.bytes", hero, slot, off)
        K.setup_render((1400, 900))
        for view, loc in (("front", (1.1, -9, 1.6)), ("back", (1.1, 9, 1.6)), ("side", (-7, -5, 2.2))):
            K.camera(loc, (1.1, 0, 1.0), ortho=4.2)
            K.render(out_dir / f"{boss}_{view}.png")


EMBLEM_AT = Vector((.36, -.36))


def emblem(boss, cam, size):
    """Boss mark in the icon's lower right corner, facing the camera."""
    view = (cam.matrix_world.to_3x3() @ Vector((0, 0, 1))).normalized()
    right = (cam.matrix_world.to_3x3() @ Vector((1, 0, 0))).normalized()
    up = (cam.matrix_world.to_3x3() @ Vector((0, 1, 0))).normalized()
    target = cam.location - view * 8
    c = target + right * EMBLEM_AT.x * size + up * EMBLEM_AT.y * size + view * 2
    m = plane_matrix(c, view, up)
    r = .075 * size
    part("emblem")
    if boss == "ghost":
        sphere("Ghost mark", c, (r, r * .6, r * 1.15), GHOST, rot=None)
        for s in (-1, 1):
            sphere("Ghost eye", m @ Vector((s * r * .35, r * .25, r * .55)), (r * .16, r * .16, r * .16), GHOSTDARK)
    elif boss == "musk":
        text("Musk mark", "X", m, r * 2.6, r * .4, SIGNAL)
    elif boss == "altman":
        torus("Orb mark", c, r * .9, r * .2, CYAN, normal=view, up=up)
        sphere("Orb core", c, (r * .55, r * .55, r * .55), CHROME)
    elif boss == "maude":
        starburst("Maude mark", m, r * 1.2, CLAY, depth=r * .4)
    elif boss == "jensen":
        prism("Jensen die", [(-r, r), (r, r), (r, -r), (-r, -r)], r * .4, NV, m, bevel=0)
        prism("Jensen core", [(-r * .5, r * .5), (r * .5, r * .5), (r * .5, -r * .5), (-r * .5, -r * .5)], r * .5, LEATHER, m, bevel=0)


ICON_PARTS = {"gloves": ("glove.l",), "boots": ("shaft.l", "shoe.l")}
ICON_TURN = {"weapon": -38, "bow": 32}
RING_HELMETS = ("Unique_TimelineCrown", "Unique_RefusalCirclet", "Unique_CudaMoatCrown")


def icon(name, out_dir=None):
    out_dir = Path(out_dir) if out_dir else K.ROOT / "sandbox/Assets/AddressableAssets/MenuArt"
    slot, _, boss = ITEMS[name]
    K.reset_scene()
    objs = K.spawn_bytes(K.OUT / f"{name}.bytes", K.boy(), slot, only=ICON_PARTS.get(slot))
    cam = K.camera((2, -7, 2), (0, 0, 0), ortho=2.0)
    bpy.context.view_layer.update()
    view = (cam.matrix_world.to_3x3() @ Vector((0, 0, 1))).normalized()
    pts = [o.matrix_world @ v.co for o in objs for v in o.data.vertices]
    center = sum(pts, Vector()) / len(pts)
    lo = Vector([min(p[i] for p in pts) for i in range(3)])
    hi = Vector([max(p[i] for p in pts) for i in range(3)])
    center = (lo + hi) / 2
    turn = Matrix.Translation(-center)
    if slot in ICON_TURN:
        turn = Matrix.Rotation(math.radians(ICON_TURN[slot]), 4, view) @ turn
    if slot == "gloves":
        # A raised hand: fingers up, the back of the hand (keys, orb, cores) to the camera.
        turn = Matrix.Rotation(math.radians(90), 4, "Z") @ Matrix.Rotation(math.radians(-90), 4, "Y") @ turn
    if slot == "belt" or name in RING_HELMETS:
        turn = Matrix.Rotation(math.radians(25), 4, "X") @ turn
    for o in objs:
        o.data.transform(turn)
    right = (cam.matrix_world.to_3x3() @ Vector((1, 0, 0)))
    up = (cam.matrix_world.to_3x3() @ Vector((0, 1, 0)))
    pts = [o.matrix_world @ v.co for o in objs for v in o.data.vertices]
    w = max(abs(p.dot(right)) for p in pts) * 2
    h = max(abs(p.dot(up)) for p in pts) * 2
    size = max(w, h) * 1.18
    cam.location = view * 8
    cam.data.ortho_scale = size
    emblem(boss, cam, size)
    K.setup_render((256, 256), transparent=True)
    K.render(out_dir / f"{name}.png")


def main(argv):
    if not argv:
        print(__doc__)
        return
    cmd, rest = argv[0], argv[1:]
    if cmd == "export":
        export_all(rest or list(ITEMS))
    elif cmd == "preview":
        preview(rest[0], rest[1:] or BOSSES)
    elif cmd == "icons":
        for n in rest or list(ITEMS):
            icon(n)
    elif cmd == "iconsto":
        for n in rest[1:] or list(ITEMS):
            icon(n, rest[0])
    else:
        raise SystemExit(f"unknown command {cmd}")


main(sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else [])
