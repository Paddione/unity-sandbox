using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

/// <summary>sloplike-audio-mix: the runtime factories hand out sources that sit on their bus.</summary>
public class AudioMixerRoutingPlayTests
{
    [SetUp]
    public void Setup()
    {
        DiabloAudio.MutePlayback = true;
    }

    [TearDown]
    public void TearDown()
    {
        var md = Object.FindFirstObjectByType<MusicDirector>();
        if (md != null) Object.Destroy(md.gameObject);
        var amb = Object.FindFirstObjectByType<DiabloAmbience>();
        if (amb != null) Object.Destroy(amb.gameObject);
    }

    static void AssertBus(AudioSource s, string bus, string who)
    {
        Assert.IsNotNull(s, who);
        Assert.IsNotNull(s.outputAudioMixerGroup, who + " has a mixer group");
        Assert.AreEqual(bus, s.outputAudioMixerGroup.name, who);
    }

    [UnityTest]
    public IEnumerator Factories_RouteTheirSourcesToTheirBus()
    {
        var md = MusicDirector.Ensure();
        foreach (var s in md.GetComponents<AudioSource>()) AssertBus(s, "Music", "MusicDirector");

        var amb = DiabloAmbience.Ensure(null);
        foreach (var s in amb.GetComponents<AudioSource>()) AssertBus(s, "Ambience", "DiabloAmbience");

        DiabloAudio.PlaySwing();
        var sfx = GameObject.Find("DiabloAudio");
        Assert.IsNotNull(sfx);
        foreach (var s in sfx.GetComponents<AudioSource>()) AssertBus(s, "SFX", "DiabloAudio");

        AssertBus(StoryVoice.EnsureSource(), "Voice", "StoryVoice");
        yield return null;
    }
}
