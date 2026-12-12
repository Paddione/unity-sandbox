using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Full Sloplike Startup / Expedition Select screen.
/// Shows atmospheric 3D-rendered sanctuary key art, heraldic crest, two detailed class
/// cards (portrait + role lore + skill icon badges), Continue saved expedition info card,
/// Difficulty switcher, embedded Settings modal, and Quit.
/// Preserves existing contracts: ClassFlag, IsOpen, ClassFromCommandLine, ShouldShow,
/// SetOpen, ChooseNew, Continue, and object names ClassSelectCanvas / Card_fenwalker / Card_lanternbearer.
/// </summary>
public sealed class ClassSelectUI : MonoBehaviour
{
    public const string ClassFlag = "-class";

    public bool IsOpen { get; private set; }

    static readonly List<ClassSelectUI> live = new List<ClassSelectUI>();

    /// <summary>Any start/class screen open (no scene scan).</summary>
    public static bool AnyOpen
    {
        get
        {
            for (int i = 0; i < live.Count; i++)
                if (live[i] != null && live[i].IsOpen) return true;
            return false;
        }
    }

    void OnEnable() { if (!live.Contains(this)) live.Add(this); }

    void OnDestroy()
    {
        live.Remove(this);
        PlayerAccount.NameChanged -= RefreshAccountLabel;
        if (Account != null) PlayerAccount.AccountChanged -= Account.Refresh;
        CloudHeroSync.Synced -= OnCloudSynced;
        CloudHeroSync.Conflict -= OnCloudConflict;
    }
    public static bool ClassFromCommandLine { get; private set; }

    Canvas canvas;
    GameObject mainContent;
    GameObject settingsModal;
    /// <summary>accounts S1: player name window, opened from the title row.</summary>
    public AccountPanel Account { get; private set; }
    Text accountLabel;
    Button continueBtn;
    Text continueLabel;
    Text diffBadgeText;
    Button diffToggleBtn;
    readonly List<UnityEngine.Events.UnityAction> settingsRefreshes = new List<UnityEngine.Events.UnityAction>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void ReadCommandLine()
    {
        ClassFromCommandLine = false;
        var args = System.Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length - 1; i++)
            if (args[i] == ClassFlag)
            {
                RunProfile.ClassId = ClassCatalog.Get(args[i + 1].ToLowerInvariant()).id;
                ClassFromCommandLine = true;
                Debug.Log($"[Class] command line: {RunProfile.Class.displayName}");
            }
    }

    // ---- continue after an in-game reload ("New run") ----
    bool awaitingReloadContinue;
    int reloadStartFrame;
    float reloadDeadline;
    public const float ReloadContinueTimeout = 10f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void HookSceneReload()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
    }

    static void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        if (SaveService.ContinueAfterReload || SaveService.NewHeroAfterReload != null) BeginReloadContinue();
    }

    bool StartFreshHero(string classId)
    {
        RunProfile.ClassId = ClassCatalog.Get(classId).id;
        RunProfile.Hero = HeroProfile.Sanitized(SaveService.NewHeroProfile);
        ApplyToHero();
        HeroInWorld = true;
        Debug.Log($"[Class] Fresh {RunProfile.Class.displayName} after the reload.");
        if (Application.isPlaying) IntroCutsceneView.Begin(resumedFromSave: false); // sloplike-intro-cutscene
        return true;
    }

    /// <summary>
    /// Resume the saved hero once the reloaded scene's hero stands (network
    /// takeover included). Runtime boots do not re-run after LoadScene, so
    /// without this a "New run" would leave a fresh level-1 hero that the next
    /// autosave writes over the real save.
    /// </summary>
    public static ClassSelectUI BeginReloadContinue()
    {
        var ui = new GameObject("ReloadContinue").AddComponent<ClassSelectUI>();
        ui.awaitingReloadContinue = true;
        ui.reloadStartFrame = Time.frameCount;
        ui.reloadDeadline = Time.unscaledTime + ReloadContinueTimeout;
        return ui;
    }

    void TickReloadContinue()
    {
        var target = Hero();
        bool settled = Time.frameCount >= reloadStartFrame + 3; // let the owned hero take over 'Player'
        var net = target != null ? target.GetComponent<DiabloNetworkPlayer>() : null;
        var nm = Unity.Netcode.NetworkManager.Singleton;
        bool netReady = net == null || nm == null || !nm.IsListening || net.IsSpawned;
        if (target != null && settled && netReady)
        {
            awaitingReloadContinue = false;
            string p = SaveService.ContinueAfterReloadPath;
            SaveService.ContinueAfterReload = false;
            SaveService.ContinueAfterReloadPath = null;
            string newClass = SaveService.NewHeroAfterReload;
        SaveService.NewHeroAfterReload = null;
        bool ok = newClass != null ? StartFreshHero(newClass) : Continue(p);
            Debug.Log(!ok ? "[Class] Reload continue found no readable save."
                : newClass != null ? "[Class] Fresh hero stands after the reload."
                : "[Class] Resumed the saved hero after the reload.");
            Destroy(gameObject);
        }
        else if (Time.unscaledTime > reloadDeadline)
        {
            awaitingReloadContinue = false;
            SaveService.ContinueAfterReload = false;
            SaveService.NewHeroAfterReload = null;
            Debug.LogWarning("[Class] Reload continue timed out: no hero.");
            Destroy(gameObject);
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (!ShouldShow(System.Environment.GetCommandLineArgs())) return;
        if (Object.FindFirstObjectByType<ClassAppearance>(FindObjectsInactive.Include) == null) return;
        var ui = new GameObject("ClassSelect").AddComponent<ClassSelectUI>();
        ui.SetOpen(true);
    }

    /// <summary>Pure rule: no select screen for automation, co-op peers or an explicit class.</summary>
    public static bool ShouldShow(string[] args)
    {
        if (AutomationArgs.SkipsStartScreen(args) || AutomationArgs.Any(args, ClassFlag)) return false;
        return !MultiplayerAutoStarter.IsClone();
    }

    void Update()
    {
        if (awaitingReloadContinue) { TickReloadContinue(); return; }
        if (!IsOpen) return;
        var kb = Keyboard.current;
        if (kb != null && kb.escapeKey.wasPressedThisFrame && CustomizeVisible)
        {
            CancelCustomize();
            DiabloUIFactory.MarkEscConsumed();
            return;
        }
        if (kb != null && kb.escapeKey.wasPressedThisFrame && ConfirmVisible)
        {
            CancelNew();
            DiabloUIFactory.MarkEscConsumed();
            return;
        }
        if (kb != null && kb.escapeKey.wasPressedThisFrame && Account != null && Account.IsOpen)
        {
            Account.SetOpen(false);
            DiabloUIFactory.MarkEscConsumed();
            return;
        }
        if (kb != null && kb.escapeKey.wasPressedThisFrame && settingsModal != null && settingsModal.activeSelf)
        {
            ShowSettings(false);
            DiabloUIFactory.MarkEscConsumed();
        }
    }

    public const float FadeOutSeconds = 0.45f;
    CanvasGroup fadeGroup;
    Coroutine fadeRoutine;

    public void SetOpen(bool open)
    {
        if (!live.Contains(this)) live.Add(this); // EditMode AddComponent skips OnEnable
        if (open && canvas == null) Build();
        bool wasOpen = IsOpen;
        IsOpen = open;
        if (fadeRoutine != null) { StopCoroutine(fadeRoutine); fadeRoutine = null; }
        if (fadeGroup != null) { fadeGroup.alpha = 1f; fadeGroup.blocksRaycasts = open; }
        if (!open && wasOpen) { try { MusicDirector.Ensure().PlayZone(ActProgress.Town); } catch { } }
        else if (open && !wasOpen && Application.isPlaying) { try { MusicDirector.Ensure().PlayMenu(); } catch { } }
        // Leaving the start screen for the world: a short fade instead of a hard cut
        // (input is released at once; only the picture lingers).
        if (!open && wasOpen && canvas != null && fadeGroup != null && Application.isPlaying && isActiveAndEnabled)
            fadeRoutine = StartCoroutine(FadeOut());
        else if (canvas != null) canvas.enabled = open;
        DiabloClickController.ExternalDrive = open;
        if (!open && previewView != null) previewView.Hide();
        ShowCardFigures(open);
        if (open)
        {
            PendingCustomizeClass = null;
            if (customizeModal != null) customizeModal.SetActive(false);
            CancelNew();
            SetMainVisible(true);
            ShowSettings(false);
            RefreshContinueAndDiff();
        }
    }

    System.Collections.IEnumerator FadeOut()
    {
        float t0 = Time.unscaledTime;
        while (Time.unscaledTime - t0 < FadeOutSeconds)
        {
            fadeGroup.alpha = 1f - Mathf.SmoothStep(0f, 1f, (Time.unscaledTime - t0) / FadeOutSeconds);
            yield return null;
        }
        fadeGroup.alpha = 1f;
        canvas.enabled = false;
        fadeRoutine = null;
    }

    /// <summary>New character of a class (direct seam). The first autosave replaces an old save.</summary>
    public void ChooseNew(string classId)
    {
        DiabloAudio.PlayUIClick();
        RunProfile.ClassId = ClassCatalog.Get(classId).id;
        ApplyToHero();
        Debug.Log($"[Class] New {RunProfile.Class.displayName}.");
        HeroInWorld = true;
        SetOpen(false);
        if (Application.isPlaying) IntroCutsceneView.Begin(resumedFromSave: false); // sloplike-intro-cutscene
    }

    // ---- "Begin as <class>" with a hero at stake ----

    /// <summary>True once a hero entered the world this session (new or continued).</summary>
    public static bool HeroInWorld;
    /// <summary>Class awaiting confirmation (null when no confirm is open). Test seam.</summary>
    public string PendingNewClass { get; private set; }
    public bool ConfirmVisible => confirmModal != null && confirmModal.activeSelf;
    GameObject confirmModal;
    Text confirmBody;
    Text confirmGoLabel;

    // ---- character-creation step (after the class pick) ----
    GameObject customizeModal;
    Text customizeClassLabel;
    HeroPreviewView previewView;
    /// <summary>True while the embedded 3D draft preview stands (test seam).</summary>
    public bool PreviewVisible => previewView != null && previewView.IsLive;
    Text hairColorValue, customizeHint;
    Button[] genderChips, hairChips, buildChips, colorChips;
    GameObject showcase;
    HeroPreviewView showcaseView;
    Text showcaseName;
    Button startBtn;
    Text startLabel;
    Text confirmLead;
    HeroChoiceView cloudCard, localCard;
    Button customizeStartBtn;
    Text customizeStartLabel;
    InputField heroNameField;
    /// <summary>Class being customized (null when the step is closed). Test seam.</summary>
    public string PendingCustomizeClass { get; private set; }
    /// <summary>Draft hero look while customizing. Test seam.</summary>
    public HeroProfile DraftProfile { get; private set; }
    public bool CustomizeVisible => customizeModal != null && customizeModal.activeSelf;
    readonly System.Random draftRng = new System.Random();

    /// <summary>What a new hero would replace, or null when nothing is at stake.</summary>
    /// <summary>Save path the confirm text peeks (null = default). Test seam.</summary>
    public static string PeekPathOverride;

    public static string ReplacedHeroLine(string path = null)
    {
        path = path ?? PeekPathOverride;
        if (HeroInWorld)
        {
            var hero = Hero();
            var prog = hero != null ? hero.GetComponent<DiabloProgression>() : null;
            return Loc.F("menu.newhero.replaces_current", RunProfile.Class.displayName, (prog != null ? prog.Level : 1));
        }
        if (SaveService.TryPeek(out SaveGame save, path))
            return Loc.F("menu.newhero.replaces_saved", ClassCatalog.Get(save.classId).displayName, save.level, save.gold);
        return null;
    }

    /// <summary>Card button: confirm first when a hero would be replaced, then customize.</summary>
    public void RequestNew(string classId)
    {
        string replaced = ReplacedHeroLine();
        if (replaced == null || confirmModal == null) { OpenCustomize(classId); return; }
        DiabloAudio.PlayUIClick();
        PendingNewClass = ClassCatalog.Get(classId).id;
        var cls = ClassCatalog.Get(PendingNewClass);
        string accent = DiabloPalette.ToHex(DiabloPalette.ClassAccent(cls.id));
        confirmLead.text = Loc.F("menu.newhero.lead", cls.displayName, accent);
        confirmBody.text = Loc.F("menu.newhero.detail", replaced);
        confirmGoLabel.text = Loc.F("menu.newhero.go", cls.displayName);
        SetMainVisible(false);
        confirmModal.SetActive(true);
    }

    public void ConfirmNew()
    {
        string id = PendingNewClass;
        CancelNew();
        if (id != null) OpenCustomize(id);
    }

    public void CancelNew()
    {
        PendingNewClass = null;
        if (confirmModal != null) confirmModal.SetActive(false);
        if (!CustomizeVisible) SetMainVisible(true);
    }

    // ---- character-creation step ----

    bool draftNameEdited;

    /// <summary>Open the creation step for a class with a fresh random draft (name included).</summary>
    public void OpenCustomize(string classId)
    {
        if (customizeModal == null) { BeginNew(classId); return; }
        DiabloAudio.PlayUIClick();
        PendingCustomizeClass = ClassCatalog.Get(classId).id;
        DraftProfile = HeroProfile.CreateDefault(draftRng);
        draftNameEdited = false;
        SetMainVisible(false);
        if (confirmModal != null) confirmModal.SetActive(false);
        customizeModal.SetActive(true);
        RefreshCustomize();
        PreviewDraft();
    }

    public void CancelCustomize()
    {
        PendingCustomizeClass = null;
        if (previewView != null) previewView.Hide();
        if (customizeModal != null) customizeModal.SetActive(false);
        SetMainVisible(true);
        ApplyToHero();
    }

    void PreviewDraft()
    {
        var target = Hero();
        if (target == null || PendingCustomizeClass == null) return;
        var cls = ClassCatalog.Get(PendingCustomizeClass);
        var look = target.GetComponent<ClassAppearance>();
        if (look != null) look.Apply(cls, DraftProfile);
        // The embedded 3D preview mirrors the same draft on its own rig.
        if (previewView != null) previewView.Show(cls, DraftProfile);
    }

    void RefreshCustomize()
    {
        var p = DraftProfile;
        string clsName = ClassCatalog.Get(PendingCustomizeClass ?? ClassCatalog.HeroId).displayName;
        if (customizeClassLabel != null)
        {
            customizeClassLabel.text = clsName;
            customizeClassLabel.color = DiabloPalette.ClassAccent(PendingCustomizeClass ?? ClassCatalog.HeroId);
        }
        if (customizeHint != null) customizeHint.color = DiabloPalette.ParchmentDim;
        StyleChips(genderChips, p.gender);
        StyleChips(hairChips, p.hairStyle);
        StyleChips(buildChips, p.build);
        if (colorChips != null)
            for (int i = 0; i < colorChips.Length; i++)
            {
                var ring = colorChips[i].GetComponent<Outline>();
                bool on = i == p.hairColor;
                ring.effectColor = on ? DiabloPalette.TrimGold : DiabloPalette.PanelEdge;
                ring.effectDistance = on ? new Vector2(3f, -3f) : new Vector2(1f, -1f);
            }
        if (hairColorValue != null)
            hairColorValue.text = Loc.T("menu.create.haircolor").ToUpperInvariant() + "  ·  " + Loc.T($"menu.create.haircolor.{Mathf.Clamp(p.hairColor, 0, 9)}");
        if (heroNameField != null && heroNameField.text != p.heroName) heroNameField.SetTextWithoutNotify(p.heroName);
        if (customizeStartLabel != null) customizeStartLabel.text = Loc.F("menu.create.start", clsName);
    }

    static void StyleChips(Button[] chips, int selected)
    {
        if (chips == null) return;
        for (int i = 0; i < chips.Length; i++) HudChrome.StyleChip(chips[i], i == selected);
    }

    /// <summary>Chip pick: gender (a fresh name unless the player typed one).</summary>
    public void SetGender(int g)
    {
        var p = DraftProfile;
        p.gender = Mathf.Clamp(g, 0, 2);
        if (!draftNameEdited) p.heroName = HeroNames.RandomName((HeroGender)p.gender, draftRng);
        DraftProfile = p; RefreshCustomize(); PreviewDraft();
    }

    public void SetHair(int style)
    {
        var p = DraftProfile; p.hairStyle = Mathf.Clamp(style, 0, HeroAppearance.HairStyleCount - 1);
        DraftProfile = p; RefreshCustomize(); PreviewDraft();
    }

    public void SetHairColor(int color)
    {
        var p = DraftProfile; p.hairColor = Mathf.Clamp(color, 0, HeroAppearance.HairColorCount - 1);
        DiabloAudio.PlayUIClick();
        DraftProfile = p; RefreshCustomize(); PreviewDraft();
    }

    public void SetBuild(int build)
    {
        var p = DraftProfile; p.build = Mathf.Clamp(build, 0, HeroAppearance.BuildCount - 1);
        DraftProfile = p; RefreshCustomize(); PreviewDraft();
    }

    public void CycleGender()
    {
        var p = DraftProfile;
        p.gender = (p.gender + 1) % 3;
        if (!draftNameEdited) p.heroName = HeroNames.RandomName((HeroGender)p.gender, draftRng);
        DraftProfile = p; RefreshCustomize(); PreviewDraft();
    }

    public void CycleHair()
    {
        var p = DraftProfile; p.hairStyle = (p.hairStyle + 1) % HeroAppearance.HairStyleCount;
        DraftProfile = p; RefreshCustomize(); PreviewDraft();
    }

    public void CycleHairColor()
    {
        var p = DraftProfile; p.hairColor = (p.hairColor + 1) % HeroAppearance.HairColorCount;
        DraftProfile = p; RefreshCustomize(); PreviewDraft();
    }

    public void CycleBuild()
    {
        var p = DraftProfile; p.build = (p.build + 1) % HeroAppearance.BuildCount;
        DraftProfile = p; RefreshCustomize(); PreviewDraft();
    }

    /// <summary>Dice button: a fresh random name for the draft gender.</summary>
    public void RerollDraftName()
    {
        var p = DraftProfile;
        p.heroName = HeroNames.RandomName((HeroGender)Mathf.Clamp(p.gender, 0, 2), draftRng);
        DraftProfile = p; draftNameEdited = false; RefreshCustomize();
    }

    /// <summary>Name field edit (test seam mirrors the InputField).</summary>
    public void SetDraftName(string raw)
    {
        var p = DraftProfile; p.heroName = raw ?? ""; DraftProfile = p; draftNameEdited = true;
        if (heroNameField != null && heroNameField.text != p.heroName) heroNameField.SetTextWithoutNotify(p.heroName);
    }

    /// <summary>Start button: a clean name is required; the draft becomes the hero and the run begins.</summary>
    public void StartCustomizedHero()
    {
        if (PendingCustomizeClass == null) return;
        string raw = heroNameField != null ? heroNameField.text : DraftProfile.heroName;
        string clean = HeroNames.Clean(raw);
        if (clean == null)
        {
            if (customizeHint != null) { customizeHint.text = Loc.T("menu.create.name.rule"); customizeHint.color = DiabloPalette.MenuDangerText; }
            return;
        }
        var p = DraftProfile; p.heroName = clean; DraftProfile = p;
        RunProfile.Hero = HeroProfile.Sanitized(p);
        string classId = PendingCustomizeClass;
        PendingCustomizeClass = null;
        if (previewView != null) previewView.Hide();
        if (customizeModal != null) customizeModal.SetActive(false);
        BeginNew(classId);
    }

    /// <summary>
    /// Fresh hero. Mid-session (solo) the world reloads with a reset run so
    /// level, gear, act progress and dead enemies do not carry over; co-op
    /// keeps the old in-place class switch (a reload would drop the peers).
    /// </summary>
    void BeginNew(string classId)
    {
        if (HeroInWorld && Application.isPlaying && Diablo.IsSolo())
        {
            DiabloAudio.PlayUIClick();
            SaveService.NewHeroAfterReload = ClassCatalog.Get(classId).id;
            SaveService.NewHeroProfile = HeroProfile.Sanitized(RunProfile.Hero);
            SaveService.ContinueAfterReload = false;
            RunProfile.Reset();
            SessionComplete.ResetRun();
            Debug.Log($"[Class] New {ClassCatalog.Get(classId).displayName}: reloading a fresh world.");
            SceneReload.ReloadActiveScene();
            return;
        }
        ChooseNew(classId);
    }

    /// <summary>Continue the saved character (class from the save, no choice).</summary>
    public bool Continue(string path = null)
    {
        var target = Hero();
        if (target == null || !SaveService.TryLoad(target, path)) return false;
        DiabloAudio.PlayUIClick();
        ApplyToHero();
        Debug.Log($"[Class] Continue as {RunProfile.Class.displayName}.");
        HeroInWorld = true;
        SetOpen(false);
        return true;
    }

    public void ShowSettings(bool visible)
    {
        if (canvas == null) Build();
        SetMainVisible(!visible);
        if (settingsModal != null) settingsModal.SetActive(visible);
        if (visible) foreach (var r in settingsRefreshes) r?.Invoke();
    }

    public void QuitGame()
    {
        Debug.Log("[Class] Quit requested.");
#if UNITY_EDITOR
        if (Application.isPlaying && !Application.isBatchMode)
            UnityEditor.EditorApplication.isPlaying = false;
#else
        if (!Application.isBatchMode) Application.Quit();
#endif
    }

    static GameObject Hero() => GameObject.Find(DiabloNetworkPlayer.HeroName);

    void ApplyToHero()
    {
        var target = Hero();
        if (target == null) return;
        RunProfile.Hero = HeroProfile.Sanitized(RunProfile.Hero);
        var look = target.GetComponent<ClassAppearance>();
        if (look != null) look.Apply(RunProfile.Class, RunProfile.Hero);
        var net = target.GetComponent<DiabloNetworkPlayer>();
        if (net != null) net.PublishHeroName();
    }

    /// <summary>Continue button text with the saved hero when the save is readable.</summary>
    public static string ContinueLabel(string path = null)
    {
        if (!SaveService.TryPeek(out SaveGame save, path))
            return Loc.T("menu.continue.plain");
        var cls = ClassCatalog.Get(save.classId);
        return Loc.F("menu.continue.hero", cls.displayName.ToUpperInvariant(), save.level, save.gold, Loc.Display(save.difficulty ?? RunProfile.Normal).ToUpperInvariant());
    }

    void RefreshContinueAndDiff()
    {
        bool hasSave = SaveService.HasSave();
        if (continueBtn != null)
        {
            continueBtn.gameObject.SetActive(hasSave);
            if (hasSave && continueLabel != null)
                continueLabel.text = ContinueLabel();
        }
        if (diffBadgeText != null) diffBadgeText.text = DiabloInventoryUI.DifficultyText();
        if (diffToggleBtn != null)
        {
            // Locked: the label already explains how to unlock Overclocked, a dead button only repeats it.
            diffToggleBtn.gameObject.SetActive(RunProfile.DifficultyUnlocked);
            diffToggleBtn.interactable = RunProfile.DifficultyUnlocked;
            HudChrome.StyleChip(diffToggleBtn, RunProfile.Difficulty == RunProfile.Kindled);
        }
    }

    /// <summary>Artboard "Start & Klassenwahl": left column 1171×972 at (58, 54), preview column right.</summary>
    public static readonly Vector2 MainColumnSize = new Vector2(1171f, 972f);
    public const float CardsRowHeight = 600f;

    void Build()
    {
        var canvasGo = new GameObject("ClassSelectCanvas");
        canvasGo.transform.SetParent(transform, false);
        canvas = DiabloUIFactory.ConfigureOverlayCanvas(canvasGo, sortingOrder: 25);
        fadeGroup = canvasGo.AddComponent<CanvasGroup>();

        // Full-viewport backdrop over the gameplay HUD, key art, then a veil.
        var backdropBase = new GameObject("BackdropFill", typeof(RectTransform));
        backdropBase.transform.SetParent(canvasGo.transform, false);
        var baseImg = backdropBase.AddComponent<Image>();
        baseImg.color = DiabloPalette.Abyss;
        Stretch(backdropBase.GetComponent<RectTransform>());

        var keyArt = DiabloMenuArt.MenuArtSprite("StartupBackdrop");
        if (keyArt != null)
        {
            var artGo = new GameObject("StartupKeyArt", typeof(RectTransform));
            artGo.transform.SetParent(canvasGo.transform, false);
            var artImg = artGo.AddComponent<Image>();
            artImg.sprite = keyArt;
            artImg.preserveAspect = true;
            artImg.color = DiabloPalette.KeyArtTint;
            artImg.raycastTarget = false;
            Stretch(artGo.GetComponent<RectTransform>());
        }
        var veilGo = new GameObject("BackdropVignette", typeof(RectTransform));
        veilGo.transform.SetParent(canvasGo.transform, false);
        var vImg = veilGo.AddComponent<Image>();
        vImg.color = DiabloPalette.BackdropVeil;
        vImg.raycastTarget = false;
        Stretch(veilGo.GetComponent<RectTransform>());

        // Preview column (right): label, class name, standing figure.
        showcase = new GameObject("HeroShowcase", typeof(RectTransform));
        showcase.transform.SetParent(canvasGo.transform, false);
        var sr = (RectTransform)showcase.transform;
        sr.anchorMin = sr.anchorMax = sr.pivot = new Vector2(1f, 0.5f);
        sr.anchoredPosition = new Vector2(-60f, 0f);
        sr.sizeDelta = new Vector2(560f, 912f);
        var sLabel = HudChrome.Body(showcase.transform, "ShowcaseLabel", Loc.T("menu.create.preview"), 14, DiabloPalette.ParchmentDim, TextAnchor.MiddleCenter);
        HudChrome.TopLeft(sLabel.rectTransform, 0f, 0f, 560f, 20f);
        showcaseName = HudChrome.Display(showcase.transform, "ShowcaseName", "", 30, DiabloPalette.TrimGold, TextAnchor.MiddleCenter);
        HudChrome.TopLeft(showcaseName.rectTransform, 0f, 22f, 560f, 40f);
        var glow = HudChrome.Img(showcase.transform, "ShowcaseGlow", DiabloMenuArt.SoftGlowSprite(), DiabloPalette.WithAlpha(DiabloPalette.LanternEmber, 0.10f));
        HudChrome.TopLeft(glow.rectTransform, 30f, 160f, 500f, 700f);
        var shadow = HudChrome.Img(showcase.transform, "ShowcaseShadow", HudChrome.Circle(), DiabloPalette.Shadow(0.55f));
        HudChrome.TopLeft(shadow.rectTransform, 70f, 862f, 420f, 26f);
        var figFrame = new GameObject("ShowcaseFigure", typeof(RectTransform));
        figFrame.transform.SetParent(showcase.transform, false);
        HudChrome.TopLeft((RectTransform)figFrame.transform, 0f, 72f, 560f, 812f);
        showcaseView = HeroPreviewView.AttachTo((RectTransform)figFrame.transform, null, turntable: true);

        // Main column (left).
        mainContent = new GameObject("MainContainer", typeof(RectTransform));
        mainContent.transform.SetParent(canvasGo.transform, false);
        var mrt = mainContent.GetComponent<RectTransform>();
        mrt.anchorMin = mrt.anchorMax = mrt.pivot = new Vector2(0f, 0.5f);
        mrt.anchoredPosition = new Vector2(58f, 0f);
        mrt.sizeDelta = MainColumnSize;
        HudChrome.Column(mainContent, 0, 0, 0, 0, 14f);

        // Title row: crest, SLOPLIKE + subtitle, account button.
        var brandRow = HudChrome.Row(mainContent.transform, "BrandRow", 84f, 18f);
        var crestSprite = DiabloMenuArt.MenuArtSprite("CrestSloplike");
        if (crestSprite != null)
        {
            var crest = HudChrome.Img(brandRow.transform, "Crest", crestSprite, Color.white);
            crest.preserveAspect = true;
            DiabloUIFactory.SetLayout(crest.gameObject, prefH: 80f, prefW: 72f);
        }
        var titleCol = new GameObject("TitleCol", typeof(RectTransform));
        titleCol.transform.SetParent(brandRow.transform, false);
        DiabloUIFactory.SetLayout(titleCol, prefH: 84f, flexW: 1f);
        HudChrome.Column(titleCol, 0, 0, 10, 0, 2f);
        var mainTitle = HudChrome.Display(titleCol.transform, "GameTitle", "SLOPLIKE", 46, DiabloPalette.GoldCoin);
        DiabloUIFactory.SetLayout(mainTitle.gameObject, prefH: 50f, flexW: 1f);
        HudChrome.Hint(titleCol.transform, "Subtitle", Loc.T("menu.start.subtitle"), 16, 22f);

        // accounts S1: who other players will see; click to rename.
        var accountBtn = HudChrome.MenuButton(brandRow.transform, "AccountButton", "", MenuButtonKind.Plain, () =>
        {
            DiabloAudio.PlayUIClick();
            Account.SetOpen(true);
        }, 15);
        DiabloUIFactory.SetLayout(accountBtn.gameObject, prefH: 44f, prefW: 280f);
        accountLabel = accountBtn.transform.Find("Label").GetComponent<Text>();
        PlayerAccount.NameChanged += RefreshAccountLabel;
        RefreshAccountLabel();
        CloudHeroSync.Synced += OnCloudSynced;
        CloudHeroSync.Conflict += OnCloudConflict;
        if (!Application.isBatchMode)
            _ = CloudHeroSync.SignInAndSyncAsync(); // online name + cloud hero; offline keeps the local ones

        var rule = HudChrome.Line(mainContent.transform, "TitleRule", null, 0f);
        rule.color = DiabloPalette.TrimGoldSoft;

        // Class cards.
        var cardsRow = new GameObject("CardsRow", typeof(RectTransform));
        cardsRow.transform.SetParent(mainContent.transform, false);
        DiabloUIFactory.SetLayout(cardsRow, prefH: CardsRowHeight, flexW: 1f);
        var ch = cardsRow.AddComponent<HorizontalLayoutGroup>();
        ch.spacing = 18f;
        ch.childControlWidth = true;
        ch.childControlHeight = true;
        ch.childForceExpandWidth = true;
        ch.childForceExpandHeight = true;
        foreach (var cls in ClassCatalog.All)
            BuildClassCard(cardsRow.transform, cls);

        // Main action: start the selected class (red), then continue (gold).
        startBtn = HudChrome.MenuButton(mainContent.transform, "StartSelectedButton", "", MenuButtonKind.Primary, () => RequestNew(SelectedClass), 20, 60f);
        DiabloUIFactory.SetLayout(startBtn.gameObject, prefH: 60f, flexW: 1f);
        startLabel = startBtn.transform.Find("Label").GetComponent<Text>();
        startLabel.font = DiabloUIFactory.DisplayFont;

        continueBtn = HudChrome.MenuButton(mainContent.transform, "ContinueButton", Loc.T("menu.continue.button"), MenuButtonKind.Gold, () => Continue(), 16, 48f);
        DiabloUIFactory.SetLayout(continueBtn.gameObject, prefH: 48f, flexW: 1f);
        continueLabel = continueBtn.transform.Find("Label").GetComponent<Text>();

        // Footer: mode, Overclocked toggle, co-op, server, settings, quit.
        var footerRow = HudChrome.Row(mainContent.transform, "FooterBar", 44f, 10f);
        diffBadgeText = HudChrome.Body(footerRow.transform, "DiffLabel", DiabloInventoryUI.DifficultyText(), 15, DiabloPalette.ParchmentDim);
        DiabloUIFactory.SetLayout(diffBadgeText.gameObject, prefH: 44f, flexW: 1f);
        diffToggleBtn = HudChrome.Chip(footerRow.transform, "DifficultyToggle", Loc.Display(RunProfile.Kindled), false, () =>
        {
            if (!RunProfile.DifficultyUnlocked) return;
            DiabloAudio.PlayUIClick();
            RunProfile.Difficulty = RunProfile.Difficulty == RunProfile.Kindled ? RunProfile.Normal : RunProfile.Kindled;
            RefreshContinueAndDiff();
        });
        // coop-session S1: host or join before choosing (the panel keeps this overlay open).
        FooterButton(footerRow.transform, "CoopButton", Loc.T("menu.coop"), MenuButtonKind.Plain, () =>
        {
            DiabloAudio.PlayUIClick();
            JoinPanel.Open();
        });
        // sloplike-dedicated-server S2: one click into the always-on server (no code, no address).
        FooterButton(footerRow.transform, "JoinServerButton", Loc.T("menu.joinserver"), MenuButtonKind.Plain, () =>
        {
            DiabloAudio.PlayUIClick();
            JoinPanel.JoinServer();
            JoinPanel.Open();
        });
        FooterButton(footerRow.transform, "SettingsButton", Loc.T("menu.settings"), MenuButtonKind.Plain, () =>
        {
            DiabloAudio.PlayUIClick();
            ShowSettings(true);
        });
        FooterButton(footerRow.transform, "QuitButton", Loc.T("menu.quit"), MenuButtonKind.Dim, QuitGame);

        settingsModal = MenuSettingsPanel.Build(canvasGo.transform, "StartupSettingsPanel", settingsRefreshes, () => ShowSettings(false)).Root;

        BuildConfirm(canvasGo.transform);
        Account = AccountPanel.Build(canvasGo.transform);
        BuildHeroChoice(canvasGo.transform);
        BuildCustomize(canvasGo.transform);
        Select(SelectedClass);
        RefreshContinueAndDiff();
        canvas.enabled = false;
    }

    static void FooterButton(Transform row, string name, string label, MenuButtonKind kind, UnityEngine.Events.UnityAction onClick)
    {
        var b = HudChrome.MenuButton(row, name, label, kind, onClick, 15);
        var t = b.transform.Find("Label").GetComponent<Text>();
        DiabloUIFactory.SetLayout(b.gameObject, prefH: 44f, prefW: t.preferredWidth + 36f);
    }

    /// <summary>"Neu starten?" warning (640×340, blood ring): lead line, what gets replaced, back / start.</summary>
    void BuildConfirm(Transform canvasRoot)
    {
        var panel = HudChrome.MenuPanel(canvasRoot, "NewHeroConfirmPanel", new Vector2(640f, 340f), warning: true);
        confirmModal = panel.gameObject;
        HudChrome.Column(confirmModal, 0, 0, 0, 0, 0f);
        HudChrome.MenuHeader(panel, Loc.T("menu.newhero.title"), null, crest: DiabloMenuArt.MenuArtSprite("CrestSloplike"));
        var body = new GameObject("ConfirmBodyBox", typeof(RectTransform));
        body.transform.SetParent(panel, false);
        DiabloUIFactory.SetLayout(body, prefH: 340f - 64f - 77f, flexW: 1f);
        HudChrome.Column(body, 24, 24, 20, 12, 10f);
        confirmLead = HudChrome.Body(body.transform, "ConfirmLead", "", 19, DiabloPalette.Parchment);
        DiabloUIFactory.SetLayout(confirmLead.gameObject, prefH: 30f, flexW: 1f);
        confirmBody = HudChrome.Body(body.transform, "ConfirmBody", "", 16, DiabloPalette.ParchmentDim, TextAnchor.UpperLeft);
        DiabloUIFactory.SetLayout(confirmBody.gameObject, prefH: 64f, flexW: 1f);
        HudChrome.Line(panel, "FooterLine", null, 0f);
        var row = HudChrome.Row(panel, "ConfirmButtons", 76f, 12f);
        row.padding = new RectOffset(24, 24, 0, 0);
        row.childAlignment = TextAnchor.MiddleRight;
        var back = HudChrome.MenuButton(row.transform, "CancelNewButton", Loc.T("menu.back"), MenuButtonKind.Plain, CancelNew, 16, 48f);
        DiabloUIFactory.SetLayout(back.gameObject, prefH: 48f, prefW: 130f);
        var go = HudChrome.MenuButton(row.transform, "ConfirmNewButton", Loc.T("menu.newhero.begin"), MenuButtonKind.Primary, ConfirmNew, 16, 48f);
        DiabloUIFactory.SetLayout(go.gameObject, prefH: 48f, prefW: 280f);
        confirmGoLabel = go.transform.Find("Label").GetComponent<Text>();
        confirmModal.SetActive(false);
    }

    // ------------------------------------------------ accounts S3: cloud hero

    GameObject heroChoiceModal;
    Text heroChoiceBody;

    void OnCloudSynced()
    {
        if (this == null) return;
        RefreshContinueAndDiff();
        if (Account != null && Account.IsOpen && !string.IsNullOrEmpty(CloudHeroSync.Status))
            Account.Status.text = CloudHeroSync.Status;
    }

    void OnCloudConflict(SaveGame cloud, SaveGame local)
    {
        if (this == null || heroChoiceModal == null) return;
        cloudCard?.Fill(cloud);
        localCard?.Fill(local);
        heroChoiceModal.SetActive(true);
    }

    /// <summary>Conflict prompt body (pure): both heroes with class and level.</summary>
    public static string HeroChoiceText(SaveGame cloud, SaveGame local)
    {
        string Describe(SaveGame s) => s == null ? Loc.T("menu.herochoice.unreadable")
            : Loc.F("menu.herochoice.describe", ClassCatalog.Get(s.classId).displayName, s.level, s.gold);
        return Loc.F("menu.herochoice.body", Describe(cloud), Describe(local)) +
               Loc.T("menu.herochoice.ask");
    }

    /// <summary>Creation step size (artboard "Figur erstellen"): 400 px preview pane, choices right.</summary>
    public static readonly Vector2 CustomizePanelSize = new Vector2(1100f, 820f);
    public const float CustomizePreviewHeight = 640f;
    public const float CustomizePreviewWidth = 360f;
    const float CustomizeBodyHeight = 820f - 64f - 77f;

    void BuildCustomize(Transform canvasRoot)
    {
        var panel = HudChrome.MenuPanel(canvasRoot, "HeroCustomizePanel", CustomizePanelSize);
        customizeModal = panel.gameObject;
        HudChrome.Column(customizeModal, 0, 0, 0, 0, 0f);
        HudChrome.MenuHeader(panel, Loc.T("menu.create.title"), CancelCustomize, crest: DiabloMenuArt.MenuArtSprite("CrestSloplike"));

        var body = HudChrome.Row(panel, "CustomizeBody", CustomizeBodyHeight, 0f);
        body.childAlignment = TextAnchor.UpperLeft;
        body.childForceExpandHeight = true;

        // Preview pane (400 px, darker, bronze line on the right).
        var pane = HudChrome.Img(body.transform, "PreviewPane", null, DiabloPalette.MenuPreview);
        DiabloUIFactory.SetLayout(pane.gameObject, prefH: CustomizeBodyHeight, prefW: 400f);
        HudChrome.Column(pane.gameObject, 20, 20, 20, 20, 10f);
        var paneLine = HudChrome.Img(pane.transform, "PaneLine", null, DiabloPalette.PanelEdge);
        paneLine.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
        paneLine.rectTransform.anchorMin = new Vector2(1f, 0f);
        paneLine.rectTransform.anchorMax = Vector2.one;
        paneLine.rectTransform.pivot = new Vector2(1f, 0.5f);
        paneLine.rectTransform.sizeDelta = new Vector2(1f, 0f);
        previewView = HeroPreviewView.BuildInto(pane.transform, CustomizePreviewHeight, CustomizePreviewWidth);

        // Choices.
        var col = new GameObject("CustomizeChoices", typeof(RectTransform));
        col.transform.SetParent(body.transform, false);
        DiabloUIFactory.SetLayout(col, prefH: CustomizeBodyHeight, flexW: 1f);
        HudChrome.Column(col, 28, 28, 22, 12, 18f);

        var classRow = HudChrome.Row(col.transform, "CustomizeClassRow", 30f, 10f);
        var classLbl = HudChrome.Body(classRow.transform, "ClassLabel", Loc.T("menu.create.classlabel"), 15, DiabloPalette.ParchmentDim);
        DiabloUIFactory.SetLayout(classLbl.gameObject, prefH: 30f, prefW: classLbl.preferredWidth + 2f);
        customizeClassLabel = HudChrome.Display(classRow.transform, "CustomizeClass", "", 22, DiabloPalette.TrimGold);
        DiabloUIFactory.SetLayout(customizeClassLabel.gameObject, prefH: 30f, flexW: 1f);

        genderChips = ChipGroup(col.transform, "GenderRow", "menu.create.gender", 3,
            i => Loc.T(i == (int)HeroGender.Female ? "menu.create.gender.female" : i == (int)HeroGender.Male ? "menu.create.gender.male" : "menu.create.gender.nonbinary"),
            SetGender);
        hairChips = ChipGroup(col.transform, "HairRow", "menu.create.hair", HeroAppearance.HairStyleCount, i => Loc.T($"menu.create.hair.{i}"), SetHair);
        buildChips = ChipGroup(col.transform, "BuildRow", "menu.create.build", HeroAppearance.BuildCount, i => Loc.T($"menu.create.build.{i}"), SetBuild);

        // Hair colour: ten swatches, the chosen one named in the label.
        hairColorValue = HudChrome.Hint(col.transform, "HairColorLabel", "", 14, 20f);
        var swatches = HudChrome.Row(col.transform, "HairColorRow", 50f, 8f);
        swatches.padding = new RectOffset(3, 3, 0, 0);
        colorChips = new Button[HeroAppearance.HairColorCount];
        for (int i = 0; i < colorChips.Length; i++)
        {
            int idx = i;
            var sw = HudChrome.Img(swatches.transform, "HairColor" + i, HudChrome.Circle(), HeroAppearance.HairColor(i));
            sw.raycastTarget = true;
            DiabloUIFactory.SetLayout(sw.gameObject, prefH: 44f, prefW: 44f);
            var ring = sw.gameObject.AddComponent<Outline>();
            ring.effectDistance = new Vector2(1f, -1f);
            var b = sw.gameObject.AddComponent<Button>();
            b.targetGraphic = sw;
            b.onClick.AddListener(() => SetHairColor(idx));
            colorChips[i] = b;
        }

        HudChrome.Hint(col.transform, "HeroNameLabel", Loc.T("menu.create.name").ToUpperInvariant(), 14, 20f);
        var nameRow = HudChrome.Row(col.transform, "HeroNameRow", 48f, 10f);
        heroNameField = HudChrome.MenuField(nameRow.transform, "HeroNameField", "", 16);
        heroNameField.onValueChanged.AddListener(raw => SetDraftName(raw));
        DiabloUIFactory.SetLayout(heroNameField.gameObject, prefH: 48f, flexW: 1f);
        var diceBtn = HudChrome.MenuButton(nameRow.transform, "RerollNameButton", Loc.T("menu.create.random"), MenuButtonKind.Plain, RerollDraftName, 15, 48f);
        DiabloUIFactory.SetLayout(diceBtn.gameObject, prefH: 48f, prefW: 130f);
        customizeHint = HudChrome.Hint(col.transform, "CustomizeHint", Loc.T("menu.create.name.rule"), 14, 20f);

        HudChrome.Line(panel, "FooterLine", null, 0f);
        var row = HudChrome.Row(panel, "CustomizeButtons", 76f, 12f);
        row.padding = new RectOffset(24, 24, 0, 0);
        row.childAlignment = TextAnchor.MiddleRight;
        var backBtn = HudChrome.MenuButton(row.transform, "CancelCustomizeButton", Loc.T("menu.back"), MenuButtonKind.Plain, CancelCustomize, 16, 48f);
        DiabloUIFactory.SetLayout(backBtn.gameObject, prefH: 48f, prefW: 130f);
        customizeStartBtn = HudChrome.MenuButton(row.transform, "StartCustomizedButton", "", MenuButtonKind.Primary, StartCustomizedHero, 16, 48f);
        DiabloUIFactory.SetLayout(customizeStartBtn.gameObject, prefH: 48f, prefW: 300f);
        customizeStartLabel = customizeStartBtn.transform.Find("Label").GetComponent<Text>();
        customizeModal.SetActive(false);
    }

    /// <summary>Uppercase group label plus one chip per option (44 px, gold when chosen).</summary>
    Button[] ChipGroup(Transform parent, string rowName, string labelKey, int count, System.Func<int, string> label, System.Action<int> pick)
    {
        HudChrome.Hint(parent, rowName + "Label", Loc.T(labelKey).ToUpperInvariant(), 14, 20f);
        var row = HudChrome.Row(parent, rowName, 44f, 8f);
        var chips = new Button[count];
        for (int i = 0; i < count; i++)
        {
            int idx = i;
            chips[i] = HudChrome.Chip(row.transform, "Option" + i, label(i), false, () => { DiabloAudio.PlayUIClick(); pick(idx); });
        }
        return chips;
    }

    /// <summary>"Welche Figur?" (860×460): two comparison cards, each keeps its hero.</summary>
    void BuildHeroChoice(Transform canvasRoot)
    {
        var panel = HudChrome.MenuPanel(canvasRoot, "HeroChoicePanel", new Vector2(860f, 460f));
        heroChoiceModal = panel.gameObject;
        HudChrome.Column(heroChoiceModal, 0, 0, 0, 0, 0f);
        HudChrome.MenuHeader(panel, Loc.T("menu.herochoice.title"), null, crest: DiabloMenuArt.MenuArtSprite("CrestSloplike"));
        var body = new GameObject("HeroChoiceBox", typeof(RectTransform));
        body.transform.SetParent(panel, false);
        DiabloUIFactory.SetLayout(body, prefH: 460f - 64f, flexW: 1f);
        HudChrome.Column(body, 24, 24, 20, 20, 16f);
        heroChoiceBody = HudChrome.Hint(body.transform, "HeroChoiceBody", Loc.T("menu.herochoice.hint"), 16, 46f);
        var cards = HudChrome.Row(body.transform, "HeroChoiceButtons", 270f, 16f, expand: true);
        cards.childForceExpandHeight = true;
        cloudCard = HeroChoiceCard(cards.transform, "KeepCloudHeroButton", Loc.T("menu.herochoice.cloud"), () => ChooseHero(true));
        localCard = HeroChoiceCard(cards.transform, "KeepLocalHeroButton", Loc.T("menu.herochoice.local"), () => ChooseHero(false));
        heroChoiceModal.SetActive(false);
    }

    /// <summary>Comparison card: source label, portrait, class name, level and gold, "keep" call to action.</summary>
    HeroChoiceView HeroChoiceCard(Transform parent, string name, string source, UnityEngine.Events.UnityAction onClick)
    {
        var card = HudChrome.MenuButton(parent, name, "", MenuButtonKind.Plain, onClick);
        card.GetComponent<Image>().color = DiabloPalette.MenuInset;
        DiabloUIFactory.SetLayout(card.gameObject, prefH: 270f, flexW: 1f);
        var v = new HeroChoiceView();
        var src = HudChrome.Body(card.transform, "Source", source.ToUpperInvariant(), 13, DiabloPalette.ParchmentDim, bold: true);
        HudChrome.TopLeft(src.rectTransform, 16f, 16f, 340f, 20f);
        var frame = HudChrome.Img(card.transform, "PortraitFrame", null, DiabloPalette.MenuChip);
        HudChrome.TopLeft(frame.rectTransform, 16f, 50f, 60f, 60f);
        v.frame = frame.gameObject.AddComponent<Outline>();
        v.frame.effectDistance = new Vector2(2f, -2f);
        v.portrait = HudChrome.Img(frame.transform, "Portrait", DiabloMenuArt.ClassPortrait(ClassCatalog.HeroId), Color.white);
        v.portrait.preserveAspect = true;
        HudChrome.Stretch(v.portrait.rectTransform, 3f);
        v.cls = HudChrome.Display(card.transform, "ClassName", "", 20, DiabloPalette.TrimGold);
        HudChrome.TopLeft(v.cls.rectTransform, 90f, 54f, 280f, 28f);
        v.stats = HudChrome.Body(card.transform, "Stats", "", 15, DiabloPalette.Parchment);
        HudChrome.TopLeft(v.stats.rectTransform, 90f, 82f, 280f, 24f);
        var cta = HudChrome.Img(card.transform, "Keep", null, DiabloPalette.MenuGoldButton);
        var o = cta.gameObject.AddComponent<Outline>();
        o.effectColor = DiabloPalette.TrimGoldSoft;
        o.effectDistance = new Vector2(1f, -1f);
        cta.rectTransform.anchorMin = new Vector2(0f, 0f);
        cta.rectTransform.anchorMax = new Vector2(1f, 0f);
        cta.rectTransform.pivot = new Vector2(0.5f, 0f);
        cta.rectTransform.sizeDelta = new Vector2(-32f, 44f);
        cta.rectTransform.anchoredPosition = new Vector2(0f, 16f);
        var ct = HudChrome.Body(cta.transform, "Label", Loc.T("menu.herochoice.keep"), 15, DiabloPalette.GoldCoin, TextAnchor.MiddleCenter, bold: true);
        HudChrome.Stretch(ct.rectTransform, 0f);
        return v;
    }

    sealed class HeroChoiceView
    {
        public Outline frame;
        public Image portrait;
        public Text cls;
        public Text stats;

        public void Fill(SaveGame s)
        {
            if (s == null)
            {
                cls.text = Loc.T("menu.herochoice.unreadable");
                stats.text = "";
                return;
            }
            var def = ClassCatalog.Get(s.classId);
            var accent = DiabloPalette.ClassAccent(def.id);
            cls.text = def.displayName;
            cls.color = accent;
            frame.effectColor = accent;
            stats.text = Loc.F("menu.herochoice.stats", s.level, s.gold);
        }
    }

    async void ChooseHero(bool keepCloud)
    {
        DiabloAudio.PlayUIClick();
        if (heroChoiceModal != null) heroChoiceModal.SetActive(false);
        await CloudHeroSync.ResolveConflictAsync(keepCloud);
    }

    /// <summary>Title-row label: the name this player shows online.</summary>
    public static string AccountLabel(string name) => Loc.F("menu.account.playingas", name);

    void RefreshAccountLabel()
    {
        if (accountLabel != null) accountLabel.text = AccountLabel(PlayerAccount.DisplayName);
    }

    /// <summary>
    /// Class card (artboard "Start & Klassenwahl"): figure area with role badge,
    /// class name in the class colour, role line, blurb and three combat skills.
    /// A click selects the class; the red button below starts it. With the single
    /// hero (single-hero P1) one card spans the row, so the figure sits left.
    /// </summary>
    void BuildClassCard(Transform parent, ClassDefinition cls)
    {
        var accent = DiabloPalette.ClassAccent(cls.id);
        string id = cls.id;
        var cardBtn = HudChrome.MenuButton(parent, $"Card_{cls.id}", "", MenuButtonKind.Plain, () => { DiabloAudio.PlayUIClick(); Select(id); });
        var card = cardBtn.gameObject;
        card.GetComponent<Image>().color = DiabloPalette.MenuPanel;
        var ring = card.AddComponent<Outline>();
        ring.effectDistance = new Vector2(3f, -3f);
        cardRings.Add(new KeyValuePair<string, Outline>(cls.id, ring));

        // Figure area (left): glow in the class colour, 3D figure, role badge.
        var figArea = HudChrome.Img(card.transform, "FigureArea", null, DiabloPalette.MenuPreview);
        figArea.rectTransform.anchorMin = Vector2.zero;
        figArea.rectTransform.anchorMax = new Vector2(0f, 1f);
        figArea.rectTransform.pivot = new Vector2(0f, 0.5f);
        figArea.rectTransform.sizeDelta = new Vector2(CardFigureWidth, 0f);
        var glow = HudChrome.Img(figArea.transform, "Glow", DiabloMenuArt.SoftGlowSprite(), DiabloPalette.WithAlpha(accent, 0.22f));
        HudChrome.Stretch(glow.rectTransform, 30f);
        var edge = HudChrome.Img(figArea.transform, "Edge", null, DiabloPalette.PanelEdge);
        edge.rectTransform.anchorMin = new Vector2(1f, 0f);
        edge.rectTransform.anchorMax = Vector2.one;
        edge.rectTransform.pivot = new Vector2(1f, 0.5f);
        edge.rectTransform.sizeDelta = new Vector2(1f, 0f);

        var frame = new GameObject("PortraitFrame", typeof(RectTransform));
        frame.transform.SetParent(figArea.transform, false);
        HudChrome.Stretch((RectTransform)frame.transform, 16f);
        Image portraitImg = null;
        var portSprite = DiabloMenuArt.ClassPortrait(cls.id);
        if (portSprite != null)
        {
            portraitImg = HudChrome.Img(frame.transform, "Portrait", portSprite, Color.white);
            portraitImg.preserveAspect = true;
            HudChrome.Stretch(portraitImg.rectTransform, 8f);
        }
        // Full-body 3D figure over the bust art (the art stays as fallback without a hero rig).
        var figureGo = new GameObject("Figure", typeof(RectTransform));
        figureGo.transform.SetParent(frame.transform, false);
        var fr = (RectTransform)figureGo.transform;
        HudChrome.Stretch(fr, 0f);
        cardFigures.Add(new KeyValuePair<string, HeroPreviewView>(cls.id, HeroPreviewView.AttachTo(fr, portraitImg, turntable: false)));

        var badge = HudChrome.Img(figArea.transform, "RoleBadge", HudChrome.Pill(), DiabloPalette.WithAlpha(DiabloPalette.Abyss, 0.8f));
        badge.type = Image.Type.Sliced;
        badge.pixelsPerUnitMultiplier = 4.8f; // 13 px radius
        var bo = badge.gameObject.AddComponent<Outline>();
        bo.effectColor = accent;
        bo.effectDistance = new Vector2(1f, -1f);
        var bt = HudChrome.Body(badge.transform, "Text", CardBadge(cls), 13, accent, TextAnchor.MiddleCenter, bold: true);
        bt.horizontalOverflow = HorizontalWrapMode.Overflow;
        HudChrome.Stretch(bt.rectTransform, 0f);
        HudChrome.TopLeft(badge.rectTransform, 12f, 12f, bt.preferredWidth + 22f, 26f);

        // Info column (right of the figure).
        var info = new GameObject("Info", typeof(RectTransform));
        info.transform.SetParent(card.transform, false);
        var ir = (RectTransform)info.transform;
        ir.anchorMin = Vector2.zero;
        ir.anchorMax = Vector2.one;
        ir.offsetMin = new Vector2(CardFigureWidth, 0f);
        ir.offsetMax = Vector2.zero;
        HudChrome.Column(info, 32, 32, 28, 26, 10f);

        var nameLbl = HudChrome.Display(info.transform, "ClassName", cls.displayName, 34, accent);
        DiabloUIFactory.SetLayout(nameLbl.gameObject, prefH: 44f, flexW: 1f);
        HudChrome.Hint(info.transform, "ClassRole", CardSubtitle(cls), 17, 24f);
        var blurb = HudChrome.Body(info.transform, "ClassBlurb", cls.blurb, 19, DiabloPalette.Parchment, TextAnchor.UpperLeft);
        blurb.lineSpacing = 1.1f;
        DiabloUIFactory.SetLayout(blurb.gameObject, prefH: 84f, flexW: 1f);
        HudChrome.Hint(info.transform, "ClassTag", CardStatTag(cls), 15, 22f);
        HudChrome.Spacer(info.transform, 0f, 1f);

        HudChrome.Hint(info.transform, "SkillsHeader", Loc.T("menu.class.skills"), 13, 18f);
        var skills = HudChrome.Row(info.transform, "Skills", 92f, 16f);
        skills.childAlignment = TextAnchor.UpperLeft;
        int shown = 0;
        foreach (var (_, sk) in HeroLoadout.Default().Bound()) // single-hero: start skills
        {
            if (shown++ >= CardSkillCount) break;
            var tile = new GameObject($"Skill_{sk}", typeof(RectTransform));
            tile.transform.SetParent(skills.transform, false);
            DiabloUIFactory.SetLayout(tile, prefH: 92f, prefW: 112f);
            var slot = HudChrome.Img(tile.transform, "IconSlot", null, DiabloPalette.MenuChip);
            HudChrome.Anchor(slot.rectTransform, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(60f, 60f));
            var so = slot.gameObject.AddComponent<Outline>();
            so.effectColor = shown == 1 ? accent : DiabloPalette.PanelEdge;
            so.effectDistance = new Vector2(1f, -1f);
            var icon = DiabloMenuArt.SkillIcon(sk);
            if (icon != null)
            {
                var ii = HudChrome.Img(slot.transform, "Icon", icon, Color.white);
                ii.preserveAspect = true;
                HudChrome.Stretch(ii.rectTransform, 6f);
            }
            var sn = HudChrome.Body(tile.transform, "SkillName", DiabloSkills.SkillName(sk), 14, DiabloPalette.MenuSkillText, TextAnchor.UpperCenter);
            HudChrome.Anchor(sn.rectTransform, new Vector2(0.5f, 0f), Vector2.zero, new Vector2(112f, 28f));
        }
    }

    /// <summary>Skills shown per class card (artboard: three).</summary>
    public const int CardSkillCount = 3;

    /// <summary>Class card figure area: tall enough for the whole standing hero.</summary>
    public const float CardFigureWidth = 380f;
    public const float CardFigureHeight = CardsRowHeight;

    readonly List<KeyValuePair<string, HeroPreviewView>> cardFigures = new List<KeyValuePair<string, HeroPreviewView>>();
    readonly List<KeyValuePair<string, Outline>> cardRings = new List<KeyValuePair<string, Outline>>();

    /// <summary>Class the red start button begins (card click selects). Test seam.</summary>
    public string SelectedClass { get; private set; } = ClassCatalog.All[0].id;

    /// <summary>Select a class card: gold ring, preview column and start label follow.</summary>
    public void Select(string classId)
    {
        SelectedClass = ClassCatalog.Get(classId).id;
        var cls = ClassCatalog.Get(SelectedClass);
        foreach (var kv in cardRings)
        {
            bool on = kv.Key == SelectedClass;
            kv.Value.effectColor = on ? DiabloPalette.WithAlpha(DiabloPalette.TrimGold, 0.55f) : DiabloPalette.Abyss;
            kv.Value.effectDistance = on ? new Vector2(3f, -3f) : new Vector2(1f, -1f);
            var edge = kv.Value.GetComponents<Outline>()[0];
            if (edge != kv.Value) edge.effectColor = on ? DiabloPalette.TrimGold : DiabloPalette.PanelEdge;
        }
        if (startLabel != null) startLabel.text = Loc.F("menu.class.cta", cls.displayName.ToUpperInvariant());
        if (showcaseName != null) { showcaseName.text = cls.displayName; showcaseName.color = DiabloPalette.ClassAccent(cls.id); }
        if (showcaseView != null && showcaseView.IsLive && Application.isPlaying) showcaseView.Show(cls, CardProfile(cls));
    }

    /// <summary>Live card figures by class (test seam).</summary>
    public HeroPreviewView CardFigure(string classId)
    {
        foreach (var kv in cardFigures) if (kv.Key == classId) return kv.Value;
        return null;
    }

    /// <summary>Showcase look per class card (the creation step picks the real one).</summary>
    public static HeroProfile CardProfile(ClassDefinition cls)
    {
        var p = new HeroProfile { heroName = cls.displayName, hairStyle = 0, build = (int)HeroBuild.Athletic };
        if (cls.id == ClassCatalog.LanternbearerId) { p.gender = (int)HeroGender.Female; p.hairStyle = 1; p.hairColor = 5; }
        else if (cls.id == ClassCatalog.RogueId) { p.gender = (int)HeroGender.Male; p.hairStyle = 2; p.hairColor = 7; }
        else { p.gender = (int)HeroGender.Male; p.hairStyle = 0; p.hairColor = 1; }
        return HeroProfile.Sanitized(p);
    }

    void ShowCardFigures(bool show)
    {
        foreach (var kv in cardFigures)
        {
            if (kv.Value == null) continue;
            if (show && Application.isPlaying) kv.Value.Show(ClassCatalog.Get(kv.Key), CardProfile(ClassCatalog.Get(kv.Key)));
            else kv.Value.Hide();
        }
        if (showcaseView != null)
        {
            var cls = ClassCatalog.Get(SelectedClass);
            if (show && Application.isPlaying) showcaseView.Show(cls, CardProfile(cls));
            else showcaseView.Hide();
        }
    }

    /// <summary>Main screen (card column and preview column) on or off; modals hide it.</summary>
    void SetMainVisible(bool visible)
    {
        if (mainContent != null) mainContent.SetActive(visible);
        if (showcase != null) showcase.SetActive(visible);
    }

    /// <summary>Card role line, driven by the party role so new classes never inherit another's title.</summary>
    public static string CardSubtitle(ClassDefinition cls)
    {
        if (cls.id == ClassCatalog.HeroId) return Loc.T("menu.class.role.hero");
        switch (cls.role)
        {
            case ClassDefinition.PartyRole.Healer: return Loc.T("menu.class.role.healer");
            case ClassDefinition.PartyRole.Dps: return Loc.T("menu.class.role.dps");
            default: return Loc.T("menu.class.role.tank");
        }
    }

    /// <summary>Short role badge on the card figure ("FLEXIBEL", "SCHILD" …).</summary>
    public static string CardBadge(ClassDefinition cls)
    {
        if (cls.id == ClassCatalog.HeroId) return Loc.T("menu.class.badge.hero");
        switch (cls.role)
        {
            case ClassDefinition.PartyRole.Healer: return Loc.T("menu.class.badge.healer");
            case ClassDefinition.PartyRole.Dps: return Loc.T("menu.class.badge.dps");
            default: return Loc.T("menu.class.badge.tank");
        }
    }

    /// <summary>Starter weapon and real skill count (matches ClassAppearance.SwapStarterWeapon).</summary>
    public static string CardStatTag(ClassDefinition cls)
    {
        string starter = cls.id == ClassCatalog.LanternbearerId ? ItemDatabase.StarterLanternBase
            : cls.id == ClassCatalog.RogueId ? ItemDatabase.StarterBowBase
            : ItemDatabase.StarterSwordBase;
        return Loc.F("menu.class.stattag", LootDrop.PrettyName(starter), cls.skills.Length);
    }

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }
}
