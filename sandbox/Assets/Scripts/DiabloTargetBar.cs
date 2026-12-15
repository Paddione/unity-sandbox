using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// D2-style target bar (top-center): name + HP of the last husk struck,
/// within range and inside the fade window. Hoverable for the target card
/// (sloplike-ui-tooltips): the raycaster exists for the invisible hit, which
/// takes rays only while the bar is visible. Solo-first: anchors to the
/// hero named "Player".
/// </summary>
public sealed class DiabloTargetBar : MonoBehaviour
{
    public const float MaxRange = 12f;
    public const float FadeSeconds = 3f;

    Canvas canvas;
    Text nameText;
    Text tierBadge;
    Text pctText;
    Image fill;
    Image chip;
    readonly BarGlide glide = new BarGlide(); // sloplike-feel-polish D3/D4
    EnemyHealth glidingFor;
    RectTransform targetPanel;
    CanvasGroup targetGroup;

    // Boss bar: wide, above the target bar, while a living boss is near.
    public const float BossRange = 24f;
    const float BossScanInterval = 0.5f;
    GameObject bossPanel;
    Text bossNameText;
    Text bossPhaseText;
    Image bossFill;
    Image bossChip;
    readonly BarGlide bossGlide = new BarGlide();
    EnemyHealth bossGlidingFor;
    EnemyHealth trackedBoss;
    float nextBossScan;

    /// <summary>Boss currently shown on the boss bar (null when hidden). Test seam.</summary>
    public EnemyHealth ShownBoss => bossPanel != null && bossPanel.activeSelf ? trackedBoss : null;

    void Awake()
    {
        BuildUI();
        SetVisible(false);
    }

    void Update()
    {
        var target = DiabloMelee.LastStruck;
        var hero = GameObject.Find("Player");
        bool bossShown = UpdateBossBar(hero);
        if (target != null && trackedBoss != null && bossShown && target == trackedBoss.gameObject)
            target = null; // the boss bar already shows it
        if (target == null || hero == null)
        {
            SetVisible(false);
            return;
        }
        var health = target.GetComponent<EnemyHealth>();
        if (health == null)
        {
            SetVisible(false);
            return;
        }
        var d = target.transform.position - hero.transform.position;
        d.y = 0f;
        if (d.magnitude > MaxRange || Time.time - DiabloMelee.LastStruckTime > FadeSeconds)
        {
            SetVisible(false);
            return;
        }
        SetVisible(true);
        shownTarget = target;
        shownHealth = health;
        nameText.text = DisplayName(target.gameObject);
        nameText.color = TierColor(health.tier);
        if (glidingFor != health) { glide.Snap(health.HPFraction()); glidingFor = health; }
        else glide.Tick(health.HPFraction(), Time.unscaledDeltaTime);
        fill.fillAmount = glide.Shown;
        chip.fillAmount = glide.Chip;
        if (pctText != null) pctText.text = PercentText(health.HPFraction());
        if (tierBadge != null)
        {
            string tier = TierLabel(health.tier);
            tierBadge.transform.parent.gameObject.SetActive(tier.Length > 0);
            tierBadge.text = tier;
            tierBadge.color = TierColor(health.tier);
            tierBadge.transform.parent.GetComponent<Outline>().effectColor = TierColor(health.tier);
        }
    }

    /// <summary>
    /// sloplike-enemy-variety: role bodies keep their slot names, so the role
    /// component names them; an elite affix prefixes the name ("Turbo Schlacke-Mech").
    /// </summary>
    public static string DisplayName(GameObject go)
    {
        if (go == null) return "";
        string name;
        if (go.GetComponent<Leaper>() != null) name = Loc.T("name.enemy.leaper");
        else if (go.GetComponent<Mender>() != null) name = Loc.T("name.enemy.mender");
        else if (go.GetComponent<Summoner>() != null) name = Loc.T("name.enemy.summoner");
        else name = DisplayName(go.name);
        var affix = go.GetComponent<EliteAffix>();
        return affix != null ? Loc.F("affix.elite.format", Loc.T(affix.LocKey), name) : name;
    }

    /// <summary>
    /// Player-facing enemy name from the scene object name: drops builder
    /// indices ("Ash Lancer_0", "Kiln Summon_1_2") and maps internal names.
    /// </summary>
    public static string DisplayName(string objectName)
    {
        if (string.IsNullOrEmpty(objectName)) return "";
        string n = objectName.Replace("(Clone)", "").Trim();
        n = System.Text.RegularExpressions.Regex.Replace(n, @"(_\d+)+$", "");
        switch (n)
        {
            case "Kiln Summon": return Loc.T("name.enemy.thrall");
            case DiabloNetworkBootstrap.SummonPrefabName: return Loc.T("name.enemy.minion");
            case "Hollow Abbot": return Loc.T("name.enemy.abbot");
            case "Musk": return Loc.T("npc.musk.name");
            default: return Loc.Display(n.Replace('_', ' '));
        }
    }

    /// <summary>Name tint: elites blue-steel, bosses gold, the rest parchment.</summary>
    public static Color TierColor(LootTier tier)
    {
        switch (tier)
        {
            case LootTier.Elite: return DiabloPalette.FenSteel;
            case LootTier.Boss:
            case LootTier.ActBoss: return DiabloPalette.GoldBright;
            default: return DiabloPalette.Parchment;
        }
    }

    /// <summary>Plaque text next to the name (hud-redesign): empty for normal foes.</summary>
    public static string TierLabel(LootTier tier)
    {
        switch (tier)
        {
            case LootTier.Elite: return Loc.T("hud.tier.elite");
            case LootTier.Boss: return Loc.T("hud.tier.boss");
            case LootTier.ActBoss: return Loc.T("hud.tier.actboss");
            default: return "";
        }
    }

    /// <summary>"62 %" centred on the bar.</summary>
    public static string PercentText(float fraction) => $"{Mathf.CeilToInt(Mathf.Clamp01(fraction) * 100f)} %";

    /// <summary>Tier plaque shown (test seam).</summary>
    public bool TestTierBadgeShown => tierBadge != null && tierBadge.transform.parent.gameObject.activeSelf;

    /// <summary>Target panel currently shown (test seam, sloplike-ui-tooltips).</summary>
    public bool TestBarShown => targetVisible;

    // sloplike-ui-tooltips: what the hit image currently stands for (set in
    // Update while the bar is visible; the provider reads them on hover).
    GameObject shownTarget;
    EnemyHealth shownHealth;

    bool targetVisible;

    void SetVisible(bool visible)
    {
        targetVisible = visible;
        // Alpha, not SetActive: the panel stays findable while hidden (scene lookups by name).
        if (targetGroup != null)
        {
            targetGroup.alpha = visible ? 1f : 0f;
            targetGroup.blocksRaycasts = visible; // the hover hit only takes rays while shown
        }
        if (!visible) { shownTarget = null; shownHealth = null; }
        RefreshCanvas();
    }

    void RefreshCanvas()
    {
        if (canvas != null) canvas.enabled = targetVisible || (bossPanel != null && bossPanel.activeSelf);
    }

    /// <summary>Boss tier enemies get the wide bar.</summary>
    public static bool IsBossTier(LootTier tier) => tier == LootTier.Boss || tier == LootTier.ActBoss;

    /// <summary>Phase label for the boss bar (both boss controllers split at 50 %).</summary>
    public static string PhaseLabel(EnemyHealth boss)
    {
        if (boss == null) return "";
        var abbot = boss.GetComponent<BossController>();
        if (abbot != null) return abbot.Phase.Value >= 2 ? Loc.T("hud.boss.phase2") : Loc.T("hud.boss.phase1");
        var musk = boss.GetComponent<MuskBossController>();
        if (musk != null) return musk.Current == MuskBossController.Phase.Car ? Loc.T("hud.boss.phase2") : Loc.T("hud.boss.phase1");
        var glass = boss.GetComponent<GlasswrightController>();
        if (glass != null) return glass.PhaseTwo ? Loc.T("hud.boss.phase2") : Loc.T("hud.boss.phase1");
        return "";
    }

    bool UpdateBossBar(GameObject hero)
    {
        if (bossPanel == null) return false;
        if (hero == null) { ShowBoss(false); return false; }
        bool alive = trackedBoss != null && trackedBoss.isActiveAndEnabled && trackedBoss.HPFraction() > 0f;
        if (!alive) trackedBoss = null;
        if (Time.unscaledTime >= nextBossScan) // scene scan at 2 Hz, never per frame
        {
            nextBossScan = Time.unscaledTime + BossScanInterval;
            trackedBoss = null;
            float best = BossRange;
            foreach (var e in Object.FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
            {
                if (e == null || !IsBossTier(e.tier) || !e.isActiveAndEnabled || e.HPFraction() <= 0f) continue;
                var d = e.transform.position - hero.transform.position;
                d.y = 0f;
                if (d.magnitude <= best) { best = d.magnitude; trackedBoss = e; }
            }
        }
        if (trackedBoss == null) { ShowBoss(false); return false; }
        ShowBoss(true);
        bossNameText.text = DisplayName(trackedBoss.name).ToUpperInvariant();
        bossPhaseText.text = PhaseLabel(trackedBoss);
        if (bossGlidingFor != trackedBoss) { bossGlide.Snap(trackedBoss.HPFraction()); bossGlidingFor = trackedBoss; }
        else bossGlide.Tick(trackedBoss.HPFraction(), Time.unscaledDeltaTime);
        bossFill.fillAmount = bossGlide.Shown;
        bossChip.fillAmount = bossGlide.Chip;
        return true;
    }

    void ShowBoss(bool on)
    {
        if (bossPanel == null) return;
        if (bossPanel.activeSelf != on) bossPanel.SetActive(on);
        if (targetPanel != null) targetPanel.anchoredPosition = new Vector2(0f, on ? -84f : -12f);
        RefreshCanvas();
    }

    /// <summary>sloplike-feel-polish seams: shown and chip fractions of the target and boss bars.</summary>
    public float TargetShown => fill != null ? fill.fillAmount : -1f;
    public float TargetChip => chip != null ? chip.fillAmount : -1f;
    public float BossShown => bossFill != null ? bossFill.fillAmount : -1f;
    public float BossChip => bossChip != null ? bossChip.fillAmount : -1f;

    /// <summary>Test seam (strikeCount precedent): shown fill, -1 when unbuilt.</summary>
    public float TestFillAmount => fill != null ? fill.fillAmount : -1f;

    void BuildUI()
    {
        var canvasGo = new GameObject("TargetBarCanvas");
        canvasGo.transform.SetParent(transform, false);
        canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<GraphicRaycaster>(); // sloplike-ui-tooltips: the bars are hover targets

        var panelGo = new GameObject("Panel");
        panelGo.transform.SetParent(canvasGo.transform, false);
        var panel = panelGo.AddComponent<Image>();
        panel.color = DiabloPalette.WithAlpha(DiabloPalette.Abyss, 0.55f); // soft backing so the name reads on bright ground
        panel.raycastTarget = false;
        var rect = panelGo.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.sizeDelta = new Vector2(640f, 70f);
        rect.anchoredPosition = new Vector2(0f, -12f);
        targetPanel = rect;
        targetGroup = panelGo.AddComponent<CanvasGroup>();
        targetGroup.blocksRaycasts = false;

        // Name row: Cinzel name in tier colour plus an outlined tier plaque beside it.
        var row = new GameObject("NameRow", typeof(RectTransform));
        row.transform.SetParent(panelGo.transform, false);
        var rowRt = (RectTransform)row.transform;
        rowRt.anchorMin = new Vector2(0f, 1f); rowRt.anchorMax = new Vector2(1f, 1f); rowRt.pivot = new Vector2(0.5f, 1f);
        rowRt.sizeDelta = new Vector2(0f, 32f); rowRt.anchoredPosition = new Vector2(0f, -4f);
        var hz = row.AddComponent<HorizontalLayoutGroup>();
        hz.spacing = 10f;
        hz.childAlignment = TextAnchor.MiddleCenter;
        hz.childControlWidth = false; hz.childControlHeight = false;
        hz.childForceExpandWidth = false; hz.childForceExpandHeight = false;

        nameText = DiabloUIFactory.MakeText(row.transform, "Label", "", 22, DiabloPalette.Parchment, TextAnchor.MiddleCenter, font: DiabloUIFactory.DisplayFont);
        nameText.fontStyle = FontStyle.Bold;
        nameText.horizontalOverflow = HorizontalWrapMode.Overflow;
        nameText.rectTransform.sizeDelta = new Vector2(360f, 30f);
        var fitter = nameText.gameObject.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        tierBadge = HudChrome.Badge(row.transform, "TierBadge", "ELITE", DiabloPalette.FenSteel, 13);
        tierBadge.transform.parent.gameObject.SetActive(false);

        var bgRect = HudChrome.Bar(panelGo.transform, "BarBg", new Vector2(600f, 18f), DiabloPalette.Blood, out fill);
        fill.gameObject.name = "BarFill";
        chip = BarGlide.MakeChip(fill, DiabloPalette.BarChip);
        bgRect.anchorMin = bgRect.anchorMax = bgRect.pivot = new Vector2(0.5f, 0f);
        bgRect.anchoredPosition = new Vector2(0f, 10f);
        pctText = DiabloUIFactory.MakeText(bgRect, "BarPct", "", 13, Color.white, TextAnchor.MiddleCenter, font: DiabloUIFactory.BodyFont);
        pctText.fontStyle = FontStyle.Bold;
        HudChrome.Stretch(pctText.rectTransform, 0f);

        // sloplike-ui-tooltips: invisible hover hit over the whole panel. The
        // group only blocks rays while the bar is visible (SetVisible), so the
        // hidden state never swallows clicks.
        var hitGo = new GameObject("TargetHoverHit", typeof(RectTransform));
        hitGo.transform.SetParent(panelGo.transform, false);
        var hitImg = hitGo.AddComponent<Image>();
        hitImg.color = Color.clear;
        hitImg.raycastTarget = true;
        var hitRect = hitGo.GetComponent<RectTransform>();
        hitRect.anchorMin = Vector2.zero;
        hitRect.anchorMax = Vector2.one;
        hitRect.offsetMin = hitRect.offsetMax = Vector2.zero;
        TooltipWiring.Bind(hitGo, gameObject, () =>
        {
            var health = shownHealth;
            if (health == null || shownTarget == null) return ("", "", "", "");
            return (DisplayName(shownTarget), TierLabel(health.tier),
                Loc.F("hud.tip.target.hp", health.CurrentHP, health.maxHP, PercentText(health.HPFraction())), "");
        });

        BuildBossBar(canvasGo.transform);
    }

    void BuildBossBar(Transform parent)
    {
        bossPanel = new GameObject("BossPanel");
        bossPanel.transform.SetParent(parent, false);
        var img = bossPanel.AddComponent<Image>();
        img.color = DiabloPalette.HudPanel;
        img.raycastTarget = true; // sloplike-ui-tooltips: the boss bar is a hover target
        var edge = bossPanel.AddComponent<Outline>();
        edge.effectColor = DiabloPalette.TrimGold;
        edge.effectDistance = new Vector2(1f, -1f);
        var r = bossPanel.GetComponent<RectTransform>();
        r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 1f);
        r.sizeDelta = new Vector2(760f, 64f);
        r.anchoredPosition = new Vector2(0f, -10f);

        bossNameText = MakeLabel(bossPanel.transform, "", 22);
        bossNameText.font = DiabloUIFactory.DisplayFont;
        bossNameText.name = "BossName";
        bossNameText.fontStyle = FontStyle.Bold;
        bossNameText.alignment = TextAnchor.UpperCenter;
        bossNameText.color = DiabloPalette.GoldBright;
        bossNameText.gameObject.AddComponent<Shadow>().effectColor = DiabloPalette.Shadow(0.9f);
        var nr = bossNameText.rectTransform;
        nr.anchorMin = new Vector2(0f, 1f); nr.anchorMax = new Vector2(1f, 1f); nr.pivot = new Vector2(0.5f, 1f);
        nr.sizeDelta = new Vector2(-40f, 28f); nr.anchoredPosition = new Vector2(0f, -6f);

        bossPhaseText = MakeLabel(bossPanel.transform, "", 13);
        bossPhaseText.name = "BossPhase";
        bossPhaseText.alignment = TextAnchor.UpperRight;
        bossPhaseText.color = DiabloPalette.ParchmentDim;
        var pr = bossPhaseText.rectTransform;
        pr.anchorMin = new Vector2(0f, 1f); pr.anchorMax = new Vector2(1f, 1f); pr.pivot = new Vector2(0.5f, 1f);
        pr.sizeDelta = new Vector2(-36f, 22f); pr.anchoredPosition = new Vector2(0f, -9f);

        var bg = new GameObject("BossBarBg");
        bg.transform.SetParent(bossPanel.transform, false);
        var bgImg = bg.AddComponent<Image>();
        bgImg.color = DiabloPalette.BossBarTrack;
        bgImg.raycastTarget = false;
        var br = bg.GetComponent<RectTransform>();
        br.anchorMin = br.anchorMax = br.pivot = new Vector2(0.5f, 0f);
        br.sizeDelta = new Vector2(700f, 16f);
        br.anchoredPosition = new Vector2(0f, 10f);
        var f = new GameObject("BossBarFill");
        f.transform.SetParent(bg.transform, false);
        bossFill = f.AddComponent<Image>();
        bossFill.sprite = DiabloMenuArt.ProgressFillSprite();
        bossFill.color = DiabloPalette.BossBarFill; // ember: reads apart from the red target bar
        bossFill.type = Image.Type.Filled;
        bossFill.fillMethod = Image.FillMethod.Horizontal;
        bossFill.raycastTarget = false;
        var fr = f.GetComponent<RectTransform>();
        fr.anchorMin = Vector2.zero; fr.anchorMax = Vector2.one;
        fr.offsetMin = new Vector2(1f, 1f); fr.offsetMax = new Vector2(-1f, -1f);
        bossChip = BarGlide.MakeChip(bossFill, DiabloPalette.BarChip);

        // sloplike-ui-tooltips: hover the boss bar for name, phase and life.
        TooltipWiring.Bind(bossPanel, gameObject, () =>
        {
            var boss = trackedBoss;
            if (boss == null || !boss.isActiveAndEnabled) return ("", "", "", "");
            return (DisplayName(boss.name).ToUpperInvariant(), PhaseLabel(boss),
                Loc.F("hud.tip.target.hp", boss.CurrentHP, boss.maxHP, PercentText(boss.HPFraction())), "");
        });
        bossPanel.SetActive(false);
    }

    Text MakeLabel(Transform parent, string text, int size)
    {
        var go = new GameObject("Label");
        go.transform.SetParent(parent, false);
        var label = go.AddComponent<Text>();
        label.text = text;
        label.font = DiabloUIFactory.BodyFont;
        label.fontSize = size;
        label.color = Color.white;
        label.raycastTarget = false;
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 0.5f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.offsetMin = new Vector2(8f, 0f);
        rect.offsetMax = new Vector2(-8f, 0f);
        return label;
    }
}
