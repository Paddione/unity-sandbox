using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// sloplike-balance-progression: samples the autoplay hero's balance counters every frame
/// (damage taken, worst 5-s burst, deaths, level, flask drinks, party damage dealt) and hands
/// <see cref="AutoplayResult.RecordPhase"/> a snapshot per reached phase. In a mortal run
/// (no -autoplay-god) it also drinks the flask below 40 % HP like a player would.
/// </summary>
public sealed class AutoplayBalanceProbe : MonoBehaviour
{
    public const float BurstWindow = 5f;
    public const float DrinkBelow = 0.4f;
    /// <summary>K5: a fight second counts as idle once no attack started for this long.</summary>
    public const float IdleGap = 2.5f;
    const float DrinkRetry = 1.5f;

    PlayerHealth health;
    DiabloProgression progression;
    HealingFlask flask;
    bool mortal;
    float startedAt;
    float burstPeak;
    float nextDrink;
    int fightFrame = -10;
    float fightSeconds, idleSeconds;
    readonly Queue<(float t, float taken)> samples = new Queue<(float, float)>();

    public void Bind(GameObject hero, bool mortalRun)
    {
        health = hero.GetComponent<PlayerHealth>();
        progression = hero.GetComponent<DiabloProgression>();
        flask = HealingFlask.For(hero);
        mortal = mortalRun;
        startedAt = Time.realtimeSinceStartup;
        CombatTally.ResetRun();
    }

    /// <summary>The driver fights this frame (boss or quest hunt): the frame counts as fight time.</summary>
    public void MarkFighting() => fightFrame = Time.frameCount;

    void Update()
    {
        if (health == null) return;
        if (Time.frameCount - fightFrame <= 1)
        {
            fightSeconds += Time.deltaTime;
            if (CombatTally.LastAttackAt < 0f || Time.time - CombatTally.LastAttackAt > IdleGap) idleSeconds += Time.deltaTime;
        }
        float now = Time.realtimeSinceStartup;
        samples.Enqueue((now, health.DamageTaken));
        while (samples.Count > 1 && now - samples.Peek().t > BurstWindow) samples.Dequeue();
        if (health.MaxHP > 0f)
            burstPeak = Mathf.Max(burstPeak, (health.DamageTaken - samples.Peek().taken) / health.MaxHP);
        if (mortal && flask != null && now >= nextDrink && health.CurrentHP < health.MaxHP * DrinkBelow)
        {
            nextDrink = now + DrinkRetry;
            flask.TryDrink();
        }
    }

    /// <summary>Cumulative counters now; the burst peak resets for the next phase.</summary>
    public AutoplayResult.MetricSnapshot Take()
    {
        var s = new AutoplayResult.MetricSnapshot
        {
            t = Time.realtimeSinceStartup - startedAt,
            damageTaken = health != null ? health.DamageTaken : 0f,
            damageDealt = EnemyHealth.DamageDealt,
            deaths = health != null ? health.Deaths : 0,
            heroLevel = progression != null ? progression.Level : 0,
            potions = flask != null ? flask.Drinks : 0,
            burstPeak = burstPeak,
            maxHP = health != null ? health.MaxHP : 0f,
            hits = health != null ? health.HitsTaken : 0,
            attacks = CombatTally.AttacksStarted,
            dodges = CombatTally.Dodges,
            fightSeconds = fightSeconds,
            idleSeconds = idleSeconds,
        };
        burstPeak = 0f;
        return s;
    }
}
