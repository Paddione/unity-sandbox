using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Behaviour roles of the enemy roster (sloplike-enemy-variety, D1). A zone counts
/// as varied when its enemies cover at least <see cref="MinRolesPerZone"/> roles;
/// the EditMode scene test and the plan's role matrix read this classifier.
/// </summary>
public static class EnemyRoles
{
    public const int MinRolesPerZone = 4;

    public enum Role { Melee, Ranged, Charge, Leap, Area, Support, Summoner, Shield, Elite }

    /// <summary>All roles one enemy fills (an affixed elite also keeps its base role).</summary>
    public static List<Role> Of(GameObject e)
    {
        var roles = new List<Role>();
        if (e.GetComponent<Summoner>() != null) roles.Add(Role.Summoner);
        else if (e.GetComponent<Mender>() != null) roles.Add(Role.Support);
        else if (e.GetComponent<Leaper>() != null) roles.Add(Role.Leap);
        else if (e.GetComponent<AshLancer>() != null) roles.Add(Role.Charge);
        else if (e.GetComponent<IndustrialRobot>() != null) roles.Add(Role.Area);
        else if (e.GetComponent<RangedCaster>() != null) roles.Add(Role.Ranged);
        else if (e.GetComponent<ShardGuard>() != null) roles.Add(Role.Shield);
        else if (e.GetComponent<EnemyAttack>() != null) roles.Add(Role.Melee);
        if (e.GetComponent<EliteAffix>() != null) roles.Add(Role.Elite);
        return roles;
    }

    /// <summary>Distance at which this enemy engages a hero (safe-site spacing in WorldEdgeTests).</summary>
    public static float AggroRange(GameObject e)
    {
        if (e.GetComponent<Leaper>() != null) return Leaper.AggroRange;
        if (e.GetComponent<Mender>() != null) return Mender.AggroRange;
        if (e.GetComponent<Summoner>() != null) return Summoner.AggroRange;
        if (e.GetComponent<RangedCaster>() != null) return RangedCaster.AggroRange;
        return EnemyAttack.AggroRange;
    }

    /// <summary>True for a pack slot re-cast into a new role (keeps or replaces the slot name).</summary>
    public static bool Recast(GameObject e) =>
        e.GetComponent<Leaper>() != null || e.GetComponent<Mender>() != null || e.GetComponent<Summoner>() != null;

    /// <summary>Name prefix of a re-cast Barrens slot (shardback names stay reserved for shield bodies).</summary>
    public static string BarrensPrefix(Role role) => role == Role.Leap ? "Springer_B" : role == Role.Support ? "Flickerin_B" : "Rufer_B";

    /// <summary>Fair-fights arrival plazas: roles hold while the hero orients.</summary>
    public static bool InPlaza(Vector3 hero) =>
        KilnLayout.PlazaSafe(hero) || BarrensLayout.PlazaSafe(hero) || ActFourZone.PlazaSafe(hero);
}
