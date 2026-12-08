using UnityEngine;

/// <summary>
/// Flickerin (sloplike-enemy-variety, role Unterstützer): stays behind its pack,
/// keeps <see cref="HoldDistance"/> from the hero and every <see cref="Interval"/>
/// seconds mends the most wounded ally within <see cref="Range"/>: a lane from
/// mender to ally fills for <see cref="Channel"/> seconds, then the ally regains
/// <see cref="HealFraction"/> of its max HP (host/solo writes HP; NetHP replicates).
/// Killing the mender first is the answer.
/// </summary>
public sealed class Mender : MonoBehaviour
{
    public const float AggroRange = 10f;
    public const float HoldDistance = 7f;
    public const float Range = 10f;
    public const float Interval = 4f;
    public const float Channel = 0.8f;
    public const float HealFraction = 0.35f;
    public const float WalkSpeed = 2f;

    public static int Heals;
    public static int HealedHP;

    public EnemyHealth Patient { get; private set; }
    public bool Channeling { get; private set; }
    float channelSince;
    float nextHeal;

    public static void ResetRun()
    {
        Heals = 0;
        HealedHP = 0;
    }

    void Update()
    {
        var hero = HitValidator.NearestLivingPlayer(transform.position);
        if (hero == null) hero = HeroLocator.Solo();
        Tick(Time.time, Time.deltaTime, hero);
    }

    public void Tick(float now, float dt, Transform hero)
    {
        if (hero == null) { Channeling = false; return; }
        var flat = hero.position - transform.position;
        flat.y = 0f;
        if (flat.magnitude > AggroRange || EnemyRoles.InPlaza(hero.position)) { Channeling = false; return; }
        if (flat.sqrMagnitude > 0.0001f) transform.rotation = Quaternion.LookRotation(flat);
        // Keep the hold band: back off when the hero closes in.
        if (flat.magnitude < HoldDistance - 1f) transform.position -= flat.normalized * WalkSpeed * dt;

        if (Channeling)
        {
            if (Patient == null || Patient.IsDead) { Channeling = false; return; }
            if (now - channelSince >= Channel)
            {
                Channeling = false;
                if (Diablo.IsLocalAuthority())
                {
                    int amount = Mathf.Max(1, Mathf.RoundToInt(Patient.maxHP * HealFraction));
                    int healed = Patient.Heal(amount);
                    if (healed > 0)
                    {
                        Heals++;
                        HealedHP += healed;
                    }
                }
            }
            return;
        }
        if (now < nextHeal) return;
        var patient = MostWounded();
        if (patient == null) return;
        Patient = patient;
        Channeling = true;
        channelSince = now;
        nextHeal = now + Interval;
        var to = patient.transform.position - transform.position;
        AttackTelegraph.Line(transform.position, to, to.magnitude, 0.6f, Channel, AttackTelegraph.Tint.Mend);
    }

    /// <summary>Most wounded living ally in range (below full HP; never itself or a boss).</summary>
    public EnemyHealth MostWounded()
    {
        EnemyHealth best = null;
        float bestFrac = 1f;
        foreach (var e in Object.FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
        {
            if (e == null || e.IsDead || e.gameObject == gameObject || e.tier == LootTier.Boss) continue;
            var d = e.transform.position - transform.position;
            d.y = 0f;
            if (d.magnitude > Range) continue;
            float f = e.HPFraction();
            if (f < bestFrac - 0.001f) { bestFrac = f; best = e; }
        }
        return best;
    }
}
