using UnityEngine;
using Unity.Netcode;

/// <summary>
/// The Hollow Abbot (S5 boss, ~260 HP for a level 5–8 hero with S4 points).
/// Phase 1: melee combo (reuse <see cref="EnemyAttack"/>) + ground-circle
/// telegraph slam. Phase 2 (at/below 50 % HP): summons 3 husks once and
/// adds a projectile fan to the slam. Death is owned by
/// <see cref="EnemyHealth"/> (Boss tier: guaranteed Rare+, 150–250 gold);
/// this controller polls the fraction each frame and — on the same frame,
/// before the deferred destroy — records the kill and opens
/// <see cref="SessionComplete"/>. S2 co-op: phase replicates via
/// <see cref="Phase"/> (1/2, server writes), summons spawn via
/// NetworkObject.Spawn on the server, slam/phase telegraphs fan out per
/// ClientRpc so clients see the windup.
/// </summary>
public sealed class BossController : NetworkBehaviour, IDamageFilter
{
    // sloplike-boss-signature-fights (ghost pilot): phase 1 grinds a rigid bot
    // rotation (slam, slam, slam, then an AFK window taking extra damage);
    // phase 2 switches accounts: teleport to one of three spots, decoys stand
    // on the other two. Brain on the authority, visuals per ClientRpc.
    public const int GrindRotation = 3;
    public const float AfkSeconds = 2.5f;
    public const float SwapInterval = 7f;
    public const float SwapRadius = 3.5f;
    public const float SwapRange = 14f;
    public const float DecoyLife = 3f;
    /// <summary>After an account switch the slam waits this long (the hero has to find the real one first).</summary>
    public const float SwapCalm = 1.2f;
    public static int AfkWindows;
    public static int Swaps;
    public static int AfkBonusHits;
    int grindSlams;
    float afkUntil = float.NegativeInfinity;
    float lastSwap = float.NegativeInfinity;
    float calmUntil = float.NegativeInfinity;
    Vector3 swapAnchor;
    readonly System.Collections.Generic.HashSet<string> said = new System.Collections.Generic.HashSet<string>();
    bool SignatureAuthority => IsSpawned ? IsServer : Diablo.IsLocalAuthority();
    /// <summary>Bot break: the rotation pauses and hits land harder.</summary>
    public bool Afk(float now) => now < afkUntil;

    public const string BossName = "Hollow Abbot";
    public const int BossMaxHP = 260; // sloplike-balance-progression: was 150, fell in 4-5 s
    public const float PhaseTwoFraction = 0.5f;
    public const float SlamRadius = 3f;
    public const float SlamWindup = 0.8f;
    public const int SlamDamage = 3;

    /// <summary>Replicated phase (1 or 2, server writes).</summary>
    public readonly NetworkVariable<int> Phase = new NetworkVariable<int>(1,
        NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    /// <summary>Skeleton model for phase-2 summons (assigned by the builder); scene template wins when null.</summary>
    public GameObject summonModel;

    /// <summary>Boss kills this run (test seam).</summary>
    public static int BossesKilled;
    /// <summary>Phase-2 entries this run (test seam).</summary>
    public static int PhaseTwoEntries;
    /// <summary>Rarity line shown on the session screen (test seam).</summary>
    public static string LastBossDrop = "";

    bool phaseTwo;
    bool dead;
    float slamStart = -1f;

    public override void OnNetworkSpawn()
    {
        if (IsServer) Phase.Value = phaseTwo ? 2 : 1;
        else if (Phase.Value == 2 && !phaseTwo) { phaseTwo = true; }
        Phase.OnValueChanged += OnPhaseChanged;
    }

    public override void OnNetworkDespawn()
    {
        Phase.OnValueChanged -= OnPhaseChanged;
    }

    void OnPhaseChanged(int oldV, int newV)
    {
        if (IsServer) return;
        if (newV == 2 && !phaseTwo)
        {
            phaseTwo = true;
            PhaseTwoEntries++;
            Debug.Log($"[Boss] {BossName} mirrors phase 2 (adds={PhaseTwoEntries}).");
        }
    }

    void Update()
    {
        if (dead) return;
        if (CutsceneDirector.HoldBosses) return; // boss intro runs: no slam, no phase entry
        var hp = GetComponent<EnemyHealth>();
        if (hp == null) return;
        if (!phaseTwo && hp.HPFraction() <= PhaseTwoFraction)
            EnterPhaseTwo();
        if (hp.HPFraction() <= 0f)
        {
            var hero = AcquireHero();
            OnBossDeath(hero != null ? hero.gameObject : null);
            return;
        }
        if (phaseTwo && SignatureAuthority) TickSwap(Time.time, AcquireHero());
        if (slamStart >= 0f && Time.time - slamStart >= SlamWindup)
        {
            slamStart = -1f;
            ResolveSlam();
            if (!phaseTwo && SignatureAuthority) CountGrindSlam(Time.time);
        }
        else if (slamStart < 0f && !Afk(Time.time) && Time.time >= calmUntil)
        {
            var hero = AcquireHero();
            if (hero != null && Planar(hero) <= SlamRadius + 0.5f)
            {
                slamStart = Time.time; // ground-circle telegraph starts
                PresentationVfx.BossTelegraph(transform.position, SlamRadius);
                if (IsSpawned && IsServer) SlamTelegraphClientRpc();
            }
        }
    }

    /// <summary>Bot grind: every <see cref="GrindRotation"/>th slam opens the AFK window (headless-callable).</summary>
    public bool CountGrindSlam(float now)
    {
        grindSlams++;
        if (grindSlams % GrindRotation != 0) return false;
        StartAfk(now);
        if (IsSpawned && IsServer) AfkClientRpc();
        BossSignatureCatalog.Announce(said, "abbot.grind");
        return true;
    }

    void StartAfk(float now)
    {
        afkUntil = now + AfkSeconds;
        AfkWindows++;
        Debug.Log($"[Boss] {BossName} goes AFK (windows={AfkWindows}).");
        if (Application.isPlaying) AbbotAfkMarker.Show(transform, AfkSeconds);
    }

    [ClientRpc]
    void AfkClientRpc()
    {
        if (IsServer) return;
        StartAfk(Time.time);
    }

    /// <summary>AFK window: hits land <see cref="BalanceTable.AbbotAfkDamageMul"/> times harder.</summary>
    public int Filter(int amount, Vector3 from)
    {
        if (amount <= 0 || !Afk(Time.time)) return amount;
        AfkBonusHits++;
        return Mathf.CeilToInt(amount * BalanceTable.AbbotAfkDamageMul);
    }

    /// <summary>Account switch step (headless-callable): every <see cref="SwapInterval"/> s while a hero is near.</summary>
    public bool TickSwap(float now, Transform hero)
    {
        if (!phaseTwo || hero == null || Planar(hero) > SwapRange) return false;
        if (now - lastSwap < SwapInterval) return false;
        lastSwap = now;
        float a0 = (Swaps * 137f + 40f) * Mathf.Deg2Rad;
        var spots = new Vector3[3];
        for (int i = 0; i < 3; i++)
        {
            float a = a0 + i * Mathf.PI * 2f / 3f;
            spots[i] = swapAnchor + new Vector3(Mathf.Cos(a) * SwapRadius, 0f, Mathf.Sin(a) * SwapRadius);
        }
        int real = Swaps % 3;
        var realPos = spots[real];
        var d1 = spots[(real + 1) % 3];
        var d2 = spots[(real + 2) % 3];
        ApplySwap(realPos, d1, d2);
        if (IsSpawned && IsServer) SwapClientRpc(realPos, d1, d2);
        BossSignatureCatalog.Announce(said, "abbot.swap");
        return true;
    }

    void ApplySwap(Vector3 realPos, Vector3 d1, Vector3 d2)
    {
        Swaps++;
        slamStart = -1f; // a switched account forgets its windup
        calmUntil = Time.time + SwapCalm;
        Debug.Log($"[Boss] {BossName} switches account (swaps={Swaps}).");
        if (Application.isPlaying) { AccountDecoy.Spawn(gameObject, d1); AccountDecoy.Spawn(gameObject, d2); }
        transform.position = realPos;
        DiabloJuice.OnBlast(realPos);
    }

    [ClientRpc]
    void SwapClientRpc(Vector3 realPos, Vector3 d1, Vector3 d2)
    {
        if (IsServer) return;
        ApplySwap(realPos, d1, d2);
    }

    /// <summary>Phase-2 trigger (headless-callable): summons 3 husks once.</summary>
    public void EnterPhaseTwo()
    {
        if (phaseTwo) return;
        phaseTwo = true;
        PhaseTwoEntries++;
        swapAnchor = transform.position;
        afkUntil = float.NegativeInfinity;
        Debug.Log($"[Boss] {BossName} enters phase 2 (adds={PhaseTwoEntries}).");
        try { DiabloAudio.PlayBossRoar(); } catch { }
        try { MusicDirector.Ensure().PlayBoss(); } catch { }
        StoryBarks.Say("abbot.phase2");
        PresentationVfx.PhaseTwoBurst(transform.position);
        // Showcase only where the story layer ticks the director to its end (real scenes).
        if (FindFirstObjectByType<StoryDirector>() != null)
            CutsceneDirector.TryStartPhaseTwoShowcase("intro.abbot", Time.time);
        if (IsSpawned)
        {
            if (!IsServer) return;
            Phase.Value = 2;
            PhaseTwoClientRpc();
        }
        else if (!Diablo.IsLocalAuthority() && !Diablo.IsSolo()) return;
        // Spawn on the server (replicates to clients when spawned); solo spawns locally.
        var nm = NetworkManager.Singleton;
        bool netServer = nm != null && nm.IsListening && nm.IsServer;
        for (int i = 0; i < 3; i++)
        {
            float a = i * Mathf.PI * 2f / 3f;
            var pos = transform.position + new Vector3(Mathf.Cos(a) * 2.5f, 0.05f, Mathf.Sin(a) * 2.5f);
            SpawnHusk($"Husk_Summon_{i}_{PhaseTwoEntries}", pos, netServer, summonModel);
        }
    }

    [ClientRpc]
    void PhaseTwoClientRpc()
    {
        if (IsServer) return;
        StoryBarks.Say("abbot.phase2");
        DiabloJuice.OnBlast(transform.position);
        PresentationVfx.PhaseTwoBurst(transform.position);
    }

    [ClientRpc]
    void SlamTelegraphClientRpc()
    {
        if (IsServer) return;
        DiabloJuice.OnBlast(transform.position);
        PresentationVfx.BossTelegraph(transform.position, SlamRadius);
    }

    void ResolveSlam()
    {
        var hero = AcquireHero();
        if (hero == null) return;
        if (Planar(hero) <= SlamRadius)
        {
            var hp = hero.GetComponent<PlayerHealth>();
            int slam = DifficultyProfile.Current.ScaleDamage(SlamDamage);
            if (hp != null) hp.TakeDamage(slam, transform.position);
            Feel.Fire(FeelEvent.PlayerHurt, hero.position, null, slam);
        }
        DiabloJuice.OnBlast(transform.position);
        if (phaseTwo) FireFan(hero);
    }

    void FireFan(Transform hero)
    {
        if (!Diablo.IsLocalAuthority() && !Diablo.IsSolo()) return;
        var from = transform.position + Vector3.up * 1.4f;
        var baseDir = hero.position - from;
        baseDir.y = 0f;
        if (baseDir.sqrMagnitude < 0.0001f) baseDir = Vector3.forward;
        baseDir.Normalize();
        for (int i = -1; i <= 1; i++)
        {
            var dir = Quaternion.Euler(0f, i * 20f, 0f) * baseDir;
            DiabloProjectile.Spawn(DiabloSkills.Skill.Fireball, from, dir, transform,
                RangedCaster.ShotDamage, 11f, 18f, 0f, hostile: true);
        }
    }

    /// <summary>
    /// Boss death bookkeeping: kill counter, drop line, session screen.
    /// Loot/XP itself already ran through <see cref="EnemyHealth"/> with
    /// <see cref="LootTier.Boss"/> (guaranteed Rare+, 150–250 gold).
    /// </summary>
    public void OnBossDeath(GameObject hero)
    {
        if (dead) return;
        dead = true;
        BossesKilled++;
        // sloplike-boss-uniques: the Geister-Pilot drops from its own pool.
        var bossDrops = BossUniqueDrops.OnBossKilled(BossUniqueCatalog.Boss.GhostPilot, transform.position);
        if (bossDrops.Count > 0) LastBossDrop = LootDrop.PrettyName(bossDrops[0].uniqueId);
        if (string.IsNullOrEmpty(LastBossDrop)) LastBossDrop = Loc.T("loot.cache.boss");
        Debug.Log($"[Boss] {BossName} slain (kills={BossesKilled}, drop={LastBossDrop}).");
        // sloplike-team-autoplay K1: Kindled unlocks on the Thewes kill
        // (StoryDirector.BookFinalBossKill), no longer here.
        // act-one S1: the Abbot opens the Cinder Kiln.
        bool kilnOpened = RunProfile.Act.Unlock(ActProgress.Kiln);
        if (kilnOpened) UnityEngine.Debug.Log("[Act] Cinder Kiln unlocked.");
        if (kilnOpened && hero != null && Diablo.IsLocalAuthority()) SaveService.SaveNow(hero);
        // S5: clients autosave their own hero on the shared boss kill, like solo.
        var relay = DiabloNetworkPlayer.HostRelay();
        if (relay != null) relay.BroadcastBossKill();
        SessionComplete.Show(hero, LastBossDrop);
    }

    float Planar(Transform hero)
    {
        var d = hero.position - transform.position;
        d.y = 0f;
        return d.magnitude;
    }

    /// <summary>Hero object for the session screen (death-dispatch path).</summary>
    public GameObject HeroObject()
    {
        var h = AcquireHero();
        return h != null ? h.gameObject : null;
    }

    /// <summary>S2 co-op targeting: nearest living hero.</summary>
    public Transform AcquireHero() =>
        HitValidator.NearestLivingPlayer(transform.position) ?? HeroLocator.Hero();

    /// <summary>Ash-grey summon colour (URP Lit).</summary>
    public static readonly Color SummonTint = new Color(0.32f, 0.29f, 0.27f);

    static void SpawnHusk(string name, Vector3 pos, bool netServer, GameObject model)
    {
        // Skeleton body (sloplike-companion-rendering): explicit builder
        // model wins, else the scene husk template, else a URP-tinted capsule
        // (never the bare default material that renders magenta).
        HuskModelLibrary.SpawnHusk(name, pos, 1f, 5, LootTier.Normal, 1, model, netServer);
    }

    /// <summary>Reset run state (scene load / headless tests).</summary>
    public static void ResetRun()
    {
        BossesKilled = 0;
        PhaseTwoEntries = 0;
        AfkWindows = 0;
        Swaps = 0;
        AfkBonusHits = 0;
        LastBossDrop = "";
    }
}

/// <summary>Floating "AFK" over the ghost pilot during the bot break.</summary>
public static class AbbotAfkMarker
{
    public static void Show(Transform boss, float seconds)
    {
        var go = new GameObject("AbbotAfk");
        go.transform.SetParent(boss, false);
        go.transform.localPosition = new Vector3(0f, 2.6f, 0f);
        var tm = go.AddComponent<TextMesh>();
        tm.text = "AFK";
        tm.fontSize = 64;
        tm.characterSize = 0.06f;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.color = new Color(0.7f, 0.9f, 1f);
        var font = DiabloUIFactory.DisplayFont; // art bible font, never the engine default
        if (font != null)
        {
            tm.font = font;
            go.GetComponent<MeshRenderer>().sharedMaterial = font.material;
        }
        go.AddComponent<FaceCamera>();
        Object.Destroy(go, seconds);
    }

    sealed class FaceCamera : MonoBehaviour
    {
        void LateUpdate()
        {
            var cam = Camera.main;
            if (cam != null) transform.rotation = cam.transform.rotation;
        }
    }
}

/// <summary>
/// Ghost-pilot decoy account: a frozen copy of the boss's visible meshes
/// (no collider, no health) that fades after <see cref="BossController.DecoyLife"/> s.
/// </summary>
public sealed class AccountDecoy : MonoBehaviour
{
    public static int Shown;

    public static GameObject Spawn(GameObject boss, Vector3 at)
    {
        Shown++;
        var go = new GameObject("AccountDecoy");
        go.transform.SetPositionAndRotation(at, boss.transform.rotation);
        float s = Mathf.Max(0.01f, boss.transform.lossyScale.x);
        go.transform.localScale = Vector3.one * s;
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        Material mat = null;
        if (shader != null)
        {
            mat = new Material(shader) { color = new Color(0.55f, 0.6f, 0.75f) };
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", new Color(0.3f, 0.35f, 0.6f));
        }
        foreach (var smr in boss.GetComponentsInChildren<SkinnedMeshRenderer>())
        {
            if (!smr.enabled || smr.sharedMesh == null) continue;
            var mesh = new Mesh();
            smr.BakeMesh(mesh, true); // world-scaled vertices
            var part = new GameObject("DecoyPart");
            part.transform.SetParent(go.transform, false);
            part.transform.localPosition = boss.transform.InverseTransformPoint(smr.transform.position);
            part.transform.localRotation = Quaternion.Inverse(boss.transform.rotation) * smr.transform.rotation;
            part.transform.localScale = Vector3.one / s;
            part.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = part.AddComponent<MeshRenderer>();
            if (mat != null) r.sharedMaterial = mat;
        }
        Destroy(go, BossController.DecoyLife);
        return go;
    }

    public static void ResetRun() => Shown = 0;
}
