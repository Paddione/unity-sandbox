using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// One sector run (sloplike-sector-runs D3–D5): teleports the hero to an arena,
/// spawns three waves with the existing behaviour roles and elite affixes,
/// counts down <see cref="SectorRules.TimeLimit"/>, and ends with a reward
/// chest (cleared) or a return to Lantern Hold without reward (time out,
/// death). Authority only (solo or host); spawns go through
/// <see cref="HuskModelLibrary.SpawnHusk"/> so co-op clients see the enemies.
/// </summary>
public sealed class SectorRun : MonoBehaviour
{
    public enum Phase { Running, Cleared, Returning, Failed }

    public const string DronePrefix = "Sector Drone_";
    public const string WardenName = "Sector Warden";
    public const string HudName = "SectorRunHud";
    /// <summary>Seconds between opening the chest and the trip home.</summary>
    public const float ReturnDelay = 6f;

    public static SectorRun Active { get; private set; }
    public static int Started, Cleared, Failed;
    /// <summary>Autosave on clear (tests switch it off to keep the editor save file untouched).</summary>
    public static bool SaveOnClear = true;

    public int Tier { get; private set; }
    public int Seed { get; private set; }
    public int Arena { get; private set; }
    public int Wave { get; private set; }
    public float TimeLeft { get; private set; }
    public Phase State { get; private set; }
    public float ReturnAt { get; private set; } = -1f;
    public SectorCache Cache { get; private set; }
    public IReadOnlyList<EnemyHealth> WaveEnemies => wave;
    /// <summary>Zone enemies removed from the arena when the run began.</summary>
    public int Sealed { get; private set; }

    readonly List<EnemyHealth> wave = new List<EnemyHealth>();
    GameObject hero;
    PlayerHealth heroHealth;
    int deathsAtStart;
    int spawned;
    Text hudTitle, hudLine, hudTimer;

    /// <summary>Reset the static counters (autoplay, tests).</summary>
    public static void ResetRun()
    {
        Started = Cleared = Failed = 0;
        if (Active != null) Destroy(Active.gameObject);
        Active = null;
    }

    /// <summary>Start tier <paramref name="tier"/> for <paramref name="heroGo"/>. Null when a run is
    /// active, the tier is out of range or this peer is not the authority.</summary>
    public static SectorRun Begin(GameObject heroGo, int tier, int seed)
    {
        if (Active != null || heroGo == null) return null;
        if (!SectorRules.CanStart(tier, RunProfile.SectorBest)) return null;
        if (!Diablo.IsLocalAuthority()) return null;
        var go = new GameObject("SectorRun");
        var run = go.AddComponent<SectorRun>();
        run.Init(heroGo, tier, seed);
        return run;
    }

    void Init(GameObject heroGo, int tier, int seed)
    {
        Active = this;
        Started++;
        hero = heroGo;
        heroHealth = hero.GetComponent<PlayerHealth>();
        deathsAtStart = heroHealth != null ? heroHealth.Deaths : 0;
        Tier = tier;
        Seed = seed;
        Arena = SectorRules.ArenaIndex(RunProfile.RunSeed, Started - 1);
        TimeLeft = SectorRules.TimeLimit;
        State = Phase.Running;
        BuildHud();
        ZoneTravel.TeleportHero(hero, SectorRules.ArrivalFor(Arena));
        Sealed = SealArena(SectorRules.Arenas[Arena]);
        SpawnWave(0);
        Debug.Log($"[Sector] start tier={tier} arena={Arena} seed={seed} sealed={Sealed}");
    }

    void Update() => Tick(Time.deltaTime);

    /// <summary>Advance the run by <paramref name="dt"/> seconds (Update; tests drive it directly).</summary>
    public void Tick(float dt)
    {
        if (State == Phase.Running)
        {
            TimeLeft -= dt;
            if (heroHealth != null && heroHealth.Deaths > deathsAtStart) { Fail("death"); return; }
            if (hero == null) { Fail("nohero"); return; }
            if (TimeLeft <= 0f) { TimeLeft = 0f; Fail("time"); return; }
            wave.RemoveAll(e => e == null || e.IsDead);
            if (wave.Count == 0)
            {
                if (Wave + 1 < SectorRules.WaveSizes.Length) SpawnWave(Wave + 1);
                else Clear();
            }
        }
        else if (State == Phase.Returning && Time.time >= ReturnAt)
        {
            ReturnHome();
            Finish();
        }
        RefreshHud();
    }

    void SpawnWave(int index)
    {
        Wave = index;
        var centre = SectorRules.Arenas[Arena];
        var kinds = SectorRules.WaveKinds(index);
        int total = kinds.Count + (index == SectorRules.WaveSizes.Length - 1 ? 1 : 0);
        for (int i = 0; i < kinds.Count; i++)
        {
            bool elite = i == 0;
            var e = Spawn(DronePrefix + (++spawned), SectorRules.SpawnSpot(centre, i, total),
                elite ? SectorRules.EliteHpMul : 1f, elite ? 2 : 0, elite ? LootTier.Elite : LootTier.Normal, elite ? 1.25f : 1f);
            if (e == null) continue;
            AddRole(e.gameObject, kinds[i]);
            if (elite) e.gameObject.AddComponent<EliteAffix>().kind = EliteAffix.ForIndex(index + Tier);
        }
        if (index == SectorRules.WaveSizes.Length - 1)
        {
            var w = Spawn(WardenName, SectorRules.SpawnSpot(centre, kinds.Count, total),
                SectorRules.WardenHpMul, 3, LootTier.Elite, 1.5f);
            if (w != null)
            {
                w.gameObject.AddComponent<EliteAffix>().kind = EliteAffix.ForIndex(Tier);
                w.gameObject.AddComponent<EliteAffix>().kind = EliteAffix.ForIndex(Tier + 1);
            }
        }
        Debug.Log($"[Sector] wave {index + 1}/{SectorRules.WaveSizes.Length} enemies={wave.Count}");
    }

    /// <summary>
    /// Seal the arena: the zone's own enemies within <see cref="SectorRules.SealRadius"/>
    /// leave, so the waves are the whole fight and "cleared" means cleared.
    /// Bosses (any component named *Boss*) stay untouched.
    /// </summary>
    static int SealArena(Vector3 centre)
    {
        int n = 0;
        float r2 = SectorRules.SealRadius * SectorRules.SealRadius;
        foreach (var e in Object.FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
        {
            if (e == null || e.IsDead) continue;
            var d = e.transform.position - centre;
            d.y = 0f;
            if (d.sqrMagnitude > r2 || IsBoss(e.gameObject)) continue;
            var no = e.GetComponent<Unity.Netcode.NetworkObject>();
            if (no != null && no.IsSpawned) no.Despawn(true);
            else Destroy(e.gameObject);
            n++;
        }
        return n;
    }

    static bool IsBoss(GameObject go)
    {
        foreach (var c in go.GetComponents<MonoBehaviour>())
            if (c != null && c.GetType().Name.Contains("Boss")) return true;
        return false;
    }

    EnemyHealth Spawn(string name, Vector3 at, float hpMul, int dmgBonus, LootTier tier, float scale)
    {
        var nm = Unity.Netcode.NetworkManager.Singleton;
        bool listening = nm != null && nm.IsListening;
        var go = HuskModelLibrary.SpawnHusk(name, at, scale, SectorRules.EnemyHP(Tier, hpMul), tier,
            SectorRules.EnemyDamage(Tier, dmgBonus), null, netServer: listening);
        var health = go != null ? go.GetComponent<EnemyHealth>() : null;
        if (health != null) wave.Add(health);
        return health;
    }

    static void AddRole(GameObject e, SectorRules.Kind kind)
    {
        switch (kind)
        {
            case SectorRules.Kind.Leap: e.AddComponent<Leaper>(); break;
            case SectorRules.Kind.Support: e.AddComponent<Mender>(); break;
            case SectorRules.Kind.Summoner: e.AddComponent<Summoner>(); break;
        }
    }

    void Clear()
    {
        State = Phase.Cleared;
        Cleared++;
        RunProfile.SectorBest = Mathf.Max(RunProfile.SectorBest, Tier);
        var at = SectorRules.Arenas[Arena] + new Vector3(0f, 0f, 3f);
        Cache = SectorCache.Spawn(at, this);
        if (hero != null && SaveOnClear) SaveService.SaveNow(hero);
        Debug.Log($"[Sector] cleared tier={Tier} best={RunProfile.SectorBest} timeLeft={TimeLeft:0.0}");
    }

    /// <summary>The chest spilled its items: head home after <see cref="ReturnDelay"/>.</summary>
    public void OnCacheOpened()
    {
        if (State != Phase.Cleared) return;
        State = Phase.Returning;
        ReturnAt = Time.time + ReturnDelay;
    }

    void Fail(string why)
    {
        State = Phase.Failed;
        Failed++;
        foreach (var e in wave)
            if (e != null && !e.IsDead) Destroy(e.gameObject);
        wave.Clear();
        if (why != "death") ReturnHome(); // death already respawned the hero in Lantern Hold
        Debug.Log($"[Sector] failed tier={Tier} reason={why}");
        Finish();
    }

    void ReturnHome()
    {
        if (hero == null) return;
        var spawn = GameObject.Find("CoopSpawn_0");
        ZoneTravel.TeleportHero(hero, spawn != null ? spawn.transform.position : new Vector3(0f, 0.1f, 11f));
    }

    void Finish()
    {
        if (Active == this) Active = null;
        Destroy(gameObject);
    }

    void OnDestroy()
    {
        if (Active == this) Active = null;
    }

    // ---- HUD ----------------------------------------------------------------

    void BuildHud()
    {
        var canvasGo = new GameObject(HudName, typeof(RectTransform));
        canvasGo.transform.SetParent(transform, false);
        DiabloUIFactory.ConfigureOverlayCanvas(canvasGo, 12, raycaster: false);
        var panel = HudChrome.MenuPanel(canvasGo.transform, "SectorPanel", new Vector2(420f, 96f));
        panel.anchorMin = panel.anchorMax = new Vector2(0.5f, 1f);
        panel.pivot = new Vector2(0.5f, 1f);
        panel.anchoredPosition = new Vector2(0f, -18f);
        hudTitle = HudChrome.Display(panel, "Title", "", 20, DiabloPalette.TrimGold, TextAnchor.MiddleCenter);
        HudChrome.TopLeft(hudTitle.rectTransform, 0f, 10f, 420f, 28f);
        hudLine = HudChrome.Body(panel, "Line", "", 16, DiabloPalette.Parchment, TextAnchor.MiddleCenter);
        HudChrome.TopLeft(hudLine.rectTransform, 0f, 40f, 420f, 22f);
        hudTimer = HudChrome.Display(panel, "Timer", "", 18, DiabloPalette.Parchment, TextAnchor.MiddleCenter);
        HudChrome.TopLeft(hudTimer.rectTransform, 0f, 64f, 420f, 24f);
        RefreshHud();
    }

    void RefreshHud()
    {
        if (hudTitle == null) return;
        hudTitle.text = Loc.F("sector.hud.title", Tier);
        int secs = Mathf.CeilToInt(TimeLeft);
        switch (State)
        {
            case Phase.Running:
                hudLine.text = Loc.F("sector.hud.wave", Wave + 1, SectorRules.WaveSizes.Length, wave.Count);
                hudTimer.text = $"{secs / 60}:{secs % 60:00}";
                hudTimer.color = TimeLeft < 30f ? DiabloPalette.MenuDangerText : DiabloPalette.Parchment;
                break;
            case Phase.Cleared:
                hudLine.text = Loc.T("sector.hud.cleared");
                hudTimer.text = Loc.T("sector.hud.open");
                hudTimer.color = DiabloPalette.TrimGold;
                break;
            case Phase.Returning:
                hudLine.text = Loc.T("sector.hud.cleared");
                hudTimer.text = Loc.F("sector.hud.return", Mathf.Max(0, Mathf.CeilToInt(ReturnAt - Time.time)));
                break;
        }
    }
}
