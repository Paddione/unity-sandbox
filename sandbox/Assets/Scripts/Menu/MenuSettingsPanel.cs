using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Settings window of the menu redesign (artboard "Einstellungen"): 760×740,
/// four tabs (Ton, Anzeige, Spielgefühl, Beute) with real switches, chips and
/// sliders instead of one long button list. Edits <see cref="DiabloSettings"/>
/// and saves on every change. Shared by the start screen and the pause menu.
/// </summary>
public sealed class MenuSettingsPanel
{
    public static readonly Vector2 Size = new Vector2(760f, 740f);
    public const int TabCount = 4;
    public static readonly string[] TabKeys = { "settings.tab.audio", "settings.tab.display", "settings.tab.feel", "settings.tab.loot" };

    public GameObject Root { get; private set; }
    public int ActiveTab { get; private set; }
    readonly Button[] tabs = new Button[TabCount];
    readonly GameObject[] pages = new GameObject[TabCount];

    /// <summary>Tab page root (test seam).</summary>
    public GameObject Page(int i) => pages[Mathf.Clamp(i, 0, TabCount - 1)];

    /// <summary>
    /// Build the (inactive) window under <paramref name="canvas"/>. Refresh actions
    /// land in <paramref name="refreshes"/>; <paramref name="onStartNewRun"/> adds the
    /// "Neuer Lauf" block to the Spielgefühl tab.
    /// </summary>
    public static MenuSettingsPanel Build(Transform canvas, string name, List<UnityEngine.Events.UnityAction> refreshes,
        UnityEngine.Events.UnityAction onBack, System.Action<string> onStartNewRun = null)
    {
        var p = new MenuSettingsPanel();
        var root = HudChrome.MenuPanel(canvas, name, Size);
        p.Root = root.gameObject;
        HudChrome.Column(p.Root, 0, 0, 0, 0, 0f);
        HudChrome.MenuHeader(root, Loc.T("menu.settings.title"), onBack, crest: DiabloMenuArt.MenuArtSprite("SettingsCog"));

        // Tab strip (52 px, bronze line below).
        var strip = HudChrome.Row(root, "Tabs", 52f, 4f);
        strip.padding = new RectOffset(16, 16, 0, 0);
        strip.childControlHeight = true;
        strip.childForceExpandHeight = true;
        for (int i = 0; i < TabCount; i++)
        {
            int idx = i;
            var b = HudChrome.MenuButton(strip.transform, "Tab" + i, Loc.T(TabKeys[i]), MenuButtonKind.Plain, () =>
            {
                DiabloAudio.PlayUIClick();
                p.ShowTab(idx);
            });
            var t = b.transform.Find("Label").GetComponent<Text>();
            DiabloUIFactory.SetLayout(b.gameObject, prefH: 52f, prefW: t.preferredWidth + 44f);
            var underline = HudChrome.Img(b.transform, "Underline", null, DiabloPalette.TrimGold);
            underline.rectTransform.anchorMin = Vector2.zero;
            underline.rectTransform.anchorMax = new Vector2(1f, 0f);
            underline.rectTransform.pivot = new Vector2(0.5f, 0f);
            underline.rectTransform.sizeDelta = new Vector2(0f, 3f);
            p.tabs[i] = b;
        }
        HudChrome.Line(root, "TabsLine", null, 0f);

        var body = new GameObject("Pages", typeof(RectTransform));
        body.transform.SetParent(root, false);
        DiabloUIFactory.SetLayout(body, prefH: Size.y - HudChrome.MenuHeaderHeight - 53f - 73f, flexW: 1f);
        for (int i = 0; i < TabCount; i++)
        {
            var page = new GameObject("Page_" + TabKeys[i].Substring("settings.tab.".Length), typeof(RectTransform));
            page.transform.SetParent(body.transform, false);
            HudChrome.Stretch((RectTransform)page.transform, 0f);
            HudChrome.Column(page, 28, 28, 14, 14, 0f);
            p.pages[i] = page;
        }

        BuildAudio(p.pages[0].transform, refreshes);
        BuildDisplay(p.pages[1].transform, refreshes);
        BuildFeel(p.pages[2].transform, refreshes, onStartNewRun);
        BuildLoot(p.pages[3].transform, refreshes);

        HudChrome.Line(root, "FooterLine", null, 0f);
        var footer = HudChrome.Row(root, "SettingsFooter", 72f, 12f);
        footer.padding = new RectOffset(24, 24, 0, 0);
        var reset = HudChrome.MenuButton(footer.transform, "ResetButton", Loc.T("settings.reset"), MenuButtonKind.Dim, () =>
        {
            DiabloAudio.PlayUIClick();
            DiabloSettings.ResetDefaults();
            foreach (var r in refreshes) r?.Invoke();
        }, 15);
        DiabloUIFactory.SetLayout(reset.gameObject, prefH: 44f, prefW: 170f);
        HudChrome.Spacer(footer.transform).GetComponent<LayoutElement>().flexibleWidth = 1f;
        var done = HudChrome.MenuButton(footer.transform, "CloseButton", Loc.T("settings.done"), MenuButtonKind.Primary, onBack, 16, 48f);
        DiabloUIFactory.SetLayout(done.gameObject, prefH: 48f, prefW: 150f);

        refreshes.Add(() => p.ShowTab(p.ActiveTab));
        p.ShowTab(0);
        foreach (var r in refreshes) r?.Invoke();
        p.Root.SetActive(false);
        return p;
    }

    public void ShowTab(int index)
    {
        ActiveTab = Mathf.Clamp(index, 0, TabCount - 1);
        for (int i = 0; i < TabCount; i++)
        {
            bool on = i == ActiveTab;
            if (pages[i] != null) pages[i].SetActive(on);
            var b = tabs[i];
            if (b == null) continue;
            var img = b.GetComponent<Image>();
            img.color = on ? DiabloPalette.MenuChipActive : new Color(0f, 0f, 0f, 0f);
            b.GetComponent<Outline>().effectColor = new Color(0f, 0f, 0f, 0f);
            var t = b.transform.Find("Label").GetComponent<Text>();
            t.color = on ? DiabloPalette.Parchment : DiabloPalette.ParchmentDim;
            t.fontStyle = on ? FontStyle.Bold : FontStyle.Normal;
            b.transform.Find("Underline").gameObject.SetActive(on);
        }
    }

    static void Save() { DiabloSettings.Save(); DiabloSettings.Apply(); }

    static void BuildAudio(Transform page, List<UnityEngine.Events.UnityAction> refreshes)
    {
        var sliders = new List<(Slider s, Text t, System.Func<float> get)>
        {
            Vol(page, "Master", "settings.master", () => DiabloSettings.MasterVol, v => DiabloSettings.MasterVol = v),
            Vol(page, "Music", "settings.music", () => DiabloSettings.MusicVol, v => DiabloSettings.MusicVol = v),
            Vol(page, "Sfx", "settings.sfx", () => DiabloSettings.SFXVol, v => DiabloSettings.SFXVol = v),
            Vol(page, "UI", "settings.ui", () => DiabloSettings.UIVol, v => DiabloSettings.UIVol = v),
            Vol(page, "Voice", "settings.voice", () => DiabloSettings.VoiceVol, v => DiabloSettings.VoiceVol = v),
        };
        refreshes.Add(() =>
        {
            foreach (var (s, t, get) in sliders)
            {
                s.SetValueWithoutNotify(get());
                t.text = HudChrome.Percent(get());
            }
        });
    }

    static (Slider, Text, System.Func<float>) Vol(Transform page, string id, string key, System.Func<float> get, System.Action<float> set)
    {
        HudChrome.SettingRow(page, id + "Row", Loc.T(key), out var c);
        var s = HudChrome.MenuSlider(c, id, get(), v => { set(v); Save(); }, out var pct);
        DiabloUIFactory.SetLayout(s.transform.parent.gameObject, prefH: 44f, flexW: 1f);
        return (s, pct, get);
    }

    static void BuildDisplay(Transform page, List<UnityEngine.Events.UnityAction> refreshes)
    {
        HudChrome.SettingRow(page, "QualityRow", Loc.T("settings.quality.label"), out var qc);
        string[] qNames = { Loc.T("settings.quality.low"), Loc.T("settings.quality.med"), Loc.T("settings.quality.high") };
        var q = new Button[3];
        for (int i = 0; i < 3; i++)
        {
            int level = i;
            q[i] = HudChrome.Chip(qc, "Quality" + i, qNames[i], false, () =>
            {
                DiabloAudio.PlayUIClick();
                DiabloSettings.QualityLevel = level;
                Save();
                Refresh(refreshes);
            });
        }

        HudChrome.SettingRow(page, "ResolutionRow", Loc.T("settings.resolution"), out var rc);
        var res = HudChrome.Chip(rc, "ResolutionButton", DiabloSettings.ResolutionLabel, true, () =>
        {
            DiabloAudio.PlayUIClick();
            DiabloSettings.CycleResolution();
            Save();
            Refresh(refreshes);
        }, 160f);

        HudChrome.SettingRow(page, "ScreenRow", Loc.T("settings.display"), out var sc);
        var full = HudChrome.Chip(sc, "FullscreenButton", Loc.T("settings.fullscreen"), false, () =>
        {
            DiabloAudio.PlayUIClick();
            DiabloSettings.Fullscreen = true;
            Save();
            Refresh(refreshes);
        });
        var win = HudChrome.Chip(sc, "WindowButton", Loc.T("settings.screen.window"), false, () =>
        {
            DiabloAudio.PlayUIClick();
            DiabloSettings.Fullscreen = false;
            Save();
            Refresh(refreshes);
        });

        var vsync = SwitchRow(page, "VSyncRow", "settings.vsync", null, v => { DiabloSettings.VSync = v; Save(); });
        var fps = SwitchRow(page, "FpsRow", "settings.fps", "settings.fps.hint", v => { DiabloSettings.ShowFPS = v; Save(); });

        refreshes.Add(() =>
        {
            for (int i = 0; i < 3; i++) HudChrome.StyleChip(q[i], DiabloSettings.QualityLevel == i);
            res.transform.Find("Label").GetComponent<Text>().text = DiabloSettings.ResolutionLabel;
            HudChrome.StyleChip(full, DiabloSettings.Fullscreen);
            HudChrome.StyleChip(win, !DiabloSettings.Fullscreen);
            vsync.Set(DiabloSettings.VSync);
            fps.Set(DiabloSettings.ShowFPS);
        });
    }

    static void BuildFeel(Transform page, List<UnityEngine.Events.UnityAction> refreshes, System.Action<string> onStartNewRun)
    {
        var shake = SwitchRow(page, "ShakeRow", "settings.shake", "settings.shake.hint", v => { DiabloSettings.ScreenShake = v; Save(); });
        var hit = SwitchRow(page, "HitStopRow", "settings.hitstop", "settings.hitstop.hint", v => { DiabloSettings.HitStop = v; Save(); });
        var dmg = SwitchRow(page, "DamageNumbersRow", "settings.dmgnums.label", "settings.dmgnums.hint", v => { DiabloSettings.ShowDamageNumbers = v; Save(); });

        Text diffText = null;
        Button kindled = null;
        if (onStartNewRun != null)
        {
            HudChrome.Spacer(page, 18f);
            HudChrome.Hint(page, "NewRunLabel", Loc.T("settings.newrun.title"), 14);
            diffText = HudChrome.Hint(page, "DiffStatus", DiabloInventoryUI.DifficultyText(), 14);
            diffText.color = DiabloPalette.TrimGold;
            var row = HudChrome.Row(page, "RunDiffRow", 44f, 10f);
            var normal = HudChrome.MenuButton(row.transform, "NewRunNormalButton", Loc.T("settings.newrun.normal"), MenuButtonKind.Plain,
                () => onStartNewRun(RunProfile.Normal), 15);
            DiabloUIFactory.SetLayout(normal.gameObject, prefH: 44f, prefW: 220f);
            kindled = HudChrome.MenuButton(row.transform, "NewRunKindledButton", Loc.T("settings.newrun.kindled"), MenuButtonKind.Danger,
                () => onStartNewRun(RunProfile.Kindled), 15);
            DiabloUIFactory.SetLayout(kindled.gameObject, prefH: 44f, prefW: 240f);
        }

        refreshes.Add(() =>
        {
            shake.Set(DiabloSettings.ScreenShake);
            hit.Set(DiabloSettings.HitStop);
            dmg.Set(DiabloSettings.ShowDamageNumbers);
            if (diffText != null) diffText.text = DiabloInventoryUI.DifficultyText();
            if (kindled != null) kindled.interactable = RunProfile.DifficultyUnlocked;
        });
    }

    static void BuildLoot(Transform page, List<UnityEngine.Events.UnityAction> refreshes)
    {
        var labels = SwitchRow(page, "LootLabelsRow", "settings.loot.labels", "settings.loot.labels.hint", v => { DiabloSettings.LootLabelsAlways = v; DiabloSettings.Save(); });
        labels.button.gameObject.name = "LootLabelsButton";

        HudChrome.SettingRow(page, "LootFilterRow", Loc.T("settings.loot.filter"), out var fc);
        var all = HudChrome.Chip(fc, "LootFilterAll", Loc.T("settings.loot.filter.all"), false, () =>
        {
            DiabloAudio.PlayUIClick();
            DiabloSettings.LootFilterUniqueOnly = false;
            DiabloSettings.Save();
            Refresh(refreshes);
        });
        var unique = HudChrome.Chip(fc, "LootFilterButton", Loc.T("settings.loot.filter.unique"), false, () =>
        {
            DiabloAudio.PlayUIClick();
            DiabloSettings.LootFilterUniqueOnly = true;
            DiabloSettings.Save();
            Refresh(refreshes);
        });

        var gate = SwitchRow(page, "LootGateRow", "settings.loot.gate", "settings.loot.gate.hint", v => { DiabloSettings.LootRequiresKey = v; DiabloSettings.Save(); });
        gate.button.gameObject.name = "LootKeyGateButton";

        HudChrome.SettingRow(page, "LootKeyRow", Loc.T("settings.loot.key"), out var kc);
        var hint = HudChrome.Body(kc, "Hint", Loc.T("settings.loot.key.hint"), 14, DiabloPalette.ParchmentDim);
        DiabloUIFactory.SetLayout(hint.gameObject, prefH: 44f, flexW: 1f);
        var key = HudChrome.MenuButton(kc, "LootKeyButton", "", MenuButtonKind.Gold, () =>
        {
            DiabloAudio.PlayUIClick();
            LootClick.CapturingKey = !LootClick.CapturingKey;
        }, 16);
        DiabloUIFactory.SetLayout(key.gameObject, prefH: 44f, prefW: 150f);
        var bind = key.gameObject.AddComponent<LootKeyBindButton>();
        bind.button = key;
        bind.restyle = StyleKey;

        refreshes.Add(() =>
        {
            labels.Set(DiabloSettings.LootLabelsAlways);
            HudChrome.StyleChip(all, !DiabloSettings.LootFilterUniqueOnly);
            HudChrome.StyleChip(unique, DiabloSettings.LootFilterUniqueOnly);
            gate.Set(DiabloSettings.LootRequiresKey);
            StyleKey(key);
        });
    }

    /// <summary>Key button text: the bound key, or the capture prompt while armed.</summary>
    static void StyleKey(Button b)
    {
        if (b == null) return;
        var t = b.transform.Find("Label")?.GetComponent<Text>();
        if (t != null) t.text = LootClick.CapturingKey ? Loc.T("settings.loot.key.capture") : LootClick.KeyName(DiabloSettings.LootKey);
    }

    /// <summary>Switch row: label, dim hint (optional), switch with AN/AUS.</summary>
    static MenuSwitch SwitchRow(Transform page, string id, string labelKey, string hintKey, System.Action<bool> onChange)
    {
        HudChrome.SettingRow(page, id, Loc.T(labelKey), out var c);
        var hint = HudChrome.Body(c, "Hint", hintKey != null ? Loc.T(hintKey) : "", 14, DiabloPalette.ParchmentDim);
        DiabloUIFactory.SetLayout(hint.gameObject, prefH: 44f, flexW: 1f);
        return HudChrome.Switch(c, "Switch", false, onChange);
    }

    static void Refresh(List<UnityEngine.Events.UnityAction> refreshes)
    {
        foreach (var r in refreshes) r?.Invoke();
    }
}
