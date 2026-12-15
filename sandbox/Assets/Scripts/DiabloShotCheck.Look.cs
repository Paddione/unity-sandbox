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
    const string PatchFlag = "-patch-shots";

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

    /// <summary>
    /// Shotcheck part: floor patch closeups (-patch-shots, sloplike-ground-variety).
    /// Per zone one frame straight onto a quilt patch of each motif, so the
    /// scattered decals can be checked without hunting them in wide shots.
    /// </summary>
    IEnumerator PatchShots(DiabloClickController hero)
    {
        float baseDist = hero.distance, basePitch = hero.pitch;
        for (int z = 0; z < WorldBounds.Zones.Length; z++)
        {
            var b = WorldBounds.Zones[z];
            var root = GameObject.Find(ZoneGroundQuilt.Prefix + b.name);
            if (root == null) { Log($"patch {b.name}: no quilt in scene"); continue; }
            var mesh = root.GetComponent<MeshFilter>().sharedMesh;
            var verts = mesh.vertices;
            for (int m = 0; m < 3; m++)
            {
                var tris = mesh.GetTriangles(m);
                if (tris.Length == 0) { Log($"patch {b.name} motif {m}: empty"); continue; }
                var center = (root.transform.TransformPoint(verts[tris[0]])
                              + root.transform.TransformPoint(verts[tris[1]])) * .5f;
                var stand = center + new Vector3(2.4f, 0f, 2.4f);
                stand.y = 1f;
                TeleportHero(hero, stand);
                Face(hero, center - stand);
                hero.distance = 4.5f;
                hero.pitch = 28f;
                DiabloAmbience.ApplyZone(ZoneMap.IndexAt(hero.transform.position));
                yield return Wait(1.4f); // atmosphere cross-fade
                yield return Shot($"patch_{z + 1}_{b.name}_{m}");
            }
        }
        hero.distance = baseDist;
        hero.pitch = basePitch;
    }

    const string LookBenchFlag = "-look-bench";

    /// <summary>Per look stop, alternates full post / bloom off / post off in 1.5 s windows
    /// (6 cycles) at a fixed camera and logs mean frame times. External GPU load drifts over all
    /// three states alike, so the deltas attribute the post stack's cost.</summary>
    IEnumerator LookBench(DiabloClickController hero)
    {
        var hp = hero.GetComponent<PlayerHealth>();
        string[] modes = { "full", "nobloom", "off" };
        var total = new double[modes.Length];
        var count = new int[modes.Length];
        foreach (var s in LookStops())
        {
            TeleportHero(hero, s.pos);
            DiabloAmbience.ApplyZone(s.zone);
            yield return Wait(1.6f);
            var sum = new double[modes.Length];
            var n = new int[modes.Length];
            for (int cycle = 0; cycle < 6; cycle++)
                for (int m = 0; m < modes.Length; m++)
                {
                    LookPerfProbe.SetPost(modes[m] != "off");
                    LookPerfProbe.SetBloom(modes[m] == "full");
                    if (hp != null) hp.Heal(999f);
                    yield return new WaitForSecondsRealtime(0.25f);
                    float end = Time.realtimeSinceStartup + 1.5f;
                    while (Time.realtimeSinceStartup < end)
                    {
                        yield return null;
                        sum[m] += Time.unscaledDeltaTime * 1000.0;
                        n[m]++;
                    }
                }
            LookPerfProbe.SetPost(true);
            LookPerfProbe.SetBloom(true);
            var line = new System.Text.StringBuilder($"[LookBench] {s.name}");
            for (int m = 0; m < modes.Length; m++)
            {
                line.Append($" {modes[m]}={sum[m] / System.Math.Max(1, n[m]):F2}ms");
                total[m] += sum[m];
                count[m] += n[m];
            }
            Log(line.ToString());
        }
        var all = new System.Text.StringBuilder("[LookBench] all");
        for (int m = 0; m < modes.Length; m++) all.Append($" {modes[m]}={total[m] / System.Math.Max(1, count[m]):F2}ms");
        Log(all.ToString());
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
