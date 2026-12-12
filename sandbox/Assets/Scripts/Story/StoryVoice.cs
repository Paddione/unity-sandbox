using UnityEngine;

/// <summary>
/// Spoken story lines (sloplike-story-voice). Every dialog and bark line key
/// has a German clip with address <c>Voice/&lt;key&gt;</c> (AddressableAssets/Voice), rendered offline by
/// <c>scripts/voice/render_voices.py</c> (synthetic Qwen3-TTS voices, one per
/// speaker, see <c>docs/audio/voices.json</c>). Only German is voiced; with
/// <c>-lang en</c> the subtitles stay and the clips stay silent. One line plays
/// at a time: a new line or closing the window cuts the old one.
/// </summary>
public static class StoryVoice
{
    public const string ResourceFolder = "Voice/";

    /// <summary>Test counters: lines started, lines without a clip, last key asked for.</summary>
    public static int played;
    public static int missing;
    public static string lastKey;

    static AudioSource source;
    static float speakingUntil;

    /// <summary>The clip for a catalog line key, or null when none is rendered.</summary>
    public static AudioClip Clip(string key) =>
        !string.IsNullOrEmpty(key) && Res.TryGet<AudioClip>(ResourceFolder + key, out var clip) ? clip : null;

    /// <summary>Whether voice playback applies at all (German, not muted, not batchmode).</summary>
    public static bool Active
    {
        get
        {
            if (Loc.Language != Loc.German || DiabloAudio.MutePlayback) return false;
            try { return !Application.isBatchMode; } catch { return false; }
        }
    }

    /// <summary>Speaks <paramref name="key"/>; returns the clip length in seconds (0 when silent).</summary>
    public static float Play(string key)
    {
        lastKey = key;
        Stop();
        if (Loc.Language != Loc.German) return 0f;
        var clip = Clip(key);
        if (clip == null) { missing++; return 0f; }
        played++;
        MarkSpeaking(clip.length);
        if (!Active) return clip.length;
        try
        {
            EnsureSource();
            source.clip = clip;
            source.volume = SloplikeAudioMix.SourceGain(AudioBus.Voice);
            source.Play();
        }
        catch { }
        return clip.length;
    }

    public static void Stop()
    {
        speakingUntil = 0f;
        if (source != null && source.isPlaying) source.Stop();
    }

    /// <summary>Holds the mix duck for <paramref name="seconds"/> of a line (also when playback is muted,
    /// so batch runs and tests see the same mix decisions).</summary>
    public static void MarkSpeaking(float seconds)
    {
        speakingUntil = Mathf.Max(speakingUntil, Now + Mathf.Max(0f, seconds));
    }

    /// <summary>A voice line is running: Music and Ambience duck (<see cref="SloplikeAudioMix"/>).</summary>
    public static bool Speaking => IsPlaying || Now < speakingUntil;

    static float Now
    {
        get { try { return Time.realtimeSinceStartup; } catch { return 0f; } }
    }

    public static bool IsPlaying => source != null && source.isPlaying;

    public static AudioSource EnsureSource()
    {
        if (source != null) return source;
        var go = new GameObject("StoryVoice");
        Object.DontDestroyOnLoad(go);
        source = go.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.priority = 16;
        SloplikeAudioMix.Route(source, AudioBus.Voice);
        return source;
    }
}
