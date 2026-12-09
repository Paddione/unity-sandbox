using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Sector terminal in Lantern Hold (sloplike-sector-runs D2, D8). Built at
/// runtime next to the hold's spawn in every zone scene; locked until the
/// Jensen kill, then it opens <see cref="SectorTerminalUI"/> for tier choice.
/// </summary>
public sealed class SectorTerminal : MonoBehaviour, IUsable
{
    public const string ObjectName = "SectorTerminal";
    public const float Radius = 3f;
    /// <summary>Preferred offset from <c>CoopSpawn_0</c>; the first free spot of
    /// <see cref="FindFreeSpot"/> wins when props stand there.</summary>
    public static readonly Vector3 SpawnOffset = new Vector3(4.5f, 0f, -1f);
    /// <summary>Clearance around the terminal that must hold no collider.</summary>
    public const float Clearance = 2.2f;

    SectorTerminalUI ui;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        Ensure();
    }

    static void OnSceneLoaded(Scene s, LoadSceneMode m) => Ensure();

    /// <summary>Unlock state now; latches the sticky profile flag after the Jensen kill.</summary>
    public static bool IsUnlocked()
    {
        bool open = SectorRules.Unlocked(RunProfile.SectorUnlocked, RunProfile.Story.Status(SectorRules.UnlockQuest));
        if (open) RunProfile.SectorUnlocked = true;
        return open;
    }

    /// <summary>Build the terminal once per zone scene (marker <c>CoopSpawn_0</c>).</summary>
    public static SectorTerminal Ensure()
    {
        var existing = GameObject.Find(ObjectName);
        if (existing != null) return existing.GetComponent<SectorTerminal>();
        var spawn = GameObject.Find("CoopSpawn_0");
        if (spawn == null) return null;
        var root = new GameObject(ObjectName);
        root.transform.position = FindFreeSpot(spawn.transform.position);
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        Material Mat(Color c, float glow)
        {
            if (shader == null) return null;
            var m = new Material(shader) { color = c };
            if (glow > 0f) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", c * glow); }
            return m;
        }
        Part(root.transform, "Base", PrimitiveType.Cube, new Vector3(0f, 0.8f, 0f), new Vector3(1.4f, 1.6f, 0.9f), Mat(new Color(0.16f, 0.17f, 0.2f), 0f));
        Part(root.transform, "Screen", PrimitiveType.Cube, new Vector3(0f, 1.95f, 0.1f), new Vector3(1.3f, 0.8f, 0.12f), Mat(new Color(0.2f, 0.85f, 0.8f), 1.4f));
        Part(root.transform, "Beacon", PrimitiveType.Cylinder, new Vector3(0f, 2.7f, 0f), new Vector3(0.18f, 0.35f, 0.18f), Mat(DiabloPalette.TrimGold, 2f));
        var col = root.AddComponent<BoxCollider>();
        col.center = new Vector3(0f, 1.2f, 0f);
        col.size = new Vector3(1.5f, 2.4f, 1f);
        return root.AddComponent<SectorTerminal>();
    }

    /// <summary>First spot on rings of 4.5/6/7.5 m around <paramref name="origin"/> (preferred
    /// offset first) whose clearance sphere hits no collider other than the ground.</summary>
    public static Vector3 FindFreeSpot(Vector3 origin)
    {
        var first = origin + SpawnOffset;
        if (IsFree(first)) return first;
        foreach (float r in new[] { 4.5f, 6f, 7.5f })
            for (int i = 0; i < 12; i++)
            {
                float a = i / 12f * Mathf.PI * 2f;
                var p = origin + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
                if (IsFree(p)) return p;
            }
        return first;
    }

    static bool IsFree(Vector3 p)
    {
        foreach (var c in Physics.OverlapSphere(p + Vector3.up * (Clearance + 0.3f), Clearance, ~0, QueryTriggerInteraction.Ignore))
            if (c != null && c.bounds.max.y > p.y + 0.3f) return false; // ground and floor plates stay below
        return true;
    }

    static void Part(Transform parent, string name, PrimitiveType type, Vector3 pos, Vector3 scale, Material mat)
    {
        var p = GameObject.CreatePrimitive(type);
        p.name = name;
        p.transform.SetParent(parent, false);
        p.transform.localPosition = pos;
        p.transform.localScale = scale;
        Object.Destroy(p.GetComponent<Collider>());
        if (mat != null) p.GetComponent<Renderer>().sharedMaterial = mat;
    }

    void OnEnable() => Usables.Register(this);
    void OnDisable() => Usables.Unregister(this);

    public float UseRadius => Radius;
    public string UseLabel => Loc.T(IsUnlocked() ? "sector.terminal.use" : "sector.terminal.locked");

    public SectorTerminalUI UI
    {
        get
        {
            if (ui == null) ui = SectorTerminalUI.Build(transform);
            return ui;
        }
    }

    public void Use(GameObject hero)
    {
        if (SectorRun.Active != null) return;
        UI.Open(hero, IsUnlocked());
    }
}
