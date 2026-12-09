using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Expedition log ("Fuhrbuch", key J; sloplike-deutsch-story S4): main and
/// side tasks per act with objective counts, ready and done marks. Talking and
/// fighting move the state, never this window. sloplike-group-quest-map:
/// open offers name their giver, every open task has a track switch for the
/// HUD tracker and the maps (<see cref="StoryTracking"/>) and names the zone it leads to.
/// </summary>
public sealed class StoryQuestUI : MonoBehaviour
{
    public bool IsOpen { get; private set; }
    Canvas canvas;
    Transform list;

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null || DiabloUIFactory.IsRemoteMirror(this)) return;
        if (kb.jKey.wasPressedThisFrame && (!DiabloUIFactory.IsAnyModalOpen(gameObject) || IsOpen))
            SetOpen(!IsOpen);
        else if (kb.escapeKey.wasPressedThisFrame && IsOpen)
        {
            SetOpen(false);
            DiabloUIFactory.MarkEscConsumed();
        }
    }

    public void SetOpen(bool open)
    {
        EnsureBuilt();
        if (DiabloUIFactory.IsRemoteMirror(this)) open = false;
        if (IsOpen != open) DiabloAudio.PlayUIClick();
        IsOpen = open;
        if (open) DiabloUIFactory.CloseSecondaryPanels(gameObject, this);
        canvas.enabled = open;
        if (open) Refresh();
    }

    /// <summary>One display line per started quest plus its objectives (test seam).</summary>
    public static string[] Lines(StoryState s)
    {
        var rows = new System.Collections.Generic.List<string>();
        foreach (var q in StoryCatalog.All)
        {
            int status = s.Status(q.id);
            if (status == StoryStatus.Locked || status == StoryStatus.Available) continue;
            string mark = status == StoryStatus.Done ? " ✓" : status == StoryStatus.Ready ? " !" : "";
            rows.Add(Loc.T(q.TitleKey) + mark);
            if (status == StoryStatus.Done) continue;
            for (int i = 0; i < q.objectives.Length; i++)
            {
                var o = q.objectives[i];
                string row = "  " + Loc.T(o.textKey);
                if (o.count > 1) row += "  " + s.Count(q.id, i) + "/" + o.count;
                else if (s.ObjectiveDone(q, i)) row += " ✓";
                rows.Add(row);
            }
        }
        return rows.ToArray();
    }

    public void Refresh()
    {
        EnsureBuilt();
        HudChrome.ClearChildren(list);
        var s = StoryDirector.State;
        AddOffers(s);
        AddSection(s, true);
        AddSection(s, false);
        AddDone(s);
        bool any = false;
        foreach (var q in StoryCatalog.All)
            if (s.Status(q.id) > StoryStatus.Available) { any = true; break; }
        if (!any) HudChrome.FlowText(list, "EmptyHint", Loc.T("story.log.empty"), 16, DiabloPalette.ParchmentDim);
    }

    void AddSection(StoryState s, bool main)
    {
        bool header = false;
        foreach (var q in StoryCatalog.All)
        {
            if (q.main != main) continue;
            int status = s.Status(q.id);
            if (status == StoryStatus.Locked || status == StoryStatus.Available || status == StoryStatus.Done) continue;
            if (!header)
            {
                Section(Loc.T(main ? "story.log.main" : "story.log.side"));
                header = true;
            }
            AddQuestCard(s, q, status);
        }
    }

    /// <summary>One card per open task: title, act, ready mark, track switch, summary, zone and objectives.</summary>
    void AddQuestCard(StoryState s, StoryQuest q, int status)
    {
        bool tracked = StoryTracking.IsTracked(s, q.id);
        var card = HudChrome.ContentCard(list, "Quest_" + q.id, tracked);
        var row = HudChrome.Row(card, "QuestTrackRow_" + q.id, 44f, 10f);
        var title = HudChrome.Display(row.transform, "QuestTitle", Loc.T(q.TitleKey), 17, DiabloPalette.GoldBright);
        title.horizontalOverflow = HorizontalWrapMode.Wrap;
        DiabloUIFactory.SetLayout(title.gameObject, prefH: 44f, flexW: 1f);
        HudChrome.Tag(row.transform, "Act", Loc.F("story.log.act", q.act), false);
        if (status == StoryStatus.Ready) HudChrome.Tag(row.transform, "Ready", Loc.T("story.log.ready"), true);
        string id = q.id;
        HudChrome.Chip(row.transform, "Track_" + q.id, Loc.T(tracked ? "story.log.tracked" : "story.log.track"), tracked,
            () => ToggleTrack(id), 150f);

        HudChrome.FlowText(card, "Summary", Loc.T(q.SummaryKey), 15, DiabloPalette.ParchmentDim);
        int zone = WhereZone(q.id);
        if (zone > 0) HudChrome.FlowText(card, "Where", Loc.F("story.log.where", ActProgress.ZoneName(zone)), 14, DiabloPalette.FenSteel);
        string gold = DiabloPalette.ToHex(DiabloPalette.GoldCoin);
        string dim = DiabloPalette.ToHex(DiabloPalette.ParchmentDim);
        for (int i = 0; i < q.objectives.Length; i++)
        {
            var o = q.objectives[i];
            bool done = s.ObjectiveDone(q, i);
            string text = Loc.T(o.textKey);
            string row2 = done ? Loc.F("story.log.obj.done", dim, text)
                : o.count > 1 ? Loc.F("story.log.obj.count", text, gold, s.Count(q.id, i), o.count)
                : Loc.F("story.log.obj.open", text);
            HudChrome.FlowText(card, "QuestRow", row2, 16, done ? DiabloPalette.ParchmentDim : DiabloPalette.Parchment);
        }
    }

    void AddOffers(StoryState s)
    {
        var offers = StoryTracking.Offers(s);
        if (offers.Count == 0) return;
        Section(Loc.T("story.log.offers"));
        string dim = DiabloPalette.ToHex(DiabloPalette.ParchmentDim);
        foreach (var q in offers)
        {
            var card = HudChrome.ContentCard(list, "Offer_" + q.id, false, 10);
            HudChrome.FlowText(card, "QuestRow",
                Loc.F("story.log.offer", Loc.T(q.TitleKey), $"<color={dim}>" + Loc.T("npc." + q.giver + ".name") + "</color>"),
                16, DiabloPalette.LanternEmber);
        }
    }

    /// <summary>Finished tasks as one dim line each, below the open ones.</summary>
    void AddDone(StoryState s)
    {
        bool header = false;
        foreach (var q in StoryCatalog.All)
        {
            if (s.Status(q.id) != StoryStatus.Done) continue;
            if (!header) { Section(Loc.T("story.log.done")); header = true; }
            HudChrome.FlowText(list, "QuestRow", "✓  " + Loc.F("story.log.act", q.act) + "  ·  " + Loc.T(q.TitleKey), 15, DiabloPalette.ParchmentDim);
        }
    }

    void Section(string text)
    {
        var t = HudChrome.SectionLabel(list, "Section", text.ToUpperInvariant());
        t.rectTransform.sizeDelta = new Vector2(0f, 26f);
    }

    /// <summary>Flips tracking of <paramref name="questId"/> and redraws (button and test seam).</summary>
    public void ToggleTrack(string questId)
    {
        StoryTracking.Toggle(StoryDirector.State, questId);
        DiabloAudio.PlayUIClick();
        if (IsOpen) Refresh();
    }

    int WhereZone(string questId)
    {
        var director = GetComponent<StoryDirector>();
        if (director == null) return 0;
        foreach (var m in director.Marks)
            if (m.questId == questId && m.kind != QuestMarkKind.Offer) return m.zone;
        return 0;
    }

    void EnsureBuilt()
    {
        if (canvas != null) return;
        var canvasGo = new GameObject("StoryLogCanvas");
        canvasGo.transform.SetParent(transform, false);
        canvas = DiabloUIFactory.ConfigureOverlayCanvas(canvasGo, sortingOrder: 24);
        canvas.enabled = false;
        HudChrome.Scrim(canvasGo.transform);
        var panel = HudChrome.TownPanel(canvasGo.transform, "LogPanel", new Vector2(800f, 900f), Vector2.zero,
            Loc.T("story.log.title"), () => SetOpen(false));
        HudChrome.Hint(panel, "Lead", Loc.T("story.log.lead"));
        list = HudChrome.ListScroll(panel, "LogList", 900f - 82f - 60f - 34f, 12f);
        list.GetComponent<VerticalLayoutGroup>().childControlHeight = true;
        HudChrome.PinBottom(HudChrome.KeyFooter(panel, "Footer",
            ("J", Loc.T("vendor.key.toggle")), ("Esc", Loc.T("town.key.close"))), 44f);
    }
}
