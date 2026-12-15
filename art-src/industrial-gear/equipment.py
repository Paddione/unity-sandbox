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
    elif name.startswith("Unique_"):
        BOSS_UNIQUES[name]()
    else:
        raise ValueError(name)


# ---- sloplike-boss-uniques: 25 pieces in their boss's palette, emblem bottom right ----
BONE = (.86, .83, .72)
GHOST = (.55, .88, .98)
MARS = (.82, .28, .10)
CHROME = (.80, .83, .86)
GLASS = (.60, .86, .96)
WHITE = (.94, .95, .96)
CLAY = (.80, .46, .33)
CREAM = (.93, .88, .76)
NVGREEN = (.46, .76, .02)
LEATHER = (.06, .05, .05)


def emblem(boss):
    """Small corner mark so the boss reads at a glance in the bag."""
    x, z, y = .66, -.66, -.62
    if boss == "ghost":
        ellipsoid("Ghost mark", (x, y, z+.04), (.30, .12, .34), GHOST)
        for dx in (-.08, .08):
            face("Eye", x+dx, z+.08, .05, .07, DARK, y=y-.07)
    elif boss == "musk":
        trace([(x-.14, z-.14), (x+.14, z+.14)], MARS, .07, y)
        trace([(x-.14, z+.14), (x+.14, z-.14)], CHROME, .07, y-.02)
    elif boss == "altman":
        ring(x, z, .14, GLASS, 0, 360, .06)
        drum("Orb", x, z, .12, .06, WHITE, y-.04)
    elif boss == "maude":
        for a in (0, 60, 120):
            r = math.radians(a)
            trace([(x-.15*math.cos(r), z-.15*math.sin(r)), (x+.15*math.cos(r), z+.15*math.sin(r))], CLAY, .06, y)
    elif boss == "jensen":
        face("Die", x, z, .28, .28, NVGREEN, y=y)
        face("Die core", x, z, .14, .14, LEATHER, y=y-.04)


def glove(main, trim, accent):
    housing("Cuff", -.05, -.55, .70, .34, trim, .60)
    housing("Palm plate", 0, -.08, .78, .66, main, .45)
    for i, x in enumerate((-.27, -.09, .09, .27)):
        housing("Finger", x, .42 + (.05 if i in (1, 2) else 0), .15, .48, main, .36)
        face("Knuckle", x, .20, .14, .10, accent, y=-.25)
    housing("Thumb", .48, -.05, .17, .42, main, .36, -.55)


def boot(main, trim, accent):
    housing("Shaft", -.18, .22, .62, .95, main, .55)
    housing("Foot", .10, -.42, 1.12, .40, main, .58)
    housing("Sole", .12, -.66, 1.20, .12, trim, .62)
    face("Strap", -.18, .25, .64, .10, accent)
    face("Toe cap", .52, -.40, .22, .24, accent, y=-.32)


def belt(main, buckle, accent):
    housing("Band", 0, 0, 1.80, .34, main, .30)
    for x in (-.62, .62):
        face("Rivet", x, 0, .09, .09, accent, y=-.18)
    housing("Buckle", 0, 0, .52, .52, buckle, .38)
    face("Buckle core", 0, 0, .30, .26, accent, y=-.22)


def _afk_farmer():
    bow()
    for i in range(3):
        drum("Bot pip", -.55, .45 - i*.30, .16, .08, GHOST if i == 2 else BONE, -.30)
    trace([(-.20, -.75), (.10, -.75)], GHOST, .06)
    emblem("ghost")


def _boosted_account():
    vest(BONE, GHOST, False)
    ellipsoid("Second self", (.30, .25, .30), (.70, .30, .90), GHOST)
    face("Rank badge", -.30, .40, .26, .18, AMBER, y=-.38)
    emblem("ghost")


def _pilot_visor():
    ellipsoid("Pilot hood", (0, 0, .10), (1.20, .84, 1.40), BONE)
    face("Visor", 0, .18, 1.02, .30, DARK, y=-.42)
    face("Idle scan", -.05, .18, .80, .10, GHOST, y=-.47)
    housing("Antenna", .44, .68, .07, .42, STEEL)
    emblem("ghost")


def _macro_gloves():
    glove(BONE, DARK, GHOST)
    for i in range(3):
        face("Macro key", -.30 + i*.30, -.55, .20, .14, GHOST if i == 1 else STEEL, y=-.36)
    emblem("ghost")


def _alt_tab_treads():
    boot(BONE, DARK, GHOST)
    ellipsoid("Afterimage", (-.55, .25, .20), (.40, .20, .95), GHOST)
    emblem("ghost")


def _mars_ping():
    housing("Launch handle", -.13, -.12, .24, 1.65, CHROME, angle=.20)
    housing("Rocket head", .24, .53, .88, .47, MARS, angle=.20)
    face("Cutting jaw", .53, .49, .21, .56, CHROME, .20)
    ring(.10, .55, .50, MARS, 200, 340, .05)
    emblem("musk")


def _cybertruck_plating():
    trace([(-.62, -.72), (-.62, .30), (0, .70), (.62, .30), (.62, -.72), (-.62, -.72)], CHROME, .22)
    housing("Steel wedge", 0, -.15, 1.08, 1.00, CHROME, .70)
    face("Shatter", -.10, .05, .40, .30, DARK, .55, y=-.40)
    face("Light bar", 0, .38, .92, .06, WHITE, y=-.40)
    emblem("musk")


def _timeline_crown():
    ring(0, -.02, .58, CHROME, 122, 418, .20)
    for i, x in enumerate((-.40, 0, .40)):
        housing("Post", x, .55 + (.12 if i == 1 else 0), .16, .40, MARS, .30)
    face("Tweet bar", 0, -.02, .70, .14, GHOST, y=-.40)
    emblem("musk")


def _fsd_beta_boots():
    boot(CHROME, DARK, MARS)
    for i in range(3):
        face("Lane mark", -.70, .55 - i*.30, .06, .18, WHITE, y=-.30)
    face("Beta tag", -.18, -.02, .34, .12, AMBER, y=-.32)
    emblem("musk")


def _hyperloop_belt():
    belt(CHROME, MARS, WHITE)
    drum("Tube", 0, .32, .36, 1.60, GHOST, 0).rotation_euler = (0, math.pi/2, 0)
    emblem("musk")


def _compute_censer():
    ellipsoid("Datacenter vessel", (0, 0, -.22), (1.09, .86, .96), WHITE)
    for x in (-.30, -.10, .10, .30):
        housing("GPU slot", x, .30, .14, .60, NVGREEN if x in (-.10, .10) else GLASS, .24)
    face("Load gauge", 0, -.22, .43, .12, TEAL, y=-.45)
    emblem("altman")


def _memory_leak_vest():
    vest(GLASS, WHITE, False)
    for i, (x, z) in enumerate(((-.20, -.60), (.05, -.75), (.25, -.62))):
        ellipsoid("Leak drop", (x, -.36, z), (.16, .10, .22), TEAL)
    emblem("altman")


def _agi_soon_helm():
    helmet(WHITE, GLASS)
    for i in range(5):
        face("Hype bar", -.40 + i*.20, .82, .12, .10 + i*.06, TEAL if i == 4 else GLASS, y=-.20)
    emblem("altman")


def _scarcity_sash():
    belt(WHITE, GLASS, TEAL)
    face("Empty slot", .60, .30, .20, .24, DARK, y=-.20)
    face("Empty slot", -.60, .30, .20, .24, DARK, y=-.20)
    emblem("altman")


def _orb_scanner_grips():
    glove(WHITE, GLASS, TEAL)
    drum("Orb", 0, -.05, .46, .30, GLASS, -.32)
    drum("Iris", 0, -.05, .22, .10, DARK, -.48)
    emblem("altman")


def _constitution_lantern():
    beacon(CLAY, False)
    for i in range(3):
        face("Clause", 0, .20 - i*.18, .36, .06, CREAM, y=-.32)
    trace([(-.25, .58), (-.19, .84), (.19, .84), (.25, .58)], CREAM, .10, -.01)
    emblem("maude")


def _rlhf_robe():
    vest(CREAM, CLAY, False)
    for i in range(4):
        face("Feedback stripe", -.30 + i*.20, -.55, .10, .30, CLAY if i % 2 else AMBER, y=-.36)
    emblem("maude")


def _refusal_circlet():
    ring(0, -.02, .58, CREAM, 122, 418, .20)
    drum("Refusal seal", 0, .48, .40, .20, CLAY, -.22)
    trace([(-.12, .36), (.12, .60)], CREAM, .06, -.36)
    emblem("maude")


def _scaling_gauntlets():
    glove(CLAY, STEEL, CREAM)
    for i in range(4):
        face("Scale bar", -.62, -.55 + i*.20, .10 + i*.05, .10, CREAM, y=-.30)
    emblem("maude")


def _slow_down_sabatons():
    boot(CLAY, STEEL, CREAM)
    drum("Brake disc", -.18, -.30, .42, .12, STEEL, -.34)
    drum("Brake core", -.18, -.30, .18, .06, AMBER, -.42)
    emblem("maude")


def _keynote_blade():
    housing("Grip", -.29, -.58, .20, .57, LEATHER, angle=.48)
    housing("Power guard", -.15, -.31, .62, .16, NVGREEN, angle=.48)
    housing("Silicon cutter", .14, .24, .31, 1.28, CHROME, angle=.48)
    face("Energised edge", .21, .25, .085, 1.17, NVGREEN, .48)
    for i in range(3):
        trace([(.05 + i*.12, -.02 + i*.20), (.30 + i*.12, .10 + i*.20)], AMBER, .04)
    emblem("jensen")


def _leather_jacket():
    vest(LEATHER, STEEL, False)
    for sign in (-1, 1):
        face("Lapel", sign*.16, .32, .18, .50, (.12, .11, .10), sign*.30, y=-.36)
    face("Zip", 0, -.12, .05, .95, CHROME, y=-.38)
    emblem("jensen")


def _cuda_moat_crown():
    helmet(LEATHER, NVGREEN)
    ring(0, .70, .45, NVGREEN, 0, 180, .08)
    emblem("jensen")


def _buy_more_belt():
    belt(LEATHER, NVGREEN, AMBER)
    for x in (-.45, -.30, .30, .45):
        drum("Coin", x, .30, .16, .05, AMBER, -.22)
    emblem("jensen")


def _tensor_core_gauntlets():
    glove(LEATHER, STEEL, NVGREEN)
    for i in range(3):
        for j in range(3):
            face("Tensor core", -.16 + i*.16, -.20 + j*.16, .11, .11, NVGREEN if (i+j) % 2 else CHROME, y=-.30)
    emblem("jensen")


BOSS_UNIQUES = {
    "Unique_AfkFarmer": _afk_farmer,
    "Unique_BoostedAccount": _boosted_account,
    "Unique_PilotVisor": _pilot_visor,
    "Unique_MacroGloves": _macro_gloves,
    "Unique_AltTabTreads": _alt_tab_treads,
    "Unique_MarsPing": _mars_ping,
    "Unique_CybertruckPlating": _cybertruck_plating,
    "Unique_TimelineCrown": _timeline_crown,
    "Unique_FsdBetaBoots": _fsd_beta_boots,
    "Unique_HyperloopBelt": _hyperloop_belt,
    "Unique_ComputeCenser": _compute_censer,
    "Unique_MemoryLeakVest": _memory_leak_vest,
    "Unique_AgiSoonHelm": _agi_soon_helm,
    "Unique_ScarcitySash": _scarcity_sash,
    "Unique_OrbScannerGrips": _orb_scanner_grips,
    "Unique_ConstitutionLantern": _constitution_lantern,
    "Unique_RlhfRobe": _rlhf_robe,
    "Unique_RefusalCirclet": _refusal_circlet,
    "Unique_ScalingGauntlets": _scaling_gauntlets,
    "Unique_SlowDownSabatons": _slow_down_sabatons,
    "Unique_KeynoteBlade": _keynote_blade,
    "Unique_LeatherJacket": _leather_jacket,
    "Unique_CudaMoatCrown": _cuda_moat_crown,
    "Unique_BuyMoreBelt": _buy_more_belt,
    "Unique_TensorCoreGauntlets": _tensor_core_gauntlets,
}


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


# Optional filter: blender -b -P equipment.py -- Unique_AfkFarmer Unique_MarsPing ...
# ("-- Unique_*" renders every boss unique, existing or not). Without names every
# existing icon is re-rendered, as before.
import sys
_wanted = sys.argv[sys.argv.index("--")+1:] if "--" in sys.argv else []
if _wanted:
    names = []
    for w in _wanted:
        names += sorted(BOSS_UNIQUES) if w == "Unique_*" else [w]
    for n in names:
        render(n)
else:
    for asset in sorted(MENU.glob('*.png')):
        if asset.stem != "HealingPotion":
            render(asset.stem)
