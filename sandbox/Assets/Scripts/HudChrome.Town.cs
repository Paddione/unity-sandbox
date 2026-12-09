using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Item filter of the town panels (vendor wares, stash): one chip per value.</summary>
public enum TownFilter { All, Weapons, Armor, Consumables }

/// <summary>
/// Town panel kit (sloplike-ui-stadt): item tiles in a scrollable grid, the
/// filter chip bar, the compare card and the key-hint footer. Builds on the
/// menu kit in HudChrome.Menu.cs; spec in docs/ui-redesign/stadt-spec.md.
/// </summary>
public static partial class HudChrome
{
    public static readonly TownFilter[] TownFilters =
        { TownFilter.All, TownFilter.Weapons, TownFilter.Armor, TownFilter.Consumables };

    /// <summary>Pure filter rule: weapons, wearable armor pieces, consumables.</summary>
    public static bool MatchesFilter(ItemInstance item, TownFilter filter)
    {
        if (item == null) return false;
        switch (filter)
        {
            case TownFilter.Weapons: return item.slot == ItemSlot.Weapon;
            case TownFilter.Consumables: return item.slot == ItemSlot.Consumable;
            case TownFilter.Armor: return item.slot != ItemSlot.Weapon && item.slot != ItemSlot.Consumable;
            default: return true;
        }
    }

    public static string FilterLabel(TownFilter filter)
    {
        switch (filter)
        {
            case TownFilter.Weapons: return Loc.T("town.filter.weapons");
            case TownFilter.Armor: return Loc.T("town.filter.armor");
            case TownFilter.Consumables: return Loc.T("town.filter.consumables");
            default: return Loc.T("town.filter.all");
        }
    }

    /// <summary>Row of filter chips ("Filter_All", "Filter_Weapons", ...); chips[i] matches TownFilters[i].</summary>
    public static Button[] FilterBar(Transform parent, string name, TownFilter current, Action<TownFilter> onPick)
    {
        var row = Row(parent, name, MenuButtonHeight, 8f);
        var chips = new Button[TownFilters.Length];
        for (int i = 0; i < TownFilters.Length; i++)
        {
            var f = TownFilters[i];
            chips[i] = Chip(row.transform, "Filter_" + f, FilterLabel(f), f == current, () => onPick(f));
        }
        return chips;
    }

    /// <summary>Restyle a filter bar after a pick.</summary>
    public static void StyleFilterBar(Button[] chips, TownFilter current)
    {
        if (chips == null) return;
        for (int i = 0; i < chips.Length && i < TownFilters.Length; i++)
            StyleChip(chips[i], TownFilters[i] == current);
    }

    /// <summary>
    /// Scroll/Viewport/&lt;rowsName&gt; with a GridLayoutGroup of square tiles
    /// (fixed column count, content grows downward).
    /// </summary>
    public static Transform TileGrid(Transform parent, string rowsName, float cell, float spacing, int columns, float height)
    {
        var scrollGo = new GameObject("Scroll", typeof(RectTransform));
        scrollGo.transform.SetParent(parent, false);
        DiabloUIFactory.SetLayout(scrollGo, prefH: height, flexW: 1f);
        var sr = scrollGo.AddComponent<ScrollRect>();
        sr.horizontal = false;
        sr.vertical = true;
        sr.scrollSensitivity = 28f;
        sr.movementType = ScrollRect.MovementType.Clamped;

        var vp = new GameObject("Viewport", typeof(RectTransform));
        vp.transform.SetParent(scrollGo.transform, false);
        vp.AddComponent<RectMask2D>();
        var vpImg = vp.AddComponent<Image>();
        vpImg.color = new Color(0f, 0f, 0f, 0.01f);
        var vpr = (RectTransform)vp.transform;
        Stretch(vpr, 0f);
        sr.viewport = vpr;

        var rows = new GameObject(rowsName, typeof(RectTransform));
        rows.transform.SetParent(vp.transform, false);
        var rr = (RectTransform)rows.transform;
        rr.anchorMin = new Vector2(0f, 1f);
        rr.anchorMax = new Vector2(1f, 1f);
        rr.pivot = new Vector2(0.5f, 1f);
        rr.offsetMin = rr.offsetMax = Vector2.zero;
        var grid = rows.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(cell, cell);
        grid.spacing = new Vector2(spacing, spacing);
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = columns;
        grid.startAxis = GridLayoutGroup.Axis.Horizontal;
        grid.childAlignment = TextAnchor.UpperLeft;
        var csf = rows.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        sr.content = rr;
        return rows.transform;
    }

    /// <summary>
    /// Square item tile: rarity slot frame, icon, optional bottom caption
    /// ("Price": cost, yield), gold ring when selected.
    /// </summary>
    public static Button ItemTile(Transform parent, string name, ItemInstance item, string caption, Color captionColor,
        bool selected, UnityAction onClick, UnityAction onHover = null)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var bg = go.AddComponent<Image>();
        bg.sprite = DiabloMenuArt.SlotBackground(item != null ? item.rarity : (ItemRarity?)null, 96);
        bg.type = Image.Type.Sliced;
        var ring = go.AddComponent<Outline>();
        ring.effectColor = selected ? DiabloPalette.TrimGold : (item != null ? DiabloPalette.Rarity(item.rarity) : DiabloPalette.PanelEdge);
        ring.effectDistance = selected ? new Vector2(2f, -2f) : new Vector2(1f, -1f);
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = bg;
        if (onClick != null) btn.onClick.AddListener(onClick);

        if (item != null)
        {
            var icon = Img(go.transform, "Icon", DiabloMenuArt.ItemIcon(item.baseType, item.rarity), Color.white);
            icon.preserveAspect = true;
            Stretch(icon.rectTransform, 8f);
            if (!string.IsNullOrEmpty(caption)) icon.rectTransform.offsetMin = new Vector2(8f, 22f);
        }
        if (!string.IsNullOrEmpty(caption))
        {
            var t = Body(go.transform, "Price", caption, 13, captionColor, TextAnchor.LowerCenter, bold: true);
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.raycastTarget = false;
            Stretch(t.rectTransform, 3f);
        }
        if (onHover != null && EventSystem.current != null)
        {
            var trig = go.AddComponent<EventTrigger>();
            var entry = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
            entry.callback.AddListener(_ => onHover());
            trig.triggers.Add(entry);
        }
        return btn;
    }


    /// <summary>Scroll/Viewport/&lt;rowsName&gt; with a vertical list of full-width rows.</summary>
    public static Transform ListScroll(Transform parent, string rowsName, float height, float spacing = 8f)
    {
        var rows = TileGrid(parent, rowsName, 10f, spacing, 1, height);
        var go = rows.gameObject;
        UnityEngine.Object.DestroyImmediate(go.GetComponent<GridLayoutGroup>());
        var v = go.AddComponent<VerticalLayoutGroup>();
        v.spacing = spacing;
        v.childControlWidth = true;
        v.childControlHeight = false;
        v.childForceExpandWidth = true;
        v.childForceExpandHeight = false;
        return rows;
    }

    /// <summary>48 px selectable list row (chip look): gold when selected, dim and inert when locked.</summary>
    public static Button ListRow(Transform parent, string name, string label, string tail, bool selected, bool locked, UnityAction onClick)
    {
        var b = MenuButton(parent, name, label, MenuButtonKind.Plain, onClick, 16, 48f);
        DiabloUIFactory.SetLayout(b.gameObject, prefH: 48f, flexW: 1f);
        AlignLeft(b);
        StyleChip(b, selected);
        if (locked)
        {
            b.interactable = false;
            var t = b.transform.Find("Label")?.GetComponent<Text>();
            if (t != null) t.color = DiabloPalette.DisabledText;
        }
        if (!string.IsNullOrEmpty(tail))
        {
            var tt = Body(b.transform, "Tail", tail, 14, DiabloPalette.ParchmentDim, TextAnchor.MiddleRight);
            tt.horizontalOverflow = HorizontalWrapMode.Overflow;
            Stretch(tt.rectTransform, 0f);
            tt.rectTransform.offsetMax = new Vector2(-14f, 0f);
        }
        return b;
    }

    /// <summary>Inset card with a rich-text body (item vs. equipped comparison).</summary>
    public static Text CompareCard(Transform parent, string name, string text, float height)
    {
        var box = Inset(parent, name, height);
        var t = Body(box.transform, "CompareText", text, 15, DiabloPalette.Parchment, TextAnchor.UpperLeft);
        t.supportRichText = true;
        t.verticalOverflow = VerticalWrapMode.Truncate;
        Stretch(t.rectTransform, 14f);
        return t;
    }

    /// <summary>Gold/material style stat tile (dim caption over a Cinzel value).</summary>
    public static Text StatTile(Transform parent, string name, string caption, float width = -1f)
    {
        var box = Inset(parent, name, 64f);
        if (width > 0f) DiabloUIFactory.SetLayout(box.gameObject, prefH: 64f, prefW: width);
        else DiabloUIFactory.SetLayout(box.gameObject, prefH: 64f, flexW: 1f);
        var c = Body(box.transform, "Caption", caption, 13, DiabloPalette.ParchmentDim, TextAnchor.UpperLeft);
        Anchor(c.rectTransform, new Vector2(0f, 1f), new Vector2(16f, -10f), new Vector2(400f, 18f));
        c.rectTransform.pivot = new Vector2(0f, 1f);
        var v = Display(box.transform, "Value", "", 21, DiabloPalette.GoldCoin, TextAnchor.LowerLeft);
        Stretch(v.rectTransform, 0f);
        v.rectTransform.offsetMin = new Vector2(16f, 8f);
        return v;
    }

    /// <summary>44 px footer with a top rule and key badges ("V öffnet und schließt").</summary>
    public static RectTransform KeyFooter(Transform parent, string name, params (string key, string label)[] hints)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        DiabloUIFactory.SetLayout(go, prefH: 44f, flexW: 1f);
        var rule = Img(go.transform, "Line", null, DiabloPalette.PanelEdge);
        rule.rectTransform.anchorMin = new Vector2(0f, 1f);
        rule.rectTransform.anchorMax = new Vector2(1f, 1f);
        rule.rectTransform.pivot = new Vector2(0.5f, 1f);
        rule.rectTransform.sizeDelta = new Vector2(0f, 1f);
        var rowGo = new GameObject("Hints", typeof(RectTransform));
        rowGo.transform.SetParent(go.transform, false);
        Stretch((RectTransform)rowGo.transform, 0f);
        ((RectTransform)rowGo.transform).offsetMin = new Vector2(22f, 0f);
        var hz = rowGo.AddComponent<HorizontalLayoutGroup>();
        hz.spacing = 18f;
        hz.childAlignment = TextAnchor.MiddleLeft;
        hz.childControlWidth = true;
        hz.childControlHeight = true;
        hz.childForceExpandWidth = false;
        hz.childForceExpandHeight = false;
        foreach (var (key, label) in hints)
        {
            var hint = new GameObject("Hint_" + key, typeof(RectTransform));
            hint.transform.SetParent(rowGo.transform, false);
            var h = hint.AddComponent<HorizontalLayoutGroup>();
            h.spacing = 6f;
            h.childAlignment = TextAnchor.MiddleLeft;
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = false;
            var badge = Img(hint.transform, "Badge", null, DiabloPalette.MenuGoldButton);
            var bo = badge.gameObject.AddComponent<Outline>();
            bo.effectColor = DiabloPalette.PanelEdge;
            bo.effectDistance = new Vector2(1f, -1f);
            var k = Body(badge.transform, "Key", key, 12, DiabloPalette.GoldCoin, TextAnchor.MiddleCenter, bold: true);
            k.horizontalOverflow = HorizontalWrapMode.Overflow;
            Stretch(k.rectTransform, 0f);
            DiabloUIFactory.SetLayout(badge.gameObject, prefH: 22f, prefW: Mathf.Max(22f, k.preferredWidth + 12f));
            var t = Body(hint.transform, "Label", label, 14, DiabloPalette.ParchmentDim);
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            DiabloUIFactory.SetLayout(t.gameObject, prefH: 22f, prefW: t.preferredWidth);
        }
        return (RectTransform)go.transform;
    }


    /// <summary>
    /// Town panel shell: MenuPanel at <paramref name="pos"/> (canvas center
    /// offset), header pinned to the top, a padded layout column for the body
    /// and room for a pinned <see cref="KeyFooter"/> at the bottom.
    /// </summary>
    public static RectTransform TownPanel(Transform canvas, string name, Vector2 size, Vector2 pos, string title,
        UnityAction onClose, bool warning = false, float spacing = 12f, string closeName = "CloseIconButton")
    {
        var p = MenuPanel(canvas, name, size, warning);
        p.anchoredPosition = pos;
        var header = MenuHeader(p, title, onClose, closeName); // no layout yet: pins itself to the top
        Column(p.gameObject, 22, 22, (int)MenuHeaderHeight + 18, 44 + 16, spacing);
        header.GetComponent<LayoutElement>().ignoreLayout = true;
        return p;
    }

    /// <summary>Pin a layout child to the bottom edge of its parent (footer bars).</summary>
    public static RectTransform PinBottom(RectTransform rt, float height)
    {
        var le = rt.GetComponent<LayoutElement>() ?? rt.gameObject.AddComponent<LayoutElement>();
        le.ignoreLayout = true;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = new Vector2(1f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.sizeDelta = new Vector2(0f, height);
        rt.anchoredPosition = Vector2.zero;
        return rt;
    }

    /// <summary>Footer close button pinned bottom-right (save-on-close seam "SmallButton").</summary>
    public static Button FooterClose(Transform panel, string label, UnityAction onClick)
    {
        var b = MenuButton(panel, "SmallButton", label, MenuButtonKind.Dim, onClick, 14);
        var le = b.GetComponent<LayoutElement>();
        le.ignoreLayout = true;
        var t = b.transform.Find("Label").GetComponent<Text>();
        Anchor((RectTransform)b.transform, new Vector2(1f, 0f), new Vector2(-12f, 4f), new Vector2(t.preferredWidth + 40f, 36f));
        return b;
    }

    /// <summary>Remove every child (play mode: Destroy, edit mode: DestroyImmediate).</summary>
    public static void ClearChildren(Transform t)
    {
        if (t == null) return;
        for (int i = t.childCount - 1; i >= 0; i--)
        {
            var c = t.GetChild(i).gameObject;
            c.transform.SetParent(null, false);
            if (Application.isPlaying) UnityEngine.Object.Destroy(c);
            else UnityEngine.Object.DestroyImmediate(c);
        }
    }
}
