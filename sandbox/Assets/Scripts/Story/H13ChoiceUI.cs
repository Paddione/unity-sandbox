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

    void Awake()
    {
        var canvasGo = new GameObject("H13Canvas");
        canvasGo.transform.SetParent(transform, false);
        DiabloUIFactory.ConfigureOverlayCanvas(canvasGo, sortingOrder: 55);
        var panel = DiabloUIFactory.MakePanel(canvasGo.transform, "H13Panel", new Vector2(640f, 300f), Vector2.zero);
        var title = DiabloUIFactory.MakeText(panel.transform, "H13Title", Loc.T("quest.h13.title"), 26, DiabloPalette.TrimGold,
            TextAnchor.MiddleCenter, font: DiabloUIFactory.DisplayFont);
        Place(title.rectTransform, new Vector2(0f, 105f), new Vector2(580f, 44f));
        var body = DiabloUIFactory.MakeText(panel.transform, "H13Body", Loc.T("quest.h13.summary"), 17, DiabloPalette.Parchment,
            TextAnchor.MiddleCenter, font: DiabloUIFactory.BodyFont);
        Place(body.rectTransform, new Vector2(0f, 25f), new Vector2(580f, 110f));
        var shatter = DiabloUIFactory.MakeButton(panel.transform, "H13Shatter", Loc.T("h13.choice.shatter"), 18, primary: true,
            onClick: () => Choose(true));
        Place(shatter.GetComponent<RectTransform>(), new Vector2(-140f, -95f), new Vector2(240f, 48f));
        var hold = DiabloUIFactory.MakeButton(panel.transform, "H13Hold", Loc.T("h13.choice.hold"), 18,
            onClick: () => Choose(false));
        Place(hold.GetComponent<RectTransform>(), new Vector2(140f, -95f), new Vector2(240f, 48f));
    }

    static void Place(RectTransform rt, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    void OnDestroy()
    {
        if (open == this) open = null;
    }
}
