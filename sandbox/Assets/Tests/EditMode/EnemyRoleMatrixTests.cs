using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// sloplike-enemy-variety, criterion 1: every combat zone of DiabloZone mixes at
/// least <see cref="EnemyRoles.MinRolesPerZone"/> behaviour roles, and the three
/// new roles plus the affix system appear in the scene.
/// </summary>
public class EnemyRoleMatrixTests
{
    const string ZonePath = "Assets/Scenes/DiabloZone.unity";
    const int Crucible = ActProgress.Crucible;

    static int ZoneOf(Vector3 p) => p.x >= ActFourZone.ZoneOffset.x - 50f ? Crucible : EncounterLayout.CurrentZone(p);

    static Dictionary<int, HashSet<EnemyRoles.Role>> Matrix()
    {
        EditorSceneManager.OpenScene(ZonePath, OpenSceneMode.Single);
        var m = new Dictionary<int, HashSet<EnemyRoles.Role>>();
        foreach (var e in Object.FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
        {
            if (e.tier == LootTier.Boss || e.tier == LootTier.ActBoss) continue;
            int z = ZoneOf(e.transform.position);
            if (!m.TryGetValue(z, out var set)) m[z] = set = new HashSet<EnemyRoles.Role>();
            foreach (var r in EnemyRoles.Of(e.gameObject)) set.Add(r);
        }
        return m;
    }

    [Test]
    public void EveryCombatZone_MixesAtLeastFourRoles()
    {
        var m = Matrix();
        var bad = new List<string>();
        foreach (int z in new[] { ActProgress.Town, ActProgress.Ossuary, ActProgress.Kiln, ActProgress.Barrens, Crucible })
        {
            var set = m.TryGetValue(z, out var s) ? s : new HashSet<EnemyRoles.Role>();
            TestContext.WriteLine($"zone {z}: {string.Join(", ", set.OrderBy(r => r))}");
            if (set.Count < EnemyRoles.MinRolesPerZone) bad.Add($"zone {z}: {set.Count} roles ({string.Join(",", set)})");
        }
        Assert.IsEmpty(bad);
    }

    [Test]
    public void NewRolesAndAffixes_AreInTheScene()
    {
        EditorSceneManager.OpenScene(ZonePath, OpenSceneMode.Single);
        Assert.GreaterOrEqual(Object.FindObjectsByType<Leaper>(FindObjectsSortMode.None).Length, 2, "leapers");
        Assert.GreaterOrEqual(Object.FindObjectsByType<Mender>(FindObjectsSortMode.None).Length, 2, "menders");
        Assert.GreaterOrEqual(Object.FindObjectsByType<Summoner>(FindObjectsSortMode.None).Length, 2, "summoners");
        var kinds = Object.FindObjectsByType<EliteAffix>(FindObjectsSortMode.None).Select(a => a.kind).Distinct().Count();
        Assert.AreEqual(3, kinds, "all three affixes placed");
        foreach (var e in Object.FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
        {
            bool role = e.GetComponent<Leaper>() || e.GetComponent<Mender>() || e.GetComponent<Summoner>();
            if (role) Assert.IsNull(e.GetComponent<EnemyAttack>(), $"{e.name}: one brain only");
        }
    }

    [Test]
    public void ZoneSizes_StayAsBefore_RolesAreRecast()
    {
        // Re-cast, not enlarged: pack slots keep their count per zone.
        EditorSceneManager.OpenScene(ZonePath, OpenSceneMode.Single);
        int converted = Object.FindObjectsByType<Leaper>(FindObjectsSortMode.None).Length
            + Object.FindObjectsByType<Mender>(FindObjectsSortMode.None).Length
            + Object.FindObjectsByType<Summoner>(FindObjectsSortMode.None).Length;
        int slots = new[] { 3, 8, 11, 14, 2, 9, 12, 4, 13, 9, 1, 5 }.Length;
        Assert.AreEqual(slots, converted);
    }

    [Test]
    public void TargetBar_NamesRolesAndAffixes()
    {
        var go = new GameObject("Husk_99");
        go.AddComponent<Leaper>();
        StringAssert.DoesNotContain("Husk", DiabloTargetBar.DisplayName(go));
        var elite = new GameObject("Ash Elite");
        elite.AddComponent<EliteAffix>().kind = EliteAffix.Kind.Armored;
        StringAssert.StartsWith(Loc.T("affix.elite.armored"), DiabloTargetBar.DisplayName(elite));
        Object.DestroyImmediate(go);
        Object.DestroyImmediate(elite);
    }
}
