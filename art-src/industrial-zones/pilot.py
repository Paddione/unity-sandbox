"""Model the supply cache and checkpoint display; paint the quadruped shell."""
from pathlib import Path
import bpy
import numpy as np
from mathutils import Vector
import sys

sys.path.insert(0, str(Path(__file__).resolve().parent))
from source_model import source_model

assets = Path(__file__).resolve().parents[2] / "sandbox/Assets"
pilot = assets / "Art/LocalArtPilot"


def box(position, dimensions, material):
    bpy.ops.mesh.primitive_cube_add(size=1, location=position)
    piece = bpy.context.object
    piece.dimensions = dimensions
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    piece.data.materials.append(material)
    edge = piece.modifiers.new("Edge break", "BEVEL")
    edge.width = min(dimensions)*.11
    edge.segments = 2
    bpy.ops.object.modifier_apply(modifier=edge.name)
    return piece


def model(file):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    with source_model(file) as source:
        bpy.ops.import_scene.gltf(filepath=source)
    originals = list(bpy.context.scene.objects)
    for original in originals:
        if original.type != "MESH":
            continue
        name, meshname = original.name, original.data.name
        mat = original.data.materials[0]
        texture = {"LootChest":"BarrensStone", "BannerPole":"Iron", "TornBannerCloth":"WaystoneRune"}[name]
        mat.use_nodes = True
        nodes = mat.node_tree.nodes
        nodes.clear()
        output = nodes.new("ShaderNodeOutputMaterial")
        finish = nodes.new("ShaderNodeBsdfPrincipled")
        finish.inputs["Metallic"].default_value = .45
        paint = nodes.new("ShaderNodeTexImage")
        paint.image = bpy.data.images.load(str(assets/"Art/Zones/Textures"/(texture+"_Albedo.png")))
        mat.node_tree.links.new(paint.outputs["Color"], finish.inputs["Base Color"])
        mat.node_tree.links.new(finish.outputs["BSDF"], output.inputs["Surface"])
        if name == "BannerPole":
            continue
        points = [Vector(p) for p in original.bound_box]
        low, high = [Vector([fn(p[i] for p in points) for i in range(3)]) for fn in (min,max)]
        transform = original.matrix_world.copy()
        mat = original.data.materials[0]
        specs = [
            ((0,0,.49),(.93,.90,.75)), ((0,0,.89),(1,1,.22)),
            ((-.35,0,.42),(.13,1,.84)), ((.35,0,.42),(.13,1,.84)),
            ((0,-.48,.63),(.36,.09,.19)), ((0,0,.07),(.87,.86,.14)),
        ] if name == "LootChest" else [
            ((0,0,.5),(1,.65,1)), ((0,-.32,.56),(.90,.20,.71)),
            ((0,-.42,.70),(.58,.10,.045)), ((0,-.42,.57),(.54,.10,.04)),
            ((-.24,-.42,.34),(.11,.10,.07)), ((-.07,-.42,.34),(.11,.10,.07)),
        ]
        bpy.data.objects.remove(original, do_unlink=True)
        pieces = [box(pos,dims,mat) for pos,dims in specs]
        bpy.ops.object.select_all(action="DESELECT")
        for piece in pieces:
            piece.select_set(True)
        bpy.context.view_layer.objects.active = pieces[0]
        bpy.ops.object.join()
        result = bpy.context.object
        bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
        box_min, box_max = [Vector([fn(p[i] for p in result.bound_box) for i in range(3)]) for fn in (min,max)]
        for vert in result.data.vertices:
            for axis in range(3):
                fraction = (vert.co[axis]-box_min[axis])/(box_max[axis]-box_min[axis])
                vert.co[axis] = low[axis]+fraction*(high[axis]-low[axis])
        bpy.data.orphans_purge(do_recursive=True)
        result.name = name
        result.data.name = meshname
        result.matrix_world = transform
    bpy.ops.export_scene.gltf(filepath=str(file), export_format="GLB", export_animations=False)


for filename in ("LootChest.glb","TornBanner.glb"):
    model(pilot / filename)


def shell(name):
    target = pilot / ("EmberHound_"+name+".png")
    img = bpy.data.images.load(str(target))
    size = img.size[0]
    # Paint in strips to avoid duplicating a complete 4K coordinate grid.
    pixels = np.ones((size,size,4),dtype=np.float32)
    x = np.arange(size)[None,:]/size
    for start in range(0,size,32):
        y = np.arange(start,start+32)[:,None]/size
        u,v = (x*8 + .5*np.floor(8*y))%1,(8*y)%1
        seam = np.minimum.reduce(np.broadcast_arrays(u,1-u,v,1-v))<.035
        indicator = (u>.20)&(u<.52)&(v>.12)&(v<.17)
        if name == "Albedo":
            color = np.where(seam[:,:,None],[.13,.16,.17],[.37,.45,.47])
            color[indicator] = [.12,.78,.70]
        elif name == "Normal":
            slope = np.where(u<.045,-.12,np.where(u>.955,.12,0))
            color = np.stack(np.broadcast_arrays(.5+slope,.5+.08*(v<.045),.99+0*u),axis=2)
        else:
            color = np.where(seam[:,:,None],[.18,.54,.12],[.67,.43,.12])
        pixels[start:start+32,:,:3] = color
    img.colorspace_settings.name = "Non-Color"
    img.pixels.foreach_set(pixels.ravel())
    img.file_format = "PNG"
    img.save()
    bpy.data.images.remove(img)


for texture in ("Albedo","MetalRough","Normal"):
    shell(texture)

# The world pickup billboard uses a separate texture from the inventory.
icon = bpy.data.images.load(str(assets/"AddressableAssets/MenuArt/LootChest.png"))
billboard = bpy.data.images.load(str(pilot/"LootIcon.png"))
icon.scale(*billboard.size)
icon.filepath_raw = str(pilot/"LootIcon.png")
icon.save()
