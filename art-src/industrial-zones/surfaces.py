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
    save_map(path, colors.clip(0, 1))
    height = .54 + grain*.4 + .12*rim - .28*recess - .15*screws
    save_map(textures/f"{name}_Height.png", height[:,:,None])
    emission = textures/f"{name}_Emission.png"
    if name in {"KilnBasalt", "PortalVeil", "WaystoneRune", "CrucibleWafer", "CrucibleRack", "RobotLamp"}:
        strength = .66 if name == "CrucibleWafer" else 1.0
        save_map(emission, marking[:,:,None]*rgb(signal)*strength)


only = set(__import__("os").environ.get("SURFACES_ONLY", "").split(",")) - {""}
for slot, parameters in surfaces.items():
    if not only or slot in only:
        bake(slot, *parameters)
