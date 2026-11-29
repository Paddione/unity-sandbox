using UnityEngine;

/// <summary>
/// sloplike-act-four scaffold: Jensen, final boss of Act IV (P9, scaffold
/// only — no balance). Three beats on the shared boss pattern (no new boss
/// system, no new arena; melee via EnemyAttack wired by the builder):
/// 4a human intro (Jensen in person), 4b transform at 50 % into the
/// Leather Leviathan (scale-up + jacket glow + heat shimmer), 4c combat
/// bark, 4d defeat pointe ("Still Indians", flag act4.pointe.stillindians).
/// Satire guard D2 + Jensen note D5: 4d stays a Zeitungs-Anspielung ("steht
/// doch in der Zeitung") with no invented details.
/// TODO(integration, after P3/P4 land): register the act-4 entry in
/// ActBossGate (act 4, quest h20+, intro.jensen), book the kill via
/// StoryDirector.BookKill(Jensen) -> finale/ActProgress completion, and
/// play 4a-4d through CutsceneDirector/StoryBarks.
/// </summary>
public sealed class JensenBossController : MonoBehaviour
{
    public const string BossName = "Jensen";
    public const string KillTarget = "Jensen";
    public const int MaxHP = 600;
    public const float PhaseTwoFraction = 0.5f;
    /// <summary>Defeat pointe flag (story flag, no new persisted field).</summary>
    public const string PointeFlag = "act4.pointe.stillindians";

    /// <summary>Intro beat keys (LocCatalog.ActFour.cs, verbatim D4).</summary>
    public const string IntroHuman = "intro.jensen.4a";
    public const string IntroTransform = "intro.jensen.4b";
    public const string BarkCombat = "boss.jensen.4c";
    public const string PointeDefeat = "pointe.jensen.4d";

    /// <summary>Heat/fan glow: rises per landed hit (visual hook for the builder's shimmer light).</summary>
    public int HeatGlow { get; private set; }
    /// <summary>True once the 4b transform fired (Leather Leviathan).</summary>
    public bool Transformed { get; private set; }
    /// <summary>True once the 4d pointe booked (defeat).</summary>
    public bool PointeShown { get; private set; }
    /// <summary>Transform announcements this run (test seam: exactly once).</summary>
    public int TransformEntries { get; private set; }

    /// <summary>Landed hit on Jensen: the fans spin up (heat glow per hit).</summary>
    public void NoteHit() => HeatGlow++;

    /// <summary>
    /// 4b transform check: call with the current HP fraction; fires exactly
    /// once at or below <see cref="PhaseTwoFraction"/>. True the first time.
    /// </summary>
    public bool CheckTransform(float hpFraction)
    {
        if (Transformed || hpFraction > PhaseTwoFraction) return false;
        Transformed = true;
        TransformEntries++;
        return true;
    }

    /// <summary>4d defeat: books the "Still Indians" pointe flag (story flag rides the save, no new field).</summary>
    public bool NoteDefeat()
    {
        if (PointeShown) return false;
        PointeShown = true;
        return true;
    }

    /// <summary>Reset run state (scene load / headless tests).</summary>
    public void ResetRun()
    {
        HeatGlow = 0;
        Transformed = false;
        PointeShown = false;
        TransformEntries = 0;
    }
}
