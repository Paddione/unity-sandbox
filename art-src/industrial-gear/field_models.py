"""Rebuild the loaded KayKit variants on their existing Unity skeletons and pivots.

Run with blender -b --python art-src/industrial-gear/field_models.py from the repo.
The pinned source makes the Blender conversion repeatable without feeding an
already converted armature, atlas or mesh back into the importer.
"""
from pathlib import Path
from tempfile import TemporaryDirectory
import subprocess
import sys

import bpy
import numpy as np
from mathutils import Vector

ROOT = Path(__file__).resolve().parents[2]
BASE = "737bacc813d95a916ccb8063fc90f7a7465935bf"
KITS = ROOT / "sandbox/Assets/ThirdParty/KayKit"
COLORS = {
    "carbon": (.035,.052,.075), "steel": (.20,.30,.34),
    "ceramic": (.68,.74,.72), "signal": (.045,.94,.78),
    "warning": (1,.39,.04), "optic": (.72,.19,.91),
}


def original(path, directory):
    dest = directory/path.name
    dest.write_bytes(subprocess.check_output(
        ["git","-C",str(ROOT),"cat-file","--filters",f"{BASE}:{path.relative_to(ROOT)}"]))
    return dest


def paint_atlas(path, directory):
    image = bpy.data.images.load(str(original(path,directory)))
    w,h=image.size
    values=np.empty((h,w,4),dtype=np.float32)
    image.pixels.foreach_get(values.ravel())
    # Albedo and URP metallic/smoothness use the same normalized UVs.
    # Preserve the surrounding surface mask for equipment sharing the atlas.
    surface_map = path.name.endswith("_surface.png")
    if not surface_map:
        luma = values[:,:,:3] @ np.array([.2126,.7152,.0722], dtype=np.float32)
        for channel,tint in enumerate((.66,.86,.92)):
            values[:,:,channel] = .015 + tint*luma
    swatch_width, swatch_height = w//16, 3*h//64
    for i,(name,color) in enumerate(COLORS.items()):
        swatch = values[:swatch_height, i*swatch_width:(i+1)*swatch_width]
        if surface_map:
            metallic, smoothness = (.75,.61) if name == "steel" else (.16,.46)
            swatch[:] = metallic, 0, 0, smoothness
        else:
            swatch[:] = *color, 1
    image.pixels.foreach_set(values.ravel())
    image.filepath_raw=str(path)
    image.file_format='PNG'
    image.save()
    bpy.data.images.remove(image)


def bounds(points):
    low=Vector(tuple(min(v[i] for v in points) for i in range(3)))
    high=Vector(tuple(max(v[i] for v in points) for i in range(3)))
    return (low+high)*.5,high-low


class Shell:
    """Combine bevelled plates into one existing (possibly skinned) mesh."""
    def __init__(self,obj):
        self.obj=obj
        self.vertices=[]
        self.faces=[]
        self.swatches=[]
        self.weights=[]
        self.center,self.size=bounds([obj.matrix_world @ v.co for v in obj.data.vertices])

    def panel(self, pos, size, color, group=None, center=None, extent=None):
        center=self.center if center is None else center
        extent=self.size if extent is None else extent
        center=Vector(tuple(center[i]+pos[i]*extent[i] for i in range(3)))
        width,depth,height=[max(.001,extent[i]*size[i]) for i in range(3)]
        hw,hd=width*.5,depth*.5
        cut=min(hw,hd)*.26
        ring=[(-hw+cut,-hd),(hw-cut,-hd),(hw,-hd+cut),(hw,hd-cut),
              (hw-cut,hd),(-hw+cut,hd),(-hw,hd-cut),(-hw,-hd+cut)]
        base=len(self.vertices)
        inverse=self.obj.matrix_world.inverted()
        for z in (-height*.5,height*.5):
            for x,y in ring:
                self.vertices.append(inverse @ (center+Vector((x,y,z))))
                self.weights.append(group)
        faces=[tuple(reversed(range(8))),tuple(range(8,16))]
        faces.extend((i,(i+1)%8,(i+1)%8+8,i+8) for i in range(8))
        for face in faces:
            self.faces.append(tuple(base+i for i in face))
            self.swatches.append(color)

    def finish(self):
        obj=self.obj
        old=obj.data
        name=old.name
        mesh=bpy.data.meshes.new("Replacement")
        mesh.from_pydata(self.vertices,[],self.faces)
        mesh.update()
        for mat in old.materials:
            mesh.materials.append(mat)
        uv=mesh.uv_layers.new(name="UVMap")
        for poly,color in zip(mesh.polygons,self.swatches):
            # Centre of solid 16x12 pixel swatch on the shared 256px atlas.
            coords=((16*list(COLORS).index(color)+8)/256,6/256)
            for loop in poly.loop_indices:
                uv.data[loop].uv=coords
        groups = [g.name for g in obj.vertex_groups]
        obj.data=mesh
        for group_name in groups:
            if obj.vertex_groups.get(group_name) is None:
                obj.vertex_groups.new(name=group_name)
        for group in obj.vertex_groups:
            indices=[i for i,name in enumerate(self.weights) if name==group.name]
            if indices:
                group.add(indices,1,'REPLACE')
        bpy.data.meshes.remove(old)
        mesh.name=name


def outfit(obj,accent):
    shell=Shell(obj)
    part=obj.name.rsplit('_',1)[-1]
    groups={g.name:[] for g in obj.vertex_groups}
    for v in obj.data.vertices:
        if v.groups:
            primary=max(v.groups,key=lambda g:g.weight)
            groups[obj.vertex_groups[primary.group].name].append(obj.matrix_world @ v.co)
    def plate(pos,size,shade):
        shell.panel(pos,size,shade,next(iter(groups),None))

    if part in ("Hat","Helmet","HelmetVisor","Hood","Mask","BearHat"):
        plate((0,0,-.16),(.92,.9,.42),"steel")
        plate((0,-.36,-.16),(.84,.24,.15),accent)
        plate((-.34,0,.13),(.15,.23,.50),"ceramic")
    elif part in ("Skull","Head"):
        plate((0,0,0),(.91,.88,.90),"ceramic")
        plate((0,-.42,.03),(.97,.16,.28),"carbon")
        plate((-.03,-.50,.04),(.70,.07,.095),accent)
        plate((0,-.38,-.29),(.45,.24,.19),"steel")
    elif part in ("Eyes","Jaw"):
        plate((0,0,0),(.8,.87,.45),accent if part=="Eyes" else "steel")
    elif part in ("Cloak","Cape","Quiver"):
        plate((0,0,0),(.69,.78,.70),"carbon")
        for i in range(3):
            plate((0,.36,-.18+i*.17),(.57,.14,.075),accent if i==2 else "steel")
    else:
        for index,(bone,points) in enumerate(groups.items()):
            if not points:
                continue
            center,extent=bounds(points)
            # Each articulated limb segment follows its original dominant bone.
            extent=Vector(tuple(max(.045,n) for n in extent))
            shell.panel((0,0,0),(.97,.97,.99),"steel" if index%2==0 else "carbon",bone,center,extent)
            shell.panel((0,-.40,.05),(.80,.23,.66),"ceramic",bone,center,extent)
            shell.panel((0,-.52,.12),(.59,.045,.12),accent,bone,center,extent)
        if not shell.vertices:
            plate((0,0,0),(.95,.90,.96),"steel")
    shell.finish()


def infrastructure(obj,asset):
    shell=Shell(obj)
    panel=shell.panel
    if asset.startswith('chest'):
        lid='lid' in obj.name
        panel((0,0,0),(1,1,1),"steel" if lid else "carbon")
        for x in (-.34,.34):
            panel((x,0,0),(.10,1.015,1.02),"warning" if 'gold' in asset else "ceramic")
        panel((0,-.495,.15),(.28,.04,.22),"signal")
    elif asset.startswith(('wall','pillar','column','floor')):
        panel((0,0,0),(1,1,.96),"steel")
        for x in (-.39,.39):
            panel((x,0,0),(.09,1.018,1.025),"carbon")
        for i in range(3):
            panel((0,-.5,-.28+i*.20),(.48,.025,.048),"signal" if i==2 else "ceramic")
        panel((0,0,.49),(.55,.12,.028),"warning")
    elif asset=='bow_withString':
        panel((-.33,0,0),(.30,.23,.70),"carbon")
        for sign in (-1,1):
            panel((-.18,sign*.25,0),(.57,.25,.83),"ceramic")
            panel((.06,sign*.39,0),(.53,.13,.69),"steel")
            panel((.32,sign*.455,0),(.28,.09,.92),"warning")
        panel((.38,0,0),(.08,.9,.13),"signal")
    elif asset=='torch_lit':
        panel((0,0,-.26),(.46,.51,.48),"steel")
        panel((0,0,.12),(.67,.68,.44),"warning")
        panel((0,0,.41),(.84,.8,.15),"carbon")
    elif asset=='barrel_small_stack':
        for i,(x,z) in enumerate(((-.25,-.25),(.25,-.25),(0,.22))):
            panel((x,0,z),(.47,.96,.46),"steel")
            panel((x,-.48,z),(.28,.06,.12),"warning" if i==2 else "signal")
    elif asset.startswith('rubble') or asset=='sword_shield_broken':
        for x,y,z,w,d,h in ((-.23,-.16,-.25,.51,.63,.44),(.20,.03,-.22,.55,.63,.53),
                             (-.07,.15,.13,.71,.50,.40),(.18,.18,.38,.30,.33,.23)):
            panel((x,y,z),(w,d,h),"steel" if z<0 else "ceramic")
        panel((-.06,-.12,.14),(.32,.08,.08),"warning")
    else:
        # Projectiles and handheld gear keep the original forward/grip axes.
        axis=max(range(3),key=lambda i:shell.size[i])
        for offset,length,thickness,color in ((-.35,.30,.43,"carbon"),(0,.42,.90,"steel"),
                                              (.33,.30,.52,"signal")):
            pos=[0,0,0]
            sizes=[thickness]*3
            pos[axis]=offset
            sizes[axis]=length
            panel(pos,sizes,color)
    shell.finish()


def export_asset(path,directory,character):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=str(original(path,directory)))
    accent="warning" if "Knight" in path.stem or "Warrior" in path.stem else (
        "optic" if "Mage" in path.stem or "Rogue" in path.stem else "signal")
    for obj in list(bpy.data.objects):
        if obj.type=='MESH':
            if character:
                outfit(obj,accent)
            else:
                infrastructure(obj,path.stem)
    bpy.ops.export_scene.fbx(filepath=str(path), add_leaf_bones=False, bake_anim=False,
                             path_mode='STRIP', apply_scale_options='FBX_SCALE_ALL')


def main():
    with TemporaryDirectory() as temporary:
        directory=Path(temporary)
        inventory=(ROOT/"docs/sloplike-asset-inventory.tsv").read_text().splitlines()
        paths={ROOT/'sandbox'/line.split('\t',1)[0] for line in inventory[1:]}
        for path in sorted(paths):
            if KITS not in path.parents:
                continue
            if path.name.endswith(('_texture.png', '_surface.png')):
                paint_atlas(path,directory)
            if path.suffix=='.fbx' and "CharacterAnimations" not in path.parts and "--maps-only" not in sys.argv:
                export_asset(path,directory,"Characters" in path.parts)


if __name__ == "__main__":
    main()
