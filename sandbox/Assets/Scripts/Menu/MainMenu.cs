using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Main menu (presentation S4): Title state over live scene backdrop,
/// New/Continue/Settings/Quit + Host/Join (coop overlay, hidden when
/// JoinPanel unavailable). Continue only with save. Settings edits
/// GameSettings.Current (resolution, fullscreen, volumes, shake,
/// damage numbers) and persists on close. HD scaler 1920x1080 match 0.5.
/// </summary>
public sealed class MainMenu : MonoBehaviour
{
    public enum State { Title, Settings, Playing }
    public static State CurrentState = State.Title;
    public static int Opens;
    public static string LastAction = "";

    Canvas canvas;
    GameObject settingsPanel;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        var args = System.Environment.GetCommandLineArgs();
        if (SkippedFor(args)) return; // automation boots straight into gameplay
        if (Object.FindFirstObjectByType<MainMenu>(FindObjectsInactive.Include) != null) return;
        if (ClassSelectOwnsStart(args)) return;
        var go = new GameObject("MainMenu");
        go.AddComponent<MainMenu>().Open();
    }

    /// <summary>Pure rule: automation, batch and explicit net launches never get the title screen.</summary>
    public static bool SkippedFor(string[] args) => AutomationArgs.SkipsStartScreen(args);

    /// <summary>
    /// One start screen: in the game scene the startup/class screen
    /// (<see cref="ClassSelectUI"/>) already offers Continue, Co-op, Settings
    /// and Quit, so this legacy title would only stack a second screen above it.
    /// </summary>
    public static bool ClassSelectOwnsStart(string[] args) =>
        ClassSelectUI.ShouldShow(args)
        && Object.FindFirstObjectByType<ClassAppearance>(FindObjectsInactive.Include) != null;

    public void Open()
    {
        if (canvas == null) Build();
        CurrentState = State.Title;
        Opens++;
        canvas.enabled = true;
        DiabloClickController.ExternalDrive = true;
        LastAction = "open";
        try { MusicDirector.Ensure().PlayMenu(); } catch { }
    }

    public void CloseToGame()
    {
        CurrentState = State.Playing;
        if (canvas != null) canvas.enabled = false;
        DiabloClickController.ExternalDrive = false;
        LastAction = "play";
        try { MusicDirector.Ensure().PlayZone(ActProgress.Town); } catch { }
    }

    public bool NewGame(bool confirmOverwrite)
    {
        if (SaveService.HasSave() && !confirmOverwrite) return false;
        SaveService.DeleteSave();
        LastAction = "new";
        CloseToGame();
        return true;
    }

    public bool ContinueGame()
    {
        var hero = GameObject.Find(DiabloNetworkPlayer.HeroName);
        if (hero == null || !SaveService.HasSave()) return false;
        if (!SaveService.TryLoad(hero)) return false;
        LastAction = "continue";
        CloseToGame();
        return true;
    }

    public void OpenSettings()
    {
        CurrentState = State.Settings;
        if (settingsPanel != null) settingsPanel.SetActive(true);
        LastAction = "settings";
    }

    public void CloseSettings()
    {
        CurrentState = State.Title;
        if (settingsPanel != null) settingsPanel.SetActive(false);
        GameSettings.Save();
        LastAction = "settings-closed";
    }

    public void Quit()
    {
        LastAction = "quit";
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void HostOrJoin()
    {
        LastAction = "coop";
        try { JoinPanel.Open(); } catch { }
    }

    void Build()
    {
        var root = new GameObject("MainMenuCanvas");
        root.transform.SetParent(transform, false);
        canvas = DiabloUIFactory.ConfigureOverlayCanvas(root, sortingOrder: 30);
        HudChrome.Scrim(root.transform, "Scrim", DiabloPalette.WithAlpha(DiabloPalette.MenuScrim, 0.45f));

        var panel = HudChrome.MenuPanel(root.transform, "MenuPanel", new Vector2(560f, 640f));
        HudChrome.Column(panel.gameObject, 40, 40, 40, 36, 12f);
        var title = HudChrome.Display(panel, "Title", "SLOPLIKE", 56, DiabloPalette.GoldCoin, TextAnchor.MiddleCenter);
        DiabloUIFactory.SetLayout(title.gameObject, prefH: 72f, flexW: 1f);
        var press = HudChrome.Hint(panel, "Press", Loc.T("menu.main.press"), 14, 24f);
        press.alignment = TextAnchor.MiddleCenter;
        HudChrome.Line(panel, "TitleRule", DiabloPalette.TrimGoldSoft, 10f);

        bool hasSave = false;
        try { hasSave = SaveService.HasSave(); } catch { }
        if (hasSave) MenuButton(panel, "ContinueButton", Loc.T("menu.continue.button"), MenuButtonKind.Gold, () => ContinueGame());
        MenuButton(panel, "NewGameButton", hasSave ? Loc.T("menu.main.new_overwrite") : Loc.T("menu.main.new"),
            hasSave ? MenuButtonKind.Plain : MenuButtonKind.Primary, () => NewGame(hasSave));
        MenuButton(panel, "CoopButton", Loc.T("menu.main.coop"), MenuButtonKind.Plain, () => HostOrJoin());
        MenuButton(panel, "SettingsButton", Loc.T("menu.settings"), MenuButtonKind.Plain, () => OpenSettings());
        MenuButton(panel, "QuitButton", Loc.T("menu.quit"), MenuButtonKind.Dim, () => Quit());

        // Settings: the GameSettings store (volumes, shake, damage numbers) in the menu-kit rows.
        var sp = HudChrome.MenuPanel(root.transform, "SettingsPanel", new Vector2(760f, 560f));
        settingsPanel = sp.gameObject;
        HudChrome.Column(settingsPanel, 0, 0, 0, 0, 0f);
        HudChrome.MenuHeader(sp, Loc.T("menu.settings.title"), () => CloseSettings(), crest: DiabloMenuArt.MenuArtSprite("SettingsCog"));
        var body = new GameObject("SettingsBody", typeof(RectTransform));
        body.transform.SetParent(sp, false);
        DiabloUIFactory.SetLayout(body, prefH: 560f - 64f - 73f, flexW: 1f);
        HudChrome.Column(body, 28, 28, 14, 14, 0f);
        var s = GameSettings.Current;
        SliderRow(body.transform, "Master", Loc.T("settings.master"), s.master, v => { GameSettings.Current.master = v; GameSettings.Current.Apply(); });
        SliderRow(body.transform, "Music", Loc.T("settings.music"), s.music, v => { GameSettings.Current.music = v; GameSettings.Current.Apply(); });
        SliderRow(body.transform, "Sfx", Loc.T("settings.sfx"), s.sfx, v => { GameSettings.Current.sfx = v; GameSettings.Current.Apply(); });
        SliderRow(body.transform, "Voice", Loc.T("settings.voice"), s.voice, v => { GameSettings.Current.voice = v; GameSettings.Current.Apply(); });
        SwitchRow(body.transform, "Shake", Loc.T("settings.shake"), s.shake, v => { GameSettings.Current.shake = v; GameSettings.Current.Apply(); });
        SwitchRow(body.transform, "DamageNumbers", Loc.T("settings.dmgnums.label"), s.damageNumbers, v => { GameSettings.Current.damageNumbers = v; GameSettings.Current.Apply(); });
        HudChrome.Line(sp, "FooterLine", null, 0f);
        var footer = HudChrome.Row(sp, "SettingsFooter", 72f, 12f);
        footer.padding = new RectOffset(24, 24, 0, 0);
        footer.childAlignment = TextAnchor.MiddleRight;
        var done = HudChrome.MenuButton(footer.transform, "BackButton", Loc.T("settings.done"), MenuButtonKind.Primary, () => CloseSettings(), 16, 48f);
        DiabloUIFactory.SetLayout(done.gameObject, prefH: 48f, prefW: 150f);
        settingsPanel.SetActive(false);
        canvas.enabled = false;
    }

    static void MenuButton(Transform parent, string name, string text, MenuButtonKind kind, UnityEngine.Events.UnityAction onClick)
    {
        var b = HudChrome.MenuButton(parent, name, text, kind, onClick, 18, 52f);
        DiabloUIFactory.SetLayout(b.gameObject, prefH: 52f, flexW: 1f);
    }

    static void SliderRow(Transform parent, string id, string label, float value, System.Action<float> onChange)
    {
        HudChrome.SettingRow(parent, "Slider_" + id, label, out var c);
        var slider = HudChrome.MenuSlider(c, id, value, onChange, out _);
        DiabloUIFactory.SetLayout(slider.transform.parent.gameObject, prefH: 44f, flexW: 1f);
    }

    static void SwitchRow(Transform parent, string id, string label, bool value, System.Action<bool> onChange)
    {
        HudChrome.SettingRow(parent, "Toggle_" + id, label, out var c);
        HudChrome.Spacer(c).GetComponent<LayoutElement>().flexibleWidth = 1f;
        HudChrome.Switch(c, "Switch", value, onChange);
    }

    public static void ResetForTests()
    {
        CurrentState = State.Title;
        LastAction = "";
    }
}
