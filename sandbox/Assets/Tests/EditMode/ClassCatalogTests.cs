using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

/// <summary>second-class S1: class catalog, Fenwalker regression anchor, save v3 class id.</summary>
public class ClassCatalogTests
{
    string path;

    [SetUp]
    public void Setup()
    {
        path = Path.Combine(Path.GetTempPath(), $"cinderreach-class-{System.Guid.NewGuid():N}.json");
        RunProfile.Reset();
    }

    [TearDown]
    public void Teardown()
    {
        foreach (var f in new[] { path, path + ".tmp", SaveMigrations.BackupPath(path, 2) })
            if (File.Exists(f)) File.Delete(f);
        RunProfile.Reset();
    }

    [Test]
    public void SkillEnum_KeepsNetworkValues()
    {
        Assert.AreEqual(0, (int)DiabloSkills.Skill.Fireball);
        Assert.AreEqual(1, (int)DiabloSkills.Skill.Arrow);
        Assert.AreEqual(2, (int)DiabloSkills.Skill.Cleave);
        Assert.AreEqual(3, (int)DiabloSkills.Skill.LanternBolt);
        Assert.AreEqual(6, (int)DiabloSkills.Skill.VeilStep);
    }

    [Test]
    public void Fenwalker_IsTheTankKit()
    {
        // class-kits-parity: six own skills, Fireball/Arrow left the kit (still castable as base set).
        var f = ClassCatalog.Fenwalker;
        CollectionAssert.AreEqual(
            new[] { DiabloSkills.Skill.Cleave, DiabloSkills.Skill.MireHook, DiabloSkills.Skill.SeismicSlam,
                DiabloSkills.Skill.BogCharge, DiabloSkills.Skill.MireGround, DiabloSkills.Skill.IronVow }, f.skills);
        CollectionAssert.AreEqual(new[] { "Q", "E", "R", "Space", "F", "G" }, f.keys);
        Assert.AreEqual(1f, f.focusSkillFactor);
        Assert.AreEqual(1f, f.strengthMeleeFactor);
        Assert.AreEqual("Adventurers/Characters/Knight.fbx", f.modelPath);

        // Regression anchor: today's skill and sheet constants stay as they are.
        var go = new GameObject("AnchorHero");
        var skills = go.AddComponent<DiabloSkills>();
        Assert.AreEqual(3, skills.fireballDamage);
        Assert.AreEqual(2, skills.arrowDamage);
        Assert.AreEqual(4, skills.cleaveDamage);
        Assert.AreEqual(1.0f, skills.fireballCooldown, 0.0001f);
        Assert.AreEqual(0.35f, skills.arrowCooldown, 0.0001f);
        Assert.AreEqual(6f, skills.cleaveCooldown, 0.0001f);
        Object.DestroyImmediate(go);
        Assert.AreEqual(0.20f, CharacterSheet.RankDamageBonus, 0.0001f);
        Assert.AreEqual(0.08f, CharacterSheet.FocusSkillDamagePerPoint, 0.0001f);
        Assert.AreEqual(1, CharacterSheet.StrengthMeleePerPoint);
    }

    [Test]
    public void Lanternbearer_HasFourOwnSkillsOnQERSpace()
    {
        var l = ClassCatalog.Lanternbearer;
        Assert.AreEqual(6, l.skills.Length);
        Assert.AreEqual(6, l.keys.Length);
        foreach (var s in ClassCatalog.Fenwalker.skills)
            Assert.IsFalse(l.Has(s), $"{s} belongs to the Fenwalker");
        Assert.Greater(l.focusSkillFactor, 1f);
        Assert.AreEqual("Adventurers/Characters/Mage.fbx", l.modelPath);
        Assert.IsTrue(File.Exists("Assets/ThirdParty/KayKit/" + l.modelPath));
    }



}
