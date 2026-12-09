using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Tier choice window of the sector terminal (sloplike-sector-runs D3), built
/// from the menu kit (<see cref="HudChrome"/>). Shows the lock hint before the
/// Jensen kill, else tier chips 1..best+1, the tier's stakes and the start button.
/// </summary>
public sealed class SectorTerminalUI : MonoBehaviour
{
    public const string CanvasName = "SectorTerminalCanvas";
    public static readonly Vector2 PanelSize = new Vector2(600f, 520f);
    /// <summary>At most this many tier chips (the highest ones) are shown.</summary>
    public const int MaxChips = 8;

    public bool IsOpen => canvas != null && canvas.activeSelf;
    public int SelectedTier { get; private set; } = 1;

    GameObject canvas;
    GameObject hero;
    Text best, stakes, locked;
    Transform chipRow;
    Button start;
    readonly List<Button> chips = new List<Button>();
    bool unlocked;

    public static SectorTerminalUI Build(Transform owner)
    {
        var ui = owner.gameObject.AddComponent<SectorTerminalUI>();
        ui.BuildCanvas();
        return ui;
    }

    void BuildCanvas()
    {
        canvas = new GameObject(CanvasName, typeof(RectTransform));
        canvas.transform.SetParent(transform, false);
        DiabloUIFactory.ConfigureOverlayCanvas(canvas, 40);
        HudChrome.Scrim(canvas.transform);
        var panel = HudChrome.MenuPanel(canvas.transform, "SectorPanel", PanelSize);
        HudChrome.Column(panel.gameObject, 0, 0, 0, 0, 0f);
        HudChrome.MenuHeader(panel, Loc.T("sector.terminal.title"), () => Close(), "CloseTerminalButton");
        var body = new GameObject("SectorBody", typeof(RectTransform));
        body.transform.SetParent(panel, false);
        DiabloUIFactory.SetLayout(body, flexH: 1f, flexW: 1f);
        HudChrome.Column(body, 24, 24, 18, 22, 12f);
        var b = body.transform;
        HudChrome.Hint(b, "SectorHint", Loc.T("sector.terminal.hint"), 15, 44f);
        locked = HudChrome.StatusRow(b, "LockedRow", DiabloPalette.Blood);
        locked.text = Loc.T("sector.terminal.lockedhint");
        best = HudChrome.SectionLabel(b, "BestLabel", "");
        chipRow = HudChrome.Row(b, "TierRow", 44f, 8f).transform;
        stakes = HudChrome.Body(b, "Stakes", "", 16, DiabloPalette.Parchment, TextAnchor.UpperLeft);
        DiabloUIFactory.SetLayout(stakes.gameObject, prefH: 120f, flexW: 1f);
        HudChrome.Spacer(b, 0f, 1f);
        start = HudChrome.MenuButton(b, "StartSectorButton", Loc.T("sector.terminal.start"), MenuButtonKind.Primary,
            () => StartSelected(), 18, 54f);
        canvas.SetActive(false);
    }

    public void Open(GameObject heroGo, bool isUnlocked)
    {
        hero = heroGo;
        unlocked = isUnlocked;
        SelectedTier = SectorRules.HighestSelectable(RunProfile.SectorBest);
        canvas.SetActive(true);
        DiabloClickController.ExternalDrive = true;
        Refresh();
    }

    public void Close()
    {
        if (!IsOpen) return;
        canvas.SetActive(false);
        DiabloClickController.ExternalDrive = false;
    }

    public void SelectTier(int tier)
    {
        if (!SectorRules.CanStart(tier, RunProfile.SectorBest)) return;
        SelectedTier = tier;
        Refresh();
    }

    /// <summary>Start the selected tier; closes the window when the run began.</summary>
    public SectorRun StartSelected()
    {
        if (!unlocked) return null;
        int seed = RunProfile.RunSeed + SelectedTier * 31 + SectorRun.Started;
        var run = SectorRun.Begin(hero, SelectedTier, seed);
        if (run != null) Close();
        return run;
    }

    void Refresh()
    {
        locked.transform.parent.gameObject.SetActive(!unlocked);
        best.gameObject.SetActive(unlocked);
        chipRow.gameObject.SetActive(unlocked);
        stakes.gameObject.SetActive(unlocked);
        start.interactable = unlocked;
        if (!unlocked) return;
        best.text = RunProfile.SectorBest > 0 ? Loc.F("sector.terminal.best", RunProfile.SectorBest) : Loc.T("sector.terminal.nobest");
        foreach (var c in chips) if (c != null) Destroy(c.gameObject);
        chips.Clear();
        int top = SectorRules.HighestSelectable(RunProfile.SectorBest);
        for (int t = Mathf.Max(1, top - MaxChips + 1); t <= top; t++)
        {
            int tier = t;
            chips.Add(HudChrome.Chip(chipRow, "Tier" + tier, tier.ToString(), tier == SelectedTier, () => SelectTier(tier), 52f));
        }
        stakes.text = Loc.F("sector.terminal.stakes",
            Mathf.RoundToInt((SectorRules.HpScale(SelectedTier) - 1f) * 100f),
            Mathf.RoundToInt((SectorRules.DamageScale(SelectedTier) - 1f) * 100f),
            Mathf.RoundToInt(SectorRules.TimeLimit),
            SectorRules.ChestItems(SelectedTier),
            SectorRules.ChestItemLevel(SelectedTier),
            Mathf.RoundToInt(SectorRules.UniqueChance(SelectedTier) * 100f));
        start.GetComponentInChildren<Text>().text = Loc.F("sector.terminal.starttier", SelectedTier);
    }

    void Update()
    {
        if (IsOpen && UnityEngine.InputSystem.Keyboard.current != null
            && UnityEngine.InputSystem.Keyboard.current.escapeKey.wasPressedThisFrame) Close();
    }
}
