using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum MapIconShape { Dot, Diamond, Arrow, Ring, Square }

/// <summary>Legend filter categories on the zone map (sloplike-map-overlay). None = always shown (hero).</summary>
[System.Flags]
public enum MapCategory
{
    None = 0,
    Quests = 1 << 0,
    Party = 1 << 1,
    Waypoints = 1 << 2,
    Persons = 1 << 3,
    Elites = 1 << 4,
    All = Quests | Party | Waypoints | Persons | Elites,
}

/// <summary>One live map icon at a world position.</summary>
public struct MapIcon
{
    public Vector3 world;
    public MapIconShape shape;
    public Color color;
    public float size;
    /// <summary>UI z-rotation in degrees (arrows).</summary>
    public float rotation;
    /// <summary>Quest icons stay on the minimap edge as an arrow when their place is out of view.</summary>
    public bool pinToEdge;
    /// <summary>Legend category this marker belongs to; None is never filtered out.</summary>
    public MapCategory category;
    /// <summary>Tooltip title (sloplike-ui-tooltips); null leaves the icon raycast-free.</summary>
    public string tipTitle;
    /// <summary>Tooltip body; only shown together with <see cref="tipTitle"/>.</summary>
    public string tipBody;
}

/// <summary>Pure legend filtering for the zone map: a category toggle hides exactly its markers.</summary>
public static class WorldMapFilter
{
    public static bool IsVisible(MapIcon icon, MapCategory enabled)
        => icon.category == MapCategory.None || (enabled & icon.category) != 0;

    public static void Apply(List<MapIcon> icons, MapCategory enabled, List<MapIcon> into)
    {
        into.Clear();
        if (icons == null) return;
        foreach (var icon in icons)
            if (IsVisible(icon, enabled)) into.Add(icon);
    }
}

/// <summary>Pure zoom math for the zone map: 75–150 %, centred on the hero (sloplike-map-overlay).</summary>
public static class WorldMapZoom
{
    public const float MinZoom = 0.75f;
    public const float MaxZoom = 1.5f;

    public static float ClampZoom(float zoom) => Mathf.Clamp(zoom, MinZoom, MaxZoom);

    /// <summary>
    /// Picture offset in pixels (frame-centre pivot) so the hero at
    /// <paramref name="heroMap"/> (0..1) sits in the middle, clamped so a
    /// zoomed-in picture always covers the frame and a zoomed-out one stays inside it.
    /// </summary>
    public static Vector2 Offset(Vector2 heroMap, float zoom, float mapPx)
    {
        float z = ClampZoom(zoom);
        var raw = (new Vector2(0.5f, 0.5f) - heroMap) * (mapPx * z);
        float limit = Mathf.Abs(mapPx * z - mapPx) * 0.5f;
        return new Vector2(Mathf.Clamp(raw.x, -limit, limit), Mathf.Clamp(raw.y, -limit, limit));
    }

    /// <summary>Local pixel position of a 0..1 map point when the view is centred on <paramref name="centerMap"/>.</summary>
    public static Vector2 ToLocal(Vector2 map01, Vector2 centerMap, float zoom, float mapPx)
        => (map01 - new Vector2(0.5f, 0.5f)) * (mapPx * ClampZoom(zoom)) + Offset(centerMap, zoom, mapPx);
}

/// <summary>Procedural icon sprites (no texture assets): dot, diamond, arrow, ring, square.</summary>
public static class MapIcons
{
    const int Size = 64;
    static readonly Dictionary<MapIconShape, Sprite> sprites = new Dictionary<MapIconShape, Sprite>();

    public static readonly Color QuestMain = DiabloPalette.GoldBright;
    public static readonly Color QuestSide = DiabloPalette.MapNeutral;
    public static readonly Color Offer = DiabloPalette.LanternEmber;
    public static readonly Color Ally = DiabloPalette.FenSteel;
    public static readonly Color Enemy = DiabloPalette.MapHostile;
    public static readonly Color Npc = DiabloPalette.Parchment;
    public static readonly Color Gate = DiabloPalette.MapStory;
    public static readonly Color GateLocked = DiabloPalette.MapMuted;
    public static readonly Color Waypoint = DiabloPalette.MapWaypoint;
    public static readonly Color Self = Color.white;

    public static Sprite For(MapIconShape shape)
    {
        if (sprites.TryGetValue(shape, out var s) && s != null) return s;
        var tex = new Texture2D(Size, Size, TextureFormat.RGBA32, false)
        {
            name = "MapIcon_" + shape,
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp,
        };
        var px = new Color32[Size * Size];
        for (int y = 0; y < Size; y++)
            for (int x = 0; x < Size; x++)
            {
                float u = (x + 0.5f) / Size * 2f - 1f, v = (y + 0.5f) / Size * 2f - 1f;
                float a = Coverage(shape, u, v);
                px[y * Size + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(a) * 255f));
            }
        tex.SetPixels32(px);
        tex.Apply(false, true);
        s = Sprite.Create(tex, new Rect(0, 0, Size, Size), new Vector2(0.5f, 0.5f), 100f);
        s.name = tex.name;
        sprites[shape] = s;
        return s;
    }

    /// <summary>Alpha of a shape at (u, v) in [-1, 1], with a soft 2-pixel edge.</summary>
    static float Coverage(MapIconShape shape, float u, float v)
    {
        const float edge = 2f / Size * 2f;
        float d; // signed distance, negative inside
        switch (shape)
        {
            case MapIconShape.Diamond: d = (Mathf.Abs(u) + Mathf.Abs(v)) * 0.7071f - 0.66f; break;
            case MapIconShape.Square: d = Mathf.Max(Mathf.Abs(u), Mathf.Abs(v)) - 0.72f; break;
            case MapIconShape.Ring: d = Mathf.Abs(Mathf.Sqrt(u * u + v * v) - 0.72f) - 0.16f; break;
            case MapIconShape.Arrow:
                // Pointing up: apex (0, 0.9), base corners (±0.75, -0.75), notch up to (0, -0.35).
                d = Mathf.Abs(u) * 0.92f + v * 0.42f - 0.38f;
                d = Mathf.Max(d, -(v + 0.35f + 0.57f * Mathf.Abs(u)) * 0.85f);
                break;
            default: d = Mathf.Sqrt(u * u + v * v) - 0.8f; break;
        }
        return 0.5f - d / edge;
    }
}

/// <summary>Pooled UI images for live map icons on one rect.</summary>
public sealed class MapIconLayer
{
    readonly RectTransform root;
    readonly List<Image> pool = new List<Image>();
    public int Shown { get; private set; }

    public MapIconLayer(RectTransform root) { this.root = root; }

    /// <summary>
    /// Places <paramref name="icons"/>; <paramref name="toLocal"/> maps a world
    /// point to local pixels on <c>root</c> (centre pivot). With
    /// <paramref name="halfSize"/> &gt; 0, icons outside that box are dropped,
    /// except edge-pinned ones, which sit on the border as an outward arrow.
    /// Icons with a <c>tipTitle</c> become hover targets after
    /// <see cref="EnableHover"/>; the provider reads the slot's live data.
    /// </summary>
    public void Draw(List<MapIcon> icons, System.Func<Vector3, Vector2> toLocal, Vector2 halfSize)
    {
        int n = 0;
        foreach (var icon in icons)
        {
            var p = toLocal(icon.world);
            var shape = icon.shape;
            float rot = icon.rotation, size = icon.size;
            if (halfSize.x > 0f && (Mathf.Abs(p.x) > halfSize.x || Mathf.Abs(p.y) > halfSize.y))
            {
                if (!icon.pinToEdge) continue;
                float inset = size * 0.6f;
                float sx = (halfSize.x - inset) / Mathf.Max(0.001f, Mathf.Abs(p.x));
                float sy = (halfSize.y - inset) / Mathf.Max(0.001f, Mathf.Abs(p.y));
                rot = Mathf.Atan2(p.x, p.y) * -Mathf.Rad2Deg;
                p *= Mathf.Min(sx, sy);
                shape = MapIconShape.Arrow;
            }
            var img = Get(n++);
            while (last.Count <= n - 1) last.Add(new IconState());
            var st = last[n - 1];
            var sprite = MapIcons.For(shape);
            // sloplike-map-overlay perf: setting sprite/color/rect dirty the
            // canvas each tick; skip unchanged properties (icons pool per map).
            if (st.sprite != sprite) { img.sprite = sprite; st.sprite = sprite; }
            if (st.color != icon.color) { img.color = icon.color; st.color = icon.color; }
            var rt = img.rectTransform;
            if (st.pos != p) { rt.anchoredPosition = p; st.pos = p; }
            if (st.size != size) { rt.sizeDelta = new Vector2(size, size); st.size = size; }
            if (st.rot != rot) { rt.localRotation = Quaternion.Euler(0f, 0f, rot); st.rot = rot; }
            // sloplike-ui-tooltips: tips travel with the pooled slot.
            if (st.tipTitle != icon.tipTitle) st.tipTitle = icon.tipTitle;
            if (st.tipBody != icon.tipBody) st.tipBody = icon.tipBody;
            bool hover = host != null && icon.tipTitle != null;
            if (st.raycast != hover) { img.raycastTarget = hover; st.raycast = hover; }
            if (!st.enabled) { st.enabled = true; }
            if (!img.enabled) img.enabled = true;
            last[n - 1] = st;
        }
        for (int i = n; i < pool.Count; i++)
        {
            if (pool[i].enabled) pool[i].enabled = false;
            if (pool[i].raycastTarget) pool[i].raycastTarget = false;
            if (last.Count > i) { var s = last[i]; s.enabled = false; s.raycast = false; last[i] = s; }
        }
        Shown = n;
    }

    GameObject host; // sloplike-ui-tooltips: owner of the shared InfoTooltip

    /// <summary>sloplike-ui-tooltips: icons with a tipTitle become hover targets.</summary>
    public void EnableHover(GameObject owner) { host = owner; }

    Image Get(int i)
    {
        while (pool.Count <= i)
        {
            var go = new GameObject("MapIcon", typeof(RectTransform));
            go.transform.SetParent(root, false);
            var img = go.AddComponent<Image>();
            img.raycastTarget = false;
            if (host != null)
            {
                int slot = i;
                TooltipWiring.Bind(go, host, () =>
                {
                    if (slot >= last.Count) return ("", "", "", "");
                    var st = last[slot];
                    if (!st.enabled || string.IsNullOrEmpty(st.tipTitle)) return ("", "", "", "");
                    return (st.tipTitle, "", st.tipBody ?? "", "");
                });
                img.raycastTarget = false; // Draw opts the slot in per icon tip
            }
            var rt = img.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            pool.Add(img);
        }
        return pool[i];
    }

    struct IconState
    {
        public Vector2 pos;
        public float size;
        public float rot;
        public Sprite sprite;
        public Color color;
        public bool enabled;
        public bool raycast; // sloplike-ui-tooltips: hover opt-in per slot
        public string tipTitle;
        public string tipBody;
    }

    readonly List<IconState> last = new List<IconState>();
}

/// <summary>
/// What the maps draw for one zone (sloplike-group-quest-map): gates,
/// waypoints, story NPCs, enemies, allies, quest places and the hero last,
/// so it sits on top. Static scene objects are looked up every half second.
/// </summary>
public static class MapScene
{
    static float stamp = -1f;
    static readonly List<ZoneGate> gates = new List<ZoneGate>();
    static readonly List<WaypointShrine> waypoints = new List<WaypointShrine>();
    static readonly List<StoryNpc> npcs = new List<StoryNpc>();
    static readonly List<EnemyHealth> enemies = new List<EnemyHealth>();

    static void Refresh()
    {
        float now = Time.realtimeSinceStartup;
        if (stamp >= 0f && now - stamp < 0.5f) return;
        stamp = now;
        gates.Clear(); gates.AddRange(Object.FindObjectsByType<ZoneGate>(FindObjectsSortMode.None));
        waypoints.Clear(); waypoints.AddRange(Object.FindObjectsByType<WaypointShrine>(FindObjectsSortMode.None));
        npcs.Clear(); npcs.AddRange(Object.FindObjectsByType<StoryNpc>(FindObjectsSortMode.None));
        enemies.Clear(); enemies.AddRange(Object.FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None));
    }

    public static void ResetCache() => stamp = -1f;

    /// <summary>
    /// Icons for zone <paramref name="zone"/>. Quest places in other zones are
    /// drawn on the gate toward them when <paramref name="routeOtherZones"/> is set
    /// (minimap: the next step); the world map shows each place on its own zone.
    /// </summary>
    public static void Gather(int zone, Transform self, List<QuestMark> marks, IQuestWorld world,
        bool routeOtherZones, bool withEnemies, List<MapIcon> into)
    {
        into.Clear();
        Refresh();
        foreach (var g in gates)
        {
            if (g == null || !g.gameObject.activeInHierarchy || ZoneMap.IndexAt(g.transform.position) != zone) continue;
            into.Add(new MapIcon { world = g.transform.position, shape = MapIconShape.Ring,
                color = g.Locked ? MapIcons.GateLocked : MapIcons.Gate, size = 16f, category = MapCategory.Waypoints,
                tipTitle = Loc.T("map.legend.gate"),
                tipBody = Loc.F(g.Locked ? "map.tip.gate.locked.body" : "map.tip.gate.body", ActProgress.ZoneName(g.targetZone)) });
        }
        foreach (var w in waypoints)
        {
            if (w == null || !w.gameObject.activeInHierarchy || ZoneMap.IndexAt(w.transform.position) != zone) continue;
            into.Add(new MapIcon { world = w.transform.position, shape = MapIconShape.Diamond, color = MapIcons.Waypoint, size = 11f, category = MapCategory.Waypoints,
                tipTitle = Loc.Display(w.displayName), tipBody = Loc.T("map.tip.waypoint.body") });
        }
        foreach (var n in npcs)
        {
            if (n == null || !n.isActiveAndEnabled || ZoneMap.IndexAt(n.transform.position) != zone) continue;
            if (n.npcId == StoryIds.Merle && !RunProfile.Act.ActOneComplete) continue;
            into.Add(new MapIcon { world = n.transform.position, shape = MapIconShape.Dot, color = MapIcons.Npc, size = 9f, category = MapCategory.Persons,
                tipTitle = Loc.T("npc." + n.npcId + ".name"), tipBody = Loc.T("map.tip.npc.body") });
        }
        if (withEnemies)
            foreach (var e in enemies)
            {
                if (e == null || !e.IsAlive || !e.gameObject.activeInHierarchy) continue;
                var p = e.transform.position;
                if (ZoneMap.IndexAt(p) != zone) continue;
                bool big = e.tier != LootTier.Normal;
                into.Add(new MapIcon { world = p, shape = MapIconShape.Dot, color = MapIcons.Enemy, size = big ? 9f : 6f, category = MapCategory.Elites });
            }
        foreach (var h in HeroLocator.AllHeroes())
        {
            if (h == null || h == self || ZoneMap.IndexAt(h.position) != zone) continue;
            into.Add(new MapIcon { world = h.position, shape = MapIconShape.Dot, color = MapIcons.Ally, size = 10f, category = MapCategory.Party });
        }
        if (marks != null)
            foreach (var m in marks)
            {
                var at = m.position;
                if (m.zone != zone)
                {
                    if (!routeOtherZones || m.kind == QuestMarkKind.Offer) continue;
                    if (!QuestDestinations.Route(world, zone, m, out at)) continue;
                }
                var icon = QuestIcon(m, at);
                if (m.zone != zone)
                    icon.tipBody = (icon.tipBody ?? "") + "\n" + Loc.F("map.tip.quest.routed", ActProgress.ZoneName(m.zone));
                into.Add(icon);
            }
        if (self != null && ZoneMap.IndexAt(self.position) == zone)
            into.Add(new MapIcon { world = self.position, shape = MapIconShape.Arrow, color = MapIcons.Self, size = 18f,
                rotation = ZoneMap.IconRotation(self.eulerAngles.y) });
    }

    static MapIcon QuestIcon(QuestMark m, Vector3 at)
    {
        // sloplike-ui-tooltips: the quest title names the pin, the kind explains it.
        var q = StoryCatalog.Get(m.questId);
        string title = q != null ? Loc.T(q.TitleKey) : null;
        MapIcon icon;
        switch (m.kind)
        {
            case QuestMarkKind.Offer:
                icon = new MapIcon { world = at, shape = MapIconShape.Diamond, color = MapIcons.Offer, size = 14f, pinToEdge = true, category = MapCategory.Quests,
                    tipTitle = title, tipBody = Loc.T("map.tip.quest.offer.body") };
                break;
            case QuestMarkKind.TurnIn:
                icon = new MapIcon { world = at, shape = MapIconShape.Square, color = m.main ? MapIcons.QuestMain : MapIcons.QuestSide, size = 14f, pinToEdge = true, category = MapCategory.Quests,
                    tipTitle = title, tipBody = Loc.T("map.tip.quest.turnin.body") };
                break;
            default:
                icon = new MapIcon { world = at, shape = MapIconShape.Diamond, color = m.main ? MapIcons.QuestMain : MapIcons.QuestSide, size = 15f, pinToEdge = true, category = MapCategory.Quests,
                    tipTitle = title, tipBody = Loc.T("map.tip.quest.objective.body") };
                break;
        }
        return icon;
    }
}
