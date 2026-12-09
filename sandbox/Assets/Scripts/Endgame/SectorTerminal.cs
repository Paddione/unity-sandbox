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
    /// <summary>Offset from <c>CoopSpawn_0</c> (west of the hold's arrival).</summary>
    public static readonly Vector3 SpawnOffset = new Vector3(-4f, 0f, -2.5f);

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
        root.transform.position = spawn.transform.position + SpawnOffset;
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        Material Mat(Color c, float glow)
        {
            if (shader == null) return null;
            var m = new Material(shader) { color = c };
            if (glow > 0f) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", c * glow); }
            return m;
        }
        Part(root.transform, "Base", PrimitiveType.Cube, new Vector3(0f, 0.6f, 0f), new Vector3(1.1f, 1.2f, 0.7f), Mat(new Color(0.16f, 0.17f, 0.2f), 0f));
        Part(root.transform, "Screen", PrimitiveType.Cube, new Vector3(0f, 1.45f, 0.05f), new Vector3(1f, 0.6f, 0.1f), Mat(new Color(0.2f, 0.85f, 0.8f), 1.4f));
        var col = root.AddComponent<BoxCollider>();
        col.center = new Vector3(0f, 0.9f, 0f);
        col.size = new Vector3(1.2f, 1.8f, 0.8f);
        return root.AddComponent<SectorTerminal>();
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
