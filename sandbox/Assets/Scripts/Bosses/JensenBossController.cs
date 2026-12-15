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
public sealed class JensenBossController : MonoBehaviour, IEnemyDeathHook, IDamageFilter, ISignatureEventSink
{
    public const string BossName = "Jensen";
    public const string KillTarget = "Jensen";
    public const int MaxHP = BalanceTable.JensenHP;
    public const float PhaseTwoFraction = 0.5f;
    /// <summary>Defeat pointe flag (story flag, no new persisted field).</summary>
    public const string PointeFlag = "act4.pointe.stillindians";

    /// <summary>Intro beat keys (LocCatalog.ActFour.cs, verbatim D4).</summary>
    public const string IntroHuman = "intro.jensen.4a";
    public const string IntroTransform = "intro.jensen.4b";
    public const string BarkCombat = "boss.jensen.4c";
    public const string PointeDefeat = "pointe.jensen.4d";

    // sloplike-boss-signature-fights: human form fires keynote heat cones from
    // three back GPUs (hits from behind pop them, each popped GPU weakens the
    // cone, none left stops it); the Leviathan answers hits taken with the
    // the-more-you-buy pulse that grows with HeatGlow and resets after it lands.
    public const float AggroRange = 14f;
    public const float KeynoteInterval = 4f;
    public const float KeynoteWindup = 0.9f;
    public const float KeynoteLength = 8f;
    public const float KeynoteHalfAngle = 30f;
    public const int GpuCount = 3;
    public const int BackHitsPerGpu = 3;
    public const float RampInterval = 5f;
    public const float RampWindup = 1.1f;
    public const float RampRadius = 4.5f;
    public const int RampHitsPerPoint = 3;
    public const byte GpuPopEvent = 2;
    public static int Keynotes;
    public static int RampPulses;
    public static int GpusPopped;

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
    int backHits;
    float lastKeynote = float.NegativeInfinity;
    float lastRamp = float.NegativeInfinity;
    readonly System.Collections.Generic.HashSet<string> said = new System.Collections.Generic.HashSet<string>();
    readonly System.Collections.Generic.List<GameObject> gpuVisuals = new System.Collections.Generic.List<GameObject>();
    /// <summary>Back GPUs still running (keynote cone strength, test seam).</summary>
    public int GpusLeft { get; private set; } = GpuCount;
    /// <summary>Damage the next ramp pulse lands with.</summary>
    public int RampDamage => Mathf.Min(BalanceTable.JensenRampCap, BalanceTable.JensenRampBase + HeatGlow / RampHitsPerPoint);
    /// <summary>Damage the next keynote cone lands with (0: all GPUs popped).</summary>
    public int KeynoteDamage => Mathf.CeilToInt(BalanceTable.JensenKeynoteDamage * GpusLeft / (float)GpuCount);

    void Start()
    {
        var health = GetComponent<EnemyHealth>();
        if (health != null) health.EnsureBaseMaxHP(MaxHP);
        if (!Application.isPlaying) return;
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        for (int i = 0; i < GpuCount; i++)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name = "BackGPU_" + i;
            Destroy(g.GetComponent<Collider>());
            g.transform.SetParent(transform, false);
            g.transform.localPosition = new Vector3((i - 1) * 0.32f, 1.25f + (i == 1 ? 0.18f : 0f), -0.38f);
            g.transform.localScale = new Vector3(0.22f, 0.32f, 0.08f);
            var r = g.GetComponent<Renderer>();
            if (r != null && shader != null)
            {
                var m = new Material(shader) { color = new Color(0.2f, 0.9f, 0.2f) };
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", new Color(0.45f, 1f, 0.2f) * 2f);
                r.sharedMaterial = m;
            }
            gpuVisuals.Add(g);
        }
    }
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
        // The keynote starts once someone steps on stage: no zones while the party still clears his adds.
        if (Engaged && BossSignatureRelay.Authority(gameObject))
            TickSignatures(Time.time, SignatureTargets.Nearest(transform.position));
    }

    /// <summary>Signature step (headless-callable): keynote cone as human, ramp pulse as Leviathan.</summary>
    public bool TickSignatures(float now, Transform hero)
    {
        if (Current == Phase.Dead || hero == null) return false;
        var flat = hero.position - transform.position;
        flat.y = 0f;
        if (flat.magnitude > AggroRange) return false;
        if (Current == Phase.Human)
        {
            if (GpusLeft <= 0 || now - lastKeynote < KeynoteInterval) return false;
            lastKeynote = now;
            Keynotes++;
            BossSignatureRelay.Cast(gameObject, SignatureSpec.Cone(transform.position, flat, KeynoteLength,
                KeynoteHalfAngle, KeynoteWindup, KeynoteDamage));
            BossSignatureCatalog.Announce(said, "jensen.keynote");
            return true;
        }
        if (now - lastRamp < RampInterval) return false;
        lastRamp = now;
        RampPulses++;
        BossSignatureRelay.Cast(gameObject, SignatureSpec.Ring(transform.position, RampRadius, RampWindup, RampDamage));
        HeatGlow = 0; // bought, shipped, cooled down
        BossSignatureCatalog.Announce(said, "jensen.ramp");
        return true;
    }

    /// <summary>Every landed hit heats him up; hits from behind pop a back GPU every <see cref="BackHitsPerGpu"/>.</summary>
    public int Filter(int amount, Vector3 from)
    {
        if (amount <= 0) return amount;
        Engaged = true;
        NoteHit();
        var d = from - transform.position;
        d.y = 0f;
        if (d.sqrMagnitude > 0.0001f && Vector3.Dot(transform.forward, d.normalized) < -0.3f)
        {
            backHits++;
            if (backHits % BackHitsPerGpu == 0) PopGpu();
        }
        return amount;
    }

    /// <summary>One back GPU fails (authority; clients mirror the visual).</summary>
    public bool PopGpu()
    {
        if (GpusLeft <= 0) return false;
        GpusLeft--;
        GpusPopped++;
        HideGpu(GpusLeft);
        BossSignatureRelay.Event(gameObject, GpuPopEvent, new Vector3(GpusLeft, 0f, 0f), Vector3.zero, Vector3.zero);
        return true;
    }

    void HideGpu(int index)
    {
        if (index >= 0 && index < gpuVisuals.Count && gpuVisuals[index] != null)
        {
            gpuVisuals[index].SetActive(false);
            DiabloJuice.OnBlast(gpuVisuals[index].transform.position);
        }
    }

    public void OnSignatureEvent(byte code, Vector3 a, Vector3 b, Vector3 c)
    {
        if (code != GpuPopEvent) return;
        GpusLeft = Mathf.RoundToInt(a.x);
        for (int i = GpusLeft; i < gpuVisuals.Count; i++) HideGpu(i);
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

    /// <summary>True after the first landed hit: from then on the keynote and the ramp run.</summary>
    public bool Engaged { get; private set; }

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
        HeatGlow = 0; // the ramp counts from the transform on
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
        BossUniqueDrops.OnBossKilled(BossUniqueCatalog.Boss.Jensen, transform.position);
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
        Engaged = false;
        Transformed = false;
        PointeShown = false;
        TransformEntries = 0;
        Current = Phase.Human;
        VoicelineKey = IntroHuman;
        combatBarkSaid = false;
        GpusLeft = GpuCount;
        backHits = 0;
        lastKeynote = float.NegativeInfinity;
        lastRamp = float.NegativeInfinity;
        said.Clear();
    }

    /// <summary>Reset static run state (scene load / headless tests).</summary>
    public static void ResetStatic()
    {
        Kills = 0;
        Keynotes = 0;
        RampPulses = 0;
        GpusPopped = 0;
    }
}
