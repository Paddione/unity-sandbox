using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>sloplike-ui-story-figur: dialog, ticket log, H13 decision, character sheet and tooltip cards in the menu kit.</summary>
public class StoryFigurPanelTests
{
    GameObject hero;

    [SetUp]
    public void Setup()
    {
        RunProfile.Reset();
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        hero = new GameObject("StoryFigurHero");
    }

    [TearDown]
    public void Teardown()
    {
        var h13 = GameObject.Find(H13ChoiceUI.ObjectName);
        if (h13 != null) Object.DestroyImmediate(h13);
        if (hero != null) Object.DestroyImmediate(hero);
        if (SaveService.HasSave()) SaveService.DeleteSave();
        RunProfile.Reset();
    }

    [Test]
    public void Dialog_ShowsInitialsProgressAndPrimaryAdvance()
    {
        Assert.AreEqual("OV", StoryDialogUI.Initials("Otti \"Ping\" Voss"));
        Assert.AreEqual("M", StoryDialogUI.Initials("Musk"));
        var state = StoryDirector.State;
        state.Refresh(RunProfile.Act);
        var plan = StoryDialogs.Plan(state, StoryIds.Ottilie);
        Assert.IsNotNull(plan.dialog);
        var ui = hero.AddComponent<StoryDialogUI>();
        ui.Show(plan, StoryIds.Ottilie);
        var panel = hero.transform.Find("StoryDialogCanvas/DialogPanel");
        Assert.IsNotNull(panel);
        Assert.AreEqual(DiabloPalette.MenuPanel, panel.GetComponent<Image>().color);
        StringAssert.Contains("1 / ", panel.Find("Progress").GetComponent<Text>().text);
        var advance = panel.Find("AdvanceButton");
        Assert.IsNotNull(advance);
        Assert.GreaterOrEqual(((RectTransform)advance).sizeDelta.y, 44f);
        Assert.AreEqual(DiabloPalette.MenuPrimary, advance.GetComponent<Image>().color);
        Assert.IsNotEmpty(panel.Find("Portrait/Initials").GetComponent<Text>().text);
        ui.SetOpen(false);
    }

    [Test]
    public void Log_ShowsOpenTaskAsCardWithTrackChip_AndDoneSection()
    {
        var state = StoryDirector.State;
        state.Refresh(RunProfile.Act);
        Assert.IsTrue(state.Accept("h1"));
        var ui = hero.AddComponent<StoryQuestUI>();
        ui.SetOpen(true);
        var list = hero.transform.Find("StoryLogCanvas/LogPanel/Scroll/Viewport/LogList");
        Assert.IsNotNull(list, "log list");
        var card = list.Find("Quest_h1");
        Assert.IsNotNull(card, "card for h1");
        var track = card.Find("QuestTrackRow_h1/Track_h1");
        Assert.IsNotNull(track, "track chip");
        bool before = StoryTracking.IsTracked(state, "h1");
        ui.ToggleTrack("h1");
        Assert.AreNotEqual(before, StoryTracking.IsTracked(state, "h1"));
        Assert.IsNotNull(hero.transform.Find("StoryLogCanvas/LogPanel/Footer"), "key footer");
        ui.SetOpen(false);
    }

    [Test]
    public void H13_HasTwoChoiceCardsWithFullHeightButtons_AndNoClose()
    {
        var go = new GameObject(H13ChoiceUI.ObjectName);
        go.AddComponent<H13ChoiceUI>().Build();
        var panel = go.transform.Find("H13Canvas/H13Panel");
        Assert.IsNotNull(panel);
        var shatter = panel.Find("ShatterCard/H13Shatter");
        var hold = panel.Find("HoldCard/H13Hold");
        Assert.IsNotNull(shatter);
        Assert.IsNotNull(hold);
        Assert.GreaterOrEqual(((RectTransform)shatter).sizeDelta.y, 44f);
        Assert.GreaterOrEqual(((RectTransform)hold).sizeDelta.y, 44f);
        foreach (var b in panel.GetComponentsInChildren<Button>())
            Assert.AreNotEqual("CloseIconButton", b.name);
        Object.DestroyImmediate(go);
    }

    [Test]
    public void CharacterSheet_HasAttributeTilesAnd44pxSkillButtons()
    {
        hero.AddComponent<DiabloProgression>();
        hero.AddComponent<DiabloSkills>();
        var ui = hero.AddComponent<DiabloCharacterUI>();
        ui.Refresh();
        var attr = hero.transform.Find("CharacterCanvas/Panel/AttrRow");
        Assert.IsNotNull(attr);
        Assert.AreEqual(3, attr.childCount);
        Assert.IsNotEmpty(attr.Find("RowSTR/ValueLabel").GetComponent<Text>().text);
        var rows = hero.transform.Find("CharacterCanvas/Panel/SkillRowsContainer");
        Assert.Greater(rows.childCount, 0);
        foreach (Transform row in rows)
        {
            var plus = row.Find("Plus");
            Assert.IsNotNull(plus, row.name);
            Assert.GreaterOrEqual(plus.GetComponent<LayoutElement>().preferredHeight, 44f, row.name);
            Assert.GreaterOrEqual(plus.GetComponent<LayoutElement>().preferredWidth, 44f, row.name);
        }
        Assert.IsNotNull(hero.transform.Find("CharacterCanvas/Panel/Footer"));
    }

    [Test]
    public void Tooltips_UseOpaqueCardWithRingInRarityOrGold()
    {
        hero.AddComponent<Equipment>();
        var info = InfoTooltip.For(hero);
        info.Show("Titel", "Meta", "Body");
        var root = hero.transform.Find(InfoTooltip.CanvasName + "/InfoTooltipRoot");
        Assert.AreEqual(DiabloPalette.MenuPanel, root.GetComponent<Image>().color);
        var rings = root.GetComponents<Outline>();
        Assert.AreEqual(2, rings.Length);
        Assert.AreEqual(DiabloPalette.TrimGold.r, rings[1].effectColor.r, 0.01f);
        Assert.IsNotNull(root.Find("Rule"));
        Assert.AreEqual(DiabloUIFactory.DisplayFont, root.Find("Title").GetComponent<Text>().font);

        var item = new ItemInstance { slot = ItemSlot.Armor, rarity = ItemRarity.Rare, baseType = "Breastplate", itemLevel = 5 };
        var tip = ItemTooltip.For(hero);
        ItemTooltip.ShiftOverride = false;
        tip.Show(item, hero.GetComponent<Equipment>());
        ItemTooltip.ShiftOverride = null;
        var card = hero.transform.Find(ItemTooltip.CanvasName + "/TooltipRoot/HoverCard");
        var ring = card.GetComponents<Outline>()[1];
        var rare = DiabloPalette.Rarity(ItemRarity.Rare);
        Assert.AreEqual(rare.r, ring.effectColor.r, 0.01f);
        Assert.AreEqual(rare.g, ring.effectColor.g, 0.01f);
    }
}
