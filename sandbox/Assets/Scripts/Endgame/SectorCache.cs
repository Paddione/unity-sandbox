using UnityEngine;

/// <summary>
/// Reward chest of a cleared sector run (sloplike-sector-runs D4). Use spills
/// the deterministic <see cref="SectorRules.RollChest"/> items around the chest
/// (networked loot when hosting) and starts the trip home. One-shot.
/// </summary>
public sealed class SectorCache : MonoBehaviour, IUsable
{
    public const string ObjectName = "SectorCache";
    public const float Radius = 3f;

    public int Tier { get; private set; }
    public int Seed { get; private set; }
    public bool Opened { get; private set; }
    public static int ItemsSpilled;
    SectorRun run;

    public static SectorCache Spawn(Vector3 at, SectorRun run)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = ObjectName;
        go.transform.position = at + new Vector3(0f, 0.45f, 0f);
        go.transform.localScale = new Vector3(1.4f, 0.9f, 0.9f);
        var rend = go.GetComponent<Renderer>();
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (rend != null && shader != null)
        {
            var mat = new Material(shader) { color = DiabloPalette.TrimGold };
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", DiabloPalette.TrimGold * 0.6f);
            rend.sharedMaterial = mat;
        }
        var lid = GameObject.CreatePrimitive(PrimitiveType.Cube);
        lid.name = "Lid";
        lid.transform.SetParent(go.transform, false);
        lid.transform.localPosition = new Vector3(0f, 0.62f, 0f);
        lid.transform.localScale = new Vector3(1.04f, 0.25f, 1.04f);
        if (rend != null) lid.GetComponent<Renderer>().sharedMaterial = rend.sharedMaterial;
        Object.Destroy(lid.GetComponent<Collider>());
        var cache = go.AddComponent<SectorCache>();
        cache.run = run;
        cache.Tier = run != null ? run.Tier : 1;
        cache.Seed = run != null ? run.Seed : 0;
        return cache;
    }

    void OnEnable() => Usables.Register(this);
    void OnDisable() => Usables.Unregister(this);

    public float UseRadius => Radius;
    public string UseLabel => Opened ? null : Loc.T("sector.cache.use");

    public void Use(GameObject hero)
    {
        if (Opened || !Diablo.IsLocalAuthority()) return;
        Opened = true;
        var nm = Unity.Netcode.NetworkManager.Singleton;
        bool networked = nm != null && nm.IsListening && nm.IsServer;
        var items = SectorRules.RollChest(Tier, Seed);
        // sloplike-boss-uniques: one roll on the boss pool of this floor.
        int arena = run != null ? run.Arena : SectorRules.ArenaIndex(Seed, Tier);
        var piece = BossUniqueDrops.RollSectorPiece(arena, SectorRules.ChestItemLevel(Tier),
            Equipment.LocalMagicFind(), new System.Random(unchecked(Seed * 7919 + Tier * 31 + ItemsSpilled)));
        if (piece != null) items.Add(piece);
        for (int i = 0; i < items.Count; i++)
        {
            float a = i / (float)Mathf.Max(1, items.Count) * Mathf.PI * 2f;
            var pos = transform.position + new Vector3(Mathf.Cos(a) * 1.6f, 0.1f, Mathf.Sin(a) * 1.6f);
            if (LootDrop.SpawnItem(pos, items[i], networked) != null) ItemsSpilled++;
        }
        var lid = transform.Find("Lid");
        if (lid != null) lid.localRotation = Quaternion.Euler(-70f, 0f, 0f);
        Debug.Log($"[Sector] cache opened tier={Tier} items={items.Count}");
        if (run != null) run.OnCacheOpened();
    }
}
