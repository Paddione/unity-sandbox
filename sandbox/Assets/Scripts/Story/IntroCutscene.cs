using UnityEngine;

/// <summary>
/// Sloplike intro cutscene (sloplike-intro-cutscene): extension of the
/// <see cref="CutsceneDirector"/> pattern for a new campaign. Five narration
/// beats: four overlords seize one realm each with AI money, the masses hang
/// on brainrot screens, the click-workers are ordinary sympathetic people
/// (satire guard D2: the joke targets the firms, never the workers), the
/// protagonist sees the truth and swears to buy a 5070 Ti at release (GOAL
/// Objective verbatim), with the joyful D4 detail: he gets it for only 700
/// euros. Skippable (space/esc/click, like <see cref="CutsceneDirector"/>),
/// headless-callable, save-resume skips (see <see cref="TryStartNewCampaign"/>).
/// Entry: MainMenu -&gt; ClassSelectUI starts a new campaign; save resume
/// (Continue / ContinueAfterReload) never plays it.
/// </summary>
public static class IntroCutscene
{
    public const string Id = "intro.sloplike";
    public const string SeenFlag = "intro.sloplike.seen";
    public const float BeatSeconds = 4f;

    public static readonly string[] Beats =
    {
        "intro.beat1.line",
        "intro.beat2.line",
        "intro.beat3.line",
        "intro.beat4.line",
        "intro.beat5.line",
    };

    public static bool Active { get; private set; }
    public static string ActiveId { get; private set; } = "";
    public static int Starts, Skips, Completes;
    public static int BeatIndex { get; private set; }

    public static string BannerText => Active ? IntroText.Get("intro.banner.new") : "";
    public static string CurrentLine => Active && BeatIndex >= 0 && BeatIndex < Beats.Length ? IntroText.Get(Beats[BeatIndex]) : "";

    public static void ResetRun()
    {
        Active = false;
        ActiveId = "";
        Starts = 0;
        Skips = 0;
        Completes = 0;
        BeatIndex = 0;
        t0 = 0f;
        playedVoice = false;
    }

    static float t0;
    static bool playedVoice;

    /// <summary>
    /// Headless-callable entry for a new campaign. False when busy, already
    /// played this run, or <paramref name="resumedFromSave"/> (save resume
    /// skips the intro). Wire: ClassSelectUI.ChooseNew/BeginNew pass
    /// resumedFromSave=false; Continue/ContinueAfterReload never call this.
    /// </summary>
    public static bool TryStartNewCampaign(float now, bool resumedFromSave)
    {
        if (Active || resumedFromSave) return false;
        if (RunProfile.Story != null && RunProfile.Story.Flags.Contains(SeenFlag)) return false;
        Active = true;
        ActiveId = Id;
        Starts++;
        BeatIndex = 0;
        t0 = now;
        playedVoice = false;
        PlayBeatVoice();
        return true;
    }

    static void PlayBeatVoice()
    {
        playedVoice = true;
        try { StoryVoice.Play(Beats[BeatIndex]); } catch { }
    }

    /// <summary>Per-frame hook (same pattern as CutsceneDirector.Tick). Never throws.</summary>
    public static void Tick(float now)
    {
        try { TickInner(now); }
        catch (System.Exception e) { Debug.LogWarning($"[Intro] tick failed: {e.Message}"); }
    }

    static void TickInner(float now)
    {
        if (!Active) return;
        if (SkipPressed()) { Skip(); return; }
        int beat = (int)((now - t0) / BeatSeconds);
        if (beat != BeatIndex && beat < Beats.Length)
        {
            BeatIndex = beat;
            PlayBeatVoice();
        }
        if (now - t0 >= Beats.Length * BeatSeconds) End(false);
    }

    static bool SkipPressed()
    {
        try
        {
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null && (kb.spaceKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame)) return true;
            var mouse = UnityEngine.InputSystem.Mouse.current;
            return mouse != null && mouse.leftButton.wasPressedThisFrame;
        }
        catch { return false; }
    }

    /// <summary>Skip the running intro (headless-callable). False when idle.</summary>
    public static bool Skip()
    {
        if (!Active) return false;
        End(true);
        return true;
    }

    static void End(bool skipped)
    {
        if (skipped) Skips++;
        else Completes++;
        try { StoryVoice.Stop(); } catch { }
        try { if (RunProfile.Story != null) RunProfile.Story.Flags.Add(SeenFlag); } catch { }
        Active = false;
        ActiveId = "";
        BeatIndex = 0;
    }
}
