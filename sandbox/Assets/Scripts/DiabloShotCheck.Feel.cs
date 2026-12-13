using System.Collections;
using UnityEngine;

/// <summary>Shotcheck part: one frame per feedback event (-feel-shots, sloplike-feel-polish).</summary>
public sealed partial class DiabloShotCheck
{
    const string FeelFlag = "-feel-shots";
    /// <summary>Lets one event's tint and banner clear before the next fires.</summary>
    const float FeelGap = FeelHud.BannerInSeconds + FeelHud.BannerHoldSeconds + FeelHud.BannerOutSeconds + 0.2f;

    /// <summary>
    /// Fires every <see cref="FeelEvent"/> next to the hero and shoots it at the moment it reads
    /// best: mid-glide bars with their chip, the gold counter at its pop, the level-up banner at
    /// its overshoot, travel banners after the fade.
    /// </summary>
    IEnumerator FeelShots(DiabloClickController hero)
    {
        hero.distance = 10f;
        hero.pitch = 52f;
        var go = hero.gameObject;
        var hp = go.GetComponent<PlayerHealth>();
        keepAlive = hp;
        EnemyHealth husk = null;
        float best = float.MaxValue;
        foreach (var e in Object.FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
        {
            if (e.IsDead || e.tier == LootTier.Boss) continue;
            float d = (e.transform.position - hero.transform.position).sqrMagnitude;
            if (d < best) { best = d; husk = e; }
        }
        if (husk == null) { Log("feel: FAIL no husk in scene"); yield break; }
        var toHero = hero.transform.position - husk.transform.position;
        toHero.y = 0f;
        if (toHero.sqrMagnitude < 0.01f) toHero = Vector3.forward;
        TeleportHero(hero, husk.transform.position + toHero.normalized * 2.2f);
        Face(hero, husk.transform.position - hero.transform.position);
        DiabloMelee.LastStruck = husk.gameObject;
        DiabloMelee.LastStruckTime = Time.time;
        yield return new WaitForSecondsRealtime(0.6f);

        husk.TakeDamage(Mathf.Max(1, husk.CurrentHP / 3));
        DiabloMelee.LastStruckTime = Time.time;
        yield return new WaitForSecondsRealtime(0.12f);
        yield return Shot("feel_hit");

        yield return new WaitForSecondsRealtime(0.8f);
        float dmg = hp.MaxHP * 0.35f;
        hp.TakeDamage(dmg, husk.transform.position);
        Feel.Fire(FeelEvent.PlayerHurt, hero.transform.position, go, dmg);
        yield return new WaitForSecondsRealtime(0.12f);
        yield return Shot("feel_hurt");

        yield return new WaitForSecondsRealtime(0.8f);
        var huskPos = husk.transform.position;
        husk.TakeDamage(husk.CurrentHP);
        yield return new WaitForSecondsRealtime(0.1f);
        yield return Shot("feel_enemy_death");

        yield return new WaitForSecondsRealtime(0.8f);
        GoldDrop.Credit(go, 37, hero.transform.position);
        yield return new WaitForSecondsRealtime(FeelPop.Seconds * 0.5f);
        yield return Shot("feel_gold");

        yield return new WaitForSecondsRealtime(0.8f);
        var eq = go.GetComponent<Equipment>();
        string label = eq != null && eq.weapon != null ? LootDrop.ItemLabel(eq.weapon) : null;
        Feel.Fire(FeelEvent.Pickup, hero.transform.position, go, label: label);
        yield return new WaitForSecondsRealtime(0.15f);
        yield return Shot("feel_pickup");

        yield return new WaitForSecondsRealtime(0.8f);
        var dropAt = hero.transform.position + Vector3.Cross(Vector3.up, toHero.normalized) * 2f;
        PresentationVfx.RareBeam(dropAt, ItemRarity.Unique);
        Feel.Fire(FeelEvent.RareDrop, dropAt, null, (int)ItemRarity.Unique);
        yield return new WaitForSecondsRealtime(0.15f);
        yield return Shot("feel_rare_drop");

        yield return new WaitForSecondsRealtime(1.2f);
        var prog = go.GetComponent<DiabloProgression>();
        if (prog != null) prog.AddXp(DiabloProgression.XpToNext(prog.Level) - prog.Xp + DiabloProgression.XpToNext(prog.Level + 1) / 3);
        yield return new WaitForSecondsRealtime(0.32f);
        yield return Shot("feel_levelup");

        yield return new WaitForSecondsRealtime(2.2f);
        Feel.Fire(FeelEvent.QuestComplete, hero.transform.position, go);
        yield return new WaitForSecondsRealtime(0.12f);
        yield return Shot("feel_quest");

        yield return new WaitForSecondsRealtime(1.2f);
        Feel.Fire(FeelEvent.ZoneChange, hero.transform.position, go, ActProgress.Ossuary);
        yield return new WaitForSecondsRealtime(0.4f);
        yield return Shot("feel_zone");

        yield return new WaitForSecondsRealtime(FeelGap);
        Feel.Fire(FeelEvent.WaypointTravel, hero.transform.position, go, label: Loc.Display("Lantern Hold"));
        yield return new WaitForSecondsRealtime(0.4f);
        yield return Shot("feel_waypoint");

        yield return new WaitForSecondsRealtime(FeelGap);
        Feel.Fire(FeelEvent.PlayerDeath, hero.transform.position, go);
        yield return new WaitForSecondsRealtime(0.1f);
        yield return Shot("feel_player_death");

        yield return new WaitForSecondsRealtime(1.2f);
        keepAlive = null;
        hp.DieAndRespawn();
        yield return new WaitForSecondsRealtime(0.3f);
        yield return Shot("feel_respawn");

        Log($"feel: {Feel.Summary()} flashes={FeelHud.Flashes} banners={FeelHud.Banners}");
    }
}
