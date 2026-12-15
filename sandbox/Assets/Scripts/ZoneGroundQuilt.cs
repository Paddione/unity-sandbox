using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Seeded floor-patch scatter plan (sloplike-ground-variety): motif rows per
/// zone, pure candidate grid and the keep-clear rule. The editor builder
/// (sandbox/Assets/Editor/ZoneGroundBuilder.cs) turns a filtered plan into one
/// combined quad mesh per zone; tests pin the plan down without Unity editor
/// types. Patch decals sit at <see cref="Y"/> like the ZoneStencils adverts.
/// </summary>
public static class ZoneGroundQuilt
{
    public const string Prefix = "GroundPatch_";
    public const float Y = 0.024f;
    public const float KeepClearRadius = 2.5f;

    /// <summary>Zone (in <see cref="WorldBounds.Zones"/> order) → patch motifs. Row 0 covers Hold and Fen deck.</summary>
    public static readonly string[][] Motifs =
    {
        new[] { "DeckStain", "DeckRust", "DeckScrape" },
        new[] { "CryptBone", "CryptAsh", "CryptSlab" },
        new[] { "KilnEmber", "KilnChar", "KilnSlagSpill" },
        new[] { "SandShards", "SandRipple", "SandDrift" },
        new[] { "WaferScorch", "WaferCoolant", "WaferChips" },
    };

    public struct Scatter
    {
        public Vector2 local;   // metres from the zone centre (XZ)
        public float size;      // edge length of the decal quad
        public float yaw;       // rotation around Y
        public int motif;       // index into the zone's motif row
    }

    /// <summary>
    /// Seeded jittered-grid candidates per zone; the scene filter in the editor
    /// builder decides which survive. Pure: two calls agree exactly.
    /// </summary>
    public static Scatter[] Candidates(int zone)
    {
        var b = WorldBounds.Zones[zone];
        var rng = new System.Random(zone * 7919 + 4242);
        var list = new List<Scatter>();
        const float stride = 7f;
        int n = Mathf.Max(1, Mathf.FloorToInt(b.halfExtent * 2f / stride));
        for (int ix = 0; ix <= n; ix++)
        for (int iz = 0; iz <= n; iz++)
        {
            float jx = (float)(rng.NextDouble() - .5) * stride * .8f;
            float jz = (float)(rng.NextDouble() - .5) * stride * .8f;
            list.Add(new Scatter
            {
                local = new Vector2((ix - n * .5f) * stride + jx, (iz - n * .5f) * stride + jz),
                size = 1.6f + (float)rng.NextDouble() * 2.2f,
                yaw = (float)(rng.NextDouble() * Mathf.PI * 2),
                // Spread motifs over the grid so each zone shows all three.
                motif = (ix * 31 + iz * 17) % 3,
            });
        }
        return list.ToArray();
    }

    /// <summary>True when a patch of <paramref name="size"/> at <paramref name="world"/> keeps every point clear.</summary>
    public static bool KeepsClear(Vector3 world, float size, IReadOnlyList<(Vector3 p, float r)> keepClear)
    {
        foreach (var (p, r) in keepClear)
        {
            var flat = p - world;
            flat.y = 0f;
            if (flat.magnitude < r + size * .35f) return false;
        }
        return true;
    }
}
