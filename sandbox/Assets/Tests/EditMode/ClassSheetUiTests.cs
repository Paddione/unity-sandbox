using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>second-class S3: class-aware ranks, focus factor and character panel rows.</summary>
public class ClassSheetUiTests
{
    GameObject hero;

    [SetUp]
    public void Setup()
    {
        RunProfile.Reset();
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        hero = new GameObject("SheetHero");
        hero.AddComponent<DiabloProgression>();
        hero.AddComponent<DiabloSkills>();
    }

    [TearDown]
    public void Teardown()
    {
        Object.DestroyImmediate(hero);
        if (SaveService.HasSave()) SaveService.DeleteSave();
        RunProfile.Reset();
    }

    [Test]
    public void Ranks_SaveAllSevenAndKeepTheOtherClass()
    {
        var sheet = new CharacterSheet { fireballRank = 2, cleaveRank = 1, lanternBoltRank = 3, wispsRank = 4, haloRank = 1, veilRank = 2, slamRank = 3, quickRank = 1, flurryRank = 2, mendRank = 4, renewRank = 5 };
        var entries = sheet.ToEntries();
        Assert.AreEqual(12, entries.Count);
        var back = new CharacterSheet();
        back.FromEntries(entries);
        Assert.AreEqual(2, back.fireballRank);
        Assert.AreEqual(1, back.cleaveRank);
        Assert.AreEqual(3, back.GetRank(DiabloSkills.Skill.LanternBolt));
        Assert.AreEqual(4, back.GetRank(DiabloSkills.Skill.Wisps));
        Assert.AreEqual(1, back.GetRank(DiabloSkills.Skill.SearingHalo));
        Assert.AreEqual(2, back.GetRank(DiabloSkills.Skill.VeilStep));
        Assert.AreEqual(3, back.GetRank(DiabloSkills.Skill.SeismicSlam));
        Assert.AreEqual(1, back.GetRank(DiabloSkills.Skill.QuickShot));
        Assert.AreEqual(2, back.GetRank(DiabloSkills.Skill.BladeFlurry));
        Assert.AreEqual(4, back.GetRank(DiabloSkills.Skill.MendingLight));
        Assert.AreEqual(5, back.GetRank(DiabloSkills.Skill.RenewingCircle));
    }

    [Test]
    public void SpendSkill_RaisesEachLanternRankUpToFive()
    {
        var sheet = new CharacterSheet { freeSkillPoints = 10 };
        foreach (var s in ClassCatalog.Lanternbearer.skills) Assert.IsTrue(sheet.SpendSkill(s), s.ToString());
        Assert.AreEqual(4, sheet.freeSkillPoints);
        for (int i = 1; i < CharacterSheet.MaxSkillRank; i++) sheet.SpendSkill(DiabloSkills.Skill.LanternBolt);
        Assert.AreEqual(CharacterSheet.MaxSkillRank, sheet.lanternBoltRank);
        sheet.freeSkillPoints = 1;
        Assert.IsFalse(sheet.SpendSkill(DiabloSkills.Skill.LanternBolt), "capped at 5");
    }

    [Test]
    public void FocusFactor_OnlyScalesTheFocusBonus()
    {
        var sheet = new CharacterSheet { focus = 5, lanternBoltRank = 1 };
        Assert.AreEqual(1.4f, sheet.FocusSkillMultiplier(), 0.0001f);
        Assert.AreEqual(1.4f, sheet.FocusSkillMultiplier(1f), 0.0001f, "Fenwalker unchanged");
        Assert.AreEqual(1.6f, sheet.FocusSkillMultiplier(1.5f), 0.0001f);
        Assert.AreEqual(1.2f * 1.6f, sheet.SkillMultiplier(DiabloSkills.Skill.LanternBolt, 0, 1.5f), 0.0001f);
    }

    [Test]
    public void LanternRanks_SurviveTheSaveRoundtrip()
    {
        var path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"sloplike-sheet-{System.Guid.NewGuid():N}.json");
        try
        {
            RunProfile.ClassId = ClassCatalog.LanternbearerId;
            var prog = hero.GetComponent<DiabloProgression>();
            prog.Sheet.wispsRank = 3;
            prog.Sheet.haloRank = 2;
            SaveService.SaveNow(hero, path: path);
            var fresh = new GameObject("Fresh");
            fresh.AddComponent<DiabloProgression>();
            Assert.IsTrue(SaveService.TryLoad(fresh, path));
            var sheet = fresh.GetComponent<DiabloProgression>().Sheet;
            Assert.AreEqual(3, sheet.wispsRank);
            Assert.AreEqual(2, sheet.haloRank);
            Object.DestroyImmediate(fresh);
        }
        finally
        {
            if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
        }
    }

    [Test]
    public void CharacterPanel_ShowsTheClassSkillsWithHdScaler()
    {
        var ui = hero.AddComponent<DiabloCharacterUI>();
        ui.Refresh();
        // single-hero: one row per occupied action-bar slot, in bar order.
        CollectionAssert.AreEqual(new[] { DiabloSkills.Skill.Cleave, DiabloSkills.Skill.QuickShot, DiabloSkills.Skill.Fireball, DiabloSkills.Skill.Arrow }, ui.RowSkills);

        RunProfile.Loadout.Set(6, DiabloSkills.Skill.Wisps);
        RunProfile.Loadout.Set(11, DiabloSkills.Skill.PowderKeg);
        ui.Refresh();
        Assert.AreEqual(6, ui.RowSkills.Length);
        Assert.AreEqual(DiabloSkills.Skill.PowderKeg, ui.RowSkills[5]);
        RunProfile.Loadout = HeroLoadout.Default();

        var scaler = hero.GetComponentInChildren<CanvasScaler>();
        Assert.AreEqual(CanvasScaler.ScaleMode.ScaleWithScreenSize, scaler.uiScaleMode);
        Assert.AreEqual(new Vector2(1920f, 1080f), scaler.referenceResolution);
        var texts = hero.GetComponentsInChildren<Text>();
        bool sawWisps = false;
        foreach (var t in texts) if (t.name == "ValueLabel" && t.text.Contains("Micro-Drohnen")) sawWisps = true;
        Assert.IsTrue(sawWisps, "Wisps row rendered");
    }

    [Test]
    public void CharacterPanel_SpendSkillButtonsRankTheClassSkill()
    {
        RunProfile.ClassId = ClassCatalog.LanternbearerId;
        var prog = hero.GetComponent<DiabloProgression>();
        prog.Sheet.freeSkillPoints = 1;
        var ui = hero.AddComponent<DiabloCharacterUI>();
        ui.SpendSkill(DiabloSkills.Skill.SearingHalo);
        Assert.AreEqual(1, prog.Sheet.haloRank);
        Assert.AreEqual(0, prog.Sheet.freeSkillPoints);
    }

    [Test]
    public void CharacterPanel_HasNoAttributeSpendButtons_AndShowsTemplate()
    {
        RunProfile.ClassId = ClassCatalog.FenwalkerId;
        var ui = hero.AddComponent<DiabloCharacterUI>();
        ui.Refresh();
        // Attribute rows carry no "Plus" button anymore (auto-assignment, D3).
        foreach (var row in new[] { "RowSTR", "RowVIT", "RowFOC" })
        {
            var rowGo = ui.transform.Find("CharacterCanvas/Panel/AttrRow/" + row);
            Assert.IsNotNull(rowGo, row + " exists");
            var plus = rowGo.Find("Plus");
            Assert.IsNull(plus, row + " has no spend button");
        }
        bool sawTemplate = false;
        foreach (var t in hero.GetComponentsInChildren<Text>())
            if (t.text.Contains("Attribute je Stufe") && t.text.Contains("+2 Stärke"))
                sawTemplate = true;
        Assert.IsTrue(sawTemplate, "class template line rendered");
    }

    [Test]
    public void CharacterPanel_MarksEmpoweredSkillAtRankFive()
    {
        RunProfile.ClassId = ClassCatalog.FenwalkerId;
        var prog = hero.GetComponent<DiabloProgression>();
        prog.Sheet.cleaveRank = 5;
        var ui = hero.AddComponent<DiabloCharacterUI>();
        ui.Refresh();
        bool sawEmpowered = false;
        foreach (var t in hero.GetComponentsInChildren<Text>())
            if (t.text.Contains("Kabel-Schnitt") && t.text.Contains("Empowert"))
                sawEmpowered = true;
        Assert.IsTrue(sawEmpowered, "rank-5 row shows the empowered marker");
        prog.Sheet.cleaveRank = 4;
        ui.Refresh();
        foreach (var t in hero.GetComponentsInChildren<Text>())
            Assert.IsFalse(t.text.Contains("Kabel-Schnitt") && t.text.Contains("Empowert"),
                "rank 4 must not show the empowered marker");
    }
}
