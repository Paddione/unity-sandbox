using System.Collections.Generic;
using NUnit.Framework;

/// <summary>
/// sloplike-story-throughline: catalog and dialog rules of the vehicle-recorder
/// thread. H22 (Akt III, Steve) and H23 (Akt IV) gate their act boss, H24 hangs
/// behind the Jensen kill, every boss defeat cracks the next recorder stop in a
/// line Linus speaks, and the H13 homecoming finally has a talk window.
///
/// quest:h22 quest:h23 quest:h24 quest:h13
/// </summary>
public class StoryThroughlineTests
{
    static StoryState With(params string[] merges)
    {
        var s = new StoryState();
        foreach (var m in merges) s.Merge(m);
        return s;
    }

    [Test]
    public void NewQuests_AppendedWithActsGiversAndPrereqs()
    {
        var ids = new List<string>();
        foreach (var q in StoryCatalog.All) ids.Add(q.id);
        Assert.AreEqual(new[] { "h22", "h23", "h24" }, ids.GetRange(ids.Count - 3, 3).ToArray(), "append-only");

        var h22 = StoryCatalog.Get("h22");
        Assert.AreEqual(3, h22.act);
        Assert.AreEqual(StoryIds.Jorin, h22.giver);
        Assert.AreEqual("h10", h22.prereq);
        Assert.AreEqual(StoryStatus.Active, h22.prereqStatus);
        Assert.IsTrue(h22.turnIn, "Steve reads the notice under his thermal camera");
        Assert.AreEqual(StoryIds.Sperrvermerk, h22.objectives[0].target);

        var h23 = StoryCatalog.Get("h23");
        Assert.AreEqual(4, h23.act);
        Assert.AreEqual("h13", h23.prereq);
        Assert.IsTrue(h23.autoAccept);
        Assert.IsFalse(h23.turnIn);
        Assert.AreEqual(StoryIds.Allokation, h23.objectives[0].target);
        Assert.AreEqual(3, h23.objectives[0].count);

        var h24 = StoryCatalog.Get("h24");
        Assert.AreEqual(4, h24.act);
        Assert.AreEqual("h21", h24.prereq);
        Assert.AreEqual(StoryObjectiveType.Talk, h24.objectives[0].type);
        Assert.AreEqual(StoryIds.Ottilie, h24.objectives[0].target);
    }

    [Test]
    public void BossGates_WaitForTheRecorderQuests()
    {
        CollectionAssert.Contains(ActBossGate.RequiredQuests(3), "h22");
        CollectionAssert.AreEquivalent(new[] { "h20", "h23" }, ActBossGate.RequiredQuests(4));
        CollectionAssert.DoesNotContain(ActBossGate.RequiredQuests(4), "h24", "epilogue hangs behind Jensen");
    }

    [Test]
    public void H13_Homecoming_HasATalkWindow()
    {
        var s = With("h12:" + StoryStatus.Done + ":", "h13:" + StoryStatus.Active + ":");
        var plan = StoryDialogs.Plan(s, StoryIds.Ottilie);
        Assert.AreEqual(StoryTalkKind.Talk, plan.kind);
        Assert.IsNotNull(plan.dialog, "without a dialog TryOpenTalk opened nothing and Act IV stayed out of reach");
        Assert.AreEqual("h13.talk.ottilie", plan.dialog.id);
    }

    [Test]
    public void H22_OfferedBySteveOnceN6IsTaken()
    {
        var s = With("h10:" + StoryStatus.Done + ":", "n6:" + StoryStatus.Active + ":", "h22:" + StoryStatus.Available + ":");
        var plan = StoryDialogs.Plan(s, StoryIds.Jorin);
        Assert.AreEqual(StoryTalkKind.Offer, plan.kind);
        Assert.AreEqual("h22.offer", plan.dialog.id);
    }

    [Test]
    public void H24_ShowsTheLineOfTheH13Outcome()
    {
        var d = StoryDialogs.Get("h24.talk.ottilie");
        var shatter = new HashSet<string> { "h13.shatter" };
        var hold = new HashSet<string> { "h13.hold" };
        int shatterLines = 0, holdLines = 0;
        foreach (var sp in d.speakers)
        {
            if (StoryDialog.Visible(sp, shatter)) shatterLines++;
            if (StoryDialog.Visible(sp, hold)) holdLines++;
        }
        Assert.AreEqual(d.speakers.Length - 1, shatterLines);
        Assert.AreEqual(d.speakers.Length - 1, holdLines);
        Assert.IsTrue(StoryDialog.Visible(d.speakers[2], shatter) && !StoryDialog.Visible(d.speakers[2], hold));
        Assert.IsTrue(StoryDialog.Visible(d.speakers[3], hold) && !StoryDialog.Visible(d.speakers[3], shatter));
    }

    [Test]
    public void RecorderStops_SpokenAfterEachBoss()
    {
        // One unconditional Linus line per cracked stop, appended (dlg keys stay stable).
        string[] dialogs = { "h1.done", "h5.done", "h9.talk.ottilie" };
        foreach (var id in dialogs)
        {
            var d = StoryDialogs.Get(id);
            string last = d.speakers[d.speakers.Length - 1];
            Assert.AreEqual(StoryIds.Ottilie, last, id + " ends with Linus");
            Assert.IsTrue(StoryDialog.Visible(last, new HashSet<string>()), id + " stop line is unconditional");
            StringAssert.Contains("Halt", Loc.T(d.Key(d.speakers.Length - 1)), id);
        }
        StringAssert.Contains("Siliziumschmelze", Loc.T("dlg.h22.done.3"), "Abfahrt foreshadows Jensen");
    }

    [Test]
    public void NewLinesAndBark_ResolveInTheCatalog()
    {
        string[] ids = { "h13.talk.ottilie", "h22.offer", "h22.hint", "h22.done", "h23.hint", "h24.talk.ottilie" };
        foreach (var id in ids)
        {
            var d = StoryDialogs.Get(id);
            Assert.IsNotNull(d, id);
            for (int i = 0; i < d.speakers.Length; i++) Assert.IsTrue(Loc.Has(d.Key(i)), d.Key(i));
        }
        var bark = StoryBarks.Get("h23.done");
        Assert.IsNotNull(bark, "Linus reads the slips over the radio");
        Assert.AreEqual(StoryIds.Ottilie, bark.speaker);
        Assert.IsTrue(Loc.Has("bark.h23.done"));
        foreach (var key in new[] { "quest.h22.title", "quest.h23.title", "quest.h24.title",
                     "story.item.sperrvermerk", "story.item.allokation" })
            Assert.IsTrue(Loc.Has(key), key);
    }
}
