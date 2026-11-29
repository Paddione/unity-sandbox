using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Skill = DiabloSkills.Skill;

/// <summary>
/// Zauberbuch (goal sloplike-spellbook-hud, D2): Taste B öffnet ein Panel im
/// HUD-Stil mit allen Skills (freigeschaltet + gesperrt, Rang + Tooltip).
/// Skills lassen sich per Drag &amp; Drop auf die zwei Aktionsleisten ziehen
/// (12 Slots), Slots tauschen per Ziehen, Rechtsklick leert. Der sichtbare
/// Öffnungsmoment nach dem Akt-I-Boss (SpellbookGate.JustOpened) öffnet das
/// Buch automatisch einmal. Reine Logik (Assign/Clear/Swap) ist ohne Pointer
/// testbar; Pointer-Drag läuft über die kleinen Komponenten unten.
/// </summary>
public sealed class SpellbookUI : MonoBehaviour
{
    public bool IsOpen { get; private set; }

    Canvas canvas;
    Transform gridRoot;
    Text headerText;
    Text hintText;
    Image dragGhost;
    RectTransform canvasRect;

    Skill? dragSkill;
    int dragSlot = -1;

    /// <summary>All book skills in display order: start skills, then the ladder.</summary>
    public static Skill[] AllSkills
    {
        get
        {
            var list = new List<Skill>(SkillUnlocks.StartSkills);
            foreach (var s in SkillUnlocks.Ladder)
                if (!list.Contains(s)) list.Add(s);
            return list.ToArray();
        }
    }

    public Skill[] TileSkills => AllSkills;

    DiabloProgression prog;
    DiabloSkills skills;

    void Awake()
    {
        EnsureBuilt();
        SetOpen(false);
    }

    public void EnsureBuilt()
    {
        if (canvas != null) return;
        prog = GetComponent<DiabloProgression>();
        skills = GetComponent<DiabloSkills>();
        BuildUI();
    }

    bool IsRemoteMirror() => DiabloUIFactory.IsRemoteMirror(this);

    void Update()
    {
        // Öffnungsmoment: einmalig automatisch öffnen, dann verbrauchen.
        if (SpellbookGate.JustOpened && !IsRemoteMirror())
        {
            SpellbookGate.ConsumeJustOpened();
            SetOpen(true);
        }
        var kb = Keyboard.current;
        if (kb != null && !IsRemoteMirror())
        {
            if (kb.bKey.wasPressedThisFrame && (!DiabloUIFactory.IsAnyModalOpen(gameObject) || IsOpen))
                SetOpen(!IsOpen);
            else if (kb.escapeKey.wasPressedThisFrame && IsOpen)
            {
                SetOpen(false);
                DiabloUIFactory.MarkEscConsumed();
            }
        }
        if (dragGhost != null && dragGhost.gameObject.activeSelf && canvasRect != null)
        {
            var mouse = Mouse.current;
            if (mouse != null && RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect, mouse.position.ReadValue(), null, out var local))
                dragGhost.rectTransform.anchoredPosition = local;
        }
        if (!IsOpen) return;
        RefreshHeader();
    }

    public void SetOpen(bool open)
    {
        EnsureBuilt();
        if (IsRemoteMirror()) open = false;
        if (IsOpen != open) DiabloAudio.PlayUIClick();
        IsOpen = open;
        if (open) DiabloUIFactory.CloseSecondaryPanels(gameObject, this);
        else InfoTooltip.HideFor(gameObject);
        if (canvas != null) canvas.enabled = open;
        if (open) Refresh();
    }

    int HeroLevel() => prog != null ? prog.Level : 1;

    public bool IsUnlocked(Skill skill) => RunProfile.CanUse(skill, HeroLevel());

    public string LockReason(Skill skill)
    {
        if (IsUnlocked(skill)) return "";
        if (!RunProfile.SpellbookOpen && !SkillUnlocks.IsStartSkill(skill))
            return Loc.T("spellbook.locked.act1");
        int lv = SkillUnlocks.UnlockLevel(skill);
        if (lv == int.MaxValue) return Loc.T("spellbook.locked.unknown");
        return Loc.F("spellbook.locked.level", lv);
    }

    /// <summary>Assigns an unlocked skill to a bar slot (moves it from elsewhere). False when locked.</summary>
    public bool Assign(int slot, Skill skill)
    {
        EnsureBuilt();
        if (slot < 0 || slot >= HeroLoadout.SlotCount) return false;
        if (!IsUnlocked(skill)) return false;
        RunProfile.Loadout.Set(slot, skill);
        SaveService.SaveNow(gameObject);
        Refresh();
        return true;
    }

    public void ClearSlot(int slot)
    {
        EnsureBuilt();
        RunProfile.Loadout.Clear(slot);
        SaveService.SaveNow(gameObject);
        Refresh();
    }

    public void SwapSlots(int a, int b)
    {
        EnsureBuilt();
        RunProfile.Loadout.Swap(a, b);
        SaveService.SaveNow(gameObject);
        Refresh();
    }

    // ---------- drag state (pointer + test seam) ----------

    public void BeginDragSkill(Skill skill, Vector2 screen)
    {
        EnsureBuilt();
        if (!IsUnlocked(skill)) return;
        dragSkill = skill;
        dragSlot = -1;
        ShowGhost(DiabloMenuArt.SkillIcon(skill), screen);
    }

    public void BeginDragSlot(int slot, Vector2 screen)
    {
        EnsureBuilt();
        var s = RunProfile.Loadout.Get(slot);
        if (!s.HasValue) return;
        dragSkill = s.Value;
        dragSlot = slot;
        ShowGhost(DiabloMenuArt.SkillIcon(s.Value), screen);
    }

    public void DropOnSlot(int target)
    {
        EnsureBuilt();
        var skill = dragSkill;
        int source = dragSlot;
        CancelDrag();
        if (!skill.HasValue) return;
        if (target < 0 || target >= HeroLoadout.SlotCount) return;
        if (!IsUnlocked(skill.Value)) return;
        if (source >= 0 && source != target)
            SwapSlots(source, target);
        else
            Assign(target, skill.Value);
    }

    public void CancelDrag()
    {
        dragSkill = null;
        dragSlot = -1;
        if (dragGhost != null) dragGhost.gameObject.SetActive(false);
    }

    public Skill? DraggedSkill => dragSkill;
    public int DraggedSlot => dragSlot;

    void ShowGhost(Sprite sprite, Vector2 screen)
    {
        if (dragGhost == null) return;
        dragGhost.sprite = sprite;
        dragGhost.gameObject.SetActive(true);
        dragGhost.transform.SetAsLastSibling();
        if (canvasRect != null && RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect, screen, null, out var local))
            dragGhost.rectTransform.anchoredPosition = local;
    }

    // ---------- build ----------

    void BuildUI()
    {
        var canvasGo = new GameObject("SpellbookCanvas");
        canvasGo.transform.SetParent(transform, false);
        canvas = DiabloUIFactory.ConfigureOverlayCanvas(canvasGo, sortingOrder: 11);
        canvasRect = canvasGo.GetComponent<RectTransform>();

        var panel = HudChrome.Panel(canvasGo.transform, "SpellbookPanel",
            new Vector2(860f, 560f), goldTop: true);
        HudChrome.Anchor(panel, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(860f, 560f));

        var layout = panel.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(18, 18, 16, 16);
        layout.spacing = 10f;
        layout.childControlWidth = true;
        layout.childControlHeight = false;

        headerText = DiabloUIFactory.MakeText(panel.transform, "SpellbookTitle",
            Loc.T("spellbook.title"), 24, DiabloPalette.TrimGold, TextAnchor.MiddleCenter,
            font: DiabloUIFactory.DisplayFont);
        headerText.fontStyle = FontStyle.Bold;
        DiabloUIFactory.SetLayout(headerText.gameObject, prefH: 34f, flexW: 1f);

        hintText = DiabloUIFactory.MakeText(panel.transform, "SpellbookHint",
            Loc.T("spellbook.hint"), 14, DiabloPalette.ParchmentDim, TextAnchor.MiddleCenter,
            shadow: false, font: DiabloUIFactory.BodyFont);
        DiabloUIFactory.SetLayout(hintText.gameObject, prefH: 22f, flexW: 1f);

        var gridGo = new GameObject("SkillGrid", typeof(RectTransform));
        gridGo.transform.SetParent(panel.transform, false);
        DiabloUIFactory.SetLayout(gridGo, prefH: 380f, flexW: 1f);
        var grid = gridGo.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(HudLayout.SlotSize, HudLayout.SlotSize + 22f);
        grid.spacing = new Vector2(HudLayout.SlotGap, 8f);
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 10;
        grid.childAlignment = TextAnchor.UpperCenter;
        gridRoot = gridGo.transform;

        var foot = DiabloUIFactory.MakeText(panel.transform, "SpellbookFoot",
            Loc.T("spellbook.foot"), 13, DiabloPalette.ParchmentDim, TextAnchor.MiddleCenter,
            shadow: false, font: DiabloUIFactory.BodyFont);
        DiabloUIFactory.SetLayout(foot.gameObject, prefH: 22f, flexW: 1f);

        var ghostGo = new GameObject("SpellDragGhost", typeof(RectTransform));
        ghostGo.transform.SetParent(canvasGo.transform, false);
        dragGhost = ghostGo.AddComponent<Image>();
        dragGhost.raycastTarget = false;
        dragGhost.preserveAspect = true;
        var gr = ghostGo.GetComponent<RectTransform>();
        gr.sizeDelta = new Vector2(HudLayout.SlotSize, HudLayout.SlotSize);
        ghostGo.SetActive(false);

        BuildTiles();
    }

    void BuildTiles()
    {
        if (gridRoot == null) return;
        foreach (Transform c in gridRoot)
            if (Application.isPlaying) Destroy(c.gameObject);
            else DestroyImmediate(c.gameObject);
        foreach (var skill in AllSkills)
        {
            var sk = skill;
            var tile = new GameObject($"SpellTile_{sk}", typeof(RectTransform));
            tile.transform.SetParent(gridRoot, false);
            var rt = tile.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(HudLayout.SlotSize, HudLayout.SlotSize + 22f);

            var frame = tile.AddComponent<Image>();
            frame.sprite = DiabloMenuArt.SlotBackground(null, 96);
            frame.type = Image.Type.Sliced;
            frame.raycastTarget = true;

            bool unlocked = IsUnlocked(sk);
            var spr = DiabloMenuArt.SkillIcon(sk);
            if (spr != null)
            {
                var icon = HudChrome.Img(tile.transform, "Icon", spr,
                    unlocked ? Color.white : new Color(0.45f, 0.45f, 0.45f, 1f));
                icon.preserveAspect = true;
                var ir = icon.rectTransform;
                ir.anchorMin = new Vector2(0.5f, 1f);
                ir.anchorMax = new Vector2(0.5f, 1f);
                ir.pivot = new Vector2(0.5f, 1f);
                ir.sizeDelta = new Vector2(HudLayout.SlotSize - 12f, HudLayout.SlotSize - 12f);
                ir.anchoredPosition = new Vector2(0f, -6f);
            }

            if (!unlocked)
            {
                var veil = HudChrome.Img(tile.transform, "LockVeil", HudChrome.WhiteSprite(),
                    new Color(0.02f, 0.02f, 0.03f, 0.72f));
                HudChrome.Stretch(veil.rectTransform, 3f);
                veil.raycastTarget = false;
            }

            var sheet = prog != null ? prog.Sheet : CharacterSheet.For(gameObject);
            int rank = sheet != null ? sheet.GetRank(sk) : 0;
            string rankLine = unlocked ? RankPips(rank) : LockReason(sk);
            var rankLbl = DiabloUIFactory.MakeText(tile.transform, "Rank", rankLine, 12,
                unlocked ? DiabloPalette.TrimGold : DiabloPalette.ParchmentDim,
                TextAnchor.MiddleCenter, shadow: false, font: DiabloUIFactory.BodyFont);
            var rr = rankLbl.rectTransform;
            rr.anchorMin = rr.anchorMax = rr.pivot = new Vector2(0.5f, 0f);
            rr.sizeDelta = new Vector2(HudLayout.SlotSize + HudLayout.SlotGap, 20f);
            rr.anchoredPosition = new Vector2(0f, 1f);

            var hover = tile.AddComponent<HoverInfoSource>();
            hover.Bind(gameObject, () =>
            {
                var data = SkillBreakdown.BuildFor(gameObject, sk);
                string meta = data.meta;
                if (!unlocked) meta += "\n" + LockReason(sk);
                return (data.title, meta, data.body, "");
            });

            if (unlocked)
            {
                var drag = tile.AddComponent<SpellbookTileDrag>();
                drag.Bind(this, sk);
            }
        }
        RefreshHeader();
    }

    static string RankPips(int rank)
    {
        var sb = new System.Text.StringBuilder();
        for (int i = 0; i < CharacterSheet.MaxSkillRank; i++)
            sb.Append(i < rank ? '●' : '○');
        return sb.ToString();
    }

    void RefreshHeader()
    {
        if (headerText == null) return;
        int lv = HeroLevel();
        int n = 0;
        foreach (var s in AllSkills) if (IsUnlocked(s)) n++;
        headerText.text = Loc.F("spellbook.title.count", AllSkills.Length, n, lv);
    }

    /// <summary>Rebuild labels from level / unlock / rank state (test seam).</summary>
    public void Refresh()
    {
        EnsureBuilt();
        CancelDrag();
        BuildTiles();
    }
}

/// <summary>Drag source on a spellbook tile (unlocked skills only).</summary>
public sealed class SpellbookTileDrag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    SpellbookUI ui;
    Skill skill;

    public void Bind(SpellbookUI owner, Skill s) { ui = owner; skill = s; }

    public void OnBeginDrag(PointerEventData e)
    {
        if (ui != null) ui.BeginDragSkill(skill, e.position);
        e.useDragThreshold = false;
    }

    public void OnDrag(PointerEventData e) { }

    public void OnEndDrag(PointerEventData e)
    {
        // Drop lands on a bar slot (SpellbookBarDrop); ending elsewhere cancels.
        if (ui == null) return;
        if (e.pointerCurrentRaycast.gameObject == null) ui.CancelDrag();
    }
}

/// <summary>Drop + right-click target on an action-bar slot.</summary>
public sealed class SpellbookBarDrop : MonoBehaviour, IDropHandler, IPointerClickHandler, IBeginDragHandler
{
    SpellbookUI ui;
    int slot = -1;

    public void Bind(SpellbookUI owner, int slotIndex) { ui = owner; slot = slotIndex; }

    public void Refresh(SpellbookUI owner, int slotIndex) { ui = owner; slot = slotIndex; }

    public void OnDrop(PointerEventData e)
    {
        if (ui != null) ui.DropOnSlot(slot);
    }

    public void OnPointerClick(PointerEventData e)
    {
        if (e.button == PointerEventData.InputButton.Right && ui != null)
            ui.ClearSlot(slot);
    }

    public void OnBeginDrag(PointerEventData e)
    {
        if (e.button != PointerEventData.InputButton.Left) return;
        if (ui != null) ui.BeginDragSlot(slot, e.position);
        e.useDragThreshold = false;
    }
}
