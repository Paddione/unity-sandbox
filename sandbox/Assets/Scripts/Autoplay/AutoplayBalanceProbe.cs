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
    const float DrinkRetry = 1.5f;

    PlayerHealth health;
    DiabloProgression progression;
    HealingFlask flask;
    bool mortal;
    float startedAt;
    float burstPeak;
    float nextDrink;
    readonly Queue<(float t, float taken)> samples = new Queue<(float, float)>();

    public void Bind(GameObject hero, bool mortalRun)
    {
        health = hero.GetComponent<PlayerHealth>();
        progression = hero.GetComponent<DiabloProgression>();
        flask = HealingFlask.For(hero);
        mortal = mortalRun;
        startedAt = Time.realtimeSinceStartup;
    }

    void Update()
    {
        if (health == null) return;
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
        };
        burstPeak = 0f;
        return s;
    }
}
