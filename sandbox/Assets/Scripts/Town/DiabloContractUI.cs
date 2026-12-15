using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Hero-side contract board UI (zone-contracts S2, sloplike-ui-stadt). Shows
/// the active contract as a card on top (abandon while open, claim once
/// complete) and the two offers below (target, zone, reward, accept).
/// Refreshes only after an action completes — never mid-flight — so the
/// display can never show gold that was not persisted. <see cref="Lines"/>
/// keeps the plain-text rows as a test seam.
/// </summary>
public sealed class DiabloContractUI : MonoBehaviour
{
    public bool IsOpen { get; private set; }
    public readonly List<string> Lines = new List<string>();

    ContractOffer[] offers = new ContractOffer[0];

    /// <summary>Offers currently on display (seed + unlock state).</summary>
    public ContractOffer[] ShownOffers => offers;

    /// <summary>Board that opened the window (claim reach is measured against it).</summary>
    public ContractBoard Board { get; set; }

    Canvas canvas;
    Transform activeHolder;
    Transform offerList;
    Text activeHeading;
    Text offersHeading;
    Text noticeText;

    /// <summary>Latest action feedback (test seam).</summary>
    public string Notice { get; private set; } = "";

    public void SetOpen(bool open)
    {
        if (open && canvas == null && Application.isPlaying) Build();
        if (IsOpen == open) { if (open) Refresh(); return; }
        IsOpen = open;
        if (canvas != null) canvas.enabled = open;
        DiabloClickController.ExternalDrive = open;
        if (open)
        {
            DiabloAudio.PlayUIClick();
            Notice = "";
            Refresh();
        }
    }

    void Update()
    {
        if (!IsOpen || DiabloUIFactory.IsRemoteMirror(this)) return;
        var kb = Keyboard.current;
        if (kb != null && kb.escapeKey.wasPressedThisFrame)
        {
            SetOpen(false);
            DiabloUIFactory.MarkEscConsumed();
        }
    }

    /// <summary>Accept a shown offer. False when the run already holds a contract.</summary>
    public bool AcceptOffer(int index)
    {
        if (index < 0 || index >= offers.Length) return false;
        if (!ContractProgress.TryAccept(offers[index]))
        {
            Notice = Loc.T("contract.notice.busy");
            Refresh();
            return false;
        }
        ContractObjective.SpawnFor(ContractProgress.ActiveOffer);
        Notice = Loc.F("contract.notice.accepted", Loc.Display(offers[index].targetName));
        Refresh();
        return true;
    }

    /// <summary>
    /// Give up the active, unfinished contract (sloplike-ui-stadt Q2): its
    /// objective despawns and the board offers return. False otherwise.
    /// </summary>
    public bool Abandon()
    {
        var offer = ContractProgress.ActiveOffer;
        if (!ContractProgress.TryAbandon())
        {
            Notice = Loc.T("contract.notice.cannotabandon");
            Refresh();
            return false;
        }
        if (offer != null)
        {
            var obj = GameObject.Find(ContractObjective.ObjectivePrefix + offer.id);
            if (obj != null)
            {
                if (Application.isPlaying) Destroy(obj);
                else DestroyImmediate(obj);
            }
        }
        Notice = Loc.T("contract.notice.abandoned");
        Refresh();
        return true;
    }

    /// <summary>Claim at the board; the display updates only after the claim returns.</summary>
    public bool Claim(ContractBoard board, GameObject hero, string savePath = null)
    {
        if (board == null) return false;
        bool ok = board.TryClaim(hero, savePath);
        Notice = ok ? Loc.T("contract.notice.claimed") : Loc.T("contract.notice.claimfailed");
        Refresh();
        return ok;
    }

    void Refresh()
    {
        Lines.Clear();
        offers = ContractBoard.CurrentOffers();
        bool has = ContractProgress.HasContract && ContractProgress.ActiveOffer != null;
        if (has)
        {
            var o = ContractProgress.ActiveOffer;
            Lines.Add(Loc.F("contract.line.active", Loc.Display(o.targetName), ActProgress.ZoneName(o.zone), o.gold, ContractText.Status(ContractProgress.Status)));
        }
        else
        {
            foreach (var o in offers)
                Lines.Add(Loc.F("contract.line.offer", Loc.Display(o.targetName), ActProgress.ZoneName(o.zone), o.gold));
        }
        RebuildCards(has);
    }

    // ---- view ----------------------------------------------------------------

    void RebuildCards(bool has)
    {
        if (canvas == null) return;
        HudChrome.ClearChildren(activeHolder);
        HudChrome.ClearChildren(offerList);
        activeHeading.gameObject.SetActive(has);
        activeHolder.gameObject.SetActive(has);
        if (has)
        {
            var o = ContractProgress.ActiveOffer;
            var status = ContractProgress.Status;
            string zoneLine = ActProgress.ZoneName(o.zone) + "  •  " + ContractText.Status(status);
            if (status == ContractStatus.Active)
                Card(activeHolder, "ActiveContract", o, zoneLine, DiabloPalette.TrimGold,
                    Loc.T("contract.btn.abandon"), MenuButtonKind.Dim, () => Abandon(), true);
            else if (status == ContractStatus.Complete)
                Card(activeHolder, "ActiveContract", o, zoneLine, DiabloPalette.RogueVerdant,
                    Loc.T("contract.btn.claim"), MenuButtonKind.Primary, () => Claim(Board, gameObject), Board != null);
            else
                Card(activeHolder, "ActiveContract", o, zoneLine, DiabloPalette.PanelEdge, null, MenuButtonKind.Dim, null, false);
        }
        offersHeading.text = has ? Loc.T("contract.offers.locked") : Loc.T("contract.offers");
        for (int i = 0; i < offers.Length; i++)
        {
            int index = i;
            if (has && offers[i].id == ContractProgress.ActiveOffer.id) continue; // already on top
            Card(offerList, "Offer_" + i, offers[i], ActProgress.ZoneName(offers[i].zone), DiabloPalette.MenuInsetEdge,
                Loc.T("contract.btn.accept"), MenuButtonKind.Gold, () => AcceptOffer(index), !has);
        }
        noticeText.text = string.IsNullOrEmpty(Notice) ? Loc.T("contract.hint") : Notice;
    }

    void Card(Transform parent, string name, ContractOffer o, string sub, Color edge,
        string action, MenuButtonKind kind, UnityEngine.Events.UnityAction onAction, bool enabled)
    {
        var box = HudChrome.Inset(parent, name, 84f);
        box.GetComponent<Outline>().effectColor = edge;
        // sloplike-ui-tooltips: hover a card for type explanation, zone and
        // the frozen reward. Active cards add the live status.
        var offer = o;
        bool active = name == "ActiveContract";
        TooltipWiring.Bind(box.gameObject, gameObject, () =>
        {
            string typeKey = offer.type == ContractType.Hunt ? "contract.type.hunt" : "contract.type.recovery";
            string meta = active
                ? ActProgress.ZoneName(offer.zone) + "  •  " + ContractText.Status(ContractProgress.Status)
                : ActProgress.ZoneName(offer.zone);
            string body = Loc.F(offer.type == ContractType.Hunt ? "contract.tip.hunt.body" : "contract.tip.recovery.body",
                    ActProgress.ZoneName(offer.zone))
                + "\n" + Loc.F("contract.tip.claim.body", DiabloLifeGlobe.FormatGold(offer.gold));
            return (Loc.T(typeKey), meta, body, "");
        });
        var row = box.gameObject.AddComponent<HorizontalLayoutGroup>();
        row.padding = new RectOffset(16, 16, 14, 14);
        row.spacing = 16f;
        row.childAlignment = TextAnchor.MiddleLeft;
        row.childControlWidth = true;
        row.childControlHeight = true;
        row.childForceExpandWidth = false;
        row.childForceExpandHeight = false;

        var text = new GameObject("Text", typeof(RectTransform));
        text.transform.SetParent(box.transform, false);
        DiabloUIFactory.SetLayout(text, prefH: 56f, flexW: 1f);
        HudChrome.Column(text, 0, 0, 0, 0, 2f);
        string kindLabel = o.type == ContractType.Hunt ? Loc.T("contract.type.hunt") : Loc.T("contract.type.recovery");
        var title = HudChrome.Display(text.transform, "Title", kindLabel + ": " + Loc.Display(o.targetName), 18, DiabloPalette.Parchment);
        DiabloUIFactory.SetLayout(title.gameObject, prefH: 28f, flexW: 1f);
        var zone = HudChrome.Body(text.transform, "Zone", sub, 15, DiabloPalette.ParchmentDim);
        DiabloUIFactory.SetLayout(zone.gameObject, prefH: 22f, flexW: 1f);

        var gold = HudChrome.Body(box.transform, "Gold", Loc.F("contract.gold", o.gold), 18, DiabloPalette.GoldCoin, TextAnchor.MiddleRight, bold: true);
        DiabloUIFactory.SetLayout(gold.gameObject, prefH: 44f, prefW: 120f);
        if (action != null)
        {
            var b = HudChrome.MenuButton(box.transform, "ActionButton", action, kind, onAction);
            DiabloUIFactory.SetLayout(b.gameObject, prefH: 44f, prefW: 200f);
            b.interactable = enabled;
        }
    }

    void Build()
    {
        var canvasGo = new GameObject("ContractCanvas");
        canvasGo.transform.SetParent(transform, false);
        canvas = DiabloUIFactory.ConfigureOverlayCanvas(canvasGo, sortingOrder: 23); // above the minimap (22), below pause (24)
        canvas.enabled = false;
        HudChrome.Scrim(canvasGo.transform);
        var p = HudChrome.TownPanel(canvasGo.transform, "Panel", new Vector2(900f, 760f), Vector2.zero,
            Loc.T("contract.title"), () => SetOpen(false));
        activeHeading = HudChrome.SectionLabel(p, "ActiveHeading", Loc.T("contract.active"));
        var ah = new GameObject("ActiveHolder", typeof(RectTransform));
        ah.transform.SetParent(p, false);
        DiabloUIFactory.SetLayout(ah, prefH: 84f, flexW: 1f);
        HudChrome.Column(ah, 0, 0, 0, 0, 0f);
        activeHolder = ah.transform;
        HudChrome.Spacer(p, 4f);
        offersHeading = HudChrome.SectionLabel(p, "OffersHeading", Loc.T("contract.offers"));
        var ol = new GameObject("OfferList", typeof(RectTransform));
        ol.transform.SetParent(p, false);
        DiabloUIFactory.SetLayout(ol, prefH: 180f, flexW: 1f);
        HudChrome.Column(ol, 0, 0, 0, 0, 12f);
        offerList = ol.transform;
        HudChrome.Spacer(p, 0f, 1f);
        noticeText = HudChrome.StatusRow(p, "Notice", DiabloPalette.TrimGold, 48f, 15);
        HudChrome.PinBottom(HudChrome.KeyFooter(p, "Footer", ("Esc", Loc.T("town.key.close"))), 44f);
        HudChrome.FooterClose(p, Loc.T("town.close.plain"), () => SetOpen(false));
    }
}

/// <summary>Display text of <see cref="ContractStatus"/> (sloplike-deutsch-story).</summary>
public static class ContractText
{
    public static string Status(ContractStatus s)
    {
        switch (s)
        {
            case ContractStatus.Complete: return Loc.T("contract.status.complete");
            case ContractStatus.Claimed: return Loc.T("contract.status.claimed");
            default: return Loc.T("contract.status.active");
        }
    }
}
