using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;

public class ZoneGroundTests
{
    static bool SameSpot(ZoneGroundQuilt.Scatter a, ZoneGroundQuilt.Scatter b) =>
        a.local == b.local && a.size == b.size && a.yaw == b.yaw && a.motif == b.motif;

    [Test]
    public void CandidatesAreDeterministicSeededAndSpread()
    {
        for (int z = 0; z < WorldBounds.Zones.Length; z++)
        {
            var b = WorldBounds.Zones[z];
            var first = ZoneGroundQuilt.Candidates(z);
            var second = ZoneGroundQuilt.Candidates(z);
            Assert.AreEqual(first.Length, second.Length, $"zone {b.name}");
            for (int i = 0; i < first.Length; i++)
                Assert.IsTrue(SameSpot(first[i], second[i]), $"zone {b.name} candidate {i} must be seeded");

            Assert.GreaterOrEqual(first.Length, 60, $"zone {b.name} needs a dense grid");
            var motifs = new bool[3];
            foreach (var c in first)
            {
                Assert.LessOrEqual(Mathf.Abs(c.local.x), b.halfExtent + 3.5f, $"zone {b.name} x inside floor");
                Assert.LessOrEqual(Mathf.Abs(c.local.y), b.halfExtent + 3.5f, $"zone {b.name} z inside floor");
                Assert.That(c.size, Is.InRange(1.6f, 3.8f), $"zone {b.name} patch size");
                Assert.That(c.motif, Is.InRange(0, 2));
                motifs[c.motif] = true;
            }
            Assert.IsTrue(motifs[0] && motifs[1] && motifs[2], $"zone {b.name} grid carries all three motifs");
        }
    }

    [Test]
    public void KeepsClearHonoursRadiusAndPatchReach()
    {
        var keep = new List<(Vector3, float)> { (new Vector3(0, 0, 0), ZoneGroundQuilt.KeepClearRadius) };
        Assert.IsFalse(ZoneGroundQuilt.KeepsClear(Vector3.zero, 1f, keep));
        Assert.IsFalse(ZoneGroundQuilt.KeepsClear(new Vector3(3f, 0, 0), 3.8f, keep),
            "a big patch reaching into the radius is rejected too");
        Assert.IsTrue(ZoneGroundQuilt.KeepsClear(new Vector3(6.5f, 0, 0), 3.8f, keep),
            "the same patch fully outside the reach is accepted");
    }

    [Test]
    public void SavedQuiltsCoverEveryZoneWithoutColliders()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/DiabloZone.unity");
        try
        {
            for (int z = 0; z < WorldBounds.Zones.Length; z++)
            {
                var b = WorldBounds.Zones[z];
                var root = GameObject.Find(ZoneGroundQuilt.Prefix + b.name);
                Assert.IsNotNull(root, $"zone {b.name} needs a saved patch quilt");
                Assert.IsEmpty(root.GetComponentsInChildren<Collider>(), $"zone {b.name} quilts stay walkable");

                var renderer = root.GetComponent<MeshRenderer>();
                Assert.AreEqual(3, renderer.sharedMaterials.Length, $"zone {b.name} one material per motif");
                var filter = root.GetComponent<MeshFilter>();
                var mesh = filter.sharedMesh;
                var verts = mesh.vertices;
                Assert.AreEqual(0, verts.Length % 4, $"zone {b.name} quads of four vertices");

                // Keep-clear anchors the builder honours: adverts plus shrines.
                var keep = new List<(Vector3, float)>();
                var bearing = Quaternion.Euler(0, 45, 0);
                foreach (var (anchor, across, ahead) in ZoneStencils.Stops)
                    keep.Add((anchor + bearing * new Vector3(across, 0, ahead), ZoneGroundQuilt.KeepClearRadius));
                foreach (var shrine in Object.FindObjectsByType<WaypointShrine>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                    keep.Add((shrine.transform.position, ZoneGroundQuilt.KeepClearRadius + 1f));

                var accepted = new List<ZoneGroundQuilt.Scatter>(ZoneGroundQuilt.Candidates(z));
                var seenMotifs = new bool[3];
                int quads = verts.Length / 4;
                Assert.GreaterOrEqual(quads, 12, $"zone {b.name} shows a varied floor");
                for (int q = 0; q < quads; q++)
                {
                    var center = Vector3.zero;
                    for (int k = 0; k < 4; k++)
                    {
                        var world = root.transform.TransformPoint(verts[q * 4 + k]);
                        Assert.That(world.y, Is.EqualTo(ZoneGroundQuilt.Y).Within(.001f),
                            $"zone {b.name} quad {q} flush above the floor");
                        center += world * .25f;
                    }
                    Assert.IsTrue(b.Contains(center, 1.2f), $"zone {b.name} quad {q} inside the walkable floor");
                    Assert.IsTrue(ZoneGroundQuilt.KeepsClear(center, 1f, keep),
                        $"zone {b.name} quad {q} keeps adverts and shrines visible");

                    // Every saved quad traces back to the seeded plan.
                    var local = new Vector2(center.x - b.center.x, center.z - b.center.z);
                    int matches = 0, motif = -1;
                    for (int i = 0; i < accepted.Count; i++)
                        if ((accepted[i].local - local).sqrMagnitude < .01f)
                        {
                            matches++;
                            motif = accepted[i].motif;
                            accepted.RemoveAt(i);
                            break;
                        }
                    Assert.AreEqual(1, matches, $"zone {b.name} quad {q} matches exactly one seeded candidate");
                    seenMotifs[motif] = true;
                    Assert.Greater(mesh.GetTriangles(motif).Length, 0, $"zone {b.name} motif {motif} has quads");
                    Assert.IsNotNull(renderer.sharedMaterials[motif].mainTexture,
                        $"zone {b.name} motif {motif} carries its patch albedo");
                }
                Assert.IsTrue(seenMotifs[0] && seenMotifs[1] && seenMotifs[2],
                    $"zone {b.name} floor shows all three motifs");
            }
        }
        finally { EditorSceneManager.OpenScene("Assets/Scenes/DiabloZone.unity"); }
    }
}
