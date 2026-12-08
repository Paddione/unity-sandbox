using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Rufer (sloplike-enemy-variety, role Beschwörer): holds back like a caster and
/// every <see cref="Interval"/> seconds, while fewer than <see cref="MaxMinions"/>
/// of its own minions live, marks a spot beside itself for <see cref="Telegraph"/>
/// seconds and raises a weak husk there. Minions spawn on the host (NetworkObject,
/// like the Abbot's adds) or locally when solo; they crumble when the caller dies.
/// </summary>
public sealed class Summoner : MonoBehaviour, IEnemyDeathHook
{
    public const string MinionPrefix = "Rufer Minion_";
    public const float AggroRange = 10f;
    public const float HoldDistance = 7f;
    public const float Interval = 6f;
    public const float Telegraph = 0.9f;
    public const int MaxMinions = 2;
    public const int MinionHP = 4;
    public const float SpawnOffset = 2f;
    public const float WalkSpeed = 2f;

    public static int Summons;

    readonly List<EnemyHealth> minions = new List<EnemyHealth>();
    public int LiveMinions
    {
        get
        {
            minions.RemoveAll(m => m == null || m.IsDead);
            return minions.Count;
        }
    }
    public bool Calling { get; private set; }
    Vector3 spot;
    float callSince;
    float nextCall;

    public static void ResetRun() => Summons = 0;

    void Update()
    {
        var hero = HitValidator.NearestLivingPlayer(transform.position);
        if (hero == null) hero = HeroLocator.Solo();
        Tick(Time.time, Time.deltaTime, hero);
    }

    public void Tick(float now, float dt, Transform hero)
    {
        if (hero == null) { Calling = false; return; }
        var flat = hero.position - transform.position;
        flat.y = 0f;
        if (flat.magnitude > AggroRange || EnemyRoles.InPlaza(hero.position)) { Calling = false; return; }
        if (flat.sqrMagnitude > 0.0001f) transform.rotation = Quaternion.LookRotation(flat);
        if (flat.magnitude < HoldDistance - 1f) transform.position -= flat.normalized * WalkSpeed * dt;

        if (Calling)
        {
            if (now - callSince < Telegraph) return;
            Calling = false;
            Raise(spot);
            return;
        }
        if (now < nextCall || LiveMinions >= MaxMinions) return;
        Calling = true;
        callSince = now;
        nextCall = now + Interval;
        var side = Vector3.Cross(Vector3.up, flat.normalized);
        if ((Summons & 1) == 1) side = -side;
        spot = transform.position + side * SpawnOffset + flat.normalized * 0.5f;
        AttackTelegraph.Ring(spot, 0.9f, Telegraph, AttackTelegraph.Tint.Summon);
    }

    void Raise(Vector3 at)
    {
        var nm = Unity.Netcode.NetworkManager.Singleton;
        bool listening = nm != null && nm.IsListening;
        if (listening && !nm.IsServer) return; // clients get the host's spawn
        Summons++;
        var go = HuskModelLibrary.SpawnHusk(MinionPrefix + Summons, at, 0.85f, MinionHP, LootTier.Normal, 1,
            null, netServer: listening);
        var health = go != null ? go.GetComponent<EnemyHealth>() : null;
        if (health != null) minions.Add(health);
    }

    /// <summary>Minions crumble with their caller (authority only; NetHP/despawn replicate).</summary>
    public void OnEnemyDeath()
    {
        if (!Diablo.IsLocalAuthority()) return;
        foreach (var m in minions)
            if (m != null && !m.IsDead) m.TakeDamage(m.CurrentHP);
        minions.Clear();
    }
}
