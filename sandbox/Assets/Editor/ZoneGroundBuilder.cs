using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Floor variety quilt (sloplike-ground-variety): per zone a seeded scatter of
/// alpha-blended patch decals — oil, rust and scrapes on the steel deck, bone
/// litter and ash in the crypt, glowing ember cracks in the kiln, glass shards
/// and ripples on the dunes, scorch and coolant on the wafer floor. Each zone
/// gets one combined quad mesh with a submesh per motif, so the whole quilt
/// costs three draw calls per zone and no colliders. The plan comes from
/// <see cref="ZoneGroundQuilt"/>; this builder only filters it against the
/// live scene (props with colliders, stencil adverts, shrines, town centre)
/// and runs after <see cref="ZoneSurfaceBuilder.Apply"/> inside
/// <c>SandboxBuilder.BuildDiabloZone</c>.
/// </summary>
public static class ZoneGroundBuilder
{
    public const string Prefix = ZoneGroundQuilt.Prefix;

    [MenuItem("Sandbox/World Art/Scatter Ground Patches")]
    public static void Apply()
    {
        ZoneSurfaceBuilder.EnsureAssets();
        int total = 0;
        for (int z = 0; z < WorldBounds.Zones.Length; z++)
            total += ApplyZone(z);
        Debug.Log($"[ZoneGround] Scattered {total} floor patches across {WorldBounds.Zones.Length} zones.");
    }

    /// <summary>Rebuild one zone's patch root (deleting any previous quilt); returns accepted patches.</summary>
    public static int ApplyZone(int zone)
    {
        var b = WorldBounds.Zones[zone];
        var old = GameObject.Find(Prefix + b.name);
        if (old != null) Object.DestroyImmediate(old);

        var keepClear = KeepClearPoints();
        var accepted = new List<ZoneGroundQuilt.Scatter>();
        foreach (var c in ZoneGroundQuilt.Candidates(zone))
        {
            var world = new Vector3(b.center.x + c.local.x, 0f, b.center.z + c.local.y);
            if (!b.Contains(world, 1.2f)) continue;
            // Static props (pillars, sarcophagi, domes, racks, gates, edge
            // walls) all carry colliders above knee height; the probe box
            // floats clear of the ground collider itself.
            var probe = new Vector3(world.x, .9f, world.z);
            if (Physics.OverlapBox(probe, new Vector3(c.size * .3f, .5f, c.size * .3f)).Length > 0) continue;
            if (!ZoneGroundQuilt.KeepsClear(world, c.size, keepClear)) continue;
            accepted.Add(c);
        }
        if (accepted.Count > 0) BuildQuilt(zone, b, accepted);
        return accepted.Count;
    }

    /// <summary>Collider-free spots that must stay visible: stencil adverts, shrines, town centre, dunes and spires.</summary>
    static List<(Vector3 p, float r)> KeepClearPoints()
    {
        var points = new List<(Vector3, float)> { (SkillVariantCatalog.TownCenter, 6f) };
        var bearing = Quaternion.Euler(0, 45, 0);
        foreach (var (anchor, across, ahead) in ZoneStencils.Stops)
            points.Add((anchor + bearing * new Vector3(across, 0f, ahead), ZoneGroundQuilt.KeepClearRadius));
        foreach (var shrine in Object.FindObjectsByType<WaypointShrine>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            points.Add((shrine.transform.position, ZoneGroundQuilt.KeepClearRadius + 1f));
        foreach (var (id, name, zone, pos) in KilnLayout.Shrines)
            points.Add((pos, ZoneGroundQuilt.KeepClearRadius));
        for (int i = 0; i < BarrensLayout.ShardSpires; i++)
            points.Add((BarrensLayout.SpireAnchor(i), ZoneGroundQuilt.KeepClearRadius));
        foreach (var dune in BarrensLayout.DuneSpots)
            points.Add((BarrensLayout.BarrensOffset + new Vector3(dune.x, 0f, dune.y), 3f));
        foreach (var ruin in BarrensLayout.RuinSpots)
            points.Add((BarrensLayout.BarrensOffset + new Vector3(ruin.x, 0f, ruin.y), 3f));
        return points;
    }

    static void BuildQuilt(int zone, WorldBounds.Zone b, List<ZoneGroundQuilt.Scatter> patches)
    {
        var motifs = ZoneGroundQuilt.Motifs[zone];
        var root = new GameObject(Prefix + b.name) { isStatic = true };
        root.transform.position = new Vector3(b.center.x, 0f, b.center.z);

        var verts = new List<Vector3>();
        var norms = new List<Vector3>();
        var uv = new List<Vector2>();
        var tris = new List<int>[motifs.Length];
        for (int m = 0; m < motifs.Length; m++) tris[m] = new List<int>();
        foreach (var c in patches)
        {
            int v = verts.Count;
            var rot = Quaternion.Euler(0f, c.yaw * Mathf.Rad2Deg, 0f);
            float h = c.size * .5f;
            foreach (var corner in new[] { new Vector3(-h, 0, -h), new Vector3(h, 0, -h), new Vector3(-h, 0, h), new Vector3(h, 0, h) })
            {
                verts.Add(rot * corner + new Vector3(c.local.x, ZoneGroundQuilt.Y, c.local.y));
                norms.Add(Vector3.up);
            }
            uv.Add(new Vector2(0, 0)); uv.Add(new Vector2(1, 0)); uv.Add(new Vector2(0, 1)); uv.Add(new Vector2(1, 1));
            // Winding faces up: cross(v2-v0, v1-v0) is +Y.
            tris[c.motif].AddRange(new[] { v, v + 2, v + 1, v + 2, v + 3, v + 1 });
        }

        var mesh = new Mesh { name = Prefix + b.name + "_Mesh" };
        mesh.SetVertices(verts);
        mesh.SetNormals(norms);
        mesh.SetUVs(0, uv);
        mesh.subMeshCount = motifs.Length;
        for (int m = 0; m < motifs.Length; m++) mesh.SetTriangles(tris[m], m);
        mesh.RecalculateBounds();

        root.AddComponent<MeshFilter>().sharedMesh = mesh;
        var materials = new Material[motifs.Length];
        for (int m = 0; m < motifs.Length; m++) materials[m] = ZoneSurfaceBuilder.Load(motifs[m]);
        root.AddComponent<MeshRenderer>().sharedMaterials = materials;
    }
}
