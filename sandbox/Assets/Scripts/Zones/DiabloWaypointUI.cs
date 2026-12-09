using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Waypoint travel window (act-one S5), upgraded with WaypointSigil artwork,
/// non-overlapping rows, zone current-location markers, empty-state copy, and close button.
/// Movement is locked while open; Esc closes.
/// </summary>
public sealed class DiabloWaypointUI : MonoBehaviour
{
    public bool IsOpen { get; private set; }
    Canvas canvas;
    Transform list;
    Text emptyHint;

    void Update()
    {
        if (DiabloUIFactory.IsRemoteMirror(this)) return;
        var kb = Keyboard.current;
        if (kb != null && IsOpen && kb.escapeKey.wasPressedThisFrame)
        {
            SetOpen(false);
            DiabloUIFactory.MarkEscConsumed();
        }
    }

    public void SetOpen(bool open)
    {
        if (canvas == null) Build();
        if (DiabloUIFactory.IsRemoteMirror(this)) open = false;
        if (IsOpen != open) DiabloAudio.PlayUIClick();
        IsOpen = open;
        if (open) DiabloUIFactory.CloseSecondaryPanels(gameObject, this);
        canvas.enabled = open;
        DiabloClickController.ExternalDrive = open;
        if (open) Refresh();
    }

    /// <summary>Destination labels in the window (test seam).</summary>
    public string[] Labels()
    {
        var d = WaypointShrine.Destinations();
        var a = new string[d.Count];
        for (int i = 0; i < a.Length; i++) a[i] = Loc.Display(d[i].displayName);
        return a;
    }

    public void Refresh()
    {
        if (list == null) return;
        HudChrome.ClearChildren(list);

        var dests = WaypointShrine.Destinations();
        if (emptyHint != null) emptyHint.gameObject.SetActive(dests.Count == 0);
        foreach (var s in dests)
        {
            string id = s.shrineId;
            bool nearby = Vector3.Distance(transform.position, s.transform.position) < 8f;
            string caption = nearby ? Loc.F("waypoint.here", Loc.Display(s.displayName)) : Loc.Display(s.displayName);
            BuildRow(id, caption, nearby ? RowState.Here : RowState.Travel);
        }
        // Unattuned shrines stay visible as locked rows: the window doubles as act progress.
        foreach (var s in WaypointShrine.Locked())
            BuildRow(s.shrineId, Loc.F("waypoint.locked", Loc.Display(s.displayName), LockedReason(s)), RowState.Locked);
    }

    enum RowState { Travel, Here, Locked }

    /// <summary>Why a shrine is not a destination yet (zone sealed or shrine not reached).</summary>
    public static string LockedReason(WaypointShrine s) =>
        RunProfile.Act.IsUnlocked(s.zone) ? Loc.T("waypoint.notattuned") : Loc.T("waypoint.sealed");

    void BuildRow(string id, string caption, RowState state)
    {
        var b = HudChrome.MenuButton(list, "Waypoint_" + id, caption, MenuButtonKind.Plain, () =>
        {
            DiabloAudio.PlayUIClick();
            WaypointShrine.Travel(id, gameObject);
            SetOpen(false);
        }, 17, 56f);
        DiabloUIFactory.SetLayout(b.gameObject, prefH: 56f, flexW: 1f);
        HudChrome.StyleChip(b, state == RowState.Here);
        b.interactable = state == RowState.Travel;
        var label = b.transform.Find("Label").GetComponent<Text>();
        label.name = "DestLabel";
        label.alignment = TextAnchor.MiddleLeft;
        label.rectTransform.offsetMin = new Vector2(64f, 0f);
        label.color = state == RowState.Travel ? DiabloPalette.Parchment
            : state == RowState.Locked ? DiabloPalette.DisabledText : DiabloPalette.GoldCoin;
        if (state == RowState.Locked)
        {
            b.GetComponent<Image>().color = DiabloPalette.MenuInset;
            b.GetComponent<Outline>().effectColor = DiabloPalette.MenuInsetEdge;
        }
        var sigil = DiabloMenuArt.MenuArtSprite("WaypointSigil");
        if (sigil != null)
        {
            var img = HudChrome.Img(b.transform, "Sigil", sigil, state == RowState.Locked ? new Color(1f, 1f, 1f, 0.35f) : Color.white);
            img.preserveAspect = true;
            HudChrome.Anchor(img.rectTransform, new Vector2(0f, 0.5f), new Vector2(18f, 0f), new Vector2(30f, 30f));
            img.rectTransform.pivot = new Vector2(0f, 0.5f);
        }
        if (state == RowState.Travel)
        {
            var arrow = HudChrome.Body(b.transform, "Go", "›", 26, DiabloPalette.TrimGold, TextAnchor.MiddleRight, bold: true);
            HudChrome.Stretch(arrow.rectTransform, 0f);
            arrow.rectTransform.offsetMax = new Vector2(-18f, 0f);
        }
    }

    void Build()
    {
        var canvasGo = new GameObject("WaypointCanvas");
        canvasGo.transform.SetParent(transform, false);
        canvas = DiabloUIFactory.ConfigureOverlayCanvas(canvasGo, sortingOrder: 23); // above the minimap (22), below pause (24)
        HudChrome.Scrim(canvasGo.transform);

        var panel = HudChrome.TownPanel(canvasGo.transform, "Panel", new Vector2(600f, 740f), Vector2.zero,
            Loc.T("waypoint.title"), () => SetOpen(false), spacing: 10f);

        HudChrome.Hint(panel, "WaypointSub", Loc.T("waypoint.sub"), 15, 24f);

        emptyHint = HudChrome.Body(panel, "EmptyHint", Loc.T("waypoint.empty"), 15, DiabloPalette.ParchmentDim, TextAnchor.MiddleCenter);
        DiabloUIFactory.SetLayout(emptyHint.gameObject, prefH: 36f, flexW: 1f);
        emptyHint.gameObject.SetActive(false);

        list = HudChrome.ListScroll(panel, "List", 520f, 10f);

        HudChrome.PinBottom(HudChrome.KeyFooter(panel, "Footer", (Loc.T("waypoint.key.click"), Loc.T("waypoint.key.travel")), ("Esc", Loc.T("town.key.close"))), 44f);
    }
}
