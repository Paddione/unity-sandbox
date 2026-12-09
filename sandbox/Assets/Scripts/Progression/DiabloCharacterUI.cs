using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Runtime character & skill sheet (C toggles, Esc closes).
/// Displays hero portrait, attributes (STR/VIT/FOC), and class skill ranks with
/// Blender-rendered skill icons, crisp non-overlapping rows, disabled states at 0 points
/// or max rank, and a detailed hover breakdown.
/// </summary>
public sealed class DiabloCharacterUI : MonoBehaviour
{
    public bool IsOpen { get; private set; }

    Canvas canvas;
    Transform panelRoot;
    Transform skillSection;
    Text headerSubText;
    Text attrPointsText;
    Text skillPointsText;
    Text strengthText, strengthFx;
    Text vitalityText, vitalityFx;
    Text focusText, focusFx;
    Text detailText;
    Image portraitImg;
    readonly List<(DiabloSkills.Skill skill, Text label, Button plus)> skillRows = new List<(DiabloSkills.Skill, Text, Button)>();
    string builtFor = "";

    static string LoadoutKey() => string.Join(",", RunProfile.Loadout.ToArray());
    Text variantText;
    readonly List<(DiabloSkills.Skill skill, Button button, Text label)> variantButtons =
        new List<(DiabloSkills.Skill, Button, Text)>();
    public static string VariantLockedHint => Loc.T("char.variant.locked");
    bool building;

    /// <summary>Skills currently displayed on the sheet (class-reactive; test seam).</summary>
    public DiabloSkills.Skill[] RowSkills
    {
        get
        {
            var a = new DiabloSkills.Skill[skillRows.Count];
            for (int i = 0; i < a.Length; i++) a[i] = skillRows[i].skill;
            return a;
        }
    }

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
        var kb = Keyboard.current;
        if (kb != null && !IsRemoteMirror())
        {
            if (kb.cKey.wasPressedThisFrame && (!DiabloUIFactory.IsAnyModalOpen(gameObject) || IsOpen))
                SetOpen(!IsOpen);
            else if (kb.escapeKey.wasPressedThisFrame && IsOpen)
            {
                SetOpen(false);
                DiabloUIFactory.MarkEscConsumed();
            }
        }
        if (!IsOpen || building) return;
        var sheet = prog != null ? prog.Sheet : null;
        if (sheet != null && sheet.freeSkillPoints > 0 && skillPointsText != null)
        {
            float s = 1f + 0.06f * Mathf.Sin(Time.unscaledTime * 5f);
            skillPointsText.rectTransform.localScale = Vector3.one * s;
        }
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

    /// <summary>Rebuild all labels and button states from CharacterSheet (test seam).</summary>
    public void Refresh()
    {
        EnsureBuilt();
        var sheet = prog != null ? prog.Sheet : CharacterSheet.For(gameObject);
        if (sheet == null) return;
        if (builtFor != LoadoutKey()) BuildSkillRows(); // single-hero: rows follow the action bars

        if (portraitImg != null) portraitImg.sprite = DiabloMenuArt.ClassPortrait(RunProfile.ClassId);
        int lv = prog != null ? prog.Level : 1;
        if (headerSubText != null)
            headerSubText.text = Loc.F("char.header", RunProfile.Class.displayName, lv);

        attrPointsText.text = Loc.F("char.attr.auto",
            RunProfile.Class.attrStrengthPerLevel, RunProfile.Class.attrVitalityPerLevel,
            RunProfile.Class.attrFocusPerLevel);
        skillPointsText.text = Loc.F("char.skillpoints", sheet.freeSkillPoints);
        skillPointsText.color = sheet.freeSkillPoints > 0 ? DiabloPalette.GoldBright : DiabloPalette.ParchmentDim;

        strengthText.text = sheet.strength.ToString();
        strengthFx.text = Loc.F("char.tile.strength.fx", sheet.strength * CharacterSheet.StrengthMeleePerPoint);
        vitalityText.text = sheet.vitality.ToString();
        vitalityFx.text = Loc.F("char.tile.vitality.fx", sheet.VitalityLife());
        float factor = RunProfile.Class.focusSkillFactor;
        focusText.text = sheet.focus.ToString();
        focusFx.text = Loc.F("char.tile.focus.fx", (sheet.FocusSkillMultiplier(factor) - 1f) * 100f, (1f - sheet.CooldownMultiplier()) * 100f);

        foreach (var (skill, text, plus) in skillRows)
        {
            text.text = RowText(sheet, skill);
            if (plus != null) plus.interactable = sheet.freeSkillPoints > 0 && sheet.GetRank(skill) < CharacterSheet.MaxSkillRank;
        }
        if (variantText != null) variantText.text = VariantLines();
        RefreshVariantButtons();
        if (!sheet.HasUnspent)
        {
            attrPointsText.rectTransform.localScale = Vector3.one;
            skillPointsText.rectTransform.localScale = Vector3.one;
        }
    }

    string RowText(CharacterSheet sheet, DiabloSkills.Skill skill)
    {
        int rank = sheet.GetRank(skill);
        string line = $"<b>{DiabloSkills.SkillName(skill)}</b>";
        if (sheet.IsEmpowered(skill))
            line += Loc.F("char.skill.empowered.tag", DiabloPalette.ToHex(DiabloPalette.GoldCoin), Loc.T("char.skill.empowered"));
        line += "\n" + RankPips(rank);
        if (skill == DiabloSkills.Skill.Cleave)
        {
            string variant = RunProfile.GetSkillVariant(RunProfile.Class.id, skill);
            float radius = SkillVariantCatalog.CleaveRadiusFor(skills, variant);
            float arc = SkillVariantCatalog.CleaveArcFor(variant);
            string shape = arc >= 360f ? "360°" : Loc.F("char.variant.cone", arc);
            line += $"  ({SkillVariantCatalog.DisplayName(RunProfile.Class.id, skill, variant)}: {shape}, {radius:0.0} m)";
        }
        else if (skill == DiabloSkills.Skill.SearingHalo)
        {
            string variant = RunProfile.GetSkillVariant(RunProfile.Class.id, skill);
            float dur = SkillVariantCatalog.HaloDurationFor(variant);
            string mode = dur > 0f ? Loc.F("char.variant.stays", dur) : Loc.T("char.variant.moves");
            line += $"  ({SkillVariantCatalog.DisplayName(RunProfile.Class.id, skill, variant)}: {mode})";
        }
        else if (skill == DiabloSkills.Skill.QuickShot && RunProfile.Class.id == ClassCatalog.RogueId)
        {
            string variant = RunProfile.GetSkillVariant(RunProfile.Class.id, skill);
            string mode = variant == SkillVariantCatalog.QuickFanId
                ? Loc.F("char.variant.bolts", SkillVariantCatalog.FanBolts) : Loc.F("char.variant.bolts", 1);
            line += $"  ({SkillVariantCatalog.DisplayName(RunProfile.Class.id, skill, variant)}: {mode})";
        }
        else if (skill == DiabloSkills.Skill.Wisps && skills != null)
            line += Loc.F("char.skill.wisps", skills.WispCountFor(sheet.wispsRank));
        return line.Replace("  (", $"  <color={DiabloPalette.ToHex(DiabloPalette.ParchmentDim)}>(").Replace(")", ")</color>");
    }

    static string RankPips(int rank) => HudChrome.Pips(rank, CharacterSheet.MaxSkillRank);

    public void SpendFireball() => SpendRank(DiabloSkills.Skill.Fireball);
    public void SpendArrow() => SpendRank(DiabloSkills.Skill.Arrow);
    public void SpendCleave() => SpendRank(DiabloSkills.Skill.Cleave);
    public void SpendSkill(DiabloSkills.Skill skill) => SpendRank(skill);

    void SpendRank(DiabloSkills.Skill skill)
    {
        EnsureBuilt();
        if (prog != null && prog.SpendSkillPoint(skill)) { DiabloAudio.PlayUIClick(); Refresh(); }
    }

    // ---------- variant selection (skill-variants S1) ----------

    /// <summary>Solo session (mirrors never pick variants).</summary>
    public bool IsSoloSession()
    {
        var net = GetComponent<DiabloNetworkPlayer>();
        return net == null || !net.IsSpawned;
    }

    /// <summary>Variant switch allowed only solo inside the Lantern Hold camp.</summary>
    public bool CanChangeVariant() =>
        IsSoloSession() && SkillVariantCatalog.IsInLanternHold(transform.position);

    /// <summary>
    /// Pick a skill variant. True on success; false outside the Hold, in
    /// co-op, or for unknown ids. Points and ranks stay untouched.
    /// </summary>
    public bool TrySelectVariant(DiabloSkills.Skill skill, string variantId)
    {
        EnsureBuilt();
        if (!CanChangeVariant()) return false;
        bool ok = RunProfile.TrySetSkillVariant(RunProfile.Class.id, skill, variantId,
            transform.position, solo: true);
        if (ok) Refresh();
        return ok;
    }

    /// <summary>
    /// Swap a variant skill to its other variant (button hook). Outside the
    /// Hold or in co-op the detail line explains why nothing changed.
    /// </summary>
    public bool CycleVariant(DiabloSkills.Skill skill)
    {
        EnsureBuilt();
        var ids = SkillVariantCatalog.VariantIds(RunProfile.Class.id, skill);
        if (ids.Length < 2) return false;
        string current = RunProfile.GetSkillVariant(RunProfile.Class.id, skill);
        string next = current == ids[0] ? ids[1] : ids[0];
        bool ok = TrySelectVariant(skill, next);
        if (detailText != null)
            detailText.text = ok ? SkillVariantCatalog.Describe(RunProfile.Class.id, skill, next, skills) : VariantLockedHint;
        if (ok) DiabloAudio.PlayUIClick();
        return ok;
    }

    void RefreshVariantButtons()
    {
        bool can = CanChangeVariant();
        foreach (var (skill, button, label) in variantButtons)
        {
            if (button == null) continue;
            button.interactable = can;
            if (label != null)
                label.text = SkillVariantCatalog.DisplayName(RunProfile.Class.id, skill,
                    RunProfile.GetSkillVariant(RunProfile.Class.id, skill));
        }
    }

    /// <summary>Sheet lines for the variant skills (preview == runtime values).</summary>
    public string VariantLines()
    {
        EnsureBuilt();
        var cls = RunProfile.Class;
        var sb = new System.Text.StringBuilder();
        foreach (var skill in cls.skills)
        {
            string current = RunProfile.GetSkillVariant(cls.id, skill);
            if (current == null) continue;
            if (sb.Length > 0) sb.AppendLine();
            sb.Append($"{DiabloSkills.SkillName(skill)}: ");
            sb.Append(SkillVariantCatalog.Describe(cls.id, skill, current, skills));
        }
        if (sb.Length == 0) sb.Append(Loc.T("char.variant.none"));
        else if (!CanChangeVariant())
        {
            sb.AppendLine();
            sb.Append(VariantLockedHint);
        }
        return sb.ToString();
    }

    // ---------- build ----------

    void BuildUI()
    {
        building = true;
        var canvasGo = new GameObject("CharacterCanvas");
        canvasGo.transform.SetParent(transform, false);
        canvas = DiabloUIFactory.ConfigureOverlayCanvas(canvasGo, sortingOrder: 23); // above minimap and quest tracker

        // Character sheet (story-figur spec): menu panel on the right edge,
        // attribute tiles, skill rows with 44 px buttons, detail card, key footer.
        var pr = HudChrome.TownPanel(canvasGo.transform, "Panel", new Vector2(PanelWidth, 900f), Vector2.zero,
            Loc.T("char.title"), () => SetOpen(false), spacing: 10f);
        pr.anchorMin = pr.anchorMax = pr.pivot = new Vector2(1f, 0.5f);
        pr.anchoredPosition = new Vector2(-18f, 0f);
        // Six-skill classes plus variant lines outgrow a fixed height: fit to content.
        var fit = pr.gameObject.AddComponent<ContentSizeFitter>();
        fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        var panelGo = pr.gameObject;
        panelGo.GetComponent<VerticalLayoutGroup>().childControlHeight = true;

        var topRow = HudChrome.Row(panelGo.transform, "HeroIdentityRow", 72f, 14f);
        var pFrame = HudChrome.Img(topRow.transform, "PortraitSlot", null, DiabloPalette.MenuChip);
        var pfo = pFrame.gameObject.AddComponent<Outline>();
        pfo.effectColor = new Color(0.95f, 0.69f, 0.20f, 0.6f);
        pfo.effectDistance = new Vector2(1f, -1f);
        DiabloUIFactory.SetLayout(pFrame.gameObject, prefH: 72f, prefW: 72f);
        portraitImg = HudChrome.Img(pFrame.transform, "Portrait", DiabloMenuArt.ClassPortrait(RunProfile.ClassId), Color.white);
        portraitImg.preserveAspect = true;
        HudChrome.Stretch(portraitImg.rectTransform, 4f);
        headerSubText = HudChrome.Body(topRow.transform, "HeroClassSub", "", 16, DiabloPalette.Parchment);
        headerSubText.horizontalOverflow = HorizontalWrapMode.Wrap;
        DiabloUIFactory.SetLayout(headerSubText.gameObject, prefH: 72f, flexW: 1f);

        HudChrome.SectionLabel(panelGo.transform, "AttrSection", Loc.T("char.section.attr"));
        var attrRow = HudChrome.Row(panelGo.transform, "AttrRow", 84f, 10f, expand: true);
        AttrTile(attrRow.transform, "STR", Loc.T("char.tile.strength"), out strengthText, out strengthFx,
            Loc.T("char.strength.tip"), () => StatHoverData("strength"));
        AttrTile(attrRow.transform, "VIT", Loc.T("char.tile.vitality"), out vitalityText, out vitalityFx,
            Loc.T("char.vitality.tip"), () => StatHoverData("vitality"));
        AttrTile(attrRow.transform, "FOC", Loc.T("char.tile.focus"), out focusText, out focusFx,
            Loc.T("char.focus.tip"), () => StatHoverData("focus"));
        attrPointsText = HudChrome.Hint(panelGo.transform, "AttrTemplate", Loc.T("char.attrpoints.zero"), 14);

        var skillHead = HudChrome.Row(panelGo.transform, "SkillHead", 28f, 10f);
        var sl = HudChrome.Display(skillHead.transform, "SkillSection", Loc.T("char.section.skills"), 15, DiabloPalette.TrimGold);
        DiabloUIFactory.SetLayout(sl.gameObject, prefH: 28f, flexW: 1f);
        skillPointsText = HudChrome.Body(skillHead.transform, "SkillPoints", Loc.T("char.skillpoints.zero"), 15, DiabloPalette.GoldCoin,
            TextAnchor.MiddleRight, bold: true);
        DiabloUIFactory.SetLayout(skillPointsText.gameObject, prefH: 28f, prefW: 240f);

        var skillsGo = new GameObject("SkillRowsContainer", typeof(RectTransform));
        skillsGo.transform.SetParent(panelGo.transform, false);
        DiabloUIFactory.SetLayout(skillsGo, prefH: 0f, flexW: 1f);
        var sv = skillsGo.AddComponent<VerticalLayoutGroup>();
        sv.spacing = SkillRowSpacing;
        sv.childControlWidth = true;
        sv.childControlHeight = true;
        sv.childForceExpandHeight = false;
        skillSection = skillsGo.transform;

        panelRoot = panelGo.transform;
        BuildSkillRows();
        variantText = HudChrome.Hint(panelGo.transform, "VariantLines", "", 13, 40f);
        variantText.horizontalOverflow = HorizontalWrapMode.Wrap;

        var tipCard = HudChrome.Inset(panelGo.transform, "DetailCard", 64f);
        detailText = HudChrome.Body(tipCard.transform, "Detail", Loc.T("char.hint"), 14, DiabloPalette.ParchmentDim, TextAnchor.UpperLeft);
        detailText.horizontalOverflow = HorizontalWrapMode.Wrap;
        HudChrome.Stretch(detailText.rectTransform, 12f);

        HudChrome.PinBottom(HudChrome.KeyFooter(panelGo.transform, "Footer",
            ("C", Loc.T("vendor.key.toggle")), ("Esc", Loc.T("town.key.close"))), 44f);
        building = false;
    }

    const float PanelWidth = 560f;
    const float SkillRowHeight = 56f;
    const float SkillRowSpacing = 8f;

    /// <summary>Attribute tile "Row&lt;key&gt;": caption, Cinzel value, effect line, hover breakdown.</summary>
    void AttrTile(Transform parent, string key, string caption, out Text value, out Text effect, string tooltip,
        System.Func<(string title, string meta, string body, string hint)> infoProvider)
    {
        var box = HudChrome.Inset(parent, "Row" + key);
        box.raycastTarget = true; // hover target
        DiabloUIFactory.SetLayout(box.gameObject, prefH: 84f, flexW: 1f);
        var c = HudChrome.Body(box.transform, "Caption", caption, 13, DiabloPalette.ParchmentDim);
        HudChrome.TopLeft(c.rectTransform, 14f, 8f, 150f, 18f);
        value = HudChrome.Display(box.transform, "ValueLabel", "", 24, DiabloPalette.GoldCoin);
        HudChrome.TopLeft(value.rectTransform, 14f, 26f, 150f, 30f);
        effect = HudChrome.Body(box.transform, "Effect", "", 13, DiabloPalette.Parchment);
        effect.horizontalOverflow = HorizontalWrapMode.Overflow;
        HudChrome.TopLeft(effect.rectTransform, 14f, 58f, 150f, 18f);
        var hover = box.gameObject.AddComponent<HoverInfoSource>();
        hover.Bind(gameObject, infoProvider, onEnter: () =>
        {
            if (detailText != null && !string.IsNullOrEmpty(tooltip)) detailText.text = tooltip;
        });
    }

    /// <summary>One rank row per class skill (rebuilt cleanly inside dedicated container above DetailCard).</summary>
    void BuildSkillRows()
    {
        foreach (var (_, text, _) in skillRows)
            if (text != null)
            {
                var row = text.transform.parent.gameObject;
                if (Application.isPlaying) Destroy(row); else DestroyImmediate(row);
            }
        skillRows.Clear();
        variantButtons.Clear();
        var parent = skillSection != null ? skillSection : panelRoot;
        var cls = RunProfile.Class;
        foreach (var (slot, skill) in RunProfile.Loadout.Bound()) // single-hero: rows follow the action bars
        {
            var spr = DiabloMenuArt.SkillIcon(skill);
            var sk = skill;
            AddRow(parent, HeroLoadout.Keys[slot], spr, out Text text, out Button plus, () => SpendRank(sk),
                Loc.F("char.skill.tip", HeroLoadout.KeyLabel(slot), DiabloSkills.SkillName(sk), CharacterSheet.MaxSkillRank)
                    + "\n" + DiabloSkills.SkillDescription(sk), SkillRowHeight, () => SkillHoverData(sk));
            skillRows.Add((sk, text, plus));
            if (SkillVariantCatalog.VariantIds(cls.id, sk).Length >= 2)
            {
                var vBtn = HudChrome.MenuButton(text.transform.parent, "VariantButton", Loc.T("char.variant.btn"), MenuButtonKind.Plain,
                    () => CycleVariant(sk), 14);
                DiabloUIFactory.SetLayout(vBtn.gameObject, prefH: 44f, prefW: 120f);
                vBtn.transform.SetSiblingIndex(plus.transform.GetSiblingIndex());
                variantButtons.Add((sk, vBtn, vBtn.GetComponentInChildren<Text>()));
            }
        }
        var le = parent.GetComponent<LayoutElement>();
        if (le != null && parent == skillSection)
            le.preferredHeight = Mathf.Max(0, skillRows.Count) * (SkillRowHeight + SkillRowSpacing) - SkillRowSpacing;
        builtFor = LoadoutKey();
    }

    (string title, string meta, string body, string hint) StatHoverData(string id)
    {
        var entry = CharacterStatBreakdown.BuildFor(gameObject).Find(id);
        return entry != null
            ? (entry.name, entry.formula, entry.RenderTooltipBody(), entry.capNote)
            : ("", "", "", "");
    }

    (string title, string meta, string body, string hint) SkillHoverData(DiabloSkills.Skill skill)
    {
        var data = SkillBreakdown.BuildFor(gameObject, skill);
        return (data.title, data.meta, data.body, "");
    }

    void AddRow(Transform parent, string key, Sprite iconSprite, out Text value, out Button plusBtn,
        UnityEngine.Events.UnityAction onPlus, string tooltip, float height = SkillRowHeight,
        System.Func<(string title, string meta, string body, string hint)> infoProvider = null)
    {
        var bg = HudChrome.Inset(parent, "Row" + key);
        bg.raycastTarget = true; // hover target
        var row = bg.gameObject;
        DiabloUIFactory.SetLayout(row, prefH: height, flexW: 1f);
        var hz = row.AddComponent<HorizontalLayoutGroup>();
        hz.padding = new RectOffset(6, 8, 6, 6);
        hz.spacing = 10f;
        hz.childAlignment = TextAnchor.MiddleLeft;
        hz.childControlWidth = true;
        hz.childControlHeight = false;
        hz.childForceExpandWidth = false;

        var slot = HudChrome.Img(row.transform, "SkillSlot", DiabloMenuArt.SlotBackground(null, 64), Color.white);
        slot.type = Image.Type.Sliced;
        DiabloUIFactory.SetLayout(slot.gameObject, prefH: 44f, prefW: 44f);
        if (iconSprite != null)
        {
            var icon = HudChrome.Img(slot.transform, "Icon", iconSprite, Color.white);
            icon.preserveAspect = true;
            HudChrome.Stretch(icon.rectTransform, 3f);
        }
        var k = HudChrome.Body(slot.transform, "Key", key, 11, DiabloPalette.GoldCoin, TextAnchor.LowerRight, bold: true);
        HudChrome.Stretch(k.rectTransform, 2f);

        value = HudChrome.Body(row.transform, "ValueLabel", "", 15, DiabloPalette.Parchment);
        value.horizontalOverflow = HorizontalWrapMode.Wrap;
        value.lineSpacing = 0.95f;
        DiabloUIFactory.SetLayout(value.gameObject, prefH: height - 8f, flexW: 1f);

        plusBtn = HudChrome.MenuButton(row.transform, "Plus", "+", MenuButtonKind.Gold, onPlus, 20);
        DiabloUIFactory.SetLayout(plusBtn.gameObject, prefH: 44f, prefW: 44f);

        if (!string.IsNullOrEmpty(tooltip) || infoProvider != null)
        {
            var hover = row.AddComponent<HoverInfoSource>();
            hover.Bind(gameObject, infoProvider, onEnter: () =>
            {
                if (detailText != null && !string.IsNullOrEmpty(tooltip)) detailText.text = tooltip;
            });
        }
    }
}
