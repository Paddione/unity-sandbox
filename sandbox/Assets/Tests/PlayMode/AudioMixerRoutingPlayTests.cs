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
        var ui = sfx.transform.Find("DiabloAudioUI");
        Assert.IsNotNull(ui, "UI clicks get their own source");
        AssertBus(ui.GetComponent<AudioSource>(), "UI", "DiabloAudio UI");

        AssertBus(StoryVoice.EnsureSource(), "Voice", "StoryVoice");
        yield return null;
    }

    [UnityTest]
    public IEnumerator Sliders_MoveTheExposedParameters()
    {
        float master = DiabloSettings.MasterVol, music = DiabloSettings.MusicVol, voice = DiabloSettings.VoiceVol;
        try
        {
            DiabloSettings.MasterVol = 1f;
            DiabloSettings.MusicVol = 0.5f;
            DiabloSettings.VoiceVol = 0.25f;
            SloplikeAudioMix.ResetDuck();
            SloplikeAudioMix.ApplySettings();
            yield return null;
            var mixer = SloplikeAudioMix.Mixer;
            Assert.IsTrue(mixer.GetFloat(SloplikeAudioMix.MusicParam, out float m));
            Assert.IsTrue(mixer.GetFloat(SloplikeAudioMix.VoiceParam, out float v));
            Assert.IsTrue(mixer.GetFloat(SloplikeAudioMix.MasterParam, out float ms));
            Assert.AreEqual(-6.02f, m, 0.1f, "music 0.5 → −6 dB");
            Assert.AreEqual(-12.04f, v, 0.1f, "voice 0.25 → −12 dB");
            Assert.AreEqual(0f, ms, 0.1f, "master 1 → 0 dB");
            DiabloSettings.MusicVol = 0f;
            SloplikeAudioMix.ApplySettings();
            yield return null;
            mixer.GetFloat(SloplikeAudioMix.MusicParam, out m);
            Assert.LessOrEqual(m, -79f, "a zero slider is silence");
        }
        finally
        {
            DiabloSettings.MasterVol = master;
            DiabloSettings.MusicVol = music;
            DiabloSettings.VoiceVol = voice;
            SloplikeAudioMix.ApplySettings();
        }
    }
}
