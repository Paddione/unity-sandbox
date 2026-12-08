using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// sloplike-combat-feel: ground marker for an enemy wind-up. A ring (or a
/// lane for charges) shows the reach of the coming hit, and a fill grows from
/// the attacker to the rim over exactly the wind-up time, so the moment of
/// impact is readable from the isometric camera. Additive, pooled, unscaled
/// time (stays readable through <see cref="HitStop"/>). Static counters are
/// test seams; outside play mode only the counters move.
/// </summary>
public static class AttackTelegraph
{
    /// <summary>Lift above the floor so the decal never z-fights with MeleeConeVfx.</summary>
    const float GroundLift = 0.05f;
    const int PoolSize = 32;

    /// <summary>Marker meaning: threat (red, hurts heroes), mend (green, an enemy heals), summon (violet, an add appears).</summary>
    public enum Tint { Threat, Mend, Summon }

    static readonly Color RimColor = new Color(1f, 0.22f, 0.12f, 0.75f);
    static readonly Color FillColor = new Color(1f, 0.4f, 0.15f, 0.45f);
    static readonly Color MendRim = new Color(0.25f, 1f, 0.45f, 0.75f);
    static readonly Color MendFill = new Color(0.3f, 0.9f, 0.5f, 0.4f);
    static readonly Color SummonRim = new Color(0.75f, 0.35f, 1f, 0.75f);
    static readonly Color SummonFill = new Color(0.6f, 0.3f, 0.95f, 0.4f);

    static Color Rim(Tint t) => t == Tint.Mend ? MendRim : t == Tint.Summon ? SummonRim : RimColor;
    static Color Fill(Tint t) => t == Tint.Mend ? MendFill : t == Tint.Summon ? SummonFill : FillColor;
    /// <summary>Tint of the last marker (test seam).</summary>
    public static Tint LastTint { get; private set; }

    public static int RingsShown;
    public static int LinesShown;
    /// <summary>Duration of the last marker (test seam: equals the wind-up).</summary>
    public static float LastDuration { get; private set; }
    public static float LastRadius { get; private set; }

    static Runner runner;
    static Material baseMaterial;
    static Mesh ringMesh, discMesh, laneMesh;

    /// <summary>Circular reach around <paramref name="at"/>, filling for <paramref name="duration"/> seconds.</summary>
    public static void Ring(Vector3 at, float radius, float duration, Tint tint = Tint.Threat)
    {
        if (radius <= 0f || duration <= 0f) return;
        RingsShown++;
        LastDuration = duration;
        LastRadius = radius;
        LastTint = tint;
        var r = EnsureRunner();
        if (r == null) return;
        var feet = new Vector3(at.x, at.y + GroundLift, at.z);
        r.Spawn(RingMesh(), feet, Quaternion.identity, Vector3.one * radius, Rim(tint), duration, Grow.None);
        r.Spawn(DiscMesh(), feet + Vector3.up * 0.005f, Quaternion.identity, Vector3.one * radius, Fill(tint), duration, Grow.Radial);
    }

    /// <summary>Charge lane from <paramref name="from"/> along <paramref name="dir"/>, filling toward the end.</summary>
    public static void Line(Vector3 from, Vector3 dir, float length, float width, float duration, Tint tint = Tint.Threat)
    {
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.0001f || length <= 0f || duration <= 0f) return;
        LinesShown++;
        LastDuration = duration;
        LastRadius = length;
        LastTint = tint;
        var r = EnsureRunner();
        if (r == null) return;
        var rot = Quaternion.LookRotation(dir.normalized);
        var start = new Vector3(from.x, from.y + GroundLift, from.z);
        r.Spawn(LaneMesh(), start, rot, new Vector3(width, 1f, length), Rim(tint), duration, Grow.None);
        r.Spawn(LaneMesh(), start + Vector3.up * 0.005f, rot, new Vector3(width * 0.8f, 1f, length), Fill(tint), duration, Grow.Forward);
    }

    /// <summary>Live markers (test seam).</summary>
    public static int ActiveMarkers => runner != null ? runner.ActiveCount : 0;

    public static void ResetRun()
    {
        RingsShown = 0;
        LinesShown = 0;
        LastDuration = 0f;
        LastRadius = 0f;
        if (runner != null) runner.HideAll();
    }

    // ------------------------------------------------------------- meshes

    /// <summary>Unit annulus (inner 0.88, outer 1.0) in the XZ plane.</summary>
    static Mesh RingMesh() => ringMesh != null ? ringMesh : (ringMesh = Annulus("TelegraphRing", 0.88f));

    /// <summary>Unit disc in the XZ plane (fill).</summary>
    static Mesh DiscMesh() => discMesh != null ? discMesh : (discMesh = Annulus("TelegraphDisc", 0f));

    static Mesh Annulus(string name, float inner)
    {
        const int segments = 40;
        var verts = new List<Vector3>();
        var colors = new List<Color>();
        var tris = new List<int>();
        for (int i = 0; i <= segments; i++)
        {
            float a = i * Mathf.PI * 2f / segments;
            var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            verts.Add(d * inner);
            colors.Add(new Color(1f, 1f, 1f, inner > 0f ? 0.6f : 0.35f));
            verts.Add(d);
            colors.Add(Color.white);
        }
        for (int i = 0; i < segments; i++)
        {
            int a = i * 2, b = a + 2;
            tris.AddRange(new[] { a, b, a + 1, a + 1, b, b + 1 });
        }
        var mesh = new Mesh { name = name };
        mesh.SetVertices(verts);
        mesh.SetColors(colors);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateBounds();
        return mesh;
    }

    /// <summary>Unit lane: 1 m wide (X), 0..1 along +Z, brighter edges.</summary>
    static Mesh LaneMesh()
    {
        if (laneMesh != null) return laneMesh;
        var verts = new List<Vector3>
        {
            new Vector3(-0.5f, 0f, 0f), new Vector3(0f, 0f, 0f), new Vector3(0.5f, 0f, 0f),
            new Vector3(-0.5f, 0f, 1f), new Vector3(0f, 0f, 1f), new Vector3(0.5f, 0f, 1f),
        };
        var edge = Color.white;
        var mid = new Color(1f, 1f, 1f, 0.4f);
        var colors = new List<Color> { edge, mid, edge, edge, mid, edge };
        var tris = new List<int> { 0, 3, 1, 1, 3, 4, 1, 4, 2, 2, 4, 5 };
        laneMesh = new Mesh { name = "TelegraphLane" };
        laneMesh.SetVertices(verts);
        laneMesh.SetColors(colors);
        laneMesh.SetTriangles(tris, 0);
        laneMesh.RecalculateBounds();
        return laneMesh;
    }

    static Material BaseMaterial()
    {
        if (baseMaterial != null) return baseMaterial;
        var src = Res.Get<Material>("SkillArt/GlowAdditive");
        if (src == null) return null;
        baseMaterial = new Material(src) { name = "AttackTelegraph" };
        if (baseMaterial.HasProperty("_BaseMap")) baseMaterial.SetTexture("_BaseMap", Texture2D.whiteTexture);
        baseMaterial.mainTexture = Texture2D.whiteTexture;
        return baseMaterial;
    }

    static Runner EnsureRunner()
    {
        if (runner != null) return runner;
        if (!Application.isPlaying) return null;
        if (DedicatedServer.RequestedByProcess) return null; // nobody looks at the server
        if (BaseMaterial() == null) return null;
        var go = new GameObject("AttackTelegraph");
        Object.DontDestroyOnLoad(go);
        runner = go.AddComponent<Runner>();
        return runner;
    }

    enum Grow { None, Radial, Forward }

    sealed class Marker
    {
        public GameObject go;
        public MeshFilter filter;
        public MeshRenderer renderer;
        public MaterialPropertyBlock block;
        public Color color;
        public Vector3 scale;
        public float born;
        public float life;
        public Grow grow;
    }

    sealed class Runner : MonoBehaviour
    {
        readonly List<Marker> pool = new List<Marker>();
        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        static readonly int ColorId = Shader.PropertyToID("_Color");

        public int ActiveCount
        {
            get
            {
                int n = 0;
                foreach (var m in pool) if (m.go != null && m.go.activeSelf) n++;
                return n;
            }
        }

        public void Spawn(Mesh mesh, Vector3 pos, Quaternion rot, Vector3 scale, Color color, float life, Grow grow)
        {
            var m = Acquire();
            if (m == null) return;
            m.filter.sharedMesh = mesh;
            m.go.transform.SetPositionAndRotation(pos, rot);
            m.scale = scale;
            m.color = color;
            m.born = Time.unscaledTime;
            m.life = life;
            m.grow = grow;
            Apply(m, 0f);
            m.go.SetActive(true);
        }

        public void HideAll()
        {
            foreach (var m in pool) if (m.go != null) m.go.SetActive(false);
        }

        Marker Acquire()
        {
            Marker oldest = null;
            foreach (var m in pool)
            {
                if (m.go == null) continue;
                if (!m.go.activeSelf) return m;
                if (oldest == null || m.born < oldest.born) oldest = m;
            }
            if (pool.Count >= PoolSize) return oldest;
            var go = new GameObject("TelegraphMarker");
            go.transform.SetParent(transform, false);
            var marker = new Marker
            {
                go = go,
                filter = go.AddComponent<MeshFilter>(),
                renderer = go.AddComponent<MeshRenderer>(),
                block = new MaterialPropertyBlock(),
            };
            marker.renderer.sharedMaterial = BaseMaterial();
            marker.renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            marker.renderer.receiveShadows = false;
            go.SetActive(false);
            pool.Add(marker);
            return marker;
        }

        void Apply(Marker m, float t)
        {
            // Rim pulses brighter toward the impact; fill grows to the rim.
            var c = m.color;
            c.a *= Mathf.Lerp(0.6f, 1f, t);
            m.block.SetColor(BaseColorId, c);
            m.block.SetColor(ColorId, c);
            m.renderer.SetPropertyBlock(m.block);
            float k = Mathf.Max(0.02f, t);
            switch (m.grow)
            {
                case Grow.Radial: m.go.transform.localScale = new Vector3(m.scale.x * k, 1f, m.scale.z * k); break;
                case Grow.Forward: m.go.transform.localScale = new Vector3(m.scale.x, 1f, m.scale.z * k); break;
                default: m.go.transform.localScale = m.scale; break;
            }
        }

        void LateUpdate()
        {
            float now = Time.unscaledTime;
            foreach (var m in pool)
            {
                if (m.go == null || !m.go.activeSelf) continue;
                float t = (now - m.born) / m.life;
                if (t >= 1f) { m.go.SetActive(false); continue; }
                Apply(m, t);
            }
        }
    }
}
