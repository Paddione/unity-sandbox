using UnityEngine;

/// <summary>
/// Jensen, final boss of Act IV (sloplike-act-four P9, integrated): 4a human
/// intro (Jensen in person), 4b transform at 50 % into the Leather Leviathan
/// (jacket glow + heat shimmer), 4c combat bark, 4d defeat pointe ("Still
/// Indians", flag act4.pointe.stillindians). Damage runs through
/// <see cref="EnemyHealth"/> (the kill itself books h21 there); the death
/// hook files the pointe, saves and closes the act like the Musk precedent.
/// No new boss system, no new arena. Satire guard D2 + Jensen note D5: 4d
/// stays a Zeitungs-Anspielung with no invented details.
/// </summary>
public sealed class JensenBossController : MonoBehaviour, IEnemyDeathHook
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

    public enum Phase { Human, Leviathan, Dead }

    public Phase Current { get; private set; } = Phase.Human;
    /// <summary>Heat/fan glow: rises per landed hit (visual hook for the builder's shimmer light).</summary>
    public int HeatGlow { get; private set; }
    /// <summary>True once the 4b transform fired (Leather Leviathan).</summary>
    public bool Transformed { get; private set; }
    /// <summary>True once the 4d pointe booked (defeat).</summary>
    public bool PointeShown { get; private set; }
    /// <summary>Transform announcements this run (test seam: exactly once).</summary>
    public int TransformEntries { get; private set; }
    /// <summary>Final-boss kills this run (test seam).</summary>
    public static int Kills;
    /// <summary>Catalog key of the current voiceline (test seam).</summary>
    public string VoicelineKey { get; private set; } = IntroHuman;
    /// <summary>Resolved current voiceline in the active language.</summary>
    public string VoicelineText => Loc.T(VoicelineKey);

    bool combatBarkSaid;

    void Update()
    {
        if (Current == Phase.Dead) return;
        if (CutsceneDirector.HoldBosses) return;
        var hp = GetComponent<EnemyHealth>();
        if (hp == null) return;
        if (!Transformed && hp.HPFraction() <= PhaseTwoFraction && CheckTransform(hp.HPFraction()))
        {
            StoryBarks.Say(IntroTransform);
            try { MusicDirector.Ensure().PlayTrack(MusicDirector.JensenTrack); } catch { }
            CutsceneDirector.TryStartPhaseTwoShowcase("intro.jensen", Time.time);
        }
        if (Transformed && !combatBarkSaid)
        {
            combatBarkSaid = true;
            VoicelineKey = BarkCombat;
            StoryBarks.Say(BarkCombat);
        }
    }

    /// <summary>Spawn intro: Jensen in person (4a), the jacket stays on.</summary>
    public void PlaySpawnIntro()
    {
        if (Current != Phase.Human) return;
        VoicelineKey = IntroHuman;
        StoryBarks.Say(IntroHuman);
    }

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
        Current = Phase.Leviathan;
        VoicelineKey = IntroTransform;
        return true;
    }

    /// <summary>4d defeat: books the "Still Indians" pointe flag (story flag rides the save, no new field).</summary>
    public bool NoteDefeat()
    {
        if (PointeShown) return false;
        PointeShown = true;
        return true;
    }

    public void OnEnemyDeath()
    {
        if (Current == Phase.Dead) return;
        Current = Phase.Dead;
        Kills++;
        NoteDefeat();
        if (RunProfile.Story != null) RunProfile.Story.Flags.Add(PointeFlag);
        StoryBarks.Say(PointeDefeat);
        try { MusicDirector.Ensure().PlayZone(ActProgress.Crucible); } catch { }
        Debug.Log("[Jensen] slain, pointe booked.");
        var hero = GameObject.Find(DiabloNetworkPlayer.HeroName);
        if (hero != null && Diablo.IsLocalAuthority())
        {
            try { SaveService.SaveNow(hero); }
            catch (System.Exception e) { Debug.LogWarning($"[Jensen] save failed: {e.Message}"); }
        }
        var relay = DiabloNetworkPlayer.HostRelay();
        if (relay != null) relay.BroadcastActBossKill();
        SessionComplete.ShowActComplete(hero);
    }

    /// <summary>Reset run state (scene load / headless tests).</summary>
    public void ResetRun()
    {
        HeatGlow = 0;
        Transformed = false;
        PointeShown = false;
        TransformEntries = 0;
        Current = Phase.Human;
        VoicelineKey = IntroHuman;
        combatBarkSaid = false;
    }

    /// <summary>Reset static run state (scene load / headless tests).</summary>
    public static void ResetStatic() => Kills = 0;
}
