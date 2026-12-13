using UnityEngine;

/// <summary>
/// Springer (sloplike-enemy-variety, role Sprung): keeps a mid distance, paints a
/// landing ring on the hero's spot for <see cref="Telegraph"/> seconds, then leaps
/// there in an arc. A hero still inside <see cref="LandRadius"/> on landing takes
/// <see cref="LandDamage"/> (local authority, dash I-frames evade). Afterwards it
/// recovers for <see cref="Recover"/> seconds. Simulated per peer like every husk;
/// damage applies on the host/solo only.
/// </summary>
public sealed class Leaper : MonoBehaviour
{
    public const float AggroRange = 10f;
    public const float MinLeap = 3f;
    public const float MaxLeap = 7f;
    public const float Telegraph = 0.8f;
    public const float Airtime = 0.45f;
    public const float LandRadius = 2.2f;
    public const int LandDamage = 3;
    public const float Recover = 1.6f;
    public const float WalkSpeed = 2.2f;
    public const float ArcHeight = 2.5f;

    public enum State { Idle, Approach, Telegraph, Air, Recover }

    public static int Leaps;
    public static int HeroHits;

    public State Current { get; private set; } = State.Idle;
    /// <summary>Landing point of the running telegraph or leap.</summary>
    public Vector3 Target { get; private set; }
    float stateSince;
    Vector3 from;

    public static void ResetRun()
    {
        Leaps = 0;
        HeroHits = 0;
    }

    void Update()
    {
        var self = transform.position;
        var hero = HitValidator.NearestLivingPlayer(self);
        if (hero == null) hero = HeroLocator.Solo();
        Tick(Time.time, Time.deltaTime, hero);
    }

    /// <summary>State machine step (headless-callable with explicit time).</summary>
    public void Tick(float now, float dt, Transform hero)
    {
        if (hero != null && EnemyRoles.InPlaza(hero.position) && Current != State.Air)
        {
            Current = State.Idle;
            return;
        }
        Vector3 flat = hero != null ? hero.position - transform.position : Vector3.zero;
        flat.y = 0f;
        float dist = flat.magnitude;
        switch (Current)
        {
            case State.Idle:
            case State.Approach:
                if (hero == null || dist > AggroRange) { Current = State.Idle; return; }
                Current = State.Approach;
                if (flat.sqrMagnitude > 0.0001f) transform.rotation = Quaternion.LookRotation(flat);
                if (dist > MaxLeap) transform.position += flat.normalized * Mathf.Min(WalkSpeed * dt, dist - MaxLeap);
                else if (dist < MinLeap) transform.position -= flat.normalized * WalkSpeed * dt;
                else
                {
                    Current = State.Telegraph;
                    stateSince = now;
                    Target = new Vector3(hero.position.x, transform.position.y, hero.position.z);
                    AttackTelegraph.Ring(Target, LandRadius, Telegraph);
                }
                break;
            case State.Telegraph:
                if (now - stateSince >= Telegraph)
                {
                    Current = State.Air;
                    stateSince = now;
                    from = transform.position;
                    Leaps++;
                }
                break;
            case State.Air:
                float t = Mathf.Clamp01((now - stateSince) / Airtime);
                var p = Vector3.Lerp(from, Target, t);
                p.y += Mathf.Sin(t * Mathf.PI) * ArcHeight;
                transform.position = p;
                if (t >= 1f)
                {
                    transform.position = Target;
                    Land(hero);
                    Current = State.Recover;
                    stateSince = now;
                }
                break;
            case State.Recover:
                if (now - stateSince >= Recover) Current = State.Approach;
                break;
        }
    }

    void Land(Transform hero)
    {
        DiabloJuice.AddTrauma(Target, 0.2f);
        if (hero == null || !Diablo.IsLocalAuthority()) return;
        var d = hero.position - Target;
        d.y = 0f;
        if (d.magnitude > LandRadius) return;
        var hp = hero.GetComponent<PlayerHealth>();
        if (hp == null) return;
        int dmg = DifficultyProfile.Current.ScaleDamage(LandDamage);
        hp.TakeDamage(dmg, Target);
        if (PlayerHealth.EvadedThisFrame) return;
        HeroHits++;
        Feel.Fire(FeelEvent.PlayerHurt, hero.position, null, dmg);
    }
}
