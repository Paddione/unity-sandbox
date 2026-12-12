using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// sloplike-audio-mix: one mixer with Master/Music/Ambience/SFX/Voice groups, exposed volume
/// parameters driven by the settings sliders, and every runtime AudioSource factory routed into it.
/// Factory routing and slider → fader at runtime (AudioMixer.SetFloat only acts in play mode):
/// <c>AudioMixerRoutingPlayTests</c>.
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
