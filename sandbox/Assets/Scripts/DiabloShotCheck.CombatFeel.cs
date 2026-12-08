using System.Collections;
using UnityEngine;

/// <summary>Shotcheck part: combat readability poses (-combat-feel-shots, sloplike-combat-feel).</summary>
public sealed partial class DiabloShotCheck
{
    const string CombatFeelFlag = "-combat-feel-shots";

    /// <summary>
    /// Husk wind-up ring mid-fill, the hit pause on a struck husk, an Altman/
    /// Maude-style ram lane and a dash that swallows a hit ("Ausgewichen").
    /// </summary>
    IEnumerator CombatFeelShots(DiabloClickController hero)
    {
        hero.distance = 9f;
        hero.pitch = 50f;
        EnemyAttack husk = null;
        float best = float.MaxValue;
        foreach (var a in Object.FindObjectsByType<EnemyAttack>(FindObjectsSortMode.None))
        {
            if (a.GetComponent<EnemyHealth>() == null || a.GetComponent<MoorbrutCombat>() != null) continue;
            float d = (a.transform.position - hero.transform.position).sqrMagnitude;
            if (d < best) { best = d; husk = a; }
        }
        if (husk == null) { Log("combat-feel: FAIL no husk in scene"); yield break; }
        var toHero = hero.transform.position - husk.transform.position;
        toHero.y = 0f;
        if (toHero.sqrMagnitude < 0.01f) toHero = Vector3.forward;
        TeleportHero(hero, husk.transform.position + toHero.normalized * 1.6f);
        Face(hero, husk.transform.position - hero.transform.position);
        int rings = AttackTelegraph.RingsShown;
        for (float t = 0f; t < 4f && AttackTelegraph.RingsShown == rings; t += Time.unscaledDeltaTime)
            yield return null;
        yield return new WaitForSecondsRealtime(EnemyAttack.Windup * 0.6f);
        Log($"combat-feel: rings={AttackTelegraph.RingsShown} active={AttackTelegraph.ActiveMarkers}");
        yield return Shot("telegraph_husk");

        var huskPos = husk.transform.position;
        var health = husk.GetComponent<EnemyHealth>();
        health.TakeDamage(1);
        Log($"combat-feel: hitReactions={EnemyHealth.HitReactions} paused={health.InHitPause}");
        yield return Shot("hit_reaction");

        var lane = Quaternion.Euler(0f, 90f, 0f) * toHero.normalized;
        AttackTelegraph.Line(hero.transform.position - lane * 4f, lane, AltmanBossController.ChargeLength,
            AltmanBossController.HitRadius * 2f, 1.2f);
        yield return new WaitForSecondsRealtime(0.6f);
        yield return Shot("telegraph_ram");

        var hp = hero.GetComponent<PlayerHealth>();
        hp.EvadeFor(PlayerHealth.DodgeIFrames);
        hp.TakeDamage(3f, huskPos);
        yield return new WaitForSecondsRealtime(0.15f);
        Log($"combat-feel: evaded={PlayerHealth.EvadedHits}");
        yield return Shot("dodge_evade");
    }
}
