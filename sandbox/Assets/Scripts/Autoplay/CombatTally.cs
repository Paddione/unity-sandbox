using UnityEngine;

/// <summary>
/// sloplike-run-review-polish K5: run-wide tally of attacks aimed at a hero. Melee
/// windups (<see cref="EnemyAttack"/>) and boss signature zones (<see cref="SignatureZone"/>)
/// count as started attacks; one that resolves without landing on the hero (out of
/// reach, outside the zone, dashed through) counts as dodged. The balance probe reads
/// the time since the last attack start to split fights into pressure and idle time.
/// </summary>
public static class CombatTally
{
    public static int AttacksStarted { get; private set; }
    public static int Dodges { get; private set; }
    /// <summary><see cref="Time.time"/> of the latest attack start, negative before the first.</summary>
    public static float LastAttackAt { get; private set; } = -1f;

    public static void AttackStarted()
    {
        AttacksStarted++;
        LastAttackAt = Time.time;
    }

    public static void Dodged() => Dodges++;

    public static void ResetRun()
    {
        AttacksStarted = 0;
        Dodges = 0;
        LastAttackAt = -1f;
    }
}
