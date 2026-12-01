using UnityEngine;

/// <summary>
/// sloplike-story-rewrite K4 (D4): the human Altman walks through Akt II three
/// times without fighting. A dressed human-form body waits hidden in the
/// Glass Barrens and steps in front of the hero when a visit is due: 2a once
/// the hero entered the Barrens (h6), 2b after the augurs (h7), 2c when the
/// act's other quests are done and the boss is about to wake. Each visit
/// books its <see cref="StoryFlags.AltmanVisits"/> flag (rides the save as a
/// story flag, no new field), says its bark and leaves after
/// <see cref="StaySeconds"/>. After 2c he is gone; the next time the hero
/// sees him is the boss's spawn intro.
/// </summary>
public sealed class AltmanVisitor : MonoBehaviour
{
    public const string ObjectName = "AltmanVisitor";
    public const float StaySeconds = 7f;
    public const float AheadMeters = 4.5f;

    static readonly string[] Barks = { "bark.altman.2a", "bark.altman.2b", "bark.altman.2c" };

    /// <summary>Visits shown this run (test seam).</summary>
    public static int Appearances;
    /// <summary>True while a visit stands in the Barrens (test/shot seam).</summary>
    public bool Visible { get; private set; }
    /// <summary>Index of the visit on screen, -1 when hidden.</summary>
    public int Current { get; private set; } = -1;

    Renderer[] renderers;
    float shownAt;
    float poll;

    void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>(true);
        Hide();
    }

    /// <summary>
    /// Next visit due (0..2) or -1. Visits go strictly in order; each needs its
    /// story beat and the flags of the earlier ones (headless-callable).
    /// </summary>
    public static int Due(bool h6Done, bool h7Done, bool bossReady, System.Collections.Generic.ICollection<string> flags)
    {
        for (int i = 0; i < StoryFlags.AltmanVisits.Length; i++)
        {
            if (flags != null && flags.Contains(StoryFlags.AltmanVisits[i])) continue;
            bool beat = i == 0 ? h6Done : i == 1 ? h7Done : h7Done && bossReady;
            return beat ? i : -1;
        }
        return -1;
    }

    /// <summary>Due visit from the live run state.</summary>
    public static int DueNow()
    {
        var s = RunProfile.Story;
        if (s == null) return -1;
        return Due(s.Status("h6") == StoryStatus.Done, s.Status("h7") == StoryStatus.Done,
            ActBossGate.Ready(s, 2), s.Flags);
    }

    void Update()
    {
        if (Visible)
        {
            var heroT = HeroLocator.Solo();
            if (heroT != null) FaceToward(heroT.position);
            if (Time.time - shownAt >= StaySeconds) Hide();
            return;
        }
        poll -= Time.deltaTime;
        if (poll > 0f) return;
        poll = 0.5f;
        if (CutsceneDirector.Active) return;
        var hero = HeroLocator.Solo();
        if (hero == null || ZoneMap.IndexAt(hero.position) != ActProgress.Barrens) return;
        int due = DueNow();
        if (due >= 0) Appear(due, hero);
    }

    /// <summary>Show visit <paramref name="index"/> in front of <paramref name="hero"/> and book its flag.</summary>
    public bool Appear(int index, Transform hero)
    {
        if (index < 0 || index >= Barks.Length) return false;
        var fwd = hero.forward;
        fwd.y = 0f;
        if (fwd.sqrMagnitude < 0.01f) fwd = Vector3.forward;
        var pos = WorldBounds.Clamp(hero.position + fwd.normalized * AheadMeters, 1f);
        pos.y = 0.05f;
        transform.position = pos;
        FaceToward(hero.position);
        foreach (var r in renderers) if (r != null) r.enabled = true;
        Visible = true;
        Current = index;
        shownAt = Time.time;
        Appearances++;
        RunProfile.Story?.Flags.Add(StoryFlags.AltmanVisits[index]);
        StoryBarks.Say(Barks[index]);
        Debug.Log($"[Altman] visit {StoryFlags.AltmanVisits[index]} at {pos}.");
        return true;
    }

    public void Hide()
    {
        if (renderers != null)
            foreach (var r in renderers) if (r != null) r.enabled = false;
        Visible = false;
        Current = -1;
    }

    void FaceToward(Vector3 target)
    {
        var d = target - transform.position;
        d.y = 0f;
        if (d.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(d);
    }

    public static void ResetRun() => Appearances = 0;
}
