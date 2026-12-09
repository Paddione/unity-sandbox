using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Risk-shrine choice window (sloplike-risk-shrines S2, uGUI since
/// sloplike-ui-stadt). Opens on shrine click while the hero is in reach;
/// offers heal-to-max or the named elite as two equal deal cards, then the
/// waiting rare for pickup. Open window locks click-movement like the
/// vendor/inventory guards; closing restores it and autosaves.
/// </summary>
public sealed class DiabloRiskShrineUI : MonoBehaviour
{
    public bool IsOpen { get; private set; }

    Canvas canvas;
    Text lead;
    Transform deals;
    RiskShrineState shownState = (RiskShrineState)(-1);

    /// <summary>Open/close the shrine window (click guard + autosave on close).</summary>
    public void SetOpen(bool open)
    {
        if (IsOpen == open) return;
        if (open && canvas == null && Application.isPlaying) Build();
        IsOpen = open;
        if (canvas != null) canvas.enabled = open;
        DiabloClickController.ExternalDrive = open;
        if (open) { DiabloAudio.PlayUIClick(); Refresh(); }
        if (!open && Diablo.IsLocalAuthority()) SaveService.SaveNow(gameObject);
    }

    void Update()
    {
        if (!IsOpen) return;
        var kb = Keyboard.current;
        if (kb != null && kb.escapeKey.wasPressedThisFrame)
        {
            SetOpen(false);
            DiabloUIFactory.MarkEscConsumed();
            return;
        }
        if (RunProfile.RiskShrine.State != shownState) Refresh(); // challenge won elsewhere
    }

    /// <summary>Rebuild text and cards from the shrine state (test seam).</summary>
    public void Refresh()
    {
        var progress = RunProfile.RiskShrine;
        shownState = progress.State;
        if (canvas == null) return;
        HudChrome.ClearChildren(deals);
        var shrine = FindShrine();
        if (shrine == null)
        {
            lead.text = Loc.T("shrine.risk.none");
            return;
        }
        if (progress.State == RiskShrineState.Unchosen)
        {
            lead.text = Loc.T("shrine.risk.offer") + " " + Loc.T("shrine.risk.choice");
            Deal("HealDeal", Loc.T("shrine.risk.heal.title"), Loc.T("shrine.risk.heal.body"), Loc.T("shrine.risk.heal"),
                MenuButtonKind.Gold, DiabloPalette.RogueVerdant, () => { shrine.ChooseHeal(gameObject); Refresh(); });
            Deal("ChallengeDeal", Loc.T("shrine.risk.face.title"),
                Loc.F("shrine.risk.face.body", RiskShrine.EliteHP),
                Loc.F("shrine.risk.face", Loc.Display(RiskShrine.EliteName), RiskShrine.EliteHP),
                MenuButtonKind.Primary, DiabloPalette.MenuDangerText, () => { shrine.ChooseChallenge(gameObject); Refresh(); });
        }
        else if (progress.State == RiskShrineState.RewardAvailable)
        {
            lead.text = Loc.T("shrine.risk.slain");
            Deal("RewardDeal", Loc.T("shrine.risk.reward.title"), Loc.T("shrine.risk.slain"), Loc.T("shrine.risk.take"),
                MenuButtonKind.Primary, DiabloPalette.GoldCoin, () => { shrine.ClaimReward(gameObject); Refresh(); });
        }
        else
        {
            lead.text = progress.State == RiskShrineState.Healed
                ? Loc.T("shrine.risk.healed")
                : progress.State == RiskShrineState.ChallengeActive
                    ? Loc.F("shrine.risk.slay", Loc.Display(RiskShrine.EliteName))
                    : Loc.T("shrine.risk.settled");
        }
    }

    void Deal(string name, string title, string body, string cta, MenuButtonKind kind, Color accent,
        UnityEngine.Events.UnityAction onPick)
    {
        var card = HudChrome.Inset(deals, name);
        DiabloUIFactory.SetLayout(card.gameObject, prefW: 10f, flexW: 1f, flexH: 1f); // equal widths from flex alone
        HudChrome.Column(card.gameObject, 20, 20, 20, 20, 12f);
        var t = HudChrome.Display(card.transform, "Title", title, 19, accent);
        DiabloUIFactory.SetLayout(t.gameObject, prefH: 28f, flexW: 1f);
        var b = HudChrome.Body(card.transform, "Body", body, 16, DiabloPalette.Parchment, TextAnchor.UpperLeft);
        DiabloUIFactory.SetLayout(b.gameObject, prefH: 120f, flexW: 1f);
        HudChrome.Spacer(card.transform, 0f, 1f);
        var btn = HudChrome.MenuButton(card.transform, "PickButton", cta, kind, onPick, 16, 50f);
        DiabloUIFactory.SetLayout(btn.gameObject, prefH: 50f, flexW: 1f);
    }

    void Build()
    {
        var canvasGo = new GameObject("RiskShrineCanvas");
        canvasGo.transform.SetParent(transform, false);
        canvas = DiabloUIFactory.ConfigureOverlayCanvas(canvasGo, sortingOrder: 23); // above the minimap (22), below pause (24)
        canvas.enabled = false;
        HudChrome.Scrim(canvasGo.transform);
        var p = HudChrome.TownPanel(canvasGo.transform, "Panel", new Vector2(800f, 580f), Vector2.zero,
            Loc.T("name.shrine.risk"), () => SetOpen(false), warning: true, spacing: 16f);
        // No footer bar here: reclaim its bottom padding.
        p.GetComponent<VerticalLayoutGroup>().padding.bottom = 20;
        lead = HudChrome.Body(p, "Lead", "", 17, DiabloPalette.Parchment, TextAnchor.UpperLeft);
        DiabloUIFactory.SetLayout(lead.gameObject, prefH: 52f, flexW: 1f);
        var row = HudChrome.Row(p, "Deals", 300f, 16f, expand: true);
        row.childControlHeight = true;
        row.childForceExpandHeight = true;
        DiabloUIFactory.SetLayout(row.gameObject, prefH: 300f, flexW: 1f, flexH: 1f);
        deals = row.transform;
        var back = HudChrome.MenuButton(p, "BackButton", Loc.T("shrine.risk.back"), MenuButtonKind.Dim, () => SetOpen(false));
        DiabloUIFactory.SetLayout(back.gameObject, prefH: 44f, prefW: 220f);
        var wrap = HudChrome.Row(p, "BackRow", 44f, 0f);
        back.transform.SetParent(wrap.transform, false);
    }

    static RiskShrine FindShrine()
    {
        var go = GameObject.Find(RiskShrine.ShrineObjectName);
        return go != null ? go.GetComponent<RiskShrine>() : null;
    }
}
