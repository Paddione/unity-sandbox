using System.Collections;
using UnityEngine;

/// <summary>Shotcheck part: new enemy roles and elite affixes (-enemy-variety-shots, sloplike-enemy-variety).</summary>
public sealed partial class DiabloShotCheck
{
    const string EnemyVarietyFlag = "-enemy-variety-shots";

    IEnumerator EnemyVarietyShots(DiabloClickController hero)
    {
        hero.distance = 11f;
        hero.pitch = 52f;
        var hp = hero.GetComponent<PlayerHealth>();

        var leaper = Nearest<Leaper>(hero.transform.position);
        if (leaper != null)
        {
            Approach(hero, leaper.transform, 5f);
            for (float t = 0f; t < 6f && leaper != null && leaper.Current != Leaper.State.Telegraph; t += Time.unscaledDeltaTime)
                yield return null;
            yield return new WaitForSecondsRealtime(Leaper.Telegraph * 0.5f);
            Log($"enemy-variety: leaper state={(leaper != null ? leaper.Current.ToString() : "dead")} leaps={Leaper.Leaps}");
            yield return Shot("role_leaper_ring");
            yield return new WaitForSecondsRealtime(Leaper.Telegraph * 0.5f + Leaper.Airtime * 0.5f);
            yield return Shot("role_leaper_air");
        }
        else Log("enemy-variety: FAIL no leaper");
        if (hp != null) hp.Heal(999f);

        var mender = Nearest<Mender>(hero.transform.position);
        if (mender != null)
        {
            Approach(hero, mender.transform, 6.5f);
            var patient = mender.MostWounded();
            foreach (var e in Object.FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
            {
                if (e.gameObject == mender.gameObject || e.IsDead) continue;
                if ((e.transform.position - mender.transform.position).magnitude > Mender.Range * 0.8f) continue;
                e.TakeDamage(Mathf.Max(1, e.CurrentHP / 2));
                break;
            }
            for (float t = 0f; t < 6f && mender != null && !mender.Channeling; t += Time.unscaledDeltaTime)
                yield return null;
            yield return new WaitForSecondsRealtime(Mender.Channel * 0.5f);
            Log($"enemy-variety: mender channeling={(mender != null && mender.Channeling)} heals={Mender.Heals}");
            yield return Shot("role_mender_beam");
        }
        else Log("enemy-variety: FAIL no mender");
        if (hp != null) hp.Heal(999f);

        var caller = Nearest<Summoner>(hero.transform.position);
        if (caller != null)
        {
            Approach(hero, caller.transform, 6.5f);
            for (float t = 0f; t < 8f && caller != null && !caller.Calling; t += Time.unscaledDeltaTime)
                yield return null;
            yield return new WaitForSecondsRealtime(Summoner.Telegraph * 0.5f);
            yield return Shot("role_summoner_call");
            yield return new WaitForSecondsRealtime(Summoner.Telegraph * 0.6f);
            Log($"enemy-variety: summons={Summoner.Summons} live={(caller != null ? caller.LiveMinions : -1)}");
            yield return Shot("role_summoner_minion");
        }
        else Log("enemy-variety: FAIL no summoner");
        if (hp != null) hp.Heal(999f);

        // Affix plaque on the target bar: the armored Fen Brute as last struck target.
        EliteAffix armored = null;
        foreach (var a in Object.FindObjectsByType<EliteAffix>(FindObjectsSortMode.None))
            if (a.kind == EliteAffix.Kind.Armored && (armored == null
                || (a.transform.position - hero.transform.position).sqrMagnitude
                   < (armored.transform.position - hero.transform.position).sqrMagnitude)) armored = a;
        if (armored != null)
        {
            Approach(hero, armored.transform, 3f);
            DiabloMelee.LastStruck = armored.gameObject;
            DiabloMelee.LastStruckTime = Time.time;
            yield return new WaitForSecondsRealtime(0.4f);
            DiabloMelee.LastStruckTime = Time.time;
            Log($"enemy-variety: affix bar '{DiabloTargetBar.DisplayName(armored.gameObject)}'");
            yield return Shot("affix_armored_bar");
        }
        else Log("enemy-variety: FAIL no armored elite");
    }

    static T Nearest<T>(Vector3 from) where T : Component
    {
        T best = null;
        float bestD = float.MaxValue;
        foreach (var c in Object.FindObjectsByType<T>(FindObjectsSortMode.None))
        {
            var h = c.GetComponent<EnemyHealth>();
            if (h == null || h.IsDead || EncounterLayout.CurrentZone(c.transform.position) != EncounterLayout.CurrentZone(from)) continue;
            float d = (c.transform.position - from).sqrMagnitude;
            if (d < bestD) { bestD = d; best = c; }
        }
        return best;
    }

    static void Approach(DiabloClickController hero, Transform target, float distance)
    {
        var away = hero.transform.position - target.position;
        away.y = 0f;
        if (away.sqrMagnitude < 0.01f) away = Vector3.back;
        TeleportHero(hero, target.position + away.normalized * distance + Vector3.up * 0.1f);
        Face(hero, target.position - hero.transform.position);
    }
}
