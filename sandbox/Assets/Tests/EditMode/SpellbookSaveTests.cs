using NUnit.Framework;
using UnityEngine;
using Skill = DiabloSkills.Skill;

/// <summary>sloplike-spellbook-hud K3: bar assignment survives save/load.</summary>
public class SpellbookSaveTests
{
    [SetUp]
    public void Setup() => RunProfile.Reset();

    [TearDown]
    public void Teardown() => RunProfile.Reset();

    [Test]
    public void LoadoutRoundTripsThroughSaveGame()
    {
        RunProfile.SpellbookOpen = true;
        RunProfile.Loadout.Set(0, Skill.MireHook);
        RunProfile.Loadout.Set(6, Skill.PowderKeg);
        RunProfile.Loadout.Set(11, Skill.RenewingCircle);

        var hero = new GameObject("hero");
        try
        {
            var save = SaveService.CaptureState(hero, 1);
            Assert.AreEqual((int)Skill.MireHook, save.loadout[0]);
            Assert.AreEqual((int)Skill.PowderKeg, save.loadout[6]);
            Assert.AreEqual((int)Skill.RenewingCircle, save.loadout[11]);
            Assert.IsTrue(save.spellbookOpen);

            RunProfile.Reset();
            Assert.AreEqual(Skill.Cleave, RunProfile.Loadout.Get(0), "reset restores the default bar");
            Assert.IsNull(RunProfile.Loadout.Get(6), "PowderKeg is gone after reset");

            SaveService.ApplyState(hero, save);
            Assert.AreEqual(Skill.MireHook, RunProfile.Loadout.Get(0));
            Assert.AreEqual(Skill.PowderKeg, RunProfile.Loadout.Get(6));
            Assert.AreEqual(Skill.RenewingCircle, RunProfile.Loadout.Get(11));
            Assert.IsTrue(RunProfile.SpellbookOpen);
        }
        finally
        {
            Object.DestroyImmediate(hero);
        }
    }

    [Test]
    public void V18SaveKeepsCustomBars()
    {
        var bars = new HeroLoadout();
        bars.Set(3, Skill.Fireball);
        bars.Set(9, Skill.VenomVial);
        var json = JsonUtility.ToJson(new SaveGame { v = SaveGame.CurrentVersion, loadout = bars.ToArray(), spellbookOpen = true });
        var outcome = SaveMigrations.Migrate(json, out var save, out _);
        Assert.AreEqual(SaveMigrations.Outcome.Current, outcome);
        var loaded = HeroLoadout.FromArray(save.loadout);
        Assert.AreEqual(Skill.Fireball, loaded.Get(3));
        Assert.AreEqual(Skill.VenomVial, loaded.Get(9));
        Assert.IsTrue(save.spellbookOpen);
    }
}
