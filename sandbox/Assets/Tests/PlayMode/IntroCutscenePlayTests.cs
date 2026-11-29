using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

/// <summary>sloplike-intro-cutscene acceptance: a new campaign shows the
/// skippable intro; a save resume never shows it.</summary>
public class IntroCutscenePlayTests
{
    [SetUp]
    public void SetUp()
    {
        IntroCutscene.ResetRun();
        if (RunProfile.Story != null) RunProfile.Story.Flags.Remove(IntroCutscene.SeenFlag);
    }

    [TearDown]
    public void TearDown()
    {
        if (IntroCutscene.Active) IntroCutscene.Skip();
        IntroCutscene.ResetRun();
    }

    [UnityTest]
    public IEnumerator NewCampaign_ShowsSkippableCutscene()
    {
        Assert.IsTrue(IntroCutscene.TryStartNewCampaign(0f, resumedFromSave: false));
        Assert.IsTrue(IntroCutscene.Active);
        Assert.AreEqual(IntroCutscene.Id, IntroCutscene.ActiveId);
        Assert.IsNotEmpty(IntroCutscene.BannerText);
        Assert.IsNotEmpty(IntroCutscene.CurrentLine);
        yield return null;
        IntroCutscene.Tick(IntroCutscene.BeatSeconds * 0.5f);
        Assert.IsTrue(IntroCutscene.Active);
        Assert.IsTrue(IntroCutscene.Skip());
        Assert.IsFalse(IntroCutscene.Active);
        Assert.AreEqual(1, IntroCutscene.Skips);
    }

    [UnityTest]
    public IEnumerator NewCampaign_CompletesAllBeats()
    {
        Assert.IsTrue(IntroCutscene.TryStartNewCampaign(0f, resumedFromSave: false));
        IntroCutscene.Tick(IntroCutscene.BeatSeconds * (IntroCutscene.Beats.Length + 1));
        yield return null;
        Assert.IsFalse(IntroCutscene.Active);
        Assert.AreEqual(1, IntroCutscene.Completes);
    }

    [UnityTest]
    public IEnumerator SaveResume_SkipsCutscene()
    {
        Assert.IsFalse(IntroCutscene.TryStartNewCampaign(0f, resumedFromSave: true));
        Assert.IsFalse(IntroCutscene.Active);
        Assert.AreEqual(0, IntroCutscene.Starts);
        yield return null;
    }

    [UnityTest]
    public IEnumerator SeenFlag_SkipsCutscene()
    {
        if (RunProfile.Story != null) RunProfile.Story.Flags.Add(IntroCutscene.SeenFlag);
        Assert.IsFalse(IntroCutscene.TryStartNewCampaign(0f, resumedFromSave: false));
        Assert.AreEqual(0, IntroCutscene.Starts);
        yield return null;
    }

    [UnityTest]
    public IEnumerator BrainrotCreatures_SpawnWithNamesAndLines()
    {
        foreach (var c in BrainrotCreatures.All)
        {
            Assert.IsTrue(IntroText.HasKey(c.nameKey), c.id);
            Assert.IsTrue(IntroText.HasKey(c.lineKey), c.id);
            Assert.IsNotEmpty(BrainrotCreatures.DisplayName(c.id));
            Assert.IsNotEmpty(BrainrotCreatures.SingSangLine(c.id));
            var go = BrainrotCreatures.Spawn(c.id, Vector3.zero);
            Assert.IsNotNull(go, c.id);
            Object.Destroy(go);
        }
        yield return null;
    }
}
