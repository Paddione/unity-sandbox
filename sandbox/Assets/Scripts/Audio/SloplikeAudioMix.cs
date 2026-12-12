using UnityEngine;
using UnityEngine.Audio;

/// <summary>Mix buses of <c>Resources/Audio/SloplikeMixer.mixer</c> (built by <c>AudioMixerBuilder</c>).</summary>
public enum AudioBus { Music, Ambience, Sfx, Voice, Ui }

/// <summary>
/// sloplike-audio-mix: routes every runtime AudioSource into its mixer group and drives the
/// exposed group volumes from the <see cref="DiabloSettings"/> sliders (linear → dB). While a
/// voice line runs (<see cref="StoryVoice.Speaking"/>) Music and Ambience duck by
/// <see cref="DuckDb"/> with a <see cref="AttackSeconds"/> attack and a
/// <see cref="ReleaseSeconds"/> release; <see cref="SloplikeAudioMixDriver"/> ticks the envelope.
/// Without a loaded mixer (asset missing) sources keep the old per-source settings gain:
/// <see cref="SourceGain"/>.
/// </summary>
public static class SloplikeAudioMix
{
    public const string MixerResource = "Audio/SloplikeMixer";
    public const string MasterParam = "MasterVolume";
    public const string MusicParam = "MusicVolume";
    public const string AmbienceParam = "AmbienceVolume";
    public const string SfxParam = "SfxVolume";
    public const string VoiceParam = "VoiceVolume";
    public const string UiParam = "UiVolume";

    public const float DuckDb = -8f;
    public const float AttackSeconds = 0.2f;
    public const float ReleaseSeconds = 0.6f;
    /// <summary>Mixer floor: the group volume range ends at −80 dB.</summary>
    public const float SilentDb = -80f;

    static AudioMixer mixer;
    static bool loaded;
    static readonly AudioMixerGroup[] groups = new AudioMixerGroup[5];

    /// <summary>Current duck envelope in dB (0 = no duck, <see cref="DuckDb"/> = fully ducked).</summary>
    public static float DuckLevelDb { get; private set; }
    public static int routed;

    public static AudioMixer Mixer
    {
        get
        {
            if (!loaded || (mixer == null && !ReferenceEquals(mixer, null))) Load();
            return mixer;
        }
    }

    /// <summary>True when the mixer asset is loaded: group faders replace per-source gains.</summary>
    public static bool Active => Mixer != null;

    static void Load()
    {
        loaded = true;
        try { mixer = Resources.Load<AudioMixer>(MixerResource); }
        catch { mixer = null; }
        if (mixer == null) return;
        var all = mixer.FindMatchingGroups("Master");
        for (int b = 0; b < groups.Length; b++)
        {
            groups[b] = null;
            foreach (var g in all)
                if (g != null && g.name == GroupName((AudioBus)b)) { groups[b] = g; break; }
        }
    }

    public static string GroupName(AudioBus bus)
    {
        switch (bus)
        {
            case AudioBus.Music: return "Music";
            case AudioBus.Ambience: return "Ambience";
            case AudioBus.Voice: return "Voice";
            case AudioBus.Ui: return "UI";
            default: return "SFX";
        }
    }

    public static AudioMixerGroup Group(AudioBus bus) => Active ? groups[(int)bus] : null;

    /// <summary>Puts the source on its bus; false when no mixer is loaded.</summary>
    public static bool Route(AudioSource source, AudioBus bus)
    {
        if (source == null) return false;
        var group = Group(bus);
        if (group == null) return false;
        source.outputAudioMixerGroup = group;
        routed++;
        if (Application.isPlaying) SloplikeAudioMixDriver.Ensure();
        return true;
    }

    /// <summary>Slider value of a bus (Ambience follows the music slider; there is no own one).</summary>
    public static float SliderOf(AudioBus bus)
    {
        switch (bus)
        {
            case AudioBus.Music:
            case AudioBus.Ambience: return DiabloSettings.MusicVol;
            case AudioBus.Voice: return DiabloSettings.VoiceVol;
            case AudioBus.Ui: return DiabloSettings.UIVol;
            default: return DiabloSettings.SFXVol;
        }
    }

    /// <summary>Per-source gain: 1 when the mixer carries master and bus faders, else master × slider.</summary>
    public static float SourceGain(AudioBus bus) => Active ? 1f : DiabloSettings.MasterVol * SliderOf(bus);

    public static float ToDb(float linear) =>
        linear <= 1e-4f ? SilentDb : Mathf.Max(SilentDb, 20f * Mathf.Log10(linear));

    /// <summary>Writes every exposed volume from the sliders plus the current duck.</summary>
    public static void ApplySettings()
    {
        var m = Mixer;
        if (m == null) return;
        try
        {
            m.SetFloat(MasterParam, ToDb(DiabloSettings.MasterVol));
            m.SetFloat(MusicParam, Ducked(ToDb(SliderOf(AudioBus.Music))));
            m.SetFloat(AmbienceParam, Ducked(ToDb(SliderOf(AudioBus.Ambience))));
            m.SetFloat(SfxParam, ToDb(SliderOf(AudioBus.Sfx)));
            m.SetFloat(VoiceParam, ToDb(SliderOf(AudioBus.Voice)));
            m.SetFloat(UiParam, ToDb(SliderOf(AudioBus.Ui)));
        }
        catch { }
    }

    static float Ducked(float db) => db <= SilentDb ? SilentDb : Mathf.Max(SilentDb, db + DuckLevelDb);

    /// <summary>What asks for a duck: a running voice line.</summary>
    public static bool DuckRequested => StoryVoice.Speaking;

    /// <summary>Moves the duck envelope one step (linear in dB) and re-applies the faders.</summary>
    public static void Tick(float dt)
    {
        float target = DuckRequested ? DuckDb : 0f;
        float rate = -DuckDb / (target < DuckLevelDb ? AttackSeconds : ReleaseSeconds);
        DuckLevelDb = Mathf.MoveTowards(DuckLevelDb, target, rate * Mathf.Max(0f, dt));
        ApplySettings();
    }

    /// <summary>Test hook: clear the envelope.</summary>
    public static void ResetDuck() => DuckLevelDb = 0f;
}
