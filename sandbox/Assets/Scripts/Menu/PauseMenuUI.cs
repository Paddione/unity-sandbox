using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Sanctuary Pause / System Menu opened on Escape when no other modal dialog owns the screen.
/// Provides Resume, Inventory, Character Sheet, full embedded Settings, Return to Start Screen,
/// and Quit without losing save state.
/// </summary>
public sealed class PauseMenuUI : MonoBehaviour
{
    public bool IsOpen { get; private set; }
    public bool SettingsOpen { get; private set; }
    static readonly List<PauseMenuUI> live = new List<PauseMenuUI>();

    /// <summary>Any pause menu open (no scene scan; the modal checks run on click frames).</summary>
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

    void OnDestroy() => live.Remove(this);

    /// <summary>True while this menu holds solo time at 0 (co-op never pauses the shared world).</summary>
    public bool HoldsTime { get; private set; }

    Canvas canvas;
    GameObject mainCard;
    GameObject settingsCard;
    Text statusLabel;
    Text nameLabel;
    Image portraitImage;
    Outline portraitFrame;
    readonly List<UnityEngine.Events.UnityAction> settingsRefreshes = new List<UnityEngine.Events.UnityAction>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    internal static void Boot()
    {
        if (Object.FindFirstObjectByType<ClassAppearance>(FindObjectsInactive.Include) == null) return;
        if (Object.FindFirstObjectByType<PauseMenuUI>(FindObjectsInactive.Include) != null) return;
        new GameObject("PauseMenu").AddComponent<PauseMenuUI>();
    }

    void Update()
    {
        // A hit-stop that started just before opening restores its saved scale
        // after us; re-assert the freeze while the menu is up.
        if (HoldsTime && Time.timeScale != 0f) Time.timeScale = 0f;
        var kb = Keyboard.current;
        if (kb == null || !kb.escapeKey.wasPressedThisFrame) return;
        if (DiabloUIFactory.WasEscConsumedThisFrame) return;

        var cls = Object.FindFirstObjectByType<ClassSelectUI>(FindObjectsInactive.Include);
        if (cls != null && cls.IsOpen) return;
        if (SessionComplete.Shown > 0 && IsSessionCanvasVisible()) return;

        if (IsOpen)
        {
            if (SettingsOpen) ShowMain();
            else SetOpen(false);
            DiabloUIFactory.MarkEscConsumed();
            return;
        }

        var hero = GameObject.Find(DiabloNetworkPlayer.HeroName);
        if (DiabloUIFactory.IsAnyModalOpen(hero)) return;

        SetOpen(true);
        DiabloUIFactory.MarkEscConsumed();
    }

    static bool IsSessionCanvasVisible()
    {
        var sc = Object.FindFirstObjectByType<SessionComplete>(FindObjectsInactive.Include);
        if (sc == null) return false;
        var c = sc.GetComponentInChildren<Canvas>(true);
        return c != null && c.enabled;
    }

    public void SetOpen(bool open)
    {
        if (!live.Contains(this)) live.Add(this); // EditMode AddComponent skips OnEnable
        if (open && canvas == null) Build();
        if (IsOpen != open) DiabloAudio.PlayUIClick();
        IsOpen = open;
        if (canvas != null) canvas.enabled = open;
        DiabloClickController.ExternalDrive = open;
        SetTimeHeld(open && Application.isPlaying && Diablo.IsSolo());
        if (open)
        {
            SettingsOpen = false;
            ShowMain();
            RefreshStatus();
        }
    }

    void SetTimeHeld(bool hold)
    {
        if (hold == HoldsTime) return;
        HoldsTime = hold;
        Time.timeScale = hold ? 0f : 1f;
    }

    void OnDisable() => SetTimeHeld(false);

    public void ShowMain()
    {
        SettingsOpen = false;
        if (mainCard != null) mainCard.SetActive(true);
        if (settingsCard != null) settingsCard.SetActive(false);
        RefreshStatus();
    }

    public void ShowSettings()
    {
        if (canvas == null) Build();
        SettingsOpen = true;
        if (mainCard != null) mainCard.SetActive(false);
        if (settingsCard != null) settingsCard.SetActive(true);
        foreach (var r in settingsRefreshes) r?.Invoke();
    }

    public void OpenInventory()
    {
        SetOpen(false);
        var hero = GameObject.Find(DiabloNetworkPlayer.HeroName);
        hero?.GetComponent<DiabloInventoryUI>()?.SetOpen(true);
    }

    public void OpenCharacter()
    {
        SetOpen(false);
        var hero = GameObject.Find(DiabloNetworkPlayer.HeroName);
        hero?.GetComponent<DiabloCharacterUI>()?.SetOpen(true);
    }

    public void ReturnToMainMenu()
    {
        var hero = GameObject.Find(DiabloNetworkPlayer.HeroName);
        if (hero != null) SaveService.SaveNow(hero);
        SetOpen(false);
        var cls = Object.FindFirstObjectByType<ClassSelectUI>(FindObjectsInactive.Include);
        if (cls == null) cls = new GameObject("ClassSelect").AddComponent<ClassSelectUI>();
        cls.SetOpen(true);
    }

    public void QuitGame()
    {
        var hero = GameObject.Find(DiabloNetworkPlayer.HeroName);
        if (hero != null) SaveService.SaveNow(hero);
        Debug.Log("[Menu] Quit requested.");
#if UNITY_EDITOR
        if (Application.isPlaying && !Application.isBatchMode)
            UnityEditor.EditorApplication.isPlaying = false;
#else
        if (!Application.isBatchMode) Application.Quit();
#endif
    }

    void RefreshStatus()
    {
        if (statusLabel == null) return;
        var hero = GameObject.Find(DiabloNetworkPlayer.HeroName);
        var prog = hero != null ? hero.GetComponent<DiabloProgression>() : null;
        var wallet = hero != null ? hero.GetComponent<Wallet>() : null;
        int lv = prog != null ? prog.Level : 1;
        int gold = wallet != null ? wallet.Gold : 0;
        var accent = DiabloPalette.ClassAccent(RunProfile.ClassId);
        string heroName = string.IsNullOrEmpty(RunProfile.Hero.heroName) ? RunProfile.Class.displayName : RunProfile.Hero.heroName;
        if (nameLabel != null) { nameLabel.text = heroName; nameLabel.color = accent; }
        statusLabel.text = Loc.F("menu.pause.status", RunProfile.Class.displayName, lv, gold, Loc.Display(RunProfile.Difficulty));
        if (portraitFrame != null) portraitFrame.effectColor = accent;
        if (portraitImage != null)
        {
            var portrait = DiabloMenuArt.ClassPortrait(RunProfile.ClassId);
            portraitImage.sprite = portrait;
            portraitImage.enabled = portrait != null;
        }
    }

    /// <summary>Artboard "Pause": 460×640 panel, hero banner, resume as main action, key badges.</summary>
    public static readonly Vector2 PanelSize = new Vector2(460f, 640f);

    void Build()
    {
        var canvasGo = new GameObject("PauseCanvas");
        canvasGo.transform.SetParent(transform, false);
        canvas = DiabloUIFactory.ConfigureOverlayCanvas(canvasGo, sortingOrder: 24);
        HudChrome.Scrim(canvasGo.transform);

        var card = HudChrome.MenuPanel(canvasGo.transform, "PausePanel", PanelSize);
        mainCard = card.gameObject;
        HudChrome.Column(mainCard, 0, 0, 0, 0, 0f);
        HudChrome.MenuHeader(card, Loc.T("menu.pause.title"), () => SetOpen(false), crest: DiabloMenuArt.MenuArtSprite("CrestSloplike"));

        var body = new GameObject("PauseBody", typeof(RectTransform));
        body.transform.SetParent(card, false);
        DiabloUIFactory.SetLayout(body, prefH: PanelSize.y - HudChrome.MenuHeaderHeight, flexW: 1f);
        HudChrome.Column(body, 22, 22, 18, 16, 10f);

        // Hero banner: portrait in the class colour, name, class/level/gold/mode.
        var banner = HudChrome.Inset(body.transform, "HeroBanner", 68f);
        var frame = HudChrome.Img(banner.transform, "PortraitFrame", null, DiabloPalette.MenuChip);
        HudChrome.Anchor(frame.rectTransform, new Vector2(0f, 0.5f), new Vector2(12f, 0f), new Vector2(52f, 52f));
        portraitFrame = frame.gameObject.AddComponent<Outline>();
        portraitFrame.effectColor = DiabloPalette.TrimGold;
        portraitFrame.effectDistance = new Vector2(2f, -2f);
        var pGo = new GameObject("Portrait", typeof(RectTransform));
        pGo.transform.SetParent(frame.transform, false);
        portraitImage = pGo.AddComponent<Image>();
        portraitImage.preserveAspect = true;
        portraitImage.raycastTarget = false;
        HudChrome.Stretch(pGo.GetComponent<RectTransform>(), 3f);
        nameLabel = HudChrome.Body(banner.transform, "HeroName", "", 17, DiabloPalette.TrimGold, bold: true);
        HudChrome.TopLeft(nameLabel.rectTransform, 78f, 10f, 330f, 24f);
        statusLabel = HudChrome.Body(banner.transform, "HeroStatus", "", 15, DiabloPalette.ParchmentDim);
        HudChrome.TopLeft(statusLabel.rectTransform, 78f, 34f, 330f, 24f);

        var resume = AddMenuButton(body.transform, "ResumeButton", Loc.T("menu.pause.resume"), MenuButtonKind.Primary, () => SetOpen(false), 50f);
        HudChrome.KeyBadge(resume.transform, Loc.T("key.esc"), true);
        var inv = AddMenuButton(body.transform, "InventoryButton", Loc.T("menu.pause.inventory.plain"), MenuButtonKind.Plain, OpenInventory);
        HudChrome.KeyBadge(inv.transform, "I", false);
        var ch = AddMenuButton(body.transform, "CharacterButton", Loc.T("menu.pause.character.plain"), MenuButtonKind.Plain, OpenCharacter);
        HudChrome.KeyBadge(ch.transform, "C", false);
        AddMenuButton(body.transform, "SettingsButton", Loc.T("menu.pause.settings"), MenuButtonKind.Plain, ShowSettings);
        HudChrome.Line(body.transform);
        AddMenuButton(body.transform, "SaveMenuButton", Loc.T("menu.pause.mainmenu"), MenuButtonKind.Plain, ReturnToMainMenu);
        AddMenuButton(body.transform, "QuitButton", Loc.T("menu.pause.quit"), MenuButtonKind.Dim, QuitGame);
        HudChrome.Spacer(body.transform, 0f, 1f);
        var keys = HudChrome.Body(body.transform, "PauseHotkeys", Loc.T("menu.pause.hotkeys"), 13, DiabloPalette.ParchmentDim, TextAnchor.MiddleCenter);
        DiabloUIFactory.SetLayout(keys.gameObject, prefH: 22f, flexW: 1f);

        settingsCard = MenuSettingsPanel.Build(canvasGo.transform, "PauseSettingsPanel", settingsRefreshes, ShowMain).Root;
        canvas.enabled = false;
    }

    static Button AddMenuButton(Transform parent, string name, string label, MenuButtonKind kind, UnityEngine.Events.UnityAction onClick, float height = 48f)
    {
        var btn = HudChrome.MenuButton(parent, name, label, kind, onClick, kind == MenuButtonKind.Primary ? 17 : 16, height);
        DiabloUIFactory.SetLayout(btn.gameObject, prefH: height, flexW: 1f);
        HudChrome.AlignLeft(btn);
        return btn;
    }
}
