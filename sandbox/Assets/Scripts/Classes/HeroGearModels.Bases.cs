using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// sloplike-hero-gear-display: worn looks for the non-unique armour and
/// helmet bases, so every equipped body piece is visible. Rarity only changes
/// the accent colour; the key carries it to network mirrors
/// (<c>Breastplate</c> = magic, <c>Breastplate:rare</c> = rare).
/// </summary>
public static partial class HeroGearModels
{
    const string RareSuffix = ":rare";
    static readonly Color MagicAccent = new Color32(86, 140, 236, 255);
    static readonly Color RareAccent = new Color32(240, 206, 74, 255);
    static readonly Color Sash = new Color32(92, 66, 48, 255);

    readonly struct BaseLook
    {
        public readonly ItemSlot Slot;
        public readonly Action<Transform, Color> Build;
        public BaseLook(ItemSlot slot, Action<Transform, Color> build) { Slot = slot; Build = build; }
    }

    // Chest mount: front surface at z ≈ +.36, back at z ≈ -.36, shoulders at y ≈ .13, waist at y ≈ -.37.
    // Helmet mount (Create offsets and widens it): crown band at y ≈ .20, skull top at y ≈ .50.
    static readonly Dictionary<string, BaseLook> BaseLooks = new Dictionary<string, BaseLook>(StringComparer.Ordinal)
    {
        ["ClothTunic"] = new BaseLook(ItemSlot.Armor, (root, accent) =>
        {
            Plate(root, "Tunic front", Cloth, .05f, .36f, -.31f,.12f, -.10f,.15f, 0,.06f, .10f,.15f, .31f,.12f,
                .28f,-.36f, -.28f,-.36f);
            Plate(root, "Tunic back", Cloth, .05f, -.36f, -.31f,.12f, .31f,.12f, .28f,-.36f, -.28f,-.36f);
            Ring(root, "Tunic sash", Sash, .33f, .385f, -.26f, .055f);
            Beam(root, "Collar trim", accent, new Vector3(-.10f,.15f,.39f), new Vector3(0,.06f,.39f), .03f);
            Beam(root, "Collar trim", accent, new Vector3(0,.06f,.39f), new Vector3(.10f,.15f,.39f), .03f);
        }),
        ["LeatherVest"] = new BaseLook(ItemSlot.Armor, (root, accent) =>
        {
            Plate(root, "Vest left panel", Leather, .075f, .36f, -.32f,.12f, -.05f,.10f, -.04f,-.34f, -.29f,-.32f);
            Plate(root, "Vest right panel", Leather, .075f, .36f, .05f,.10f, .32f,.12f, .29f,-.32f, .04f,-.34f);
            Plate(root, "Vest back", Leather, .075f, -.36f, -.32f,.12f, .32f,.12f, .29f,-.33f, -.29f,-.33f);
            for (int side = -1; side <= 1; side += 2)
                Beam(root, "Shoulder strap", Dark, new Vector3(side*.20f,.15f,.38f), new Vector3(side*.20f,.15f,-.38f), .06f);
            for (int i = 0; i < 3; i++)
                Box(root, "Vest buckle", accent, new Vector3(0,.02f-i*.12f,.41f), new Vector3(.12f,.04f,.03f));
        }),
        ["Breastplate"] = new BaseLook(ItemSlot.Armor, (root, accent) =>
        {
            Plate(root, "Breastplate front", Iron, .10f, .36f, -.33f,.13f, -.12f,.17f, .12f,.17f, .33f,.13f,
                .27f,-.22f, 0,-.34f, -.27f,-.22f);
            Plate(root, "Breastplate back", Iron, .09f, -.36f, -.33f,.13f, .33f,.13f, .28f,-.30f, -.28f,-.30f);
            for (int side = -1; side <= 1; side += 2)
                Box(root, "Pauldron", Iron, new Vector3(side*.37f,.10f,0), new Vector3(.18f,.10f,.42f));
            Box(root, "Breastplate ridge", accent, new Vector3(0,-.06f,.42f), new Vector3(.05f,.32f,.03f));
        }),
        ["Hood"] = new BaseLook(ItemSlot.Helmet, (root, accent) =>
        {
            Plate(root, "Hood cowl", Cloth, .10f, .24f, -.26f,.17f, -.26f,.38f, -.11f,.50f, .11f,.50f,
                .26f,.38f, .26f,.17f, .13f,.33f, -.13f,.33f);
            Plate(root, "Hood back", Cloth, .10f, -.24f, -.26f,.14f, -.26f,.38f, -.11f,.50f, .11f,.50f,
                .26f,.38f, .26f,.14f);
            Band(root, Cloth, .27f, .45f, .52f);
            Beam(root, "Hood hem", accent, new Vector3(-.13f,.33f,.30f), new Vector3(.13f,.33f,.30f), .03f);
        }),
        ["Helm"] = new BaseLook(ItemSlot.Helmet, (root, accent) =>
        {
            Band(root, Iron, .28f, .20f, .55f);
            Plate(root, "Helm skull", Iron, .44f, 0, -.27f,.20f, -.24f,.40f, -.12f,.52f, .12f,.52f,
                .24f,.40f, .27f,.20f);
            Box(root, "Nose guard", Iron, new Vector3(0,.15f,.29f), new Vector3(.06f,.16f,.04f));
            Box(root, "Helm crest", accent, new Vector3(0,.54f,0), new Vector3(.05f,.06f,.40f));
        }),
        ["Circlet"] = new BaseLook(ItemSlot.Helmet, (root, accent) =>
        {
            Band(root, Brass, .26f, .22f, .52f);
            Crystal(root, "Circlet gem", accent, new Vector3(0,.29f,.27f), new Vector3(.10f,.13f,.05f));
        }),
    };

    /// <summary>
    /// Art key of a worn armour or helmet: the unique id when it has a model,
    /// else the base look (with <c>:rare</c> for rares and model-less uniques);
    /// null when empty or another slot.
    /// </summary>
    public static string BodyVisualKey(ItemInstance item)
    {
        if (Equipment.IsBlank(item) || (item.slot != ItemSlot.Armor && item.slot != ItemSlot.Helmet)) return null;
        if (item.rarity == ItemRarity.Unique && IsKnown(item.uniqueId, item.slot)) return item.uniqueId;
        if (item.baseType == null || !BaseLooks.TryGetValue(item.baseType, out var look) || look.Slot != item.slot)
            return null;
        return item.rarity == ItemRarity.Magic ? item.baseType : item.baseType + RareSuffix;
    }

    static bool TryBaseLook(string key, ItemSlot slot, out BaseLook look, out Color accent)
    {
        accent = MagicAccent;
        look = default;
        if (key == null) return false;
        string baseType = key;
        if (key.EndsWith(RareSuffix, StringComparison.Ordinal))
        {
            baseType = key.Substring(0, key.Length - RareSuffix.Length);
            accent = RareAccent;
        }
        return BaseLooks.TryGetValue(baseType, out look) && look.Slot == slot;
    }
}
