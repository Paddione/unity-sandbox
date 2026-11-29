"""Export NormaloBoy/Girl FBX for Unity (meshes + armature)."""
import bpy
import os

# Repo-relative (works from any worktree); the .blend lives beside this script.
OUT = os.path.join(os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))),
                   "sandbox/Assets/Art/Characters/")
os.makedirs(OUT, exist_ok=True)

def export_rig(rig_name, filename):
    rig = bpy.data.objects.get(rig_name)
    if rig is None:
        print(f"normalo export: rig {rig_name} missing")
        return
    bpy.ops.object.select_all(action="DESELECT")
    rig.select_set(True)
    for o in bpy.data.objects:
        if o.parent == rig and o.type == "MESH":
            o.select_set(True)
    bpy.context.view_layer.objects.active = rig
    path = os.path.join(OUT, filename)
    bpy.ops.export_scene.fbx(
        filepath=path,
        use_selection=True,
        add_leaf_bones=False,
        bake_anim=False,
        # Bones at scale 1 like the KayKit rigs ClassAppearance rebinds onto.
        apply_scale_options="FBX_SCALE_ALL",
    )
    print(f"normalo export: {path}")

export_rig("Rig_NormaloBoy", "NormaloBoy.fbx")
export_rig("Rig_NormaloGirl", "NormaloGirl.fbx")
