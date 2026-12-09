using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Akt III Finale H13 (story bible: zerschlagen oder halten). After the
/// homecoming talk with Ottilie (h13 Done, Thewes down) the hero decides
/// once: shatter the Brainrot lanterns or keep them. The pick books
/// <see cref="StoryDirector.BookDecision"/> (outcome flag on the story,
/// no new save field) and so opens Jensen's Crucible (Act IV). Before this
/// overlay nothing in the game called BookDecision, so Act IV stayed shut.
/// Co-op: every player sees it; a client's pick travels to the host or
/// dedicated server (<see cref="StoryDirector.StoryEventDecide"/>), which
/// books it and relays the outcome to all clients.
/// </summary>
public sealed class H13ChoiceUI : MonoBehaviour
{
    public const string ObjectName = "H13Choice";

    static H13ChoiceUI open;

    /// <summary>True while the choice is on screen.</summary>
    public static bool AnyOpen => open != null;

    /// <summary>The decision is due: h13 talked, final boss down, nothing booked yet.</summary>
    public static bool Due()
    {
        var s = RunProfile.Story;
        var f = RunProfile.Finale;
        return s != null && f != null && f.FinalBossDefeated && f.Decision == ActProgressAkt3.NoDecision
               && s.Status("h13") == StoryStatus.Done;
    }

    /// <summary>Shows the choice once it is due (poll from StoryDirector). Returns the open overlay or null.</summary>
    public static H13ChoiceUI TryOpen()
    {
        if (open != null) return open;
        if (!Due()) return null;
        var go = new GameObject(ObjectName);
        open = go.AddComponent<H13ChoiceUI>();
        Debug.Log("[Finale] H13 choice open.");
        return open;
    }

    /// <summary>Books the pick and closes (button, autoplay, tests). False when nothing is due.</summary>
    public static bool Choose(bool shatter)
    {
        bool booked = StoryDirector.BookDecision(shatter);
        if (booked) Debug.Log($"[Finale] H13 decided: {(shatter ? "shatter" : "hold")}.");
        Relay(shatter, booked);
        Close();
        return booked;
    }

    /// <summary>
    /// Co-op: a client forwards its pick to the host/server (a dedicated server
    /// has no hero to ask); a host relays its own pick to the clients.
    /// </summary>
    static void Relay(bool shatter, bool booked)
    {
        var nm = Unity.Netcode.NetworkManager.Singleton;
        if (nm == null || !nm.IsListening) return;
        if (nm.IsServer)
        {
            if (booked) DiabloNetworkPlayer.HostRelay()?.BroadcastDecision(shatter);
            return;
        }
        var local = nm.SpawnManager != null ? nm.SpawnManager.GetLocalPlayerObject() : null;
        if (local != null)
            StoryDirector.ForwardToHost(StoryDirector.StoryEventDecide,
                shatter ? StoryDirector.DecideShatter : StoryDirector.DecideHold, local.gameObject);
    }

    /// <summary>Closes an overlay whose choice someone else already made.</summary>
    public static void CloseIfStale()
    {
        if (open != null && !Due()) Close();
    }

    static void Close()
    {
        if (open != null)
        {
            if (Application.isPlaying) Destroy(open.gameObject);
            else DestroyImmediate(open.gameObject);
        }
        open = null;
    }

    void Awake() => Build();

    /// <summary>Builds the overlay once (Awake; edit-mode tests call it directly).</summary>
    public void Build()
    {
        if (transform.Find("H13Canvas") != null) return;
        // Decision panel (story-figur spec): warning ring, no close button —
        // the choice is final and opens Act IV.
        var canvasGo = new GameObject("H13Canvas");
        canvasGo.transform.SetParent(transform, false);
        DiabloUIFactory.ConfigureOverlayCanvas(canvasGo, sortingOrder: 55);
        HudChrome.Scrim(canvasGo.transform);
        var panel = HudChrome.MenuPanel(canvasGo.transform, "H13Panel", new Vector2(800f, 560f), warning: true);

        var title = HudChrome.Display(panel, "H13Title", Loc.T("quest.h13.title").ToUpperInvariant(), 21, DiabloPalette.TrimGold);
        HudChrome.TopLeft(title.rectTransform, 22f, 0f, 756f, HudChrome.MenuHeaderHeight);
        var line = HudChrome.Img(panel, "Line", null, DiabloPalette.PanelEdge);
        HudChrome.TopLeft(line.rectTransform, 0f, HudChrome.MenuHeaderHeight - 1f, 800f, 1f);

        var body = HudChrome.Body(panel, "H13Body", Loc.T("quest.h13.summary"), 18, DiabloPalette.Parchment, TextAnchor.UpperLeft);
        body.horizontalOverflow = HorizontalWrapMode.Wrap;
        HudChrome.TopLeft(body.rectTransform, 28f, 86f, 744f, 84f);

        Card(panel, "ShatterCard", 28f, Loc.T("h13.choice.shatter"), Loc.T("h13.choice.shatter.desc"),
            "H13Shatter", MenuButtonKind.Primary, () => Choose(true));
        Card(panel, "HoldCard", 28f + 363f + 18f, Loc.T("h13.choice.hold"), Loc.T("h13.choice.hold.desc"),
            "H13Hold", MenuButtonKind.Gold, () => Choose(false));

        var warn = HudChrome.Img(panel, "FinalNote", null, DiabloPalette.MenuDanger);
        var wo = warn.gameObject.AddComponent<Outline>();
        wo.effectColor = DiabloPalette.MenuPrimaryEdge;
        wo.effectDistance = new Vector2(1f, -1f);
        HudChrome.TopLeft(warn.rectTransform, 28f, 476f, 744f, 50f);
        var wt = HudChrome.Body(warn.transform, "Text", Loc.T("h13.choice.final"), 15, DiabloPalette.MenuDangerText);
        HudChrome.Stretch(wt.rectTransform, 0f);
        wt.rectTransform.offsetMin = new Vector2(14f, 0f);
    }

    static void Card(Transform panel, string name, float x, string title, string desc, string buttonName,
        MenuButtonKind kind, UnityEngine.Events.UnityAction onClick)
    {
        var card = HudChrome.Inset(panel, name);
        if (kind == MenuButtonKind.Primary) card.GetComponent<Outline>().effectColor = DiabloPalette.MenuPrimaryEdge;
        else card.GetComponent<Outline>().effectColor = new Color(0.95f, 0.69f, 0.20f, 0.6f);
        HudChrome.TopLeft(card.rectTransform, x, 186f, 363f, 270f);
        var t = HudChrome.Display(card.transform, "Title", title, 18, DiabloPalette.Parchment);
        HudChrome.TopLeft(t.rectTransform, 18f, 16f, 327f, 28f);
        var d = HudChrome.Body(card.transform, "Desc", desc, 16, DiabloPalette.ParchmentDim, TextAnchor.UpperLeft);
        d.horizontalOverflow = HorizontalWrapMode.Wrap;
        HudChrome.TopLeft(d.rectTransform, 18f, 54f, 327f, 120f);
        var b = HudChrome.MenuButton(card.transform, buttonName, title, kind, onClick, 17);
        HudChrome.Anchor((RectTransform)b.transform, new Vector2(0.5f, 0f), new Vector2(0f, 18f), new Vector2(327f, 48f));
    }

    void OnDestroy()
    {
        if (open == this) open = null;
    }
}
