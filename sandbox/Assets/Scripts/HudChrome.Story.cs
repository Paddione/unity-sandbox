using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Story and character building blocks (sloplike-ui-story-figur,
/// docs/ui-redesign/story-figur-spec.md): the shared tooltip card (opaque
/// crypt fill, bronze edge, 2 px ring in the rarity or gold), card texts,
/// pips and quest cards that size to their content.
/// </summary>
public static partial class HudChrome
{
    /// <summary>
    /// Tooltip card: #14101A, 1 px bronze edge and a 2 px ring in
    /// <paramref name="ring"/>. Vertical layout that sizes to its texts.
    /// Returns the ring so callers can recolor it per rarity.
    /// </summary>
    public static Outline TipCard(GameObject go, Color ring, float width)
    {
        var bg = go.GetComponent<Image>() ?? go.AddComponent<Image>();
        bg.sprite = null;
        bg.color = DiabloPalette.MenuPanel;
        bg.raycastTarget = false;
        var edge = go.AddComponent<Outline>();
        edge.effectColor = DiabloPalette.PanelEdge;
        edge.effectDistance = new Vector2(1f, -1f);
        var r = go.AddComponent<Outline>();
        SetTipRing(r, ring);
        var v = go.AddComponent<VerticalLayoutGroup>();
        v.padding = new RectOffset(16, 16, 12, 14);
        v.spacing = 6f;
        v.childControlWidth = true;
        v.childControlHeight = true;
        v.childForceExpandWidth = true;
        v.childForceExpandHeight = false;
        DiabloUIFactory.SetLayout(go, prefW: width);
        return r;
    }

    public static void SetTipRing(Outline ring, Color c)
    {
        if (ring == null) return;
        ring.effectColor = new Color(c.r, c.g, c.b, 0.7f);
        ring.effectDistance = new Vector2(2.5f, -2.5f);
    }

    /// <summary>Wrapping card text; Cinzel for titles, Alegreya Sans otherwise.</summary>
    public static Text TipText(Transform parent, string name, int size, Color color, FontStyle style, bool display = false)
    {
        var t = DiabloUIFactory.MakeText(parent, name, "", size, color, TextAnchor.UpperLeft, shadow: false,
            font: display ? DiabloUIFactory.DisplayFont : DiabloUIFactory.BodyFont);
        t.fontStyle = style;
        t.raycastTarget = false;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        return t;
    }

    /// <summary>1 px bronze rule inside a content-sized card.</summary>
    public static Image TipRule(Transform parent, string name = "Rule")
    {
        var img = Img(parent, name, null, DiabloPalette.PanelEdge);
        img.raycastTarget = false;
        var le = img.gameObject.AddComponent<LayoutElement>();
        le.minHeight = le.preferredHeight = 1f;
        return img;
    }

    /// <summary>Rank pips "●●●○○" as text (gold filled, dim empty).</summary>
    public static string Pips(int filled, int total)
    {
        var sb = new System.Text.StringBuilder();
        sb.Append("<color=").Append(DiabloPalette.ToHex(DiabloPalette.TrimGold)).Append('>');
        for (int i = 0; i < filled && i < total; i++) sb.Append('●');
        sb.Append("</color><color=").Append(DiabloPalette.ToHex(DiabloPalette.PanelEdge)).Append('>');
        for (int i = filled; i < total; i++) sb.Append('●');
        sb.Append("</color>");
        return sb.ToString();
    }

    /// <summary>
    /// Inset card whose height follows its content (vertical layout with
    /// controlled heights); parent lists must control child heights too.
    /// </summary>
    public static RectTransform ContentCard(Transform parent, string name, bool highlight, int pad = 14, float spacing = 6f)
    {
        var img = Inset(parent, name);
        if (highlight) img.GetComponent<Outline>().effectColor = new Color(0.95f, 0.69f, 0.20f, 0.6f);
        var v = img.gameObject.AddComponent<VerticalLayoutGroup>();
        v.padding = new RectOffset(pad + 2, pad + 2, pad, pad);
        v.spacing = spacing;
        v.childControlWidth = true;
        v.childControlHeight = true;
        v.childForceExpandWidth = true;
        v.childForceExpandHeight = false;
        return img.rectTransform;
    }

    /// <summary>Text that reports its wrapped height to a height-controlling layout.</summary>
    public static Text FlowText(Transform parent, string name, string text, int size, Color color, bool display = false, bool bold = false)
    {
        var t = display ? Display(parent, name, text, size, color, TextAnchor.UpperLeft) : Body(parent, name, text, size, color, TextAnchor.UpperLeft, bold);
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        return t;
    }

    /// <summary>Small pill label (act, "bereit") without click handling.</summary>
    public static Image Tag(Transform parent, string name, string text, bool on)
    {
        var img = Img(parent, name, null, on ? DiabloPalette.MenuChipActive : DiabloPalette.MenuChip);
        img.raycastTarget = false;
        var o = img.gameObject.AddComponent<Outline>();
        o.effectColor = on ? DiabloPalette.TrimGold : DiabloPalette.PanelEdge;
        o.effectDistance = new Vector2(1f, -1f);
        var t = Body(img.transform, "Label", text, 13, on ? DiabloPalette.GoldCoin : DiabloPalette.ParchmentDim, TextAnchor.MiddleCenter);
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        Stretch(t.rectTransform, 0f);
        var le = img.gameObject.AddComponent<LayoutElement>();
        le.preferredWidth = t.preferredWidth + 24f;
        le.preferredHeight = 26f;
        le.flexibleWidth = 0f;
        return img;
    }
}
