using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

/// <summary>
/// Screen sides of headless story logic: the intro cutscene overlay (letterbox,
/// lines, camera move across the wreck) and Musk's tweet card view.
/// </summary>
public class SloplikeViewsPlayTests
{
    [SetUp]
    public void Setup()
    {
        RunProfile.Reset();
        IntroCutscene.ResetRun();
        MuskTweetCard.ResetRun();
    }

    [TearDown]
    public void TearDown()
    {
        IntroCutscene.Skip();
        foreach (var v in Object.FindObjectsByType<IntroCutsceneView>(FindObjectsSortMode.None)) Object.DestroyImmediate(v.gameObject);
        foreach (var v in Object.FindObjectsByType<MuskTweetCardView>(FindObjectsSortMode.None)) Object.DestroyImmediate(v.gameObject);
        IntroCutscene.ResetRun();
        MuskTweetCard.ResetRun();
        RunProfile.Reset();
    }

    [UnityTest]
    public IEnumerator Intro_RevealsWreckAfterBillboard()
    {
        var cam = new GameObject("IntroTestCam", typeof(Camera)) { tag = "MainCamera" };
        try
        {
            Assert.IsTrue(IntroCutsceneView.Begin(resumedFromSave: false));
            yield return null;
            var view = Object.FindFirstObjectByType<IntroCutsceneView>();
            Assert.IsNotNull(view);
            yield return null;
            Assert.IsTrue(view.GetComponentInChildren<Canvas>().enabled, "overlay up");
            var shot = view.GetComponentInChildren<UnityEngine.UI.RawImage>();
            Assert.IsNotNull(shot.texture);
            var opening = shot.uvRect;
            yield return new WaitForSecondsRealtime(IntroCutscene.BeatSeconds + 0.3f);
            Assert.AreEqual(1, IntroCutscene.BeatIndex);
            Assert.Greater(shot.uvRect.width, opening.width);
            Assert.IsTrue(IntroCutscene.Skip());
            yield return null;
            yield return null;
            Assert.IsTrue(view == null, "overlay gone after skip");
            Assert.AreEqual(0, Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)
                .Count(t => t.name.StartsWith("Brainrot_")));
            Assert.IsFalse(IntroCutsceneView.Begin(resumedFromSave: false), "seen flag: once per campaign");
        }
        finally
        {
            Object.Destroy(cam);
        }
    }

    [UnityTest]
    public IEnumerator Intro_ResumedSave_ShowsNothing()
    {
        Assert.IsFalse(IntroCutsceneView.Begin(resumedFromSave: true));
        yield return null;
        Assert.IsNull(Object.FindFirstObjectByType<IntroCutsceneView>());
    }

    [UnityTest]
    public IEnumerator TweetCard_DrawsFlightThenVictory()
    {
        MuskTweetCard.ShowFlightTweet();
        yield return null;
        var view = Object.FindFirstObjectByType<MuskTweetCardView>();
        Assert.IsNotNull(view);
        Assert.IsTrue(view.CardVisible);
        var body = view.transform.Find("TweetCanvas/TweetCard/TweetBody").GetComponent<UnityEngine.UI.Text>();
        Assert.AreEqual(MuskTweetCard.FlightText(), body.text);
        MuskTweetCard.ShowVictoryTweet();
        yield return null;
        Assert.AreEqual(MuskTweetCard.VictoryText(), body.text);
    }
}
