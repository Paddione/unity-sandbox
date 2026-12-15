using UnityEngine;

/// <summary>
/// A2 Altman (sloplike-hero-boss-redesign D7/D8/D13, sloplike-story-rewrite
/// D4/D5): the human Speicherbaron walks through Akt II three times without
/// fighting (<see cref="StoryFlags.AltmanVisits"/>, barks 2a-2c), then the
/// spawn intro transforms him into RAM Altman (DIMMs for horns, sweater wool
/// for fleece) and the Ram phase fights with telegraphed charges. Defeat
/// books the <see cref="StoryFlags.ActuallyIndians"/> reveal (D5: Altman
/// speaks it himself). Damage runs through <see cref="EnemyHealth"/> (the
/// kill itself is booked there); no new boss system. Satire guard D2: the
/// reveal targets firms selling human click-work as AI; the workers appear
/// as normal, competent people, no accent jokes, no ethnic stereotypes.
/// </summary>
public sealed class AltmanBossController : MonoBehaviour, IEnemyDeathHook, IBossFormListener, ISignatureEventSink
{
    public const string BossName = "Altman";
    public const int MaxHP = 380;
    public const float AggroRange = 16f;
    public const float IntroToRam = 2f;
    // sloplike-boss-signature-fights: GPU hoard (a ring at the hero that locks
    // the flask) and, below PillarFraction, memory-stick pillars he grows from.
    // The ram stays Musk's alone (Goal D3).
    public const float HoardInterval = 4f;
    public const float HoardWindup = 1.0f;
    public const float HoardRadius = 3.2f;
    public const float HoardLockSeconds = 4f;
    public const float PillarFraction = 0.5f;
    public const int PillarCount = 3;
    public const float PillarRadius = 5f;
    public const float GrowthPerPillar = 0.12f;
    public const string PillarPrefix = "RAM Stick_";
    public const byte GrowEvent = 1;

    public enum Phase { Human, Ram, Dead }

    public Phase Current { get; private set; } = Phase.Human;
    /// <summary>No-fight visits so far (test seam: 2a/2b/2c in order).</summary>
    public int VisitCount { get; private set; }
    /// <summary>Catalog key of the current voiceline (test seam).</summary>
    public string VoicelineKey { get; private set; } = "bark.altman.2a";
    /// <summary>Resolved current voiceline in the active language.</summary>
    public string VoicelineText => Loc.T(VoicelineKey);
    /// <summary>Transform announcements this run (test seam: exactly once).</summary>
    public static int RamEntries;
    /// <summary>GPU hoard rings cast this run (test seam).</summary>
    public static int Hoards;
    /// <summary>Pillar raises this run (test seam).</summary>
    public static int PillarRaises;
    public static int Kills;

    float introSince = float.NegativeInfinity;
    bool introPlayed;
    float lastHoard = float.NegativeInfinity;
    bool pillarsRaised;
    float baseScale = -1f;
    int baseMelee = -1;
    int shownPillars = -1;
    readonly System.Collections.Generic.List<EnemyHealth> pillars = new System.Collections.Generic.List<EnemyHealth>();
    readonly System.Collections.Generic.HashSet<string> said = new System.Collections.Generic.HashSet<string>();

    /// <summary>Standing memory-stick pillars (growth, test seam).</summary>
    public int LivePillars
    {
        get
        {
            int n = 0;
            foreach (var p in pillars) if (p != null && p.IsAlive) n++;
            return n;
        }
    }

    /// <summary>sloplike-boss-fixes F3: a boss whose spawn intro already played (earlier
    /// session) loads in the monster form and fights at once.</summary>
    void Start()
    {
        var forms = GetComponent<BossForms>();
        if (forms != null && forms.Current == BossForms.Form.Monster) TransformToRam();
    }

    /// <summary>The spawn intro transformed the human form (<see cref="BossForms"/>).</summary>
    public void OnBossTransformed() => TransformToRam();

    void ShowMonster()
    {
        var forms = GetComponent<BossForms>();
        if (forms != null && forms.Current != BossForms.Form.Monster) forms.Show(BossForms.Form.Monster);
    }

    void Update()
    {
        if (Current == Phase.Dead) return;
        if (CutsceneDirector.HoldBosses) return;
        if (Current == Phase.Human && introPlayed && Time.time - introSince >= IntroToRam)
            TransformToRam();
        if (Current == Phase.Ram && BossSignatureRelay.Authority(gameObject))
        {
            var hp = GetComponent<EnemyHealth>();
            TickSignatures(Time.time, hp != null ? hp.HPFraction() : 1f,
                SignatureTargets.Nearest(transform.position));
        }
    }

    /// <summary>
    /// One of the three no-fight walk-throughs (D4): books the next visit
    /// flag in order and plays its bark. True while a visit fired.
    /// </summary>
    public bool PlayVisit()
    {
        if (Current != Phase.Human || VisitCount >= StoryFlags.AltmanVisits.Length) return false;
        string flag = StoryFlags.AltmanVisits[VisitCount];
        if (RunProfile.Story != null) RunProfile.Story.Flags.Add(flag);
        VoicelineKey = VisitKey(VisitCount);
        VisitCount++;
        StoryBarks.Say(VoicelineKey);
        return true;
    }

    static string VisitKey(int i)
    {
        switch (i)
        {
            case 0: return "bark.altman.2a";
            case 1: return "bark.altman.2b";
            default: return "bark.altman.2c";
        }
    }

    /// <summary>Spawn intro: the human Speicherbaron appears (D8).</summary>
    public void PlaySpawnIntro()
    {
        if (introPlayed || Current != Phase.Human) return;
        introPlayed = true;
        introSince = Time.time;
        VoicelineKey = VisitCount > 0 ? VisitKey(VisitCount - 1) : "bark.altman.2a";
    }

    /// <summary>Transform into RAM Altman (D13: DIMM horns, wool fleece).</summary>
    public void TransformToRam()
    {
        if (Current != Phase.Human) return;
        Current = Phase.Ram;
        RamEntries++;
        ShowMonster();
        Debug.Log("[Altman] transformed to RAM.");
    }

    /// <summary>Signature step (headless-callable): hoard rings, then pillars below half HP.</summary>
    public void TickSignatures(float now, float hpFraction, Transform hero)
    {
        if (Current != Phase.Ram) return;
        if (!pillarsRaised && hpFraction <= PillarFraction) RaisePillars();
        ApplyGrowth();
        if (hero == null) return;
        var flat = hero.position - transform.position;
        flat.y = 0f;
        if (flat.magnitude > AggroRange || now - lastHoard < HoardInterval) return;
        lastHoard = now;
        Hoards++;
        if (flat.sqrMagnitude > 0.0001f) transform.rotation = Quaternion.LookRotation(flat);
        var at = hero.position;
        at.y = transform.position.y;
        BossSignatureRelay.Cast(gameObject, SignatureSpec.Ring(at, HoardRadius, HoardWindup,
            BalanceTable.AltmanHoardDamage, SignatureEffect.FlaskLock, HoardLockSeconds));
        BossSignatureCatalog.Announce(said, "altman.hoard");
    }

    /// <summary>Below half HP, once: three memory-stick pillars rise (authority spawns, networked like loot).</summary>
    public void RaisePillars()
    {
        if (pillarsRaised) return;
        pillarsRaised = true;
        PillarRaises++;
        var nm = Unity.Netcode.NetworkManager.Singleton;
        bool netServer = nm != null && nm.IsListening && nm.IsServer;
        for (int i = 0; i < PillarCount; i++)
        {
            float a = (30f + i * 120f) * Mathf.Deg2Rad;
            var pos = transform.position + new Vector3(Mathf.Cos(a) * PillarRadius, 0f, Mathf.Sin(a) * PillarRadius);
            pillars.Add(SpawnPillar($"{PillarPrefix}{i}", pos, netServer));
        }
        BossSignatureCatalog.Announce(said, "altman.pillars");
        Debug.Log($"[Altman] {PillarCount} memory-stick pillars rise.");
    }

    /// <summary>Every standing pillar scales him up and adds melee damage.</summary>
    void ApplyGrowth()
    {
        int live = LivePillars;
        if (live == shownPillars) return;
        shownPillars = live;
        Grow(live);
        BossSignatureRelay.Event(gameObject, GrowEvent, new Vector3(live, 0f, 0f), Vector3.zero, Vector3.zero);
    }

    void Grow(int live)
    {
        if (baseScale < 0f) baseScale = transform.localScale.x;
        transform.localScale = Vector3.one * baseScale * (1f + GrowthPerPillar * live);
        var attack = GetComponent<EnemyAttack>();
        if (attack == null) return;
        if (baseMelee < 0) baseMelee = attack.damage;
        attack.damage = baseMelee + BalanceTable.AltmanPillarMeleeBonus * live;
    }

    public void OnSignatureEvent(byte code, Vector3 a, Vector3 b, Vector3 c)
    {
        if (code == GrowEvent) Grow(Mathf.RoundToInt(a.x));
    }

    static EnemyHealth SpawnPillar(string name, Vector3 pos, bool netServer)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.tag = "Husk";
        pos.y += 1.3f;
        go.transform.position = pos;
        go.transform.localScale = new Vector3(0.5f, 2.6f, 1.3f); // a DIMM on its edge
        var r = go.GetComponent<Renderer>();
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (r != null && shader != null)
        {
            var m = new Material(shader) { color = new Color(0.12f, 0.45f, 0.2f) };
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", new Color(0.3f, 1f, 0.45f) * 0.8f);
            r.sharedMaterial = m;
        }
        var hp = go.AddComponent<EnemyHealth>();
        hp.SetTier(BalanceTable.AltmanPillarHP, LootTier.Normal);
        if (netServer) go.AddComponent<Unity.Netcode.NetworkObject>().Spawn();
        return hp;
    }

    public void OnEnemyDeath()
    {
        if (Current == Phase.Dead) return;
        Current = Phase.Dead;
        Kills++;
        BossUniqueDrops.OnBossKilled(BossUniqueCatalog.Boss.Altman, transform.position);
        if (BossSignatureRelay.Authority(gameObject))
            foreach (var p in pillars) if (p != null && p.IsAlive) Destroy(p.gameObject);
        if (RunProfile.Story != null) RunProfile.Story.Flags.Add(StoryFlags.ActuallyIndians);
        StoryBarks.Say("bark.altman.reveal");
        Debug.Log("[Altman] slain, reveal booked.");
    }

    public static void ResetRun()
    {
        RamEntries = 0;
        Hoards = 0;
        PillarRaises = 0;
        Kills = 0;
    }
}
