using UnityEngine;
using B = BossUniqueCatalog;

/// <summary>
/// sloplike-boss-uniques: worn models of the 25 boss pieces in their boss's
/// palette (Geister-Pilot violet ghost, Musk steel and red, Altman PCB green,
/// Maude clay and pearl, Jensen black leather and green). Every unique needs
/// its own geometry (<c>SloplikeHeroArt.Verify</c>), the limb pieces also get
/// a worn look.
/// </summary>
public static partial class HeroGearModels
{
    static readonly Color Ghost = new Color32(140, 104, 214, 255);
    static readonly Color Signal = new Color32(226, 38, 44, 255);
    static readonly Color Pcb = new Color32(36, 150, 84, 255);
    static readonly Color Clay = new Color32(204, 120, 92, 255);
    static readonly Color Nv = new Color32(118, 185, 0, 255);

    static HeroGearModels()
    {
        // ---- Geister-Pilot ----
        Models[B.AfkFarmerId] = new Model(ItemSlot.Weapon, root =>
        {
            for (int side = -1; side <= 1; side += 2)
            {
                Plate(root, "Ghost limb", Ghost, .05f, 0, -.025f,0, .035f,0, .11f,.21f*side,
                    .07f,.37f*side, -.05f,.50f*side, -.02f,.34f*side, .04f,.17f*side);
                Beam(root, "String", Pearl, new Vector3(-.05f,.49f*side,0), new Vector3(-.05f,0,0), .009f);
            }
            Box(root, "Macro box", Dark, new Vector3(.07f,0,0), new Vector3(.07f,.12f,.07f));
            Box(root, "Status LED", Jade, new Vector3(.11f,.03f,0), new Vector3(.02f,.03f,.03f));
        });
        Models[B.BoostedAccountId] = new Model(ItemSlot.Armor, root =>
        {
            Plate(root, "Rank vest", Dark, .08f, .36f, -.31f,.12f, .31f,.12f, .25f,-.33f, -.25f,-.33f);
            for (int i = 0; i < 3; i++)
                Plate(root, "Rank chevron", Ghost, .04f, .41f, -.16f,.04f-i*.10f, 0,-.03f-i*.10f,
                    .16f,.04f-i*.10f, .16f,.00f-i*.10f, 0,-.07f-i*.10f, -.16f,.00f-i*.10f);
        });
        Models[B.PilotVisorId] = new Model(ItemSlot.Helmet, root =>
        {
            Plate(root, "Pilot hood", Dark, .10f, .24f, -.27f,.16f, -.26f,.37f, -.12f,.49f, .12f,.49f,
                .26f,.37f, .27f,.16f);
            Box(root, "Visor glass", Ghost, new Vector3(0,.27f,.31f), new Vector3(.40f,.07f,.03f));
            Box(root, "Antenna", Pearl, new Vector3(.18f,.55f,.20f), new Vector3(.025f,.16f,.025f));
        });
        Models[B.MacroGlovesId] = new Model(ItemSlot.Gloves, root =>
        {
            Band(root, Ghost, .22f, .10f, .38f);
            for (int i = 0; i < 4; i++)
                Box(root, "Macro key", Pearl, new Vector3(-.12f+i*.08f,.30f,.11f), new Vector3(.06f,.05f,.04f));
        });
        Models[B.AltTabTreadsId] = new Model(ItemSlot.Boots, root =>
        {
            Plate(root, "Tread sole", Dark, .05f, 0f, -.15f,-.11f, .15f,-.11f, .13f,.33f, -.13f,.33f);
            Beam(root, "Tab strap", Ghost, new Vector3(-.12f,.20f,.03f), new Vector3(.12f,.28f,.03f), .04f);
            Crystal(root, "Echo heel", Ghost, new Vector3(-.10f,.02f,-.06f), new Vector3(.08f,.12f,.05f));
        });

        // ---- Musk ----
        Models[B.MarsPingId] = new Model(ItemSlot.Weapon, root =>
        {
            Grip(root, .48f);
            Plate(root, "Rocket axe head", Iron, .07f, 0,
                -.05f,.36f, -.05f,.60f, .20f,.70f, .30f,.52f, .18f,.36f);
            Crystal(root, "Mars core", Signal, new Vector3(.14f,.53f,.04f), new Vector3(.10f,.10f,.04f));
        });
        Models[B.CybertruckPlatingId] = new Model(ItemSlot.Armor, root =>
        {
            Plate(root, "Angular steel", Iron, .10f, .36f, -.34f,.12f, 0,.18f, .34f,.12f, .34f,-.32f, -.34f,-.32f);
            Beam(root, "Cracked window", Pearl, new Vector3(-.18f,.06f,.42f), new Vector3(.10f,-.18f,.42f), .025f);
            Beam(root, "Crack branch", Pearl, new Vector3(-.02f,-.06f,.42f), new Vector3(.16f,.02f,.42f), .02f);
        });
        Models[B.TimelineCrownId] = new Model(ItemSlot.Helmet, root =>
        {
            Band(root, Dark, .27f, .20f, .52f);
            Plate(root, "X sigil", Pearl, .04f, .27f, -.10f,.30f, -.06f,.30f, .10f,.48f, .06f,.48f);
            Plate(root, "X sigil cross", Pearl, .04f, .27f, .06f,.30f, .10f,.30f, -.06f,.48f, -.10f,.48f);
        });
        Models[B.FsdBetaBootsId] = new Model(ItemSlot.Boots, root =>
        {
            Box(root, "Shaft", Iron, new Vector3(0f,.17f,0f), new Vector3(.27f,.42f,.24f));
            Box(root, "Sensor strip", Signal, new Vector3(0f,.30f,.13f), new Vector3(.20f,.04f,.03f));
            Box(root, "Sole", Dark, new Vector3(0f,-.07f,.03f), new Vector3(.30f,.07f,.36f));
        });
        Models[B.HyperloopBeltId] = new Model(ItemSlot.Belt, root =>
        {
            Band(root, Iron, .29f, .10f, .17f);
            Beam(root, "Tube", Pearl, new Vector3(-.24f,.10f,.24f), new Vector3(.24f,.10f,.24f), .07f);
            Box(root, "Pod", Signal, new Vector3(.12f,.10f,.27f), new Vector3(.08f,.05f,.05f));
        });

        // ---- RAM Altman ----
        Models[B.ComputeCenserId] = new Model(ItemSlot.Weapon, root =>
        {
            Beam(root, "Censer chain", Iron, Vector3.zero, new Vector3(0,-.19f,0), .03f);
            Box(root, "GPU housing", Dark, new Vector3(0,-.38f,0), new Vector3(.28f,.18f,.18f));
            for (int i = -1; i <= 1; i++)
                Box(root, "Fan", Pcb, new Vector3(i*.09f,-.38f,.10f), new Vector3(.07f,.07f,.02f));
        });
        Models[B.MemoryLeakVestId] = new Model(ItemSlot.Armor, root =>
        {
            Plate(root, "PCB vest", Pcb, .08f, .36f, -.30f,.11f, .30f,.11f, .24f,-.34f, -.24f,-.34f);
            for (int i = 0; i < 4; i++)
                Box(root, "RAM stick", Dark, new Vector3(-.18f+i*.12f,-.05f,.42f), new Vector3(.05f,.30f,.03f));
        });
        Models[B.AgiSoonHelmId] = new Model(ItemSlot.Helmet, root =>
        {
            Band(root, Pearl, .29f, .20f, .55f);
            Crystal(root, "Loading orb", Pcb, new Vector3(0,.46f,.18f), new Vector3(.20f,.20f,.16f));
            Box(root, "Progress bar", Pcb, new Vector3(0,.30f,.30f), new Vector3(.32f,.04f,.02f));
        });
        Models[B.ScarcitySashId] = new Model(ItemSlot.Belt, root =>
        {
            Band(root, Dark, .30f, .10f, .19f);
            foreach (float x in new[] { -.18f, 0f, .18f })
                Box(root, "Hoarded chip", Pcb, new Vector3(x,.10f,.27f), new Vector3(.09f,.09f,.04f));
        });
        Models[B.OrbScannerGripsId] = new Model(ItemSlot.Gloves, root =>
        {
            Band(root, Pearl, .23f, .10f, .41f);
            Crystal(root, "Iris orb", Iron, new Vector3(0f,.31f,.12f), new Vector3(.15f,.15f,.08f));
            Box(root, "Iris lens", Pcb, new Vector3(0f,.31f,.16f), new Vector3(.06f,.06f,.02f));
        });

        // ---- Maude ----
        Models[B.ConstitutionLanternId] = new Model(ItemSlot.Weapon, root =>
        {
            Beam(root, "Lantern bail", Brass, Vector3.zero, new Vector3(0,-.16f,0), .03f);
            Box(root, "Lantern roof", Clay, new Vector3(0,-.18f,0), new Vector3(.24f,.06f,.24f));
            Box(root, "Charter glass", Pearl, new Vector3(0,-.33f,0), new Vector3(.17f,.24f,.17f));
            Box(root, "Lantern base", Clay, new Vector3(0,-.47f,0), new Vector3(.22f,.05f,.22f));
        });
        Models[B.RlhfRobeId] = new Model(ItemSlot.Armor, root =>
        {
            Plate(root, "Feedback robe", Pearl, .06f, .36f, -.36f,.11f, .36f,.11f, .30f,-.40f, -.30f,-.40f);
            Plate(root, "Thumb up", Clay, .04f, .40f, -.20f,-.02f, -.08f,-.02f, -.08f,.10f, -.13f,.14f, -.20f,.06f);
            Plate(root, "Thumb down", Iron, .04f, .40f, .08f,-.02f, .20f,-.02f, .20f,-.12f, .13f,-.16f, .08f,-.10f);
        });
        Models[B.RefusalCircletId] = new Model(ItemSlot.Helmet, root =>
        {
            Band(root, Clay, .26f, .20f, .51f);
            Plate(root, "Stop sign", Signal, .04f, .27f, -.07f,.30f, .07f,.30f, .12f,.36f, .12f,.46f,
                .07f,.52f, -.07f,.52f, -.12f,.46f, -.12f,.36f);
        });
        Models[B.ScalingGauntletsId] = new Model(ItemSlot.Gloves, root =>
        {
            Band(root, Clay, .24f, .10f, .43f);
            Box(root, "Cap plate", Pearl, new Vector3(0f,.31f,.11f), new Vector3(.30f,.08f,.05f));
            Box(root, "Limiter dial", Brass, new Vector3(.14f,.20f,.13f), new Vector3(.06f,.06f,.04f));
        });
        Models[B.SlowDownSabatonsId] = new Model(ItemSlot.Boots, root =>
        {
            Box(root, "Shaft", Clay, new Vector3(0f,.19f,0f), new Vector3(.31f,.45f,.27f));
            Box(root, "Speed limit plate", Pearl, new Vector3(0f,.22f,.15f), new Vector3(.18f,.18f,.03f));
            Box(root, "Heavy sole", Iron, new Vector3(0f,-.09f,.02f), new Vector3(.34f,.09f,.36f));
        });

        // ---- Jensen ----
        Models[B.KeynoteBladeId] = new Model(ItemSlot.Weapon, root =>
        {
            Grip(root);
            Plate(root, "Keynote blade", Dark, .045f, 0,
                -.05f,.17f, -.06f,.60f, .02f,.74f, .07f,.60f, .06f,.17f);
            Beam(root, "Heat trace", Nv, new Vector3(0,.20f,.028f), new Vector3(.005f,.62f,.028f), .02f);
        });
        Models[B.LeatherJacketId] = new Model(ItemSlot.Armor, root =>
        {
            Plate(root, "Leather jacket", Dark, .09f, .36f, -.35f,.13f, -.08f,.16f, 0,-.06f, .08f,.16f,
                .35f,.13f, .30f,-.36f, -.30f,-.36f);
            Beam(root, "Zip", Iron, new Vector3(0,-.06f,.42f), new Vector3(0,-.34f,.42f), .02f);
            Box(root, "Collar", Dark, new Vector3(0,.15f,.40f), new Vector3(.30f,.05f,.04f));
        });
        Models[B.CudaMoatCrownId] = new Model(ItemSlot.Helmet, root =>
        {
            Band(root, Dark, .30f, .20f, .56f);
            for (int i = 0; i < 6; i++)
                Box(root, "Moat block", Nv, new Vector3(-.25f+i*.10f,.33f,.25f), new Vector3(.07f,.10f,.05f));
        });
        Models[B.BuyMoreBeltId] = new Model(ItemSlot.Belt, root =>
        {
            Band(root, Dark, .28f, .10f, .16f);
            Box(root, "Price tag", Nv, new Vector3(.20f,-.04f,.22f), new Vector3(.10f,.14f,.02f));
            Box(root, "Buckle", Brass, new Vector3(0f,.10f,.29f), new Vector3(.14f,.10f,.04f));
        });
        Models[B.TensorCoreGauntletsId] = new Model(ItemSlot.Gloves, root =>
        {
            Band(root, Dark, .25f, .10f, .44f);
            for (int i = 0; i < 3; i++)
                Box(root, "Tensor core", Nv, new Vector3(-.10f+i*.10f,.30f,-.12f), new Vector3(.07f,.07f,.05f));
        });

        // Worn looks of the limb pieces.
        Limbs[B.MacroGlovesId] = new LimbLook(ItemSlot.Gloves, Ghost, Pearl, 0, 1);
        Limbs[B.AltTabTreadsId] = new LimbLook(ItemSlot.Boots, Dark, Ghost, 0, 2);
        Limbs[B.FsdBetaBootsId] = new LimbLook(ItemSlot.Boots, Iron, Signal, 1, 3);
        Limbs[B.HyperloopBeltId] = new LimbLook(ItemSlot.Belt, Iron, Signal, 1, 4);
        Limbs[B.ScarcitySashId] = new LimbLook(ItemSlot.Belt, Dark, Pcb, 2, 5);
        Limbs[B.OrbScannerGripsId] = new LimbLook(ItemSlot.Gloves, Pearl, Pcb, 1, 6);
        Limbs[B.ScalingGauntletsId] = new LimbLook(ItemSlot.Gloves, Clay, Pearl, 2, 7);
        Limbs[B.SlowDownSabatonsId] = new LimbLook(ItemSlot.Boots, Clay, Iron, 2, 8);
        Limbs[B.BuyMoreBeltId] = new LimbLook(ItemSlot.Belt, Dark, Nv, 0, 9);
        Limbs[B.TensorCoreGauntletsId] = new LimbLook(ItemSlot.Gloves, Dark, Nv, 2, 10);
    }
}
