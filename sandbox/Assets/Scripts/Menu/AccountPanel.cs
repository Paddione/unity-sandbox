using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Start-screen account window (sloplike-accounts). S1: the name other
/// players see, with rename. S2: sign in, create an account (a guest keeps
/// its identity) and sign out. Opened from the "Playing as" button in the
/// start screen's title row; lives on the start-screen canvas.
/// </summary>
public sealed class AccountPanel
{
    public GameObject Root { get; private set; }
    public InputField NameField { get; private set; }
    public Text Status { get; private set; }
    public InputField UserField { get; private set; }
    public InputField PassField { get; private set; }
    GameObject signedOutRow, signOutRow;
    bool busy;

    public bool IsOpen => Root != null && Root.activeSelf;

    /// <summary>Build the (hidden) panel under the start-screen canvas.</summary>
    public static readonly Vector2 PanelSize = new Vector2(560f, 680f);

    public static AccountPanel Build(Transform canvas)
    {
        var p = new AccountPanel();
        var panel = HudChrome.MenuPanel(canvas, "AccountPanel", PanelSize);
        p.Root = panel.gameObject;
        HudChrome.Column(p.Root, 0, 0, 0, 0, 0f);
        HudChrome.MenuHeader(panel, Loc.T("account.title"), () => p.SetOpen(false), "CloseAccountButton",
            crest: DiabloMenuArt.MenuArtSprite("CrestSloplike"));

        var body = new GameObject("AccountBody", typeof(RectTransform));
        body.transform.SetParent(panel, false);
        DiabloUIFactory.SetLayout(body, prefH: PanelSize.y - HudChrome.MenuHeaderHeight, flexW: 1f);
        HudChrome.Column(body, 24, 24, 20, 20, 12f);

        // S1: the name other players see.
        HudChrome.SectionLabel(body.transform, "NameSection", Loc.T("account.section.name"));
        HudChrome.Hint(body.transform, "NameHint", Loc.T("account.namehint"));
        p.NameField = HudChrome.MenuField(body.transform, "NameField", PlayerAccount.DisplayName, PlayerNames.MaxLength);
        HudChrome.Hint(body.transform, "NameRule", Loc.F("account.name.rule", PlayerNames.MinLength, PlayerNames.MaxLength), 13, 18f);
        var save = HudChrome.MenuButton(body.transform, "SaveNameButton", Loc.T("account.savename"), MenuButtonKind.Gold, () => p.SaveName());
        DiabloUIFactory.SetLayout(save.gameObject, prefH: 44f, flexW: 1f);

        // S2: account (username + password); a guest's identity carries over on sign-up.
        HudChrome.Line(body.transform, "Divider", null, 6f);
        HudChrome.SectionLabel(body.transform, "AccountSection", Loc.T("account.section.account"));
        HudChrome.Hint(body.transform, "AccountHint", Loc.T("account.accounthint"));
        p.credentials = HudChrome.Row(body.transform, "Credentials", 74f, 12f, expand: true).gameObject;
        p.UserField = LabeledField(p.credentials.transform, "User", Loc.T("account.username"), AccountRules.UserMax, false);
        p.PassField = LabeledField(p.credentials.transform, "Pass", Loc.T("account.password"), AccountRules.PassMax, true);

        p.signedOutRow = HudChrome.Row(body.transform, "SignInButtons", 48f, 12f, expand: true).gameObject;
        var signIn = HudChrome.MenuButton(p.signedOutRow.transform, "SignInButton", Loc.T("account.signin"), MenuButtonKind.Primary, () => p.SignIn(), 16, 48f);
        DiabloUIFactory.SetLayout(signIn.gameObject, prefH: 48f, flexW: 1f);
        var signUp = HudChrome.MenuButton(p.signedOutRow.transform, "SignUpButton", Loc.T("account.signup"), MenuButtonKind.Plain, () => p.SignUp(), 16, 48f);
        DiabloUIFactory.SetLayout(signUp.gameObject, prefH: 48f, flexW: 1f);
        p.signOutRow = HudChrome.Row(body.transform, "SignOutButtons", 48f, 12f, expand: true).gameObject;
        var signOut = HudChrome.MenuButton(p.signOutRow.transform, "SignOutButton", Loc.T("account.signout"), MenuButtonKind.Dim, () => p.SignOut(), 16, 48f);
        DiabloUIFactory.SetLayout(signOut.gameObject, prefH: 48f, flexW: 1f);

        HudChrome.Spacer(body.transform, 0f, 1f);
        p.Status = HudChrome.StatusRow(body.transform, "AccountStatus", DiabloPalette.Shield, 48f, 15);
        PlayerAccount.AccountChanged += p.Refresh;
        p.Root.SetActive(false);
        return p;
    }

    GameObject credentials;

    /// <summary>Small label above a 48 px field (Benutzername / Passwort).</summary>
    static InputField LabeledField(Transform row, string id, string label, int limit, bool password)
    {
        var col = new GameObject(id + "Column", typeof(RectTransform));
        col.transform.SetParent(row, false);
        DiabloUIFactory.SetLayout(col, prefH: 74f, flexW: 1f);
        HudChrome.Column(col, 0, 0, 0, 0, 6f);
        var l = HudChrome.Body(col.transform, "Label", label, 14, DiabloPalette.Parchment);
        DiabloUIFactory.SetLayout(l.gameObject, prefH: 20f, flexW: 1f);
        return HudChrome.MenuField(col.transform, id + "Field", "", limit, password, fontSize: 17);
    }

    public void SetOpen(bool open)
    {
        if (Root == null) return;
        Root.SetActive(open);
        if (!open) return;
        Refresh();
    }

    /// <summary>Re-read identity: name field, status, which buttons fit (guest vs. account).</summary>
    public void Refresh()
    {
        if (Root == null || busy) return;
        NameField.text = PlayerAccount.DisplayName;
        Status.text = StatusLine();
        bool account = PlayerAccount.SignedIn && !PlayerAccount.IsGuest;
        signedOutRow.SetActive(!account);
        credentials.SetActive(!account);
        signOutRow.SetActive(account);
    }

    async void SignIn()
    {
        if (busy) return;
        DiabloAudio.PlayUIClick();
        busy = true;
        Status.text = Loc.T("account.signingin");
        var error = await PlayerAccount.SignInAsync(UserField.text.Trim(), PassField.text);
        busy = false;
        if (Root == null) return;
        PassField.text = "";
        Refresh();
        if (error != null) Status.text = error;
    }

    async void SignUp()
    {
        if (busy) return;
        DiabloAudio.PlayUIClick();
        busy = true;
        Status.text = Loc.T("account.creating");
        var error = await PlayerAccount.SignUpAsync(UserField.text.Trim(), PassField.text);
        busy = false;
        if (Root == null) return;
        if (error == null) PassField.text = "";
        Refresh();
        if (error != null) Status.text = error;
    }

    async void SignOut()
    {
        if (busy) return;
        DiabloAudio.PlayUIClick();
        busy = true;
        Status.text = Loc.T("account.signingout");
        await PlayerAccount.SignOutAsync();
        busy = false;
        if (Root != null) Refresh();
    }

    /// <summary>Who is signed in (pure enough for the panel; offline reads as such).</summary>
    public static string StatusLine()
    {
        if (!PlayerAccount.SignedIn) return Loc.T("account.status.offline");
        return PlayerAccount.IsGuest
            ? Loc.T("account.status.guest")
            : Loc.F("account.status.user", PlayerAccount.Username);
    }

    async void SaveName()
    {
        DiabloAudio.PlayUIClick();
        var wanted = NameField.text;
        if (PlayerNames.Sanitize(wanted) == null)
        {
            Status.text = Loc.F("account.name.rule", PlayerNames.MinLength, PlayerNames.MaxLength);
            return;
        }
        Status.text = Loc.T("account.saving");
        var shown = await PlayerAccount.SetDisplayNameAsync(wanted);
        if (Root == null) return;
        NameField.text = shown ?? PlayerAccount.DisplayName;
        Status.text = shown != null ? Loc.F("account.name.done", shown) : Loc.T("account.name.failed");
    }
}
