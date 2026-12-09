using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Co-op window (coop-session S1): host on a port or join "ip[:port]" without
/// restarting the game. Opened from the class select ("Co-op: host / join") or
/// with F7. Uses <see cref="MultiplayerAutoStarter.Restart"/>, so the same
/// rules as <c>-host</c>/<c>-join</c> apply (<see cref="JoinArgs"/>). HD
/// scaler convention: 1920×1080 reference, match 0.5.
/// </summary>
public sealed class JoinPanel : MonoBehaviour
{
    public const string ObjectName = "JoinPanel";

    public InputField AddressField { get; private set; }
    /// <summary>Relay join code field (S6).</summary>
    public InputField CodeField { get; private set; }
    public Text Status { get; private set; }
    public bool IsOpen => canvas != null && canvas.enabled;

    Canvas canvas;
    float nextStatus;

    /// <summary>Open (and build on first use) the co-op window.</summary>
    public static JoinPanel Open()
    {
        var panel = Find();
        if (panel == null) panel = new GameObject(ObjectName).AddComponent<JoinPanel>();
        panel.SetOpen(true);
        return panel;
    }

    public static JoinPanel Find()
    {
        var go = GameObject.Find(ObjectName);
        return go != null ? go.GetComponent<JoinPanel>() : null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    internal static void Boot()
    {
        // Hotkey host for F7; inert for automation runs.
        var args = System.Environment.GetCommandLineArgs();
        if (AutomationArgs.IsDriven(args) || AutomationArgs.Any(args, AutomationArgs.BatchMode)) return;
        if (Object.FindFirstObjectByType<MultiplayerAutoStarter>() == null) return;
        var panel = new GameObject(ObjectName).AddComponent<JoinPanel>();
        panel.SetOpen(false);
    }

    public void SetOpen(bool open)
    {
        if (open && canvas == null) Build();
        if (canvas != null) canvas.enabled = open;
        if (open) RefreshStatus();
    }

    /// <summary>Host on the port typed in the field (address part ignored).</summary>
    public bool Host()
    {
        JoinArgs.TrySplit(AddressField != null ? AddressField.text : null, out _, out var port, out _);
        return MultiplayerAutoStarter.Restart(new JoinArgs(JoinArgs.NetMode.Host, JoinArgs.DefaultAddress, port));
    }

    /// <summary>Join the "ip[:port]" typed in the field.</summary>
    public bool Join()
    {
        JoinArgs.TrySplit(AddressField != null ? AddressField.text : null, out var host, out var port, out var warning);
        if (warning != null) Debug.LogWarning($"[Net] {warning}");
        return MultiplayerAutoStarter.Restart(new JoinArgs(JoinArgs.NetMode.Client, host, port));
    }

    /// <summary>Host a relay session (join code appears in the status line).</summary>
    public bool HostRelay()
    {
        return MultiplayerAutoStarter.Restart(new JoinArgs(JoinArgs.NetMode.Host,
            JoinArgs.DefaultAddress, JoinArgs.DefaultPort, relayHost: true));
    }

    /// <summary>Find and join the published Sloplike server (no code, no address).</summary>
    public static bool JoinServer() =>
        MultiplayerAutoStarter.Restart(new JoinArgs(JoinArgs.NetMode.Client,
            JoinArgs.DefaultAddress, JoinArgs.DefaultPort, joinServer: true));

    /// <summary>Join the relay code typed in the code field.</summary>
    public bool JoinByCode()
    {
        string code = CodeField != null ? CodeField.text : null;
        return MultiplayerAutoStarter.Restart(new JoinArgs(JoinArgs.NetMode.Client,
            JoinArgs.DefaultAddress, JoinArgs.DefaultPort, joinCode: code));
    }

    void Update()
    {
        var kb = UnityEngine.InputSystem.Keyboard.current;
        if (kb != null && kb.f7Key.wasPressedThisFrame) SetOpen(!IsOpen);
        if (IsOpen && Time.unscaledTime >= nextStatus) RefreshStatus();
    }

    void RefreshStatus()
    {
        nextStatus = Time.unscaledTime + 0.5f;
        if (Status != null) Status.text = StatusText(NetworkManager.Singleton, MultiplayerAutoStarter.Current);
    }

    /// <summary>One-line session state for the window.</summary>
    public static string StatusText(NetworkManager nm, JoinArgs current)
    {
        if (nm == null) return Loc.T("join.status.offline");
        if (nm.ShutdownInProgress) return Loc.T("join.status.leaving");
        if (current.JoinServer && !nm.IsListening)
            return MultiplayerAutoStarter.ServerJoinError != null
                ? Loc.F("join.status.servererror", MultiplayerAutoStarter.ServerJoinError) : Loc.T("join.status.searching");
        if (current.JoinServer && nm.IsConnectedClient) return Loc.T("join.status.serverconnected");
        if (MultiplayerAutoStarter.ServerJoinError != null && nm.IsHost && nm.ConnectedClientsIds.Count <= 1)
            return Loc.F("join.status.serverdown", MultiplayerAutoStarter.ServerJoinError);
        if (!nm.IsListening)
            return current.JoinCode != null ? Loc.F("join.status.relayconnecting", current.JoinCode)
                : current.RelayHost ? Loc.T("join.status.relaycreating")
                : Loc.T("join.status.notconnected");
        if (nm.IsHost)
        {
            int others = Mathf.Max(0, nm.ConnectedClientsIds.Count - 1);
            if (current.RelayHost && RelayJoin.LastJoinCode != null)
                return others == 0
                    ? Loc.F("join.status.relaywaiting", RelayJoin.LastJoinCode)
                    : Loc.F("join.status.relayjoined", RelayJoin.LastJoinCode, others);
            return others == 0
                ? Loc.F("join.status.hostwaiting", current.Port)
                : Loc.F("join.status.hostjoined", current.Port, others);
        }
        if (nm.IsConnectedClient)
            return current.JoinCode != null ? Loc.F("join.status.joinedrelay", current.JoinCode)
                : Loc.F("join.status.joined", current.Address, current.Port);
        return Loc.F("join.status.connecting", current.Address, current.Port);
    }

    /// <summary>Artboard "Koop": 800×580, one-click server on top, Direct and Relay side by side, status line.</summary>
    public static readonly Vector2 PanelSize = new Vector2(800f, 580f);

    void Build()
    {
        var canvasGo = new GameObject("JoinCanvas");
        canvasGo.transform.SetParent(transform, false);
        canvas = DiabloUIFactory.ConfigureOverlayCanvas(canvasGo, sortingOrder: 30);
        HudChrome.Scrim(canvasGo.transform, "Scrim", new Color(0.020f, 0.016f, 0.031f, 0.6f));

        var panel = HudChrome.MenuPanel(canvasGo.transform, "Panel", PanelSize);
        HudChrome.MenuHeader(panel, Loc.T("menu.coop").ToUpperInvariant(), null, crest: DiabloMenuArt.MenuArtSprite("CrestSloplike"));
        var close = HudChrome.CloseButton(panel, "Button_Close", () => SetOpen(false));
        HudChrome.TopLeft((RectTransform)close.transform, PanelSize.x - 56f, 10f, 44f, 44f);

        // One-click server.
        Box(panel, "ServerBox", 24f, 84f, 752f, 84f);
        Put(HudChrome.Display(panel, "ServerTitle", Loc.T("join.server.title"), 15, DiabloPalette.TrimGold), 40f, 100f, 480f, 22f);
        Put(HudChrome.Body(panel, "ServerHint", Loc.T("join.server.hint"), 15, DiabloPalette.ParchmentDim), 40f, 124f, 480f, 24f);
        Button(panel, "JoinServer", Loc.T("join.btn.server"), MenuButtonKind.Primary, 550f, 100f, 210f, 52f, () => JoinServer());

        // Direct (left) and relay (right).
        const float colY = 184f, colW = 368f, colH = 196f;
        Box(panel, "DirectBox", 24f, colY, colW, colH);
        Put(HudChrome.Display(panel, "DirectTitle", Loc.T("join.direct.title"), 15, DiabloPalette.TrimGold), 40f, colY + 16f, 336f, 22f);
        Put(HudChrome.Body(panel, "DirectHint", Loc.T("join.direct.hint"), 14, DiabloPalette.ParchmentDim), 40f, colY + 44f, 336f, 22f);
        AddressField = HudChrome.MenuField(panel, "AddressField", $"{JoinArgs.PublicServerAddress}:{JoinArgs.DefaultPort}", 64, fontSize: 17);
        AddressField.GetComponent<Image>().color = DiabloPalette.MenuPanel;
        HudChrome.TopLeft((RectTransform)AddressField.transform, 40f, colY + 74f, 336f, 48f);
        Button(panel, "Host", Loc.T("join.btn.host"), MenuButtonKind.Plain, 40f, colY + 134f, 163f, 44f, () => Host());
        Button(panel, "Join", Loc.T("join.btn.join"), MenuButtonKind.Gold, 213f, colY + 134f, 163f, 44f, () => Join());

        const float rx = 24f + colW + 16f;
        Box(panel, "RelayBox", rx, colY, colW, colH);
        Put(HudChrome.Display(panel, "RelayTitle", Loc.T("join.relay.title"), 15, DiabloPalette.TrimGold), rx + 16f, colY + 16f, 336f, 22f);
        Put(HudChrome.Body(panel, "RelayHint", Loc.T("join.codelabel"), 14, DiabloPalette.ParchmentDim), rx + 16f, colY + 44f, 336f, 22f);
        CodeField = HudChrome.MenuField(panel, "CodeField", "", 16, placeholder: Loc.T("join.code.placeholder"), font: DiabloUIFactory.DisplayFont);
        CodeField.GetComponent<Image>().color = DiabloPalette.MenuPanel;
        HudChrome.TopLeft((RectTransform)CodeField.transform, rx + 16f, colY + 74f, 336f, 48f);
        Button(panel, "HostRelay", Loc.T("join.btn.hostrelay"), MenuButtonKind.Plain, rx + 16f, colY + 134f, 163f, 44f, () => HostRelay());
        Button(panel, "JoinByCode", Loc.T("join.btn.joincode"), MenuButtonKind.Gold, rx + 189f, colY + 134f, 163f, 44f, () => JoinByCode());

        Status = HudChrome.StatusRow(panel, "StatusRow", DiabloPalette.TrimGold);
        HudChrome.TopLeft((RectTransform)Status.transform.parent, 24f, PanelSize.y - 68f, 752f, 48f);
    }

    static void Box(Transform panel, string name, float x, float y, float w, float h)
    {
        var box = HudChrome.Inset(panel, name);
        HudChrome.TopLeft(box.rectTransform, x, y, w, h);
    }

    static void Put(Text t, float x, float y, float w, float h) => HudChrome.TopLeft(t.rectTransform, x, y, w, h);

    static void Button(Transform panel, string id, string label, MenuButtonKind kind, float x, float y, float w, float h, UnityEngine.Events.UnityAction onClick)
    {
        var b = HudChrome.MenuButton(panel, "Button_" + id, label, kind, onClick, h > 48f ? 17 : 15, h);
        HudChrome.TopLeft((RectTransform)b.transform, x, y, w, h);
    }
}
