"""Shared helpers for the three brainrot Blender builders (sloplike-intro-cutscene)."""
import os
import sys

import bpy


def clean():
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.object.delete(use_global=False)
    for coll in (bpy.data.meshes, bpy.data.materials, bpy.data.images):
        for x in list(coll):
            coll.remove(x)


def mat(name, rgb):
    m = bpy.data.materials.new(name)
    m.use_nodes = True
    b = m.node_tree.nodes["Principled BSDF"]
    b.inputs["Base Color"].default_value = (*rgb, 1.0)
    return m


def prim(typ, name, loc, scale, material=None):
    bpy.ops.mesh.primitive_cube_add() if False else None
    ops = {
        "sphere": bpy.ops.mesh.primitive_uv_sphere_add,
        "cube": bpy.ops.mesh.primitive_cube_add,
        "cylinder": bpy.ops.mesh.primitive_cylinder_add,
        "cone": bpy.ops.mesh.primitive_cone_add,
    }
    ops[typ](location=loc)
    o = bpy.context.active_object
    o.name = name
    o.scale = scale
    if material is not None:
        o.data.materials.append(material)
    return o


def out_paths(prefix):
    base = os.environ.get("INTRO_OUT_DIR", os.path.join(os.path.dirname(os.path.abspath(__file__)), "out"))
    os.makedirs(base, exist_ok=True)
    return os.path.join(base, prefix + ".fbx"), os.path.join(base, prefix + ".png")


def finish(prefix):
    fbx, png = out_paths(prefix)
    bpy.ops.export_scene.fbx(filepath=fbx, use_selection=False)
    bpy.ops.object.camera_add(location=(5.5, -5.5, 3.5), rotation=(1.1, 0, 0.785))
    bpy.context.scene.camera = bpy.context.active_object
    bpy.ops.object.light_add(type="SUN", location=(3, -4, 6))
    sc = bpy.context.scene
    sc.render.filepath = png
    sc.render.resolution_x = 640
    sc.render.resolution_y = 480
    sc.render.film_transparent = True
    try:
        bpy.ops.render.render(write_still=True)
    except Exception as e:  # headless without GPU: keep the FBX, note the render miss
        print(f"[intro] render skipped for {prefix}: {e}", file=sys.stderr)
    print(f"[intro] wrote {fbx} (+ {png})")
