"""Model and render the Sloplike field equipment with Blender's studio renderer."""
import math
from pathlib import Path

import bpy
from mathutils import Vector

MENU = Path(__file__).resolve().parents[2] / "sandbox/Assets/AddressableAssets/MenuArt"
STEEL = (.15, .22, .25)
DARK = (.038, .054, .073)
CERAMIC = (.66, .72, .71)
TEAL = (.04, .91, .79)
AMBER = (1, .41, .045)
RED = (.95, .09, .12)
VIOLET = (.68, .25, .92)


def part(name, location, size, color, angle=0, roundness=.05, cylinder=False):
    if cylinder:
        bpy.ops.mesh.primitive_cylinder_add(vertices=12, location=location)
    else:
        bpy.ops.mesh.primitive_cube_add(size=1, location=location)
    obj = bpy.context.object
    obj.name = name
    obj.dimensions = size
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    obj.rotation_euler.y = angle
    obj.color = (*color, 1)
    bevel = obj.modifiers.new("Edge radius", "BEVEL")
    bevel.width = roundness
    bevel.segments = 2
    obj.data.use_auto_smooth = True
    obj.modifiers.new("Corner normals", "WEIGHTED_NORMAL")
    return obj


def housing(name, x, z, width, height, color, depth=.55, angle=0):
    return part(name, (x, 0, z), (width, depth, height), color, angle)


def face(name, x, z, width, height, color, angle=0, y=-.30):
    return part(name, (x, y, z), (width, .065, height), color, angle, .018)


def helmet(color, profile):
    housing("Sealed shell", 0, .28, 1.18, 1.05, color, .78)
    face("Optical gasket", 0, .37, 1.16, .40, DARK, y=-.41)
    face("Polarised optics", -.04, .37, .88, .15, profile, y=-.46)
    housing("Respirator", 0, -.16, .68, .35, STEEL, .85)
    for x in (-.22, 0, .22):
        face("Intake", x, -.17, .08, .16, DARK, y=-.44)


def ellipsoid(name, location, size, color):
    bpy.ops.mesh.primitive_uv_sphere_add(segments=16,ring_count=10,location=location)
    obj=bpy.context.object
    obj.name=name
    obj.dimensions=size
    obj.color=(*color,1)
    return obj


def drum(name,x,z,diameter,depth,color,y=0):
    obj=part(name,(x,y,z),(diameter,diameter,depth),color,cylinder=True)
    obj.rotation_euler.x=math.pi/2
    return obj


def portrait(name):
    skin,uniform,accent={
        "PortraitFenwalker":((.44,.22,.115),STEEL,TEAL),
        "PortraitLanternbearer":((.79,.52,.33),CERAMIC,AMBER),
        "PortraitRogue":((.61,.30,.18),DARK,VIOLET),
        "PortraitVendor":((.26,.13,.08),STEEL,AMBER),
    }[name]
    ellipsoid("Shoulder line",(0,.05,-.76),(1.66,.77,.71),uniform)
    housing("High collar",0,-.48,.67,.24,uniform)
    ellipsoid("Unmasked face",(0,0,.05),(.86,.76,1.07),skin)
    face("Nose bridge",.04,.01,.14,.20,skin,y=-.396)
    face("Mouth",.04,-.23,.22,.035,DARK,y=-.35)
    for x in (-.18,.20):
        face("Eye",x,.14,.085,.061,DARK,y=-.37)
    if name=="PortraitFenwalker":
        ellipsoid("Patrol cap",(0,0,.52),(1.00,.84,.45),STEEL)
        face("Cap brim",.07,.39,1.06,.11,CERAMIC,y=-.40)
        face("Monocular HUD",-.22,.14,.39,.15,TEAL,y=-.42)
        housing("Radio antenna",-.49,.57,.07,.61,STEEL)
    elif name=="PortraitLanternbearer":
        ellipsoid("Shaved crown",(0,.04,.48),(.82,.71,.29),DARK)
        for side in (-1,1):
            housing("Ear receiver",side*.46,.16,.17,.35,AMBER)
        trace([(.40,.12),(.42,-.19),(.17,-.23)],STEEL,.065,-.39)
        face("Paramedic stripe",-.41,-.70,.22,.19,TEAL)
    elif name=="PortraitRogue":
        for i in range(5):
            ellipsoid("Sidecut crest",(-.08*i,.08,.56-i*.025),(.22,.62,.47),VIOLET)
        trace([(-.35,.17),(-.03,.12),(.27,.28)],TEAL,.08,-.43)
        face("Half mask",0,-.19,.54,.30,DARK,y=-.36)
    else:
        ellipsoid("Silver hair",(0,.04,.48),(.92,.74,.34),CERAMIC)
        drum("Audit loupe",-.21,.14,.34,.15,AMBER,-.40)
        drum("Glass",-.21,.14,.21,.07,DARK,-.50)
        trace([(-.30,-.20),(-.20,-.35),(.21,-.35),(.32,-.17)],CERAMIC,.10,-.32)
        face("Issue badge",.46,-.69,.27,.18,accent)


def vest(color, trim, heavy):
    housing("Ballistic shell", 0, -.10, 1.18, 1.33, color)
    for sign in (-1, 1):
        housing("Shoulder yoke", sign*.55, .50, .42, .48, STEEL, .67, sign*.20)
        face("Harness", sign*.37, .02, .13, 1.05, DARK, sign*.10)
    for i in range(3 if heavy else 1):
        face("Ceramic rib", 0, .12-i*.22, .59, .15, trim)
    face("Fastener", .34, -.38, .20, .15, AMBER, y=-.36)


def beacon(trim, tall):
    housing("Power foot", 0, -.64, .80, .30, STEEL)
    housing("Emitter tube", 0, -.03, .57, 1.03, trim)
    housing("Cap", 0, .55, .76, .23, DARK)
    for sign in (-1, 1):
        housing("Protective rail", sign*.31, -.04, .10, 1.08, CERAMIC)
    if tall:
        housing("Antenna", .15, .77, .09, .40, STEEL)


def crate(stash):
    housing("Sealed transport case", 0, -.05, 1.67, .86, STEEL, .96)
    housing("Stacking lid", 0, .40, 1.76, .19, DARK, 1.05)
    for x in (-.59,.59):
        part("Impact rail", (x,0,-.04), (.18,1.05,1.02), AMBER if stash else CERAMIC)
    face("Lock",0,.12,.43,.22,TEAL,y=-.50)


def blade(short):
    housing("Grip", -.29, -.58, .20, .57, DARK, angle=.48)
    housing("Power guard", -.15, -.31, .62,.16, AMBER,angle=.48)
    housing("Ceramic cutter", .14,.24,.31,.98 if short else 1.28,CERAMIC,angle=.48)
    face("Energised edge", .21,.25,.085,.90 if short else 1.17,TEAL,.48)


def bow():
    housing("Launcher grip",-.2,0,.24,.65,STEEL)
    for sign in (-1,1):
        housing("Compound limb",.01,sign*.55,.17,.63,CERAMIC,angle=sign*.65)
        housing("Pulley",.23,sign*.82,.23,.22,AMBER)
    housing("Tension rail",.25,0,.055,1.65,TEAL,.08)


def trace(points, color, width=.095, y=-.175):
    for (x1,z1),(x2,z2) in zip(points,points[1:]):
        face("Conductive trace",(x1+x2)/2,(z1+z2)/2,width,
             math.hypot(x2-x1,z2-z1)+.035,color,math.atan2(x2-x1,z2-z1),y)


def ring(x,z,radius,color,start=0,end=360,width=.08):
    steps=max(3,round((end-start)/24))
    points=[]
    for i in range(steps+1):
        angle=math.radians(start+(end-start)*i/steps)
        points.append((x+radius*math.cos(angle),z+radius*math.sin(angle)))
    trace(points,color,width)


def arrow(x,z,scale,color):
    trace([(x-.32*scale,z-.31*scale),(x+.27*scale,z+.28*scale)],color)
    trace([(x-.02*scale,z+.28*scale),(x+.27*scale,z+.28*scale),
           (x+.27*scale,z-.02*scale)],color)


def skill(label):
    classes = {
        TEAL: ("Arrow","QuickShot","BogCharge","MendingLight","MireGround","MireHook","RenewingCircle","VenomVial"),
        VIOLET: ("BladeFlurry","ShadowRoll","SmokePot","VeilStep"),
        RED: ("Fireball","SearingHalo"),
        AMBER: ("Cleave","IronVow","LanternBolt","PowderKeg","SeismicSlam","Wisps"),
    }
    accent=next(color for color,names in classes.items() if label in names)
    housing("Ceramic substrate",0,0,1.52,1.40,STEEL,.22)
    face("Display glass",0,.04,1.35,1.12,DARK,y=-.13)
    for i in range(3):
        face("Contact pad",-.39+i*.34,-.58,.18,.07,accent,y=-.13)
    if label=="Arrow":
        arrow(0,.01,1.4,accent)
    elif label=="QuickShot":
        for i in range(3):
            arrow(-.32+i*.29,.17-i*.13,.60,accent)
    elif label=="BladeFlurry":
        for x,z in ((-.28,-.04),(0,.12),(.25,-.08)):
            trace([(x-.18,z-.27),(x+.12,z+.19),(x+.22,z+.28)],accent)
    elif label=="BogCharge":
        for x in (-.31,.10):
            trace([(x,-.26),(x+.31,.02),(x,.32)],accent,.13)
    elif label=="Cleave":
        trace([(-.48,-.29),(-.13,-.09),(.30,.39),(.49,.35),(.20,-.04),(-.22,-.27)],accent)
    elif label=="Fireball":
        ring(.13,.12,.23,accent)
        for x,z in ((-.45,-.22),(-.28,-.40),(-.49,.02)):
            trace([(x,z),(x+.28,z+.21)],AMBER)
    elif label=="IronVow":
        trace([(-.36,.34),(.36,.34),(.32,-.02),(0,-.34),(-.32,-.02),(-.36,.34)],accent)
        trace([(0,.17),(0,-.12)],CERAMIC)
    elif label=="LanternBolt":
        trace([(.22,.38),(-.18,.03),(.13,.03),(-.22,-.32)],accent,.14)
    elif label in ("MendingLight","RenewingCircle"):
        trace([(-.20,.04),(.20,.04)],accent,.14)
        trace([(0,-.17),(0,.25)],accent,.14)
        if label=="RenewingCircle":
            ring(0,.04,.39,accent,12,322)
        else:
            for x in (-.40,.40):
                trace([(x,-.20),(x,.23)],CERAMIC,.06)
    elif label=="MireGround":
        for z in (-.21,.04,.29):
            trace([(-.43,z),(-.18,z+.08),(.09,z-.04),(.38,z+.03)],accent)
    elif label=="MireHook":
        trace([(-.34,.32),(.14,.32),(.26,.17),(.26,-.14),(.09,-.30),
               (-.13,-.30),(-.29,-.15),(-.27,.03)],accent,.13)
    elif label in ("PowderKeg","VenomVial","SmokePot"):
        trace([(-.15,.34),(.15,.34),(.15,.16),(.30,.02),(.30,-.24),
               (.17,-.32),(-.22,-.32),(-.30,-.20),(-.30,0),(-.15,.15),(-.15,.34)],accent)
        if label=="PowderKeg":
            trace([(-.12,-.20),(.10,.01),(-.04,.01),(.12,.14)],CERAMIC,.065)
        elif label=="VenomVial":
            trace([(-.16,-.16),(.16,-.16)],accent,.105)
        else:
            for x in (-.40,.37):
                trace([(x,.10),(x-.08,.24),(x,.38)],CERAMIC,.06)
    elif label=="SearingHalo":
        ring(0,.02,.22,accent)
        for i in range(8):
            angle=math.pi*i/4
            trace([(r*math.cos(angle),.02+r*math.sin(angle)) for r in (.32,.43)],AMBER,.07)
    elif label=="SeismicSlam":
        trace([(0,.39),(0,-.06)],accent,.13)
        trace([(-.22,.11),(0,-.12),(.22,.11)],accent)
        trace([(-.48,-.25),(-.24,-.16),(0,-.32),(.24,-.16),(.48,-.25)],CERAMIC,.07)
    elif label=="ShadowRoll":
        ring(.03,.02,.30,accent,-80,220,.12)
        trace([(-.40,-.02),(-.20,-.24),(-.07,-.04)],accent)
    elif label=="VeilStep":
        for x in (-.28,.25):
            trace([(x-.11,-.26),(x+.12,.29)],accent,.13)
        trace([(-.36,.03),(.34,.03)],CERAMIC,.065)
    elif label=="Wisps":
        for x,z in ((-.30,.15),(.28,.18),(0,-.17)):
            ring(x,z,.12,accent,width=.07)
            trace([(x-.07,z+.08),(x+.02,z+.23)],CERAMIC,.06)
    else:
        raise ValueError(label)


def server_hall():
    # Keep the left half dark for title, buttons and translated labels.
    part("Raised floor",(0,4,-.23),(27,28,.4),DARK)
    for row in range(6):
        for col in range(3):
            x=2.4+col*1.65
            y=row*2.7
            part("Rack enclosure",(x,y,1.7),(1.3,1.5,3.4),STEEL)
            for module in range(6):
                z=.37+.47*module
                part("Compute drawer",(x,y-.78,z),(1.14,.11,.39),DARK)
                part("Fibre link",(x-.30,y-.86,z),(.39,.04,.055),TEAL)
                part("Activity lamp",(x+.37,y-.86,z),(.10,.04,.08),AMBER)
    for x in (-2.4,-1.9,1.28):
        part("Aisle guide",(x,4,.015),(.055,26,.025),TEAL if x>0 else STEEL)
    for y in range(0,14,3):
        part("Overhead rail",(0,y,4.15),(16,.21,.23),STEEL)


def icon(name):
    if name == "StartupBackdrop":
        server_hall()
    elif name.startswith("Skill"):
        skill(name[5:])
    elif name.startswith("Portrait"):
        portrait(name)
    elif name=="Helm":
        helmet(CERAMIC,TEAL)
    elif name=="Hood":
        ellipsoid("Flex hood",(0,0,.10),(1.27,.86,1.52),DARK)
        ellipsoid("Respirator",(0,-.31,-.18),(.78,.45,.61),STEEL)
        trace([(-.45,.40),(-.06,.22),(.40,.42)],VIOLET,.12,-.45)
        for side in (-1,1):
            housing("Filter cartridge",side*.43,-.29,.21,.40,CERAMIC,.77,side*.26)
    elif name in ("Breastplate","LeatherVest","ClothTunic"):
        colors={"Breastplate":(STEEL,CERAMIC),"LeatherVest":(DARK,AMBER),"ClothTunic":(CERAMIC,TEAL)}
        vest(*colors[name],name=="Breastplate")
    elif name in ("LootChest","StashChestIcon"):
        crate(name=="StashChestIcon")
    elif name in ("Dagger","ShortSword"):
        blade(name=="Dagger")
    elif name=="ShortBow":
        bow()
    elif name=="HeavyAxe":
        housing("Powered handle",-.13,-.12,.24,1.65,DARK,angle=.20)
        housing("Drive head",.24,.53,.88,.47,CERAMIC,angle=.20)
        face("Cutting jaw",.53,.49,.21,.56,AMBER,.20)
    elif name=="Lantern":
        beacon(TEAL,False)
        trace([(-.25,.58),(-.19,.84),(.19,.84),(.25,.58)],STEEL,.10,-.01)
    elif name=="TorchSconce":
        housing("Bulkhead plate",0,-.06,.46,1.55,DARK,.30)
        for x in (-.34,.34):
            housing("Flood head",x,.40,.48,.54,CERAMIC,.53,x*.8)
            face("Amber lens",x,.40,.32,.32,AMBER,x*.8)
        housing("Cable gland",0,-.61,.24,.31,STEEL)
    elif name=="EmberCenser":
        ellipsoid("Aeration vessel",(0,0,-.22),(1.09,.86,.96),STEEL)
        for x in (-.28,0,.28):
            housing("Heat exhaust",x,.30,.15,.65,RED if x==0 else CERAMIC,.24)
        face("Gauge",0,-.22,.43,.12,AMBER,y=-.45)
        housing("Lower coupling",0,-.68,.46,.24,DARK)
    elif name=="HoodedLantern":
        housing("Survey handle",-.26,-.38,.29,.80,DARK,angle=-.30)
        drum("Projector bezel",0,.23,1.18,.54,STEEL)
        drum("Violet aperture",0,.23,.84,.12,VIOLET,-.34)
        for side in (-1,1):
            housing("Protective hood",side*.51,.42,.18,.65,CERAMIC,.67,side*-.20)
    elif name=="GoldCoin":
        drum("Credit token",0,0,1.39,.20,AMBER)
        drum("Chip inset",0,0,1.06,.09,DARK,-.15)
        for i in range(3):
            face("Bank contact",-.27+i*.27,0,.14,.41+i*.09,AMBER,-.20,y=-.22)
    elif name=="SettingsCog":
        drum("Bearing hub",0,0,1.09,.30,STEEL)
        for i in range(8):
            angle=math.pi*i/4
            housing("Drive tooth",.61*math.sin(angle),.61*math.cos(angle),.26,.33,CERAMIC,.32,angle)
        drum("Bearing race",0,0,.70,.14,AMBER,-.19)
        drum("Axle recess",0,0,.37,.09,DARK,-.28)
    elif name=="WaypointSigil":
        housing("Dock base",0,-.64,1.18,.21,STEEL)
        housing("Locator mast",0,-.35,.20,.63,CERAMIC)
        trace([(0,-.22),(-.49,.20),(-.40,.56),(0,.80),(.40,.56),(.49,.20),(0,-.22)],TEAL,.15)
        drum("Tracking eye",0,.32,.27,.12,AMBER,-.22)
    elif name=="Circlet":
        ring(0,-.02,.58,STEEL,122,418,.20)
        for x in (-.43,.43):
            drum("Temporal interface",x,.37,.37,.33,CERAMIC)
            drum("Neural contact",x,.37,.17,.12,VIOLET,-.22)
    elif name=="CrestSloplike":
        trace([(-.64,.52),(-.18,.51),(.43,-.42),(.18,-.71),(-.64,.52)],RED,.16)
        trace([(-.04,.52),(.62,.52),(.40,.14),(.21,.14)],CERAMIC,.16)
    elif name=="BloodBanner":
        housing("Terminal mast",-.42,0,.13,1.85,STEEL)
        housing("Alert screen",.03,.19,1.02,1.05,DARK)
        for i in range(3):
            face("Status stripe",.04,.46-i*.22,.68-i*.15,.10,RED)
    else:
        raise ValueError(name)


def render(name):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene=bpy.context.scene
    icon(name)
    bpy.ops.object.camera_add(location=(2,-7,2))
    cam=bpy.context.object
    cam.rotation_euler=(-cam.location).to_track_quat('-Z','Y').to_euler()
    cam.data.type='ORTHO'
    cam.data.ortho_scale=2.28
    if name == "StartupBackdrop":
        cam.location=(1.1,-8.7,2.1)
        cam.rotation_euler=(Vector((.4,5,1.6))-cam.location).to_track_quat('-Z','Y').to_euler()
        cam.data.type='PERSP'
        cam.data.lens=25
    scene.camera=cam
    scene.render.engine='BLENDER_WORKBENCH'
    scene.display.shading.color_type='OBJECT'
    scene.display.shading.show_cavity=True
    scene.display.shading.show_shadows=True
    scene.render.film_transparent=name != "StartupBackdrop"
    scene.display.shading.background_type="WORLD"
    scene.render.resolution_x=scene.render.resolution_y=256
    if name=="StartupBackdrop":
        scene.render.resolution_x,scene.render.resolution_y=1920,1080
    scene.render.resolution_percentage=100
    scene.render.filepath=str(MENU / (name+'.png'))
    bpy.ops.render.render(write_still=True)


# Optional filter: blender -b -P equipment.py -- Name1 Name2 ...
# Without names every existing icon is re-rendered. The boss unique icons
# (Unique_*) come from boss_unique_models.py, which renders them from the worn models.
import sys
_wanted = sys.argv[sys.argv.index("--")+1:] if "--" in sys.argv else []
if _wanted:
    for n in _wanted:
        render(n)
else:
    for asset in sorted(MENU.glob('*.png')):
        if asset.stem != "HealingPotion" and not asset.stem.startswith("Unique_"):
            render(asset.stem)
