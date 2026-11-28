using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>cinderreach-party-roles S3: Rogue and Healer formulas; pre-party skills keep legacy scaling.</summary>
public class PartySkillFormulaTests
{
    GameObject hero;
    DiabloSkills skills;

    [SetUp]
    public void Setup()
    {
        RunProfile.Reset();
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        hero = new GameObject("PartyFormulaHero");
        hero.AddComponent<DiabloProgression>();
        skills = hero.AddComponent<DiabloSkills>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(hero);
        RunProfile.Reset();
    }

    [Test]
    public void SkillEnum_AppendsPartySkillsWithoutMovingOldValues()
    {
        Assert.AreEqual(2, (int)DiabloSkills.Skill.Cleave);
        Assert.AreEqual(7, (int)DiabloSkills.Skill.SeismicSlam);
        Assert.AreEqual(8, (int)DiabloSkills.Skill.QuickShot);
        Assert.AreEqual(9, (int)DiabloSkills.Skill.BladeFlurry);
        Assert.AreEqual(10, (int)DiabloSkills.Skill.MendingLight);
        Assert.AreEqual(11, (int)DiabloSkills.Skill.RenewingCircle);
    }






    [Test]
    public void Mend_WithoutTargetCastsNothingAndSkipsCooldown()
    {
        RunProfile.ClassId = ClassCatalog.LanternbearerId;
        Assert.IsFalse(skills.CastToward(DiabloSkills.Skill.MendingLight, Vector3.forward), "nobody hurt");
        Assert.AreEqual(0f, skills.CooldownLeft(DiabloSkills.Skill.MendingLight), 0.0001f);
    }

    [Test]
    public void HudLine_NamesNewSkills()
    {
        // single-hero: any skill shows on whichever slot it is dragged to.
        RunProfile.Loadout = new HeroLoadout();
        RunProfile.Loadout.Set(0, DiabloSkills.Skill.QuickShot);
        RunProfile.Loadout.Set(3, DiabloSkills.Skill.ShadowRoll);
        RunProfile.Loadout.Set(11, DiabloSkills.Skill.RenewingCircle);
        var line = skills.HudLine();
        StringAssert.Contains("[Q] Schnellschuss", line);
        StringAssert.Contains("[Leertaste] Schattenrolle", line);
        StringAssert.Contains("[6] Erneuernder Kreis", line);
        RunProfile.Loadout = HeroLoadout.Default();
    }
}
