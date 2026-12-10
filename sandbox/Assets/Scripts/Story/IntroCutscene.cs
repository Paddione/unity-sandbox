using UnityEngine;

/// <summary>
/// A new campaign opens at the wreck. Continue skips the opening.
/// </summary>
public static class IntroCutscene
{
    public const string Id = "intro.sloplike";
    public const string SeenFlag = "intro.sloplike.seen";
    public const float BeatSeconds = 5f;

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

    public static string BannerText => Active ? IntroText.Get($"intro.beat{BeatIndex + 1}.title") : "";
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
    }

    static float t0;
    static int startFrame;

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
        startFrame = Time.frameCount;
        PlayBeatVoice();
        return true;
    }

    static void PlayBeatVoice()
    {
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
        if (Time.frameCount != startFrame && SkipPressed()) { Skip(); return; }
        int beat = (int)((now - t0) / BeatSeconds);
        if (beat != BeatIndex && beat < Beats.Length)
        {
            BeatIndex = beat;
            PlayBeatVoice();
        }
        if (now - t0 >= Beats.Length * BeatSeconds + 2f) End(false);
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
