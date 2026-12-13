using UnityEngine;

/// <summary>
/// Elite affixes (sloplike-enemy-variety): one per elite, chosen in the builder.
/// Schnell: moves and recovers faster (wind-up stays at least 0.4 s).
/// Gepanzert: directed hits lose <see cref="ArmorShare"/> (never below 1).
/// Explosiv: on death a ring fills for <see cref="BlastDelay"/> seconds, then
/// hits heroes inside <see cref="BlastRadius"/>. The target bar shows the affix.
/// </summary>
public sealed class EliteAffix : MonoBehaviour, IDamageFilter, IEnemyDeathHook
{
    public enum Kind { Swift, Armored, Volatile }

    public const float SwiftSpeed = 1.5f;
    public const float ArmorShare = 0.4f;
    public const float BlastDelay = 0.8f;
    public const float BlastRadius = 2.6f;
    public const int BlastDamage = 3;

    public Kind kind;

    public static int Blasts;
    public static int BlastHits;
    public static int ArmorAbsorbed;

    public static void ResetRun()
    {
        Blasts = 0;
        BlastHits = 0;
        ArmorAbsorbed = 0;
    }

    /// <summary>Loc key of the affix (target bar prefix).</summary>
    public string LocKey => kind switch
    {
        Kind.Swift => "affix.elite.swift",
        Kind.Armored => "affix.elite.armored",
        _ => "affix.elite.volatile",
    };

    /// <summary>Builder rotation: elites in one zone cycle through the kinds.</summary>
    public static Kind ForIndex(int i) => (Kind)(((i % 3) + 3) % 3);

    void Start()
    {
        if (kind != Kind.Swift) return;
        var attack = GetComponent<EnemyAttack>();
        if (attack != null) attack.speedScale = SwiftSpeed;
    }

    public int Filter(int amount, Vector3 from)
    {
        if (kind != Kind.Armored || amount <= 1) return amount;
        int kept = Mathf.Max(1, Mathf.RoundToInt(amount * (1f - ArmorShare)));
        ArmorAbsorbed += amount - kept;
        return kept;
    }

    public void OnEnemyDeath()
    {
        if (kind != Kind.Volatile) return;
        Blasts++;
        AffixBlast.Spawn(transform.position);
    }
}

/// <summary>Delayed ring blast of a volatile elite (telegraphed, local authority applies).</summary>
public sealed class AffixBlast : MonoBehaviour
{
    float bornAt;

    public static AffixBlast Spawn(Vector3 at)
    {
        var go = new GameObject("AffixBlast");
        go.transform.position = at;
        var b = go.AddComponent<AffixBlast>();
        b.bornAt = Time.time;
        AttackTelegraph.Ring(at, EliteAffix.BlastRadius, EliteAffix.BlastDelay);
        return b;
    }

    void Update()
    {
        if (Time.time - bornAt < EliteAffix.BlastDelay) return;
        DiabloJuice.OnBlast(transform.position);
        if (Diablo.IsLocalAuthority())
            foreach (var hp in Object.FindObjectsByType<PlayerHealth>(FindObjectsSortMode.None))
            {
                var d = hp.transform.position - transform.position;
                d.y = 0f;
                if (d.magnitude > EliteAffix.BlastRadius || hp.CurrentHP <= 0f) continue;
                int dmg = DifficultyProfile.Current.ScaleDamage(EliteAffix.BlastDamage);
                hp.TakeDamage(dmg, transform.position);
                if (PlayerHealth.EvadedThisFrame) continue;
                EliteAffix.BlastHits++;
                Feel.Fire(FeelEvent.PlayerHurt, hp.transform.position, null, dmg);
            }
        Destroy(gameObject);
    }
}
