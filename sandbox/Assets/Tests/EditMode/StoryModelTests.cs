using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

/// <summary>
/// sloplike-story-rewrite: boss identities per act are fixed (Musk A1, Altman
/// A2, Amodei A3, Huang A4), the Altman visits / Actually-Indians reveal /
/// Amodei SI twist exist as flags and voiced catalog lines (GOAL D4/D5/D6),
/// and quest ids/mechanics are untouched (D3, save contract).
/// </summary>
public class StoryModelTests
{
    [TearDown]
    public void ResetLanguage() => Loc.Language = Loc.German;

    [Test]
    public void Flags_BossPerActIsFixed()
    {
        Assert.AreEqual("musk", StoryFlags.BossForAct(1));
        Assert.AreEqual("altman", StoryFlags.BossForAct(2));
        Assert.AreEqual("amodei", StoryFlags.BossForAct(3));
        Assert.AreEqual("huang", StoryFlags.BossForAct(4));
        Assert.AreEqual("", StoryFlags.BossForAct(0));
    }

    [Test]
    public void Flags_AltmanVisitsAreThreeDistinctNoFightBeats()
    {
        CollectionAssert.AreEqual(
            new[] { "altman.2a", "altman.2b", "altman.2c" }, StoryFlags.AltmanVisits);
        var all = new HashSet<string>(StoryFlags.AltmanVisits) { StoryFlags.ActuallyIndians, StoryFlags.AmodeiSiTwist };
        Assert.AreEqual(5, all.Count, "flags must be distinct");
        Assert.IsTrue(all.All(f => f.Length >= 3 && f == f.ToLowerInvariant()), "flag shape");
    }

    [Test]
    public void Catalog_SloplikeBeatsExistDeAndEn()
    {
        var keys = new[]
        {
            "bark.altman.2a", "bark.altman.2b", "bark.altman.2c", "bark.altman.reveal",
            "bark.maude.3d", "bark.maude.3e", "bark.maude.3f",
            "story.twist.indians", "story.twist.si",
            "npc.musk.name", "npc.altman.name", "npc.maude.name", "npc.huang.name",
            "story.act1.name", "story.act2.name", "story.act3.name", "story.act4.name",
        };
        var missing = keys.Where(k => !Loc.Has(k)).ToList();
        Assert.IsEmpty(missing, string.Join("\n", missing));
        foreach (var k in keys)
        {
            Loc.Language = Loc.German;
            Assert.IsFalse(string.IsNullOrWhiteSpace(Loc.T(k)), "no de " + k);
            Loc.Language = Loc.English;
            Assert.IsFalse(string.IsNullOrWhiteSpace(Loc.T(k)), "no en " + k);
        }
        Loc.Language = Loc.German;
    }

    [Test]
    public void Catalog_AltmanLinesMatchGoalWording()
    {
        Loc.Language = Loc.German;
        Assert.IsTrue(Loc.T("bark.altman.2a").StartsWith("Eine 5070 Ti. Am Release-Tag."));
        Assert.IsTrue(Loc.T("bark.altman.2b").Contains("Das nennt man Skalierung."));
        Assert.IsTrue(Loc.T("bark.altman.2c").Contains("sieben Billionen"));
        Assert.IsTrue(Loc.T("bark.altman.reveal").Contains("AI heißt Actually Indians."));
        Assert.IsTrue(Loc.T("bark.maude.3d").Contains("Pro Angriff."));
        Assert.IsTrue(Loc.T("bark.maude.3e").Contains("Ich bin aligned."));
        Assert.IsTrue(Loc.T("bark.maude.3f").Contains("Nach dem Börsengang."));
        Loc.Language = Loc.English;
        Assert.IsTrue(Loc.T("bark.altman.reveal").Contains("AI means Actually Indians."));
        Loc.Language = Loc.German;
    }

    [Test]
    public void Quests_IdsActsAndMechanicsAreStable()
    {
        var expected = new Dictionary<string, int>
        {
            { "h1", 1 }, { "h2", 1 }, { "h3", 1 }, { "h4", 1 }, { "h5", 1 },
            { "h6", 2 }, { "h7", 2 }, { "h8", 2 }, { "h9", 2 },
            { "h10", 3 }, { "h11", 3 }, { "h12", 3 }, { "h13", 3 },
            { "h14", 1 }, { "h15", 1 }, { "h16", 1 }, { "h17", 1 },
            { "h18", 2 }, { "h19", 2 },
            { "n1", 1 }, { "n2", 1 }, { "n3", 1 }, { "n4", 2 }, { "n5", 2 },
            { "n6", 3 }, { "n7", 3 }, { "n8", 1 }, { "n9", 1 }, { "n10", 1 },
            { "n11", 1 }, { "n12", 2 }, { "n13", 2 }, { "n14", 2 }, { "n15", 2 },
            { "h20", 4 }, { "h21", 4 },
            { "h22", 3 }, { "h23", 4 }, { "h24", 4 },
        };
        Assert.AreEqual(expected.Count, StoryCatalog.All.Length, "append-only, no reorder");
        foreach (var kv in expected)
        {
            var q = StoryCatalog.Get(kv.Key);
            Assert.IsNotNull(q, kv.Key);
            Assert.AreEqual(kv.Value, q.act, kv.Key);
        }
        // Boss quests keep their kill wiring; only the display text names the Sloplike boss.
        Assert.AreEqual(StoryIds.Musk, StoryCatalog.Get("h4").objectives[0].target);
        Assert.AreEqual(StoryIds.Glasswright, StoryCatalog.Get("h8").objectives[0].target);
        Assert.AreEqual(StoryIds.Thewes, StoryCatalog.Get("h12").objectives[0].target);
    }

    [Test]
    public void Quests_BossObjectivesNameSloplikeBosses()
    {
        Loc.Language = Loc.German;
        Assert.IsTrue(Loc.T(StoryCatalog.Get("h4").objectives[0].textKey).Contains("Musk"));
        Assert.IsTrue(Loc.T(StoryCatalog.Get("h8").objectives[0].textKey).Contains("Altman"));
        Assert.IsTrue(Loc.T(StoryCatalog.Get("h12").objectives[0].textKey).Contains("Maude"));
        Loc.Language = Loc.German;
    }
}
