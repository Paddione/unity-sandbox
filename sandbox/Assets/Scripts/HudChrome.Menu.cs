using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>Button looks of the menu redesign (docs/ui-redesign/menues-spec.md).</summary>
public enum MenuButtonKind
{
    /// <summary>Red main action (#761A1A, edge #A03030, white bold text).</summary>
    Primary,
    /// <summary>Plain secondary (#2B2330, bronze edge, parchment text).</summary>
    Plain,
    /// <summary>Plain with dimmed text (Quit, Reset, Save and quit).</summary>
    Dim,
    /// <summary>Gold outline on dark (Continue, Join, Save name).</summary>
    Gold,
    /// <summary>Destructive secondary (red edge on dark red, pink text).</summary>
    Danger,
}

/// <summary>
/// Menu building blocks (sloplike-ui-menues): opaque crypt panel with 1 px bronze
/// edge and gold ring, 64 px header, buttons of at least 44 px, chips, switches,
/// sliders, fields and status rows. Cinzel for titles and numbers, Alegreya Sans
/// for the rest. Every block sets its LayoutElement, so it works in layout groups
/// and, with <see cref="Anchor"/>/<see cref="TopLeft"/>, in absolute layouts.
/// </summary>
public static partial class HudChrome
{
    public const float MenuHeaderHeight = 64f;
    public const float MenuButtonHeight = 44f;
    public const float MenuFieldHeight = 48f;

    // ---- text -------------------------------------------------------------

    /// <summary>Body text in Alegreya Sans without drop shadow.</summary>
    public static Text Body(Transform parent, string name, string text, int size, Color color,
        TextAnchor align = TextAnchor.MiddleLeft, bool bold = false)
    {
        var t = DiabloUIFactory.MakeText(parent, name, text, size, color, align, shadow: false, font: DiabloUIFactory.BodyFont);
        if (bold) t.fontStyle = FontStyle.Bold;
        return t;
    }

    /// <summary>Display text in Cinzel (titles, class names, numbers).</summary>
    public static Text Display(Transform parent, string name, string text, int size, Color color,
        TextAnchor align = TextAnchor.MiddleLeft)
    {
        return DiabloUIFactory.MakeText(parent, name, text, size, color, align, shadow: false, font: DiabloUIFactory.DisplayFont);
    }

    /// <summary>Cinzel 15 gold section label ("ANZEIGENAME", "DIREKT").</summary>
    public static Text SectionLabel(Transform parent, string name, string text)
    {
        var t = Display(parent, name, text, 15, DiabloPalette.TrimGold);
        DiabloUIFactory.SetLayout(t.gameObject, prefH: 22f, flexW: 1f);
        return t;
    }

    /// <summary>Dim helper line under a field or above a group.</summary>
    public static Text Hint(Transform parent, string name, string text, int size = 15, float height = 22f)
    {
        var t = Body(parent, name, text, size, DiabloPalette.ParchmentDim);
        DiabloUIFactory.SetLayout(t.gameObject, prefH: height, flexW: 1f);
        return t;
    }

    // ---- panels -----------------------------------------------------------

    /// <summary>Full-screen dark scrim behind a modal; blocks clicks into the world.</summary>
    public static Image Scrim(Transform canvas, string name = "Scrim", Color? color = null)
    {
        var img = Img(canvas, name, null, color ?? DiabloPalette.MenuScrim);
        img.raycastTarget = true;
        Stretch(img.rectTransform, 0f);
        return img;
    }

    /// <summary>
    /// Centered modal panel: opaque #14101A, 1 px bronze edge and a 3 px ring
    /// (gold, or blood red for warnings). Opaque so the ring copies never shine through.
    /// </summary>
    public static RectTransform MenuPanel(Transform parent, string name, Vector2 size, bool warning = false)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.color = DiabloPalette.MenuPanel;
        img.raycastTarget = true; // eat clicks on the panel body
        var edge = go.AddComponent<Outline>();
        edge.effectColor = DiabloPalette.PanelEdge;
        edge.effectDistance = new Vector2(1f, -1f);
        var ring = go.AddComponent<Outline>();
        ring.effectColor = warning ? DiabloPalette.MenuWarnRing : DiabloPalette.MenuRing;
        ring.effectDistance = new Vector2(3f, -3f);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = size;
        rt.anchoredPosition = Vector2.zero;
        return rt;
    }

    /// <summary>Vertical content column for a menu panel (padding, spacing, width control).</summary>
    public static VerticalLayoutGroup Column(GameObject go, int left, int right, int top, int bottom, float spacing)
    {
        var v = go.AddComponent<VerticalLayoutGroup>();
        v.padding = new RectOffset(left, right, top, bottom);
        v.spacing = spacing;
        v.childControlWidth = true;
        v.childControlHeight = false;
        v.childForceExpandWidth = true;
        v.childForceExpandHeight = false;
        return v;
    }

    /// <summary>Empty layout child (fixed or flexible height).</summary>
    public static RectTransform Spacer(Transform parent, float height = 0f, float flexH = -1f)
    {
        var go = new GameObject("Spacer", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        DiabloUIFactory.SetLayout(go, prefH: height, flexW: 1f, flexH: flexH);
        return (RectTransform)go.transform;
    }

    /// <summary>
    /// 64 px header: optional crest, Cinzel 22 gold title, 44 px close button on
    /// the right, 1 px bronze line at the bottom. Works in a layout column and,
    /// when the parent has no layout group, pins itself to the panel top.
    /// </summary>
    public static RectTransform MenuHeader(Transform parent, string title, UnityAction onClose,
        string closeName = "CloseIconButton", Sprite crest = null)
    {
        var go = new GameObject("Header", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        DiabloUIFactory.SetLayout(go, prefH: MenuHeaderHeight, flexW: 1f);
        var rt = (RectTransform)go.transform;
        if (parent.GetComponent<LayoutGroup>() == null)
        {
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(0f, MenuHeaderHeight);
            rt.anchoredPosition = Vector2.zero;
        }
        float x = 22f;
        if (crest != null)
        {
            var c = Img(go.transform, "Crest", crest, Color.white);
            c.preserveAspect = true;
            Anchor(c.rectTransform, new Vector2(0f, 0.5f), new Vector2(x, 0f), new Vector2(30f, 30f));
            x += 42f;
        }
        var t = Display(go.transform, "Title", title, 22, DiabloPalette.TrimGold);
        var tr = t.rectTransform;
        tr.anchorMin = Vector2.zero;
        tr.anchorMax = Vector2.one;
        tr.offsetMin = new Vector2(x, 0f);
        tr.offsetMax = new Vector2(onClose != null ? -64f : -22f, 0f);
        var line = Img(go.transform, "Line", null, DiabloPalette.PanelEdge);
        line.rectTransform.anchorMin = Vector2.zero;
        line.rectTransform.anchorMax = new Vector2(1f, 0f);
        line.rectTransform.pivot = new Vector2(0.5f, 0f);
        line.rectTransform.sizeDelta = new Vector2(0f, 1f);
        line.rectTransform.anchoredPosition = Vector2.zero;
        if (onClose != null)
        {
            var close = CloseButton(go.transform, closeName, onClose);
            Anchor((RectTransform)close.transform, new Vector2(1f, 0.5f), new Vector2(-12f, 0f), new Vector2(44f, 44f));
        }
        return rt;
    }

    /// <summary>44×44 plain button with a drawn X (no glyph dependency).</summary>
    public static Button CloseButton(Transform parent, string name, UnityAction onClick)
    {
        var b = MenuButton(parent, name, "", MenuButtonKind.Plain, onClick);
        DiabloUIFactory.SetLayout(b.gameObject, prefH: 44f, prefW: 44f);
        for (int i = 0; i < 2; i++)
        {
            var bar = Img(b.transform, "X" + i, null, DiabloPalette.Parchment);
            Anchor(bar.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(20f, 2f));
            bar.rectTransform.localRotation = Quaternion.Euler(0f, 0f, i == 0 ? 45f : -45f);
        }
        return b;
    }

    /// <summary>1 px horizontal line (bronze by default).</summary>
    public static Image Line(Transform parent, string name = "Divider", Color? color = null, float margin = 4f)
    {
        var holder = new GameObject(name, typeof(RectTransform));
        holder.transform.SetParent(parent, false);
        DiabloUIFactory.SetLayout(holder, prefH: 1f + margin * 2f, flexW: 1f);
        var img = Img(holder.transform, "Rule", null, color ?? DiabloPalette.PanelEdge);
        img.rectTransform.anchorMin = new Vector2(0f, 0.5f);
        img.rectTransform.anchorMax = new Vector2(1f, 0.5f);
        img.rectTransform.sizeDelta = new Vector2(0f, 1f);
        return img;
    }

    /// <summary>Inset box (#0F0C13 with #2A2230 edge) used for banners, status rows and cards.</summary>
    public static Image Inset(Transform parent, string name, float height = -1f)
    {
        var img = Img(parent, name, null, DiabloPalette.MenuInset);
        var o = img.gameObject.AddComponent<Outline>();
        o.effectColor = DiabloPalette.MenuInsetEdge;
        o.effectDistance = new Vector2(1f, -1f);
        if (height >= 0f) DiabloUIFactory.SetLayout(img.gameObject, prefH: height, flexW: 1f);
        return img;
    }

    // ---- buttons ----------------------------------------------------------

    /// <summary>Menu button (min 44 px high) with a child "Label" text.</summary>
    public static Button MenuButton(Transform parent, string name, string label, MenuButtonKind kind,
        UnityAction onClick, int fontSize = 16, float height = MenuButtonHeight)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        var edge = go.AddComponent<Outline>();
        edge.effectDistance = new Vector2(1f, -1f);
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;
        var cols = btn.colors;
        cols.normalColor = Color.white;
        cols.highlightedColor = DiabloPalette.MenuHighlightTint;
        cols.selectedColor = Color.white;
        cols.pressedColor = DiabloPalette.ButtonPressedTint;
        cols.disabledColor = DiabloPalette.MenuDisabledTint;
        btn.colors = cols;
        if (onClick != null) btn.onClick.AddListener(onClick);
        var t = Body(go.transform, "Label", label, fontSize, DiabloPalette.Parchment, TextAnchor.MiddleCenter);
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        var lr = t.rectTransform;
        lr.anchorMin = Vector2.zero;
        lr.anchorMax = Vector2.one;
        lr.offsetMin = new Vector2(12f, 0f);
        lr.offsetMax = new Vector2(-12f, 0f);
        StyleMenuButton(btn, kind);
        DiabloUIFactory.SetLayout(go, prefH: Mathf.Max(MenuButtonHeight, height));
        return btn;
    }

    /// <summary>Re-skin a menu button (also used for chip states).</summary>
    public static void StyleMenuButton(Button b, MenuButtonKind kind)
    {
        if (b == null) return;
        var img = b.GetComponent<Image>();
        var edge = b.GetComponent<Outline>();
        var t = b.transform.Find("Label")?.GetComponent<Text>();
        Color fill, line, text;
        bool bold = false;
        switch (kind)
        {
            case MenuButtonKind.Primary: fill = DiabloPalette.MenuPrimary; line = DiabloPalette.MenuPrimaryEdge; text = Color.white; bold = true; break;
            case MenuButtonKind.Gold: fill = DiabloPalette.MenuGoldButton; line = DiabloPalette.TrimGoldSoft; text = DiabloPalette.GoldCoin; bold = true; break;
            case MenuButtonKind.Danger: fill = DiabloPalette.MenuDanger; line = DiabloPalette.MenuPrimaryEdge; text = DiabloPalette.MenuDangerText; break;
            case MenuButtonKind.Dim: fill = DiabloPalette.ButtonPlain; line = DiabloPalette.PanelEdge; text = DiabloPalette.ParchmentDim; break;
            default: fill = DiabloPalette.ButtonPlain; line = DiabloPalette.PanelEdge; text = DiabloPalette.Parchment; break;
        }
        if (img != null) img.color = fill;
        if (edge != null) edge.effectColor = line;
        if (t != null) { t.color = text; t.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal; }
    }

    /// <summary>Selectable chip (44 px): gold edge and gold text when on.</summary>
    public static Button Chip(Transform parent, string name, string label, bool on, UnityAction onClick, float width = -1f)
    {
        var b = MenuButton(parent, name, label, MenuButtonKind.Plain, onClick, 15);
        var t = b.transform.Find("Label").GetComponent<Text>();
        DiabloUIFactory.SetLayout(b.gameObject, prefH: MenuButtonHeight, prefW: width > 0f ? width : t.preferredWidth + 36f);
        StyleChip(b, on);
        return b;
    }

    public static void StyleChip(Button b, bool on)
    {
        if (b == null) return;
        var img = b.GetComponent<Image>();
        var edge = b.GetComponent<Outline>();
        var t = b.transform.Find("Label")?.GetComponent<Text>();
        if (img != null) img.color = on ? DiabloPalette.MenuChipActive : DiabloPalette.MenuChip;
        if (edge != null) edge.effectColor = on ? DiabloPalette.TrimGold : DiabloPalette.PanelEdge;
        if (t != null) t.color = on ? DiabloPalette.GoldCoin : DiabloPalette.Parchment;
    }

    /// <summary>Key hint badge pinned to the right edge of a button ("Esc", "I").</summary>
    public static Text KeyBadge(Transform button, string key, bool onPrimary)
    {
        var bg = Img(button, "KeyBadge", null, onPrimary ? DiabloPalette.Shadow(0.3f) : DiabloPalette.MenuChip);
        if (!onPrimary)
        {
            var o = bg.gameObject.AddComponent<Outline>();
            o.effectColor = DiabloPalette.PanelEdge;
            o.effectDistance = new Vector2(1f, -1f);
        }
        var t = Body(bg.transform, "Key", key, 13, onPrimary ? DiabloPalette.ParchmentBright : DiabloPalette.TrimGold, TextAnchor.MiddleCenter, bold: true);
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        Stretch(t.rectTransform, 0f);
        Anchor(bg.rectTransform, new Vector2(1f, 0.5f), new Vector2(-14f, 0f), new Vector2(Mathf.Max(24f, t.preferredWidth + 16f), 22f));
        // Left-align the button label so the badge sits opposite it.
        var label = button.Find("Label")?.GetComponent<Text>();
        if (label != null) { label.alignment = TextAnchor.MiddleLeft; label.rectTransform.offsetMin = new Vector2(16f, 0f); }
        return t;
    }

    /// <summary>Left-align a button label (menu list rows).</summary>
    public static void AlignLeft(Button b)
    {
        var label = b != null ? b.transform.Find("Label")?.GetComponent<Text>() : null;
        if (label == null) return;
        label.alignment = TextAnchor.MiddleLeft;
        label.rectTransform.offsetMin = new Vector2(16f, 0f);
    }

    // ---- inputs -----------------------------------------------------------

    /// <summary>48 px text field (#0F0C13, bronze edge) with optional placeholder.</summary>
    public static InputField MenuField(Transform parent, string name, string value, int limit,
        bool password = false, string placeholder = null, Font font = null, int fontSize = 18)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        DiabloUIFactory.SetLayout(go, prefH: MenuFieldHeight, flexW: 1f);
        var img = go.AddComponent<Image>();
        img.color = DiabloPalette.MenuInset;
        var o = go.AddComponent<Outline>();
        o.effectColor = DiabloPalette.PanelEdge;
        o.effectDistance = new Vector2(1f, -1f);
        var text = DiabloUIFactory.MakeText(go.transform, "Text", "", fontSize, DiabloPalette.Parchment, TextAnchor.MiddleLeft,
            shadow: false, richText: false, font: font ?? DiabloUIFactory.BodyFont);
        Stretch(text.rectTransform, 0f);
        text.rectTransform.offsetMin = new Vector2(14f, 0f);
        text.rectTransform.offsetMax = new Vector2(-14f, 0f);
        var field = go.AddComponent<InputField>();
        field.textComponent = text;
        field.targetGraphic = img;
        field.characterLimit = limit;
        field.selectionColor = DiabloPalette.WithAlpha(DiabloPalette.TrimGold, 0.35f);
        field.caretColor = DiabloPalette.GoldCoin;
        if (password) field.contentType = InputField.ContentType.Password;
        if (placeholder != null)
        {
            var ph = DiabloUIFactory.MakeText(go.transform, "Placeholder", placeholder, fontSize, DiabloPalette.ParchmentDim,
                TextAnchor.MiddleLeft, shadow: false, font: font ?? DiabloUIFactory.BodyFont);
            ph.fontStyle = FontStyle.Italic;
            Stretch(ph.rectTransform, 0f);
            ph.rectTransform.offsetMin = new Vector2(14f, 0f);
            ph.rectTransform.offsetMax = new Vector2(-14f, 0f);
            field.placeholder = ph;
        }
        field.text = value ?? "";
        return field;
    }

    /// <summary>Status line (inset, coloured dot, text) for live state ("Relay-Code …").</summary>
    public static Text StatusRow(Transform parent, string name, Color dot, float height = 48f, int size = 16)
    {
        var box = Inset(parent, name, height);
        var d = Img(box.transform, "Dot", Circle(), dot);
        Anchor(d.rectTransform, new Vector2(0f, 0.5f), new Vector2(16f, 0f), new Vector2(10f, 10f));
        var t = Body(box.transform, "Text", "", size, DiabloPalette.Parchment);
        Stretch(t.rectTransform, 0f);
        t.rectTransform.offsetMin = new Vector2(38f, 0f);
        t.rectTransform.offsetMax = new Vector2(-14f, 0f);
        return t;
    }

    static Sprite pill;

    /// <summary>Procedural pill (sliced circle): switch tracks.</summary>
    public static Sprite Pill()
    {
        if (pill != null) return pill;
        var c = Circle();
        pill = Sprite.Create(c.texture, new Rect(0, 0, c.texture.width, c.texture.height), new Vector2(0.5f, 0.5f), 100f, 0,
            SpriteMeshType.FullRect, new Vector4(63f, 63f, 63f, 63f));
        return pill;
    }

    /// <summary>On/off switch 76×44 with a sliding knob and AN/AUS state text.</summary>
    public static MenuSwitch Switch(Transform parent, string name, bool on, Action<bool> onChange)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        DiabloUIFactory.SetLayout(go, prefH: 44f, prefW: 128f);
        var track = Img(go.transform, "Track", Pill(), DiabloPalette.MenuChip);
        track.type = Image.Type.Sliced;
        track.pixelsPerUnitMultiplier = 2.9f; // 64 px corner → 22 px radius
        track.raycastTarget = true;
        Anchor(track.rectTransform, new Vector2(0f, 0.5f), Vector2.zero, new Vector2(76f, 44f));
        var edge = track.gameObject.AddComponent<Outline>();
        edge.effectDistance = new Vector2(1f, -1f);
        var knob = Img(track.transform, "Knob", Circle(), DiabloPalette.MenuKnobOff);
        knob.rectTransform.anchorMin = knob.rectTransform.anchorMax = knob.rectTransform.pivot = new Vector2(0f, 0.5f);
        knob.rectTransform.sizeDelta = new Vector2(32f, 32f);
        var state = Body(go.transform, "State", "", 14, DiabloPalette.ParchmentDim, bold: true);
        Anchor(state.rectTransform, new Vector2(0f, 0.5f), new Vector2(88f, 0f), new Vector2(44f, 24f));
        var btn = track.gameObject.AddComponent<Button>();
        btn.transition = Selectable.Transition.None;
        var sw = go.AddComponent<MenuSwitch>();
        sw.track = track; sw.edge = edge; sw.knob = knob; sw.state = state; sw.button = btn;
        btn.onClick.AddListener(() => { DiabloAudio.PlayUIClick(); sw.Set(!sw.IsOn); onChange?.Invoke(sw.IsOn); });
        sw.Set(on);
        return sw;
    }

    /// <summary>44 px slider: thin dark track, gold fill, round gold knob, Cinzel percent.</summary>
    public static Slider MenuSlider(Transform parent, string name, float value, Action<float> onChange, out Text pct)
    {
        var row = new GameObject(name, typeof(RectTransform));
        row.transform.SetParent(parent, false);
        DiabloUIFactory.SetLayout(row, prefH: 44f, flexW: 1f);
        var hz = row.AddComponent<HorizontalLayoutGroup>();
        hz.spacing = 14f;
        hz.childAlignment = TextAnchor.MiddleLeft;
        hz.childControlWidth = true;
        hz.childControlHeight = true;
        hz.childForceExpandWidth = false;
        hz.childForceExpandHeight = false;

        var sGo = new GameObject(name + "Slider", typeof(RectTransform));
        sGo.transform.SetParent(row.transform, false);
        DiabloUIFactory.SetLayout(sGo, prefH: 44f, flexW: 1f);
        var hit = sGo.AddComponent<Image>();
        hit.color = Color.clear; // whole row height is the hit area
        var track = Img(sGo.transform, "Track", null, DiabloPalette.BarTrack);
        track.rectTransform.anchorMin = new Vector2(0f, 0.5f);
        track.rectTransform.anchorMax = new Vector2(1f, 0.5f);
        track.rectTransform.sizeDelta = new Vector2(-20f, 6f);
        var tEdge = track.gameObject.AddComponent<Outline>();
        tEdge.effectColor = DiabloPalette.PanelEdge;
        tEdge.effectDistance = new Vector2(1f, -1f);
        var fillArea = new GameObject("Fill Area", typeof(RectTransform));
        fillArea.transform.SetParent(track.transform, false);
        Stretch((RectTransform)fillArea.transform, 0f);
        var fill = Img(fillArea.transform, "Fill", null, DiabloPalette.TrimGold);
        Stretch(fill.rectTransform, 0f);
        var handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
        handleArea.transform.SetParent(sGo.transform, false);
        var har = (RectTransform)handleArea.transform;
        Stretch(har, 0f);
        har.offsetMin = new Vector2(10f, 0f);
        har.offsetMax = new Vector2(-10f, 0f);
        var knob = Img(handleArea.transform, "Handle", Circle(), DiabloPalette.GoldCoin);
        knob.rectTransform.sizeDelta = new Vector2(20f, 20f);
        knob.preserveAspect = true; // the slider stretches the handle over the row height
        var kEdge = knob.gameObject.AddComponent<Outline>();
        kEdge.effectColor = DiabloPalette.Abyss;
        kEdge.effectDistance = new Vector2(1f, -1f);

        var slider = sGo.AddComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.fillRect = fill.rectTransform;
        slider.handleRect = knob.rectTransform;
        slider.targetGraphic = knob;
        slider.SetValueWithoutNotify(value);

        var p = Display(row.transform, "Pct", Percent(value), 17, DiabloPalette.GoldCoin, TextAnchor.MiddleRight);
        DiabloUIFactory.SetLayout(p.gameObject, prefH: 44f, prefW: 64f);
        pct = p;
        slider.onValueChanged.AddListener(v => { p.text = Percent(v); onChange?.Invoke(v); });
        return slider;
    }

    public static string Percent(float v) => Mathf.RoundToInt(v * 100f) + " %";

    /// <summary>Settings row (min 60 px): fixed 190 px label, the control right of it, row line below.</summary>
    public static RectTransform SettingRow(Transform parent, string name, string label, out Transform content)
    {
        var row = new GameObject(name, typeof(RectTransform));
        row.transform.SetParent(parent, false);
        DiabloUIFactory.SetLayout(row, prefH: 60f, flexW: 1f);
        var line = Img(row.transform, "RowLine", null, DiabloPalette.MenuRowLine);
        line.rectTransform.anchorMin = Vector2.zero;
        line.rectTransform.anchorMax = new Vector2(1f, 0f);
        line.rectTransform.pivot = new Vector2(0.5f, 0f);
        line.rectTransform.sizeDelta = new Vector2(0f, 1f);
        var l = Body(row.transform, "Label", label, 17, DiabloPalette.Parchment);
        l.rectTransform.anchorMin = new Vector2(0f, 0f);
        l.rectTransform.anchorMax = new Vector2(0f, 1f);
        l.rectTransform.pivot = new Vector2(0f, 0.5f);
        l.rectTransform.sizeDelta = new Vector2(190f, 0f);
        l.rectTransform.anchoredPosition = Vector2.zero;
        var c = new GameObject("Control", typeof(RectTransform));
        c.transform.SetParent(row.transform, false);
        var cr = (RectTransform)c.transform;
        cr.anchorMin = Vector2.zero;
        cr.anchorMax = Vector2.one;
        cr.offsetMin = new Vector2(206f, 8f);
        cr.offsetMax = new Vector2(0f, -8f);
        var hz = c.AddComponent<HorizontalLayoutGroup>();
        hz.spacing = 6f;
        hz.childAlignment = TextAnchor.MiddleLeft;
        hz.childControlWidth = true;
        hz.childControlHeight = true;
        hz.childForceExpandWidth = false;
        hz.childForceExpandHeight = false;
        content = c.transform;
        return (RectTransform)row.transform;
    }

    /// <summary>Horizontal row of children (no forced expansion).</summary>
    public static HorizontalLayoutGroup Row(Transform parent, string name, float height, float spacing, bool expand = false)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        DiabloUIFactory.SetLayout(go, prefH: height, flexW: 1f);
        var hz = go.AddComponent<HorizontalLayoutGroup>();
        hz.spacing = spacing;
        hz.childAlignment = TextAnchor.MiddleLeft;
        hz.childControlWidth = true;
        hz.childControlHeight = true;
        hz.childForceExpandWidth = expand;
        hz.childForceExpandHeight = false;
        return hz;
    }

    /// <summary>Pin a rect by its top-left corner in parent pixels (artboard coordinates).</summary>
    public static void TopLeft(RectTransform r, float x, float y, float w, float h)
    {
        r.anchorMin = r.anchorMax = r.pivot = new Vector2(0f, 1f);
        r.anchoredPosition = new Vector2(x, -y);
        r.sizeDelta = new Vector2(w, h);
    }
}

/// <summary>State holder of a <see cref="HudChrome.Switch"/> (refresh without callbacks).</summary>
public sealed class MenuSwitch : MonoBehaviour
{
    public Image track;
    public Outline edge;
    public Image knob;
    public Text state;
    public Button button;

    public bool IsOn { get; private set; }

    public void Set(bool on)
    {
        IsOn = on;
        if (track != null) track.color = on ? DiabloPalette.MenuSwitchOn : DiabloPalette.MenuChip;
        if (edge != null) edge.effectColor = on ? DiabloPalette.TrimGold : DiabloPalette.PanelEdge;
        if (knob != null)
        {
            knob.color = on ? DiabloPalette.GoldCoin : DiabloPalette.MenuKnobOff;
            knob.rectTransform.anchoredPosition = new Vector2(on ? 39f : 5f, 0f);
        }
        if (state != null)
        {
            state.text = Loc.T(on ? "settings.on" : "settings.off");
            state.color = on ? DiabloPalette.GoldCoin : DiabloPalette.ParchmentDim;
        }
    }
}
