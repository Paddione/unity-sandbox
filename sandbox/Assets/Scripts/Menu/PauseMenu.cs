using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Pause menu (presentation S4): Esc toggles Time.timeScale=0 + dimmed
/// overlay; Resume / Settings / Menu. Settings edits GameSettings.Current.
/// Menu returns to MainMenu title state. Unscaled UI so it works paused.
/// </summary>
public sealed class PauseMenu : MonoBehaviour
{
    public bool IsOpen { get; private set; }
    public static int Opens;

    Canvas canvas;
    GameObject settingsRow;

    void Update()
    {
        var kb = UnityEngine.InputSystem.Keyboard.current;
        if (kb != null && kb.escapeKey.wasPressedThisFrame)
        {
            if (MainMenu.CurrentState != MainMenu.State.Playing && !IsOpen) return;
            SetOpen(!IsOpen);
        }
    }

    public void SetOpen(bool open)
    {
        if (open && canvas == null) Build();
        IsOpen = open;
        if (canvas != null) canvas.enabled = open;
        Time.timeScale = open ? 0f : 1f;
        DiabloClickController.ExternalDrive = open || MainMenu.CurrentState != MainMenu.State.Playing;
        if (open) Opens++;
    }

    public void Resume() => SetOpen(false);

    public void BackToMenu()
    {
        SetOpen(false);
        Time.timeScale = 1f;
        var menu = Object.FindFirstObjectByType<MainMenu>();
        if (menu == null) menu = new GameObject("MainMenu").AddComponent<MainMenu>();
        menu.Open();
    }

    void Build()
    {
        var root = new GameObject("PauseCanvas");
        root.transform.SetParent(transform, false);
        canvas = DiabloUIFactory.ConfigureOverlayCanvas(root, sortingOrder: 25);
        HudChrome.Scrim(root.transform, "Dim");

        var panel = HudChrome.MenuPanel(root.transform, "PausePanel", new Vector2(460f, 380f));
        HudChrome.Column(panel.gameObject, 0, 0, 0, 0, 0f);
        HudChrome.MenuHeader(panel, Loc.T("menu.pause.title"), () => Resume(), crest: DiabloMenuArt.MenuArtSprite("CrestSloplike"));
        var body = new GameObject("PauseBody", typeof(RectTransform));
        body.transform.SetParent(panel, false);
        DiabloUIFactory.SetLayout(body, prefH: 380f - 64f, flexW: 1f);
        HudChrome.Column(body, 22, 22, 22, 20, 12f);
        var resume = Btn(body.transform, "ResumeButton", Loc.T("menu.pause.resume"), MenuButtonKind.Primary, () => Resume());
        HudChrome.KeyBadge(resume.transform, Loc.T("key.esc"), true);
        Btn(body.transform, "ShakeButton", Loc.T("menu.pause.shake"), MenuButtonKind.Plain, () =>
        {
            GameSettings.Current.shake = !GameSettings.Current.shake;
            GameSettings.Current.Apply();
            GameSettings.Save();
        });
        HudChrome.Line(body.transform);
        Btn(body.transform, "MenuButton", Loc.T("menu.pause.menu"), MenuButtonKind.Plain, () => BackToMenu());
        canvas.enabled = false;
    }

    static Button Btn(Transform parent, string name, string text, MenuButtonKind kind, UnityEngine.Events.UnityAction onClick)
    {
        var b = HudChrome.MenuButton(parent, name, text, kind, onClick, kind == MenuButtonKind.Primary ? 17 : 16, 50f);
        DiabloUIFactory.SetLayout(b.gameObject, prefH: 50f, flexW: 1f);
        HudChrome.AlignLeft(b);
        return b;
    }
}
