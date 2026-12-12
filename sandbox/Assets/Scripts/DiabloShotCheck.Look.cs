using System.Collections;
using UnityEngine;

/// <summary>
/// Shotcheck part: look scorecard (-look-shots, sloplike-look-scorecard). Per surface one
/// gameplay-camera frame, one busy combat frame and one low side view for the silhouette
/// axis. The same route produces the before and after boards.
/// </summary>
public sealed partial class DiabloShotCheck
{
    const string LookFlag = "-look-shots";

    struct LookStop
    {
        public string name;
        public Vector3 pos;
        public int zone;
        public bool town;
    }

    static LookStop[] LookStops() => new[]
    {
        new LookStop { name = "hold", pos = SkillVariantCatalog.TownCenter + Vector3.up, zone = ActProgress.Town, town = true },
        new LookStop { name = "fen", pos = new Vector3(-22f, 1f, -18f), zone = ActProgress.Town },
        new LookStop { name = "ossuary", pos = KilnLayout.OssuaryOffset + new Vector3(0f, 1f, 6f), zone = ActProgress.Ossuary },
        new LookStop { name = "kiln", pos = KilnLayout.KilnArrival, zone = ActProgress.Kiln },
        new LookStop { name = "barrens", pos = BarrensLayout.BarrensArrival, zone = ActProgress.Barrens },
        new LookStop { name = "crucible", pos = ActFourZone.JensenArrival, zone = ActProgress.Crucible },
    };

    IEnumerator LookShots(DiabloClickController hero)
    {
        float baseDist = hero.distance, basePitch = hero.pitch;
        var hp = hero.GetComponent<PlayerHealth>();
        var stops = LookStops();
        for (int i = 0; i < stops.Length; i++)
        {
            var s = stops[i];
            hero.distance = baseDist;
            hero.pitch = basePitch;
            TeleportHero(hero, s.pos);
            DiabloAmbience.ApplyZone(s.zone);
            yield return Wait(1.6f); // atmosphere cross-fade
            Log($"look {s.name}: zone={ZoneMap.IndexAt(hero.transform.position)}");
            yield return Shot($"look_{i + 1}_{s.name}_wide");

            var foe = s.town ? null : NearestFoe(hero.transform.position, s.zone);
            if (foe != null)
            {
                Approach(hero, foe.transform, 3f);
                yield return Wait(0.3f);
                if (hp != null) hp.Heal(999f);
                var at = foe.transform.position + Vector3.up;
                foe.TakeDamage(1);
                DiabloJuice.OnEnemyHit(at, 37, true);
                DiabloJuice.OnBlast(at);
                yield return new WaitForSecondsRealtime(0.12f);
                yield return Shot($"look_{i + 1}_{s.name}_combat");
            }
            else if (!s.town) Log($"look {s.name}: no foe in zone, combat frame skipped");

            hero.distance = 6f;
            hero.pitch = 14f;
            yield return Wait(0.5f);
            yield return Shot($"look_{i + 1}_{s.name}_side");
            if (hp != null) hp.Heal(999f);
        }
        hero.distance = baseDist;
        hero.pitch = basePitch;
    }

    static EnemyHealth NearestFoe(Vector3 from, int zone)
    {
        EnemyHealth best = null;
        float bestD = float.MaxValue;
        foreach (var e in Object.FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
        {
            if (e.IsDead || ZoneMap.IndexAt(e.transform.position) != zone) continue;
            if (zone == ActProgress.Town
                && (e.transform.position - SkillVariantCatalog.TownCenter).sqrMagnitude < 15f * 15f) continue;
            float d = (e.transform.position - from).sqrMagnitude;
            if (d < bestD) { bestD = d; best = e; }
        }
        return best;
    }
}
