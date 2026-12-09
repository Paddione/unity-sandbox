using UnityEngine;

/// <summary>
/// Ashen-fen art bible, single source for every menu color.
/// Style: gothic ashen-fen dark fantasy — charred stone panels, ember-gold
/// trim, parchment text, blood-red life. Mood: torchlight ember key with a
/// cool fen-night shadow bounce.
/// Every menu script reads these; no literal <c>Color.*</c> outside this file
/// and <see cref="LootDrop"/> rarity colors (gameplay, kept in sync).
/// </summary>
public static class DiabloPalette
{
    public static readonly Color Panel = new Color(0.078f, 0.063f, 0.102f, 0.96f); // #14101A crypt
    public static readonly Color PanelEdge = new Color(0.23f, 0.18f, 0.13f, 1f);   // #3A2E22 bronze
    public static readonly Color TrimGold = new Color(0.95f, 0.69f, 0.20f, 1f);    // #F2B134 ember
    public static readonly Color Parchment = new Color(0.91f, 0.85f, 0.75f, 1f);   // #E8D9BE
    public static readonly Color ParchmentDim = new Color(0.65f, 0.60f, 0.52f, 1f);
    public static readonly Color Abyss = new Color(0.043f, 0.035f, 0.063f, 1f);    // #0B0910
    public static readonly Color Blood = new Color(0.70f, 0.07f, 0.09f, 1f);       // #B31217
    public static readonly Color SlotEmpty = new Color(0.10f, 0.09f, 0.12f, 1f);
    public static readonly Color TabActive = new Color(0.28f, 0.21f, 0.13f, 1f);
    public static readonly Color TabInactive = new Color(0.13f, 0.11f, 0.15f, 1f);
    public static readonly Color ButtonPrimary = new Color(0.46f, 0.10f, 0.10f, 1f);
    public static readonly Color ButtonSecondary = new Color(0.17f, 0.14f, 0.19f, 1f);
    public static readonly Color TooltipBg = new Color(0.055f, 0.045f, 0.075f, 0.96f);
    public static readonly Color GoldBright = new Color(0.98f, 0.80f, 0.28f, 1f);
    public static readonly Color LanternEmber = new Color(0.96f, 0.56f, 0.18f, 1f);
    public static readonly Color FenSteel = new Color(0.55f, 0.72f, 0.88f, 1f);
    public static readonly Color RogueVerdant = new Color(0.56f, 0.80f, 0.46f, 1f); // #8FCC75 fen-moss
    public static readonly Color DisabledText = new Color(0.45f, 0.42f, 0.38f, 1f);
    // HUD redesign (canvas "HUD im Spiel").
    public static readonly Color Shield = new Color(0.55f, 0.72f, 0.88f, 1f);        // #8CB7E0
    public static readonly Color CooldownVeil = new Color(0.043f, 0.035f, 0.063f, 0.78f);
    public static readonly Color MagicText = new Color(0.43f, 0.61f, 0.95f, 1f);     // #6E9BF2
    public static readonly Color EffectEmber = new Color(1f, 0.60f, 0.30f, 1f);      // #FF9A4D
    public static readonly Color GoldCoin = new Color(0.98f, 0.80f, 0.28f, 1f);      // #FACC47
    public static readonly Color HudPanel = new Color(0.078f, 0.063f, 0.102f, 0.90f);
    public static readonly Color BarTrack = new Color(0.043f, 0.035f, 0.063f, 1f);
    public static readonly Color ButtonPlain = new Color(0.17f, 0.14f, 0.19f, 1f);   // #2B2330
    // Menu redesign (canvas page "Menüs", docs/ui-redesign/menues-spec.md).
    public static readonly Color MenuPanel = new Color(0.078f, 0.063f, 0.102f, 1f);  // #14101A opaque
    public static readonly Color MenuInset = new Color(0.059f, 0.047f, 0.075f, 1f);  // #0F0C13 fields, status rows
    public static readonly Color MenuInsetEdge = new Color(0.165f, 0.133f, 0.188f, 1f); // #2A2230
    public static readonly Color MenuRowLine = new Color(0.133f, 0.106f, 0.153f, 1f); // #221B27
    public static readonly Color MenuChip = new Color(0.102f, 0.082f, 0.125f, 1f);   // #1A1520
    public static readonly Color MenuChipActive = new Color(0.169f, 0.125f, 0.094f, 1f); // #2B2018
    public static readonly Color MenuGoldButton = new Color(0.122f, 0.094f, 0.071f, 1f); // #1F1812
    public static readonly Color MenuPrimary = new Color(0.463f, 0.102f, 0.102f, 1f); // #761A1A
    public static readonly Color MenuPrimaryEdge = new Color(0.627f, 0.188f, 0.188f, 1f); // #A03030
    public static readonly Color MenuDanger = new Color(0.169f, 0.078f, 0.094f, 1f);  // #2B1418
    public static readonly Color MenuDangerText = new Color(0.949f, 0.627f, 0.627f, 1f); // #F2A0A0
    public static readonly Color MenuPreview = new Color(0.067f, 0.051f, 0.086f, 1f); // #110D16
    public static readonly Color MenuSwitchOn = new Color(0.353f, 0.247f, 0.078f, 1f); // #5A3F14
    public static readonly Color MenuKnobOff = new Color(0.420f, 0.373f, 0.322f, 1f); // #6B5F52
    public static readonly Color MenuScrim = new Color(0.020f, 0.016f, 0.031f, 0.62f); // rgba(5,4,8,.62)
    public static readonly Color MenuSkillText = new Color(0.812f, 0.761f, 0.675f, 1f); // #CFC2AC
    public static readonly Color MenuRing = new Color(0.95f, 0.69f, 0.20f, 0.20f);   // gold ring, drawn by 4 outline copies
    public static readonly Color MenuWarnRing = new Color(0.70f, 0.07f, 0.09f, 0.30f); // blood ring (warning dialogs)

    public static Color ClassAccent(string classId)
    {
        if (classId == ClassCatalog.HeroId) return EffectEmber; // Normalo: orange (menu canvas)
        if (classId == ClassCatalog.LanternbearerId) return LanternEmber;
        if (classId == ClassCatalog.RogueId) return RogueVerdant;
        return FenSteel;
    }

    public static Color Rarity(ItemRarity rarity)
    {
        switch (rarity)
        {
            case ItemRarity.Unique: return new Color(1f, 0.48f, 0.10f, 1f); // ember
            case ItemRarity.Rare: return new Color(0.95f, 0.76f, 0.19f, 1f); // gold
            default: return new Color(0.35f, 0.55f, 0.94f, 1f); // magic blue
        }
    }

    public static string ToHex(Color c)
    {
        return $"#{(int)(c.r * 255):X2}{(int)(c.g * 255):X2}{(int)(c.b * 255):X2}";
    }
}
