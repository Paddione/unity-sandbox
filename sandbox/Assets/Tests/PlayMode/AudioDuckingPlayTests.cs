using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

/// <summary>
/// sloplike-audio-mix D3: while a voice line runs, Music (and Ambience) duck by 8 dB with a 0.2 s
/// attack; 0.6 s release brings them back. Measured on the exposed mixer parameters.
/// </summary>
public class AudioDuckingPlayTests
{
    string language;

    [SetUp]
    public void Setup()
    {
        DiabloAudio.MutePlayback = true;
        language = Loc.Language;
        Loc.Language = Loc.German;
        StoryVoice.Stop();
    }

    [TearDown]
    public void TearDown()
    {
        StoryVoice.Stop();
        Loc.Language = language;
        var md = Object.FindFirstObjectByType<MusicDirector>();
        if (md != null) Object.Destroy(md.gameObject);
    }

    static float Param(string name)
    {
        Assert.IsTrue(SloplikeAudioMix.Mixer.GetFloat(name, out float v), name);
        return v;
    }

    [UnityTest]
    public IEnumerator Voice_DucksMusicAndAmbience_ThenReleases()
    {
        MusicDirector.Ensure();
        SloplikeAudioMix.ApplySettings();
        yield return new WaitForSecondsRealtime(0.8f);
        float music0 = Param(SloplikeAudioMix.MusicParam);
        float amb0 = Param(SloplikeAudioMix.AmbienceParam);

        const string key = "intro.beat1.line";
        Assert.IsNotNull(StoryVoice.Clip(key), "voiced intro line " + key);
        float len = StoryVoice.Play(key);
        Assert.Greater(len, 0.6f, "a voiced line");
        Assert.IsTrue(StoryVoice.Speaking, "the line counts as speaking even with playback muted");
        yield return new WaitForSecondsRealtime(0.5f);
        Assert.LessOrEqual(Param(SloplikeAudioMix.MusicParam), music0 - 6f, "music ducked ≥ 6 dB");
        Assert.LessOrEqual(Param(SloplikeAudioMix.AmbienceParam), amb0 - 6f, "ambience ducked ≥ 6 dB");

        StoryVoice.Stop();
        Assert.IsFalse(StoryVoice.Speaking);
        yield return new WaitForSecondsRealtime(1f);
        Assert.AreEqual(music0, Param(SloplikeAudioMix.MusicParam), 0.5f, "music back 1 s after the line");
        Assert.AreEqual(amb0, Param(SloplikeAudioMix.AmbienceParam), 0.5f, "ambience back 1 s after the line");
    }
}
