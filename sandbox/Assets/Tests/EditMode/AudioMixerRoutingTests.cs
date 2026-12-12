using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// sloplike-audio-mix: one mixer with Master/Music/Ambience/SFX/Voice groups, exposed volume
/// parameters driven by the settings sliders, and every runtime AudioSource factory routed into it.
/// Factory routing at runtime: <c>AudioMixerRoutingPlayTests</c>.
/// </summary>
public class AudioMixerRoutingTests
{
    static readonly string[] Groups = { "Master", "Music", "Ambience", "SFX", "Voice" };
    static readonly string[] Params =
    {
        SloplikeAudioMix.MasterParam, SloplikeAudioMix.MusicParam, SloplikeAudioMix.AmbienceParam,
        SloplikeAudioMix.SfxParam, SloplikeAudioMix.VoiceParam,
    };

    [Test]
    public void Mixer_HasTheBusGroups()
    {
        var mixer = Resources.Load<AudioMixer>(SloplikeAudioMix.MixerResource);
        Assert.IsNotNull(mixer, "Resources/" + SloplikeAudioMix.MixerResource + ".mixer");
        var names = mixer.FindMatchingGroups("Master").Select(g => g.name).ToArray();
        CollectionAssert.IsSubsetOf(Groups, names);
    }

    [Test]
    public void Mixer_ExposesOneVolumePerBus()
    {
        var mixer = Resources.Load<AudioMixer>(SloplikeAudioMix.MixerResource);
        Assert.IsNotNull(mixer);
        foreach (var p in Params)
            Assert.IsTrue(mixer.GetFloat(p, out _), "exposed parameter " + p);
    }

    [Test]
    public void Group_ResolvesEveryBus()
    {
        Assert.AreEqual("Music", SloplikeAudioMix.Group(AudioBus.Music)?.name);
        Assert.AreEqual("Ambience", SloplikeAudioMix.Group(AudioBus.Ambience)?.name);
        Assert.AreEqual("SFX", SloplikeAudioMix.Group(AudioBus.Sfx)?.name);
        Assert.AreEqual("Voice", SloplikeAudioMix.Group(AudioBus.Voice)?.name);
    }

    [Test]
    public void Sliders_MoveTheExposedParameters()
    {
        float master = DiabloSettings.MasterVol, music = DiabloSettings.MusicVol, voice = DiabloSettings.VoiceVol;
        try
        {
            DiabloSettings.MasterVol = 1f;
            DiabloSettings.MusicVol = 0.5f;
            DiabloSettings.VoiceVol = 0.25f;
            SloplikeAudioMix.ApplySettings();
            var mixer = SloplikeAudioMix.Mixer;
            Assert.IsTrue(mixer.GetFloat(SloplikeAudioMix.MusicParam, out float m));
            Assert.IsTrue(mixer.GetFloat(SloplikeAudioMix.VoiceParam, out float v));
            Assert.IsTrue(mixer.GetFloat(SloplikeAudioMix.MasterParam, out float ms));
            Assert.AreEqual(-6.02f, m, 0.1f, "music 0.5 → −6 dB");
            Assert.AreEqual(-12.04f, v, 0.1f, "voice 0.25 → −12 dB");
            Assert.AreEqual(0f, ms, 0.1f, "master 1 → 0 dB");
            DiabloSettings.MusicVol = 0f;
            SloplikeAudioMix.ApplySettings();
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

    [Test]
    public void EveryAudioSourceFactory_RoutesIntoTheMixer()
    {
        var unrouted = Directory.GetFiles(Path.Combine(Application.dataPath, "Scripts"), "*.cs", SearchOption.AllDirectories)
            .Where(f =>
            {
                var src = File.ReadAllText(f);
                bool makes = src.Contains("AddComponent<AudioSource>") || src.Contains("typeof(AudioSource)");
                return makes && !src.Contains("SloplikeAudioMix.Route(");
            })
            .Select(Path.GetFileName)
            .ToList();
        Assert.IsEmpty(unrouted, "AudioSource factories without SloplikeAudioMix.Route:\n" + string.Join("\n", unrouted));
    }
}
