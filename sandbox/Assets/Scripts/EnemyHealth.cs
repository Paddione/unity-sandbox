using System.Collections;
using UnityEngine;
using Unity.Netcode;

/// <summary>
/// Hit points for Diablo husks (Q5). Death drops a pickup orb (Q3 semantics:
/// yellow sphere + <see cref="ToyTrigger"/> pickup mode) and increments the
/// shared kill counter. KayKit shares one material per pack, so the hit
/// flash uses a material instance (<c>renderer.material</c>), never the
/// shared asset.
/// Co-op S2: host-authoritative HP. The server owns <see cref="NetHP"/>
/// (read everyone, write server); clients mirror it and never apply damage
/// locally (they send intents via ServerRpc, validated by HitValidator).
/// Offline / unspawned (EditMode tests): plain local HP, same as before.
/// </summary>
public sealed class EnemyHealth : NetworkBehaviour
{
    public int maxHP = 3;
    public LootTier tier = LootTier.Normal;
    /// <summary>Source model for the corpse (builder sets the KayKit FBX; null = clone fallback).</summary>
    public GameObject corpseModel;

    /// <summary>Replicated HP (server writes, everyone reads). 0 = dead.</summary>
    public readonly NetworkVariable<int> NetHP = new NetworkVariable<int>(0,
        NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    public static int HusksKilled;
    /// <summary>sloplike-balance-progression: damage applied to enemies on this authority (party total).</summary>
    public static int DamageDealt;
    public static int OrbsDropped;
    public static int ItemsDropped;

    int hp;
    bool dead;
    /// <summary>True once the enemy fell (gear-slots S5 burst skips corpses).</summary>
    public bool IsDead => dead;

    /// <summary>Local HP (mirrors NetHP when spawned).</summary>
    public int CurrentHP => hp;

    /// <summary>True while alive (validator seam).</summary>
    public bool IsAlive => !dead;

    void Awake()
    {
        // replayability S4: scene enemies scale by difficulty when they wake
        // (play mode only, so builder/edit-mode values stay unscaled).
        baseMaxHP = maxHP;
        if (Application.isPlaying) maxHP = DifficultyProfile.Current.ScaleHP(maxHP);
        hp = maxHP;
    }

    int baseMaxHP;

    /// <summary>Unscaled max HP (builder or <see cref="SetTier"/> value).</summary>
    public int BaseMaxHP => baseMaxHP;

    /// <summary>
    /// Bring an untouched scene boss to the balance table's HP (sloplike-run-review-polish K5):
    /// tuning lives in <see cref="BalanceTable"/>, not in the versioned scene. A boss already
    /// hurt or at that value stays as it is.
    /// </summary>
    public bool EnsureBaseMaxHP(int tableHP)
    {
        if (dead || tableHP <= 0 || baseMaxHP == tableHP || hp < maxHP) return false;
        SetTier(tableHP, tier);
        return true;
    }

    /// <summary>
    /// sloplike-team-autoplay K3: a dedicated server adopts the party's difficulty after
    /// its scene enemies woke; living enemies rescale from their unscaled HP, keeping the
    /// share of HP they still have. Returns how many changed.
    /// </summary>
    public static int RescaleAll()
    {
        int n = 0;
        foreach (var e in FindObjectsByType<EnemyHealth>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (e == null || e.dead || e.baseMaxHP <= 0) continue;
            int newMax = DifficultyProfile.Current.ScaleHP(e.baseMaxHP);
            if (newMax == e.maxHP) continue;
            e.hp = e.hp >= e.maxHP ? newMax : Mathf.Max(1, Mathf.RoundToInt(e.hp * (float)newMax / Mathf.Max(1, e.maxHP)));
            e.maxHP = newMax;
            if (e.IsSpawned && e.IsServer) e.NetHP.Value = e.hp;
            n++;
        }
        return n;
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            NetHP.Value = Mathf.Max(hp, 0);
        }
        else if (NetHP.Value > 0)
        {
            hp = NetHP.Value;
        }
        NetHP.OnValueChanged += OnNetHPChanged;
    }

    public override void OnNetworkDespawn()
    {
        NetHP.OnValueChanged -= OnNetHPChanged;
    }

    void OnNetHPChanged(int oldV, int newV)
    {
        if (IsServer) return; // server already applied locally
        hp = newV;
        if (newV <= 0)
        {
            if (!dead)
            {
                dead = true;
                Feel.Fire(FeelEvent.EnemyDeath, transform.position, gameObject);
            }
            return;
        }
        if (newV < oldV) // heals (Flickerin) mirror without a flinch
        {
            PlayHitReaction();
            Feel.Note(FeelEvent.Hit, FeelChannel.Motion); // the client's share of the hit (numbers come by RPC)
        }
    }

    /// <summary>
    /// sloplike-enemy-variety: restore up to <paramref name="amount"/> HP (capped at max).
    /// Authority only (host/solo/unspawned); clients mirror NetHP. Returns HP restored.
    /// </summary>
    public int Heal(int amount)
    {
        if (dead || amount <= 0) return 0;
        if (IsSpawned && NetworkManager.Singleton != null
            && NetworkManager.Singleton.IsListening && !IsServer) return 0;
        int before = hp;
        hp = Mathf.Min(maxHP, hp + amount);
        if (IsSpawned && IsServer) NetHP.Value = Mathf.Max(hp, 0);
        int healed = hp - before;
        if (healed > 0) Debug.Log($"[Diablo] {gameObject.name} mended +{healed} ({hp}/{maxHP}).");
        return healed;
    }

    /// <summary>Set tier HP after AddComponent (builder: elites, chests).</summary>
    public void SetTier(int tierMaxHP, LootTier lootTier)
    {
        // Runtime spawns (boss summons) scale here; the builder runs in edit mode.
        baseMaxHP = tierMaxHP;
        maxHP = Application.isPlaying ? DifficultyProfile.Current.ScaleHP(tierMaxHP) : tierMaxHP;
        hp = maxHP;
        tier = lootTier;
        if (IsSpawned && IsServer) NetHP.Value = Mathf.Max(hp, 0);
    }

    /// <summary>Damage entry point: local solo/host, server relay as client.</summary>
    public void RequestDamage(int amount, ulong attackerClientId, bool crit = false)
    {
        if (CutsceneDirector.CombatLocked) return;
        var nm = NetworkManager.Singleton;
        if (nm != null && nm.IsListening && !nm.IsServer)
        {
            var player = nm.SpawnManager.GetLocalPlayerObject();
            var relay = player != null ? player.GetComponent<DiabloNetworkPlayer>() : null;
            var netObj = GetComponent<NetworkObject>();
            if (relay != null && netObj != null && netObj.IsSpawned)
            {
                relay.SubmitAttackServerRpc(netObj.NetworkObjectId, amount);
                Feel.Fire(FeelEvent.Hit, transform.position, null, amount, crit); // attacker sees own numbers
                return;
            }
        }
        TakeDamage(amount, crit);
    }

    /// <summary>Fraction of max HP left (target bar), clamped.</summary>
    public float HPFraction() => Mathf.Clamp01((float)hp / maxHP);

    /// <summary>
    /// Shove away from the attacker (D2 pop, no physics: render transform
    /// follows immediately, queries use distance math, never triggers).
    /// </summary>
    public void ApplyKnockback(Vector3 fromPos, float distance)
    {
        if (CutsceneDirector.CombatLocked) return;
        if (dead || distance <= 0f) return;
        var push = transform.position - fromPos;
        push.y = 0f;
        if (push.sqrMagnitude < 0.0001f) push = Vector3.forward;
        push.Normalize();
        var p = transform.position + push * distance;
        p.y = transform.position.y;
        transform.position = p;
        // Keep PhysX colliders synced with transform knockback so immediate follow-up
        // strikes don't collide with the husk's pre-knockback ghost collider.
        Physics.SyncTransforms();
    }

    /// <summary>
    /// Directed damage (act-two-opening S2): every <see cref="IDamageFilter"/>
    /// on this enemy shapes the hit by its origin (Shardback glass shield),
    /// then the regular path applies it. Server/solo only filter; a spawned
    /// client keeps the early return of <see cref="TakeDamage(int, bool)"/>.
    /// </summary>
    public void TakeDamage(int amount, bool crit, Vector3 from)
    {
        if (CutsceneDirector.CombatLocked) return;
        if (dead) return;
        foreach (var f in GetComponents<IDamageFilter>()) amount = f.Filter(amount, from);
        TakeDamage(amount, crit);
    }

    /// <summary>
    /// Apply damage; kills at zero and drops a loot orb.
    /// S2 host-authoritative: spawned clients never apply directly (they mirror
    /// NetHP); the server applies and replicates. Offline/unspawned stays local.
    /// </summary>
    public void TakeDamage(int amount, bool crit = false)
    {
        if (CutsceneDirector.CombatLocked) return;
        if (dead) return;
        if (IsSpawned && NetworkManager.Singleton != null
            && NetworkManager.Singleton.IsListening && !IsServer) return;
        // sloplike-boss-uniques: orb-scanner mark and tensor-core rear hits scale the hit.
        var striker = DiabloJuice.StrikerThisFrame();
        amount = BossUniqueEffects.ShapeEnemyDamage(this, striker, amount);
        hp -= amount;
        DamageDealt += amount;
        BossUniqueEffects.OnEnemyDamaged(this, striker, amount);
        if (IsSpawned && IsServer) NetHP.Value = Mathf.Max(hp, 0);
        Feel.Fire(FeelEvent.Hit, transform.position, gameObject, amount, crit); // + flinch while alive
        // S3: host replicates the number including the crit flag; clients
        // never apply locally (early return above), they only render this.
        if (IsSpawned && NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer)
        {
            var relay = DiabloNetworkPlayer.HostRelay();
            if (relay != null) relay.BroadcastHit(transform.position, amount, crit);
        }
        Debug.Log($"[Diablo] {gameObject.name} took {amount} dmg ({Mathf.Max(hp, 0)}/{maxHP}).");
        if (hp <= 0)
        {
            Die();
            return;
        }
    }

    void Die()
    {
        dead = true;
        HusksKilled++;
        Feel.Fire(FeelEvent.EnemyDeath, transform.position, gameObject);
        DiabloProgression.AwardKill(tier, transform.position);
        GearUniqueEffects.OnKill(DiabloJuice.StrikerThisFrame(), transform.position);
        StoryDirector.BookKill(gameObject.name);
        Debug.Log($"[Diablo] {gameObject.name} died (kills={HusksKilled}).");
        DropLoot();
        // Bosses must bookkeep on death, not on the next Update poll: the
        // deferred Destroy can win the race and skip the overlay forever.
        var boss = GetComponent<BossController>();
        if (boss != null) boss.OnBossDeath(boss.HeroObject());
        foreach (var hook in GetComponents<IEnemyDeathHook>()) hook.OnEnemyDeath();
        DiabloCorpse.SpawnFrom(gameObject);
        var netObj = GetComponent<NetworkObject>();
        var nm = NetworkManager.Singleton;
        if (netObj != null && netObj.IsSpawned && nm != null && nm.IsServer)
        {
            // S3: let clients rebuild the corpse from their husk copy, then despawn.
            var relay = DiabloNetworkPlayer.HostRelay();
            if (relay != null) relay.BroadcastCorpse(netObj.NetworkObjectId);
            netObj.Despawn();
        }
        else
            Destroy(gameObject);
    }

    void DropLoot()
    {
        var rng = new System.Random();
        bool networked = NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening;
        var loot = LootDrop.SpawnLoot(transform.position + Vector3.up * 0.8f, tier, rng, networked);
        if (loot == null) DropOrb(); // no-drop roll: legacy orb keeps the Q3 loop alive
    }

    void DropOrb()
    {
        var orb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        OrbsDropped++;
        orb.name = $"DiabloOrb_{OrbsDropped}";
        orb.transform.position = transform.position + Vector3.up * 0.8f;
        orb.transform.localScale = new Vector3(0.7f, 0.7f, 0.7f);
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader != null) // dedicated server builds ship no shaders
            orb.GetComponent<Renderer>().sharedMaterial = new Material(shader) { color = new Color(1f, 0.85f, 0.2f) };
        orb.GetComponent<SphereCollider>().isTrigger = true;
        orb.AddComponent<ToyTrigger>().mode = ToyTrigger.Mode.Pickup;
    }

    /// <summary>sloplike-combat-feel: hit pause on the struck enemy only (real time, never
    /// <c>Time.timeScale</c>), so co-op clients feel the weight too.</summary>
    public const float HitPauseSeconds = 0.07f;
    /// <summary>Scale punch at the hit (back to 1 over the pause).</summary>
    public const float HitPunchScale = 1.1f;
    /// <summary>Hit reactions this run, all enemies (test seam).</summary>
    public static int HitReactions;
    /// <summary>True while this enemy's animator is held by a hit pause (test seam).</summary>
    public bool InHitPause { get; private set; }

    /// <summary>
    /// Hit feedback on every machine that renders this enemy: hit animation,
    /// red flash, a short animator pause and a scale punch. Solo/host call it
    /// from <see cref="TakeDamage(int, bool)"/>, clients from the NetHP mirror.
    /// </summary>
    /// <summary>Client: the server killed this husk (corpse RPC). Plays the death feel once.</summary>
    public void PlayRemoteDeath()
    {
        if (dead) return;
        dead = true;
        Feel.Fire(FeelEvent.EnemyDeath, transform.position, gameObject);
    }

    public void PlayHitReaction()
    {
        HitReactions++;
        var anim = GetComponent<HuskAnimator>();
        if (anim != null) anim.OnHit();
        if (!isActiveAndEnabled) return;
        StartCoroutine(Flash());
        StartCoroutine(HitPause());
    }

    IEnumerator HitPause()
    {
        if (InHitPause) yield break;
        InHitPause = true;
        var animator = GetComponentInChildren<Animator>();
        float speed = animator != null ? animator.speed : 1f;
        if (animator != null) animator.speed = 0f;
        var baseScale = transform.localScale;
        transform.localScale = baseScale * HitPunchScale;
        float start = Time.unscaledTime;
        while (Time.unscaledTime - start < HitPauseSeconds)
        {
            float t = (Time.unscaledTime - start) / HitPauseSeconds;
            transform.localScale = Vector3.Lerp(baseScale * HitPunchScale, baseScale, t);
            yield return null;
        }
        transform.localScale = baseScale;
        if (animator != null) animator.speed = speed;
        InHitPause = false;
    }

    /// <summary>Flashes counted (test seam: proves the flash reached a renderer).</summary>
    public int flashCount;

    IEnumerator Flash()
    {
        // KayKit husks carry their meshes on children; the root has no renderer.
        var rends = GetComponentsInChildren<Renderer>();
        if (rends.Length == 0) yield break;
        flashCount++;
        var mats = new Material[rends.Length];
        var colors = new Color[rends.Length];
        for (int i = 0; i < rends.Length; i++)
        {
            mats[i] = rends[i].material;
            colors[i] = mats[i].color;
            mats[i].color = new Color(1f, 0.25f, 0.25f);
        }
        yield return new WaitForSeconds(0.08f);
        for (int i = 0; i < mats.Length; i++)
            if (mats[i] != null) mats[i].color = colors[i];
    }

    /// <summary>Reset run state (scene load / headless tests).</summary>
    public static void ResetRun()
    {
        HitReactions = 0;
        HusksKilled = 0;
        DamageDealt = 0;
        OrbsDropped = 0;
        ItemsDropped = 0;
    }
}
