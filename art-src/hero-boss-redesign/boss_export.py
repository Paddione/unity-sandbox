"""Export the approved act-boss forms (A1-A4) as FBX for Unity.

Headless: blender -b --factory-startup --python art-src/hero-boss-redesign/boss_export.py
Optional env BOSS_EXPORT_OUT overrides the target folder.

Every rigged form is built on a fresh KayKit Skeleton_Warrior import placed at
the origin; only the redesign parts (prefix) plus the armature are exported,
the KayKit base meshes are deleted first. Unity binds the skinned parts to the
boss's own Skeleton_Warrior bones by name (BossFormsBuilder), so the husk
animations keep working. The e-car is a free prop without rig.
"""
import os
import sys

import bpy
from mathutils import Vector

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import hero_kit as K  # noqa: E402
import ceo_bosses  # noqa: E402
import musk_forms  # noqa: E402
import altman_forms  # noqa: E402
import dario_forms  # noqa: E402
import jensen_forms  # noqa: E402

REPO = os.path.dirname(os.path.dirname(HERE))
WARRIOR = os.path.join(REPO, "sandbox/Assets/ThirdParty/KayKit/Skeletons/Characters/Skeleton_Warrior.fbx")
OUT = os.environ.get("BOSS_EXPORT_OUT") or os.path.join(REPO, "sandbox/Assets/Art/Characters/Bosses")

# file name, builder, part prefix
RIGGED = [
    ("MuskHuman", ceo_bosses.musk, "EM_"),
    ("MuskRobot", musk_forms.robot, "EMR_"),
    ("AltmanHuman", ceo_bosses.altman, "SA_"),
    ("RamAltman", altman_forms.ram_altman, "RA_"),
    ("AmodeiHuman", ceo_bosses.amodei, "DA_"),
    ("Maude", dario_forms.maude, "MD_"),
    ("HuangHuman", ceo_bosses.huang, "JH_"),
    ("Leviathan", jensen_forms.leviathan, "JL_"),
]


def _reset():
    for o in list(bpy.data.objects):
        bpy.data.objects.remove(o, do_unlink=True)


def _import_rig():
    before = set(bpy.data.objects.keys())
    bpy.ops.import_scene.fbx(filepath=WARRIOR)
    new = [bpy.data.objects[n] for n in set(bpy.data.objects.keys()) - before]
    rig = [o for o in new if o.type == "ARMATURE"][0]
    # Keep the KayKit armature name: Unity clip paths (Rig_Medium/root/...)
    # then match the boss's own Skeleton_Warrior, also for the corpse model.
    rig.name = "Rig_Medium"
    rig.location = Vector((0, 0, 0))
    for o in new:
        if o.type == "MESH":
            bpy.data.objects.remove(o, do_unlink=True)
    bpy.context.view_layer.update()
    return rig


def _export(objs, active, filename):
    bpy.ops.object.select_all(action="DESELECT")
    for o in objs:
        o.hide_set(False)
        o.select_set(True)
    bpy.context.view_layer.objects.active = active
    path = os.path.join(OUT, filename + ".fbx")
    # FBX_SCALE_ALL bakes the unit scale into the file: bones import at scale 1
    # like the KayKit rig, so the bind poses fit the boss's own bones.
    bpy.ops.export_scene.fbx(filepath=path, use_selection=True, add_leaf_bones=False, bake_anim=False,
                             apply_scale_options="FBX_SCALE_ALL")
    print(f"boss export: {path} ({len(objs)} objects)")


def main():
    os.makedirs(OUT, exist_ok=True)
    for name, build, prefix in RIGGED:
        _reset()
        rig = _import_rig()
        build(rig, prefix)
        parts = [o for o in bpy.data.objects if o.name.startswith(prefix) and o.type == "MESH"]
        if not parts:
            raise SystemExit(f"boss export: {name} built no parts")
        _export([rig] + parts, rig, name)
    _reset()
    musk_forms.car((0.0, 0.0, 0.0), "EMC_")
    parts = [o for o in bpy.data.objects if o.name.startswith("EMC_")]
    _export(parts, parts[0], "MuskCar")


main()
