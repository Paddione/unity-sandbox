"""Bake seamless facility panel albedo, relief and status lighting in Blender."""
from pathlib import Path

import bpy
import numpy as np


textures = Path(__file__).resolve().parents[2] / "sandbox/Assets/Art/Zones/Textures"
# Existing Unity material slots, panel construction, sRGB base and signal colours.
surfaces = {
    "FenMoor": ("deck", "536568", "dba55a"),
    "BarrensSand": ("deck", "98866c", "4bb6a8"),
    "CryptFlagstone": ("deck", "536775", "b6cddd"),
    "KilnBasalt": ("deck", "514c59", "ed733e"),
    "Bark": ("duct", "4a5657", "c4a26c"),
    "DarkWood": ("duct", "3e515d", "75a5ac"),
    "Iron": ("duct", "516375", "e4ba55"),
    "Bone": ("duct", "aca895", "db773e"),
    "Moss": ("grate", "465e55", "58bdb1"),
    "Slag": ("grate", "5a5052", "d7844e"),
    "Planks": ("grate", "6f7980", "b9c9b0"),
    "BarrensStone": ("panel", "827b6f", "dbab53"),
    "Stone": ("panel", "60787c", "71bdba"),
    "CryptAshlar": ("panel", "89949a", "6499b4"),
    "KilnBrick": ("panel", "706066", "ec9454"),
    "BloodCloth": ("fabric", "883e41", "efc081"),
    "WaystoneRune": ("circuit", "46565b", "5bd9da"),
    "PortalVeil": ("circuit", "454963", "a6a2ff"),
    # sloplike-look-scorecard: Crucible, Barrens glass scar and the industrial robots.
    "CrucibleWafer": ("circuit", "1d2326", "4fe08a"),
    "CrucibleRack": ("panel", "2c3438", "5be39a"),
    "BarrensGlass": ("panel", "3c6f6a", "a4f2e6"),
    "RobotShell": ("panel", "cdc7bc", "e4ba55"),
    "RobotLamp": ("circuit", "f2a45c", "fff1d6"),
}


def rgb(value):
    return np.array(list(bytes.fromhex(value))) / 255


def periodic(size, cells, rng):
    """Seamless value noise: bilinear lattice sample with wrapped edges."""
    lattice = rng.random((cells, cells))
    g = np.indices((size, size)) * cells / size
    x0, y0 = np.floor(g[1]).astype(int) % cells, np.floor(g[0]).astype(int) % cells
    fx, fy = g[1] - np.floor(g[1]), g[0] - np.floor(g[0])
    sx, sy = 3 * fx ** 2 - 2 * fx ** 3, 3 * fy ** 2 - 2 * fy ** 3
    x1, y1 = (x0 + 1) % cells, (y0 + 1) % cells
    return ((lattice[y0, x0] * (1 - sx) + lattice[y0, x1] * sx) * (1 - sy)
            + (lattice[y1, x0] * (1 - sx) + lattice[y1, x1] * sx) * sy)


def crack_web(size, rng, cells=7, width=.021, detail=.5):
    """Thin organic crack lines: contour bands of two noise octaves."""
    web = np.abs(periodic(size, cells, rng) - .5) < width
    fine = np.abs(periodic(size, cells * 2, rng) - .5) < width * .8
    band = periodic(size, cells, rng)
    return web | (fine & (band > .38) & (band < .62)) if detail else web


# Internal floor variation (sloplike-ground-variety): patina blotches, stains,
# hue drift, cracks or ripples per zone floor, layered over the panel pattern.
floor_var = {
    "FenMoor": dict(patina=.06, stain=.15, staincut=.62, cracks=0, scratch=.012,
                    tint=(.010, .004, -.004)),
    "CryptFlagstone": dict(patina=.09, stain=.12, staincut=.60, cracks=.9, scratch=0,
                           tint=(-.004, .002, .007)),
    "KilnBasalt": dict(patina=.11, stain=.20, staincut=.58, cracks=1.0, scratch=0,
                       tint=(.014, -.002, -.007)),
    "BarrensSand": dict(patina=.13, stain=.09, staincut=.63, cracks=0, scratch=0, ripple=1,
                        tint=(.007, .002, -.009)),
    "CrucibleWafer": dict(patina=.05, stain=.18, staincut=.60, cracks=0, scratch=0,
                          tint=(-.005, .003, .005)),
}


def save_map(path, colors):
    size = colors.shape[0]
    image = bpy.data.images.new(path.stem, size, size, alpha=True)
    image.colorspace_settings.name = "Non-Color"
    pixels = np.ones((size, size, 4), dtype=np.float32)
    pixels[:, :, :3] = colors
    image.pixels.foreach_set(pixels.ravel())
    image.filepath_raw = str(path)
    image.file_format = "PNG"
    image.save()
    bpy.data.images.remove(image)


def bake(name, construction, base, signal):
    path = textures / f"{name}_Albedo.png"
    large_surfaces = {"CrucibleWafer", "BarrensSand", "BarrensStone", "CryptAshlar", "CryptFlagstone", "FenMoor", "KilnBasalt", "KilnBrick"}
    size = 1024 if name in large_surfaces else 512
    y, x = np.indices((size, size)) / size
    u, v = (2 * x + .5 * np.floor(2 * y)) % 1, (2 * y) % 1
    edge = np.minimum.reduce([u, v, 1-u, 1-v])
    recess = edge < .016
    rim = (edge >= .016) & (edge < .027)
    screws = (np.minimum(u, 1-u)-.072)**2 + (np.minimum(v, 1-v)-.072)**2 < .018**2
    marking = (u > .18) & (u < .40) & (v > .08) & (v < .105)
    if construction == "grate":
        recess |= ((u * 10) % 1 < .35) & (v > .18) & (v < .82)
    elif construction == "duct":
        recess |= (u * 4) % 1 < .045
        rim |= (v > .47) & (v < .54)
    elif construction == "deck":
        marking |= (u > .76) & (u < .82) & (v > .35) & (v < .82) & (((u+v)*10) % 1 < .5)
    elif construction == "panel":
        recess |= (u > .58) & (u < .85) & (v > .24) & (v < .53) & ((v*18) % 1 < .36)
    elif construction == "fabric":
        rim |= ((u-v)*16) % 1 < .08
        marking |= (v > .71) & (v < .75)
    elif construction == "circuit":
        trace = abs(v - (.30 + np.clip(u-.30, 0, .35))) < .019
        marking |= trace | ((u-.30)**2+(v-.30)**2 < .045**2)
    grain = np.random.default_rng(sum(name.encode())).normal(0, .012, (size,size))
    level = 1 + grain + .025*np.sin(2*np.pi*y*64)
    if construction == "deck" or name == "CrucibleWafer":
        # Chamfered service hatches with a directional lip and grime in the joint.
        a, b = abs(u-.5), abs(v-.5)
        inset = np.maximum.reduce([a, b, (a+b+.10)/2])
        level *= 1 - .20*np.exp(-edge*24) + .07*(u-v)
        level[inset < .365] *= .91
        recess |= abs(inset-.37) < .008
        rim |= (abs(inset-.355) < .006) & (v > u)
        if name == "FenMoor":
            recess |= (a < .20) & (abs(v-.24) < .055) & ((u*18)%1 < .48)
        elif name == "CryptFlagstone":
            # Twin cold-storage rails and a bank of barcode slots.
            recess |= (abs(a-.255) < .035) & (b < .27)
            marking = (abs(a-.255) < .009) & (b < .245) & (v% .24 > .035)
            recess |= (a < .12) & (abs(v-.72) < .046) & (u% .038 < .017)
        elif name == "KilnBasalt":
            channel = abs(v-.27-.42*a)
            recess |= (channel < .068) & (a < .31)
            marking = (channel < .022) & (a < .29) & (a > .025)
            level *= 1 + .26*np.exp(-channel*12)
        elif name == "BarrensSand":
            facet = a + b
            recess |= abs(facet-.29) < .012
            level[facet < .28] *= .78
            level[(facet < .28) & (u > v)] *= 1.18
            marking = (abs(facet-.23) < .014) & (b > .045)
        else:
            # Nested contacts around each die. Leave dark gaps between traces.
            recess |= (np.maximum(a,b) < .18)
            marking = (abs(np.maximum(a,b)-.13) < .012)
            marking |= (a < .09) & (b < .32) & (b > .17) & (u% .07 < .016)
            marking |= (b < .09) & (a < .32) & (a > .17) & (v% .07 < .016)
    level[recess] *= .44
    level[rim] *= 1.16
    level[screws] *= .49
    colors = level[:,:,None]*rgb(base)
    colors[marking] = rgb(signal)
    # sloplike-ground-variety: seamless patina, stains and cracks per zone floor.
    v = floor_var.get(name)
    cracked = None
    band = None
    rng2 = None
    if v:
        rng2 = np.random.default_rng(sum(name.encode()) + 7)
        p5, p6, p12 = (periodic(size, c, rng2) for c in (5, 6, 12))
        colors *= (1 + v["patina"] * (p6 - .5)[:, :, None])
        colors = np.clip(colors + np.array(v["tint"]) * (p12 - .5)[:, :, None], 0, 1)
        stain = np.clip((p5 - v["staincut"]) / .36, 0, 1)
        colors *= (1 - v["stain"] * stain[:, :, None])
        if v["cracks"]:
            cracked = crack_web(size, rng2, width=.014 + .01 * v["cracks"])
            colors *= (1 - .55 * cracked[:, :, None])
        if v["scratch"]:
            streak = np.abs(periodic(size, 6, rng2) - .5) < v["scratch"]
            colors *= (1 - .30 * streak[:, :, None])
        if v.get("ripple"):
            warp = periodic(size, 5, rng2)
            band = np.sin((y + .18 * (warp - .5)) * 2 * np.pi * 4)
            colors *= (1 + .045 * band[:, :, None])
    save_map(path, colors.clip(0, 1))
    height = .54 + grain*.4 + .12*rim - .28*recess - .15*screws
    if cracked is not None:
        height = height - .30 * cracked
    if band is not None:
        height = height + .09 * band
    save_map(textures/f"{name}_Height.png", height[:,:,None])
    emission = textures/f"{name}_Emission.png"
    if name in {"KilnBasalt", "PortalVeil", "WaystoneRune", "CrucibleWafer", "CrucibleRack", "RobotLamp"}:
        strength = .66 if name == "CrucibleWafer" else 1.0
        save_map(emission, marking[:,:,None]*rgb(signal)*strength)


only = set(__import__("os").environ.get("SURFACES_ONLY", "").split(",")) - {""}
for slot, parameters in surfaces.items():
    if not only or slot in only:
        bake(slot, *parameters)


# ---------------------------------------------------------------- ground patches
# Per-zone floor decals (sloplike-ground-variety): albedo carries coverage in
# alpha (blended over the textured base floor), height gives a relief hint and
# ember/coolant patches glow through their emission map. Deterministic by
# name seed, like the surfaces above.


def save_rgba(path, rgba):
    size = rgba.shape[0]
    image = bpy.data.images.new(path.stem, size, size, alpha=True)
    image.colorspace_settings.name = "Non-Color"
    image.pixels.foreach_set(np.ascontiguousarray(rgba, dtype=np.float32).ravel())
    image.filepath_raw = str(path)
    image.file_format = "PNG"
    image.save()
    bpy.data.images.remove(image)


def dist(size, rng, sx=1.0, sz=1.0, warp=.45):
    """Normalised warped distance from the patch centre (edge = 1)."""
    y, x = np.indices((size, size)) / size
    d = np.hypot((x - .5) / sx, (y - .5) / sz) * 2
    return d * (1 + warp * (periodic(size, 5, rng) - .5))


def cover(d, reach=1.03, slope=2.4, sharp=1.8):
    return np.clip((reach - d) * slope, 0, 1) ** sharp


def speckle(size, rng, cells=44):
    return periodic(size, cells, rng)


def painter_deck_stain(size, rng):
    d = dist(size, rng, sx=.95)
    a = cover(d, 1.02, 2.5, 2.0)
    rings = .55 + .45 * np.cos(d * 16 * np.pi)
    col = rgb("232629") * ((0.55 + .45 * rings) * (1 + .18 * (speckle(size, rng) - .5)))[:, :, None]
    height = .42 - .10 * a
    return col, height, None, a * .92


def painter_deck_rust(size, rng):
    d = dist(size, rng, sx=1.05, sz=1.15)
    a = cover(d, 1.05, 2.0, 1.6)
    pits = speckle(size, rng, 56)
    col = np.clip(rgb("6e3f24") * (0.7 + .6 * pits)[:, :, None]
                  + rgb("3a2417") * (speckle(size, rng, 22) - .5)[:, :, None], 0, 1)
    height = .45 + .25 * (pits - .5) * a
    return col, height, None, a * .95


def painter_deck_scrape(size, rng):
    y, x = np.indices((size, size)) / size
    d = dist(size, rng, sx=.95, sz=.75, warp=.3)
    a = cover(d, 1.06, 2.2, 1.5)
    warp = periodic(size, 4, rng)
    bands = np.abs(((x * 4 + .35 * (warp - .5)) % 1) - .5) < .11
    grain = speckle(size, rng, 40)
    col = np.zeros((size, size, 3))
    col[bands] = rgb("87949a") * .9
    col[bands] = np.clip(col[bands] * (1 + .3 * (grain[bands] - .5)[:, None]), 0, 1)
    height = np.full((size, size), .5) - .06 * bands
    alpha = a * np.where(bands, .85, .18)
    return col, height, None, alpha


def painter_crypt_bone(size, rng):
    yy, xx = np.indices((size, size)) / size
    col = np.zeros((size, size, 3))
    alpha = np.zeros((size, size))
    height = np.full((size, size), .5)
    for _ in range(16):
        cx, cy = .5 + (rng.random(2) - .5) * .58
        length = rng.uniform(.05, .11)
        width = rng.uniform(.012, .026)
        th = rng.uniform(0, 2 * np.pi)
        c, s = np.cos(th), np.sin(th)
        dx, dy = (xx - cx) * c + (yy - cy) * s, -(xx - cx) * s + (yy - cy) * c
        m = (dx / length) ** 2 + (dy / width) ** 2 < 1
        tone = .85 + .3 * rng.random()
        col[m] = rgb("cfc7ae") * tone
        alpha[m] = .95
        height[m] = .64
    col = np.clip(col * (1 + .12 * (speckle(size, rng, 30) - .5)[:, :, None]), 0, 1)
    return col, height, None, alpha


def painter_crypt_ash(size, rng):
    d = dist(size, rng, sx=1.15, sz=.9)
    a = cover(d, 1.05, 2.2, 1.4)
    grain = speckle(size, rng, 40)
    col = rgb("8e8b83") * (0.75 + .5 * grain)[:, :, None]
    return col, np.full((size, size), .5), None, a * .85


def painter_crypt_slab(size, rng):
    d = dist(size, rng, warp=.25)
    region = np.clip((0.92 - d) * 6, 0, 1)
    web = crack_web(size, rng, cells=8, width=.018)
    col = rgb("4a5860") * (0.9 + .2 * (speckle(size, rng, 26) - .5))[:, :, None]
    col[web] = rgb("20262b")
    height = .5 - .32 * web * region
    return col, height, None, region * .95


def painter_kiln_ember(size, rng):
    d = dist(size, rng)
    a = cover(d, 1.03, 2.4, 1.7)
    web = crack_web(size, rng, cells=6, width=.024)
    col = rgb("191310") * (0.8 + .3 * speckle(size, rng))[:, :, None]
    col[web] = np.clip(rgb("ff8747") * (0.7 + .6 * speckle(size, rng, 30)[web])[:, None], 0, 1)
    emission = web[:, :, None] * rgb("ff7a33")
    height = .38 + .12 * web
    return col, height, emission, a * .95


def painter_kiln_char(size, rng):
    d = dist(size, rng, sx=1.1, sz=.95)
    a = cover(d, 1.05, 2.0, 1.5)
    col = rgb("141110") * (0.7 + .5 * speckle(size, rng))[:, :, None]
    return col, np.full((size, size), .45), None, a * .92


def painter_kiln_slag(size, rng):
    d = dist(size, rng, sx=1.25, sz=.8)
    a = cover(d, 1.02, 2.6, 2.1)
    sheen = np.abs(periodic(size, 3, rng) - .5) < .05
    col = rgb("241d18") * (0.85 + .3 * speckle(size, rng, 32))[:, :, None]
    col[sheen] = rgb("5a4a3a")
    height = .5 + .15 * np.sin(d * 24) * a
    return col, height, None, a * .95


def painter_sand_shards(size, rng):
    yy, xx = np.indices((size, size)) / size
    col = np.zeros((size, size, 3))
    alpha = np.zeros((size, size))
    height = np.full((size, size), .5)
    for _ in range(20):
        cx, cy = .5 + (rng.random(2) - .5) * .55
        length = rng.uniform(.03, .07)
        width = length * rng.uniform(.3, .6)
        th = rng.uniform(0, 2 * np.pi)
        c, s = np.cos(th), np.sin(th)
        dx, dy = (xx - cx) * c + (yy - cy) * s, -(xx - cx) * s + (yy - cy) * c
        m = (dx / length) ** 2 + (dy / width) ** 2 < 1
        col[m] = rgb("bfeee4") * (.8 + .35 * rng.random())
        alpha[m] = .95
        height[m] = .68
    return col, height, None, alpha


def painter_sand_ripple(size, rng):
    y, _ = np.indices((size, size))
    y = y / size
    d = dist(size, rng, sx=1.15)
    a = cover(d, 1.06, 2.0, 1.3)
    warp = periodic(size, 4, rng)
    bands = np.sin((y + .25 * (warp - .5)) * 2 * np.pi * 6)
    col = rgb("9a8a70") * (1 + .12 * bands)[:, :, None]
    height = .5 + .16 * bands * a
    return col, height, None, a * .8


def painter_sand_drift(size, rng):
    d = dist(size, rng, sx=1.0, sz=1.25)
    a = cover(d, 1.08, 1.8, 1.2)
    grain = speckle(size, rng, 36)
    col = rgb("b5a68a") * (0.8 + .4 * grain)[:, :, None]
    return col, .52 + .05 * grain, None, a * .7


def painter_wafer_scorch(size, rng):
    d = dist(size, rng, warp=.35)
    p = periodic(size, 6, rng)
    zone = np.clip((0.9 - d) * 4, 0, 1)
    a = np.clip((p - .35) / .2, 0, 1) * zone
    col = rgb("101517") * (0.7 + .4 * speckle(size, rng))[:, :, None]
    return col, np.full((size, size), .47), None, a * .95


def painter_wafer_coolant(size, rng):
    d = dist(size, rng)
    a = cover(d, 1.02, 2.8, 2.2)
    col = rgb("2f6f4f") * (0.6 + .3 * speckle(size, rng))[:, :, None]
    rim = (d > .55) & (d < .78)
    col[rim] = rgb("9fffc8")
    emission = np.clip(a - .15, 0, 1)[:, :, None] * rgb("3affa0")
    return col, np.full((size, size), .46), emission, a * .95


def painter_wafer_chips(size, rng):
    yy, xx = np.indices((size, size)) / size
    col = np.zeros((size, size, 3))
    alpha = np.zeros((size, size))
    height = np.full((size, size), .5)
    for _ in range(12):
        cx, cy = .5 + (rng.random(2) - .5) * .6
        length = rng.uniform(.04, .07)
        width = length * rng.uniform(.5, .7)
        th = rng.uniform(0, 2 * np.pi)
        c, s = np.cos(th), np.sin(th)
        dx, dy = (xx - cx) * c + (yy - cy) * s, -(xx - cx) * s + (yy - cy) * c
        body = (np.abs(dx) < length) & (np.abs(dy) < width)
        pins = (np.abs(dx) >= length) & (np.abs(dx) < length + .015) & (np.abs(dy) < width * .8)
        col[body] = rgb("12181b") * (.8 + .4 * rng.random())
        alpha[body] = .95
        height[body] = .66
        col[pins] = rgb("3a4a4e")
        alpha[pins] = .85
        height[pins] = .58
    return col, height, None, alpha


patches = {
    # Fen steel deck (Hold and Moor share it), crypt, kiln, dunes, crucible.
    "DeckStain": painter_deck_stain,
    "DeckRust": painter_deck_rust,
    "DeckScrape": painter_deck_scrape,
    "CryptBone": painter_crypt_bone,
    "CryptAsh": painter_crypt_ash,
    "CryptSlab": painter_crypt_slab,
    "KilnEmber": painter_kiln_ember,
    "KilnChar": painter_kiln_char,
    "KilnSlagSpill": painter_kiln_slag,
    "SandShards": painter_sand_shards,
    "SandRipple": painter_sand_ripple,
    "SandDrift": painter_sand_drift,
    "WaferScorch": painter_wafer_scorch,
    "WaferCoolant": painter_wafer_coolant,
    "WaferChips": painter_wafer_chips,
}


def bake_patch(name, painter):
    rng = np.random.default_rng(sum(name.encode()) + 99)
    col, height, emission, alpha = painter(512, rng)
    # Feather the texture border so no blob ends in a hard straight cut.
    y, x = np.indices(alpha.shape) / alpha.shape[0]
    edge = np.clip(np.minimum.reduce([x, y, 1 - x, 1 - y]) * 14, 0, 1)
    alpha = alpha * edge
    save_rgba(textures / f"{name}_Albedo.png", np.dstack([col, alpha[:, :, None]]))
    save_map(textures / f"{name}_Height.png", height[:, :, None])
    if emission is not None:
        save_map(textures / f"{name}_Emission.png", emission)


for name, painter in patches.items():
    if not only or name in only:
        bake_patch(name, painter)
