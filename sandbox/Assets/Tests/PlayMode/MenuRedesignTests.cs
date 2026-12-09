using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

/// <summary>
/// sloplike-ui-menues: the redesigned menus use the shared menu kit (Cinzel and
/// Alegreya, 44 px targets), the settings window has four tabs with real
/// switches, and a class card selects before the red button starts.
/// </summary>
public class MenuRedesignTests
{
    readonly List<GameObject> spawned = new List<GameObject>();
    bool shake, labels;

    GameObject Track(GameObject go) { spawned.Add(go); return go; }

    [SetUp]
    public void Setup()
    {
        RunProfile.Reset();
        shake = DiabloSettings.ScreenShake;
        labels = DiabloSettings.LootLabelsAlways;
    }

    [TearDown]
    public void TearDown()
    {
        foreach (var go in spawned) if (go != null) Object.Destroy(go);
        spawned.Clear();
        var join = JoinPanel.Find();
        if (join != null) Object.Destroy(join.gameObject);
        DiabloSettings.ScreenShake = shake;
        DiabloSettings.LootLabelsAlways = labels;
        DiabloSettings.Save();
        DiabloClickController.ExternalDrive = false;
        Time.timeScale = 1f;
        RunProfile.Reset();
    }

    /// <summary>Every visible text of a menu root uses the menu fonts, never the builtin LegacyRuntime.</summary>
    static void AssertMenuFonts(GameObject root)
    {
        var allowed = new HashSet<Font> { DiabloUIFactory.DisplayFont, DiabloUIFactory.BodyFont };
        foreach (var t in root.GetComponentsInChildren<Text>(true))
            Assert.IsTrue(allowed.Contains(t.font), $"{root.name}: '{t.name}' uses {(t.font != null ? t.font.name : "no font")}");
    }

    /// <summary>Buttons of a menu root are at least 44 px high (touch/mouse target).</summary>
    static void AssertTargets(GameObject root)
    {
        foreach (var b in root.GetComponentsInChildren<Button>(true))
        {
            var le = b.GetComponent<LayoutElement>();
            float h = le != null && le.preferredHeight > 0f ? le.preferredHeight : ((RectTransform)b.transform).rect.height;
            Assert.GreaterOrEqual(h, 44f, $"{root.name}: button '{b.name}' is {h} px high");
        }
    }

    [UnityTest]
    public IEnumerator AllMenus_UseMenuFontsAndLargeTargets()
    {
        var cls = Track(new GameObject("ClassSelect")).AddComponent<ClassSelectUI>();
        cls.SetOpen(true);
        var pause = Track(new GameObject("PauseMenu")).AddComponent<PauseMenuUI>();
        pause.SetOpen(true);
        var main = Track(new GameObject("MainMenu")).AddComponent<MainMenu>();
        main.Open();
        var legacyPause = Track(new GameObject("LegacyPause")).AddComponent<PauseMenu>();
        legacyPause.SetOpen(true);
        var join = JoinPanel.Open();
        yield return null;

        foreach (var root in new[] { cls.gameObject, pause.gameObject, main.gameObject, legacyPause.gameObject, join.gameObject })
        {
            AssertMenuFonts(root);
            AssertTargets(root);
        }
        pause.SetOpen(false);
        legacyPause.SetOpen(false);
        main.CloseToGame();
        cls.SetOpen(false);
        yield return null;
    }

    [UnityTest]
    public IEnumerator Settings_FourTabsShowOnePageAndSwitchesWriteSettings()
    {
        var cls = Track(new GameObject("ClassSelect")).AddComponent<ClassSelectUI>();
        cls.SetOpen(true);
        cls.ShowSettings(true);
        yield return null;
        var panel = cls.transform.Find("ClassSelectCanvas/StartupSettingsPanel");
        Assert.IsNotNull(panel);
        Assert.AreEqual(new Vector2(760f, 740f), ((RectTransform)panel).sizeDelta, "panel widened from 560 to 760 px");

        var pages = panel.Find("Pages");
        Assert.AreEqual(MenuSettingsPanel.TabCount, pages.childCount);
        Assert.IsTrue(pages.GetChild(0).gameObject.activeSelf, "Ton is the first tab");
        for (int i = 1; i < pages.childCount; i++) Assert.IsFalse(pages.GetChild(i).gameObject.activeSelf);

        panel.Find("Tabs/Tab2").GetComponent<Button>().onClick.Invoke();
        Assert.IsTrue(pages.GetChild(2).gameObject.activeSelf, "Spielgefühl tab shows its page");
        Assert.IsFalse(pages.GetChild(0).gameObject.activeSelf);

        var shakeSwitch = pages.GetChild(2).Find("ShakeRow/Control/Switch").GetComponent<MenuSwitch>();
        bool before = DiabloSettings.ScreenShake;
        Assert.AreEqual(before, shakeSwitch.IsOn, "switch mirrors the setting");
        shakeSwitch.button.onClick.Invoke();
        Assert.AreEqual(!before, DiabloSettings.ScreenShake, "switch writes the setting");
        Assert.AreEqual(!before, shakeSwitch.IsOn);

        panel.Find("Tabs/Tab3").GetComponent<Button>().onClick.Invoke();
        var lootLabels = pages.GetChild(3).GetComponentInChildren<MenuSwitch>(true);
        Assert.AreEqual("LootLabelsButton", lootLabels.button.name, "loot label switch keeps its object name");
        Assert.IsNotNull(pages.GetChild(3).Find("LootKeyRow/Control/LootKeyButton"));

        panel.Find("SettingsFooter/CloseButton").GetComponent<Button>().onClick.Invoke();
        Assert.IsFalse(panel.gameObject.activeSelf, "Fertig closes the window");
        cls.SetOpen(false);
        yield return null;
    }

    [UnityTest]
    public IEnumerator ClassCard_SelectsAndRedButtonStartsTheSelectedClass()
    {
        var cls = Track(new GameObject("ClassSelect")).AddComponent<ClassSelectUI>();
        cls.SetOpen(true);
        yield return null;
        var main = cls.transform.Find("ClassSelectCanvas/MainContainer");
        var card = main.Find($"CardsRow/Card_{ClassCatalog.HeroId}").GetComponent<Button>();
        card.onClick.Invoke();
        Assert.AreEqual(ClassCatalog.HeroId, cls.SelectedClass);
        Assert.IsFalse(cls.CustomizeVisible, "a card click only selects");

        var start = main.Find("StartSelectedButton");
        Assert.IsNotNull(start);
        StringAssert.Contains(ClassCatalog.Hero.displayName.ToUpperInvariant(), start.Find("Label").GetComponent<Text>().text);
        Assert.AreEqual(ClassSelectUI.CardSkillCount, main.Find($"CardsRow/Card_{ClassCatalog.HeroId}/Info/Skills").childCount,
            "three combat skills per card");

        start.GetComponent<Button>().onClick.Invoke();
        Assert.IsTrue(cls.CustomizeVisible || cls.ConfirmVisible, "the red button begins the selected class");
        cls.CancelNew();
        cls.CancelCustomize();
        cls.SetOpen(false);
        yield return null;
    }

    [UnityTest]
    public IEnumerator Customize_ChipsAndSwatchesSetTheDraft()
    {
        var cls = Track(new GameObject("ClassSelect")).AddComponent<ClassSelectUI>();
        cls.SetOpen(true);
        cls.OpenCustomize(ClassCatalog.HeroId);
        yield return null;
        var panel = cls.transform.Find("ClassSelectCanvas/HeroCustomizePanel/CustomizeBody/CustomizeChoices");
        Assert.AreEqual(HeroAppearance.HairStyleCount, panel.Find("HairRow").childCount, "one chip per hairstyle");
        Assert.AreEqual(HeroAppearance.HairColorCount, panel.Find("HairColorRow").childCount, "ten hair colour swatches");

        panel.Find("HairRow/Option3").GetComponent<Button>().onClick.Invoke();
        Assert.AreEqual(3, cls.DraftProfile.hairStyle);
        panel.Find("BuildRow/Option2").GetComponent<Button>().onClick.Invoke();
        Assert.AreEqual(2, cls.DraftProfile.build);
        panel.Find("HairColorRow/HairColor6").GetComponent<Button>().onClick.Invoke();
        Assert.AreEqual(6, cls.DraftProfile.hairColor);
        StringAssert.Contains(Loc.T("menu.create.haircolor.6"), panel.Find("HairColorLabel").GetComponent<Text>().text);
        Assert.AreEqual(DiabloPalette.GoldCoin, panel.Find("HairRow/Option3/Label").GetComponent<Text>().color, "chosen chip turns gold");

        cls.CancelCustomize();
        cls.SetOpen(false);
        yield return null;
    }
}
