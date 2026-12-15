using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Minimap in the top-right corner (sloplike-group-quest-map): a window of
/// <see cref="ViewMeters"/> around the hero on the zone picture
/// (<see cref="ZoneMap"/>), turned like the camera, with live icons for
/// gates, waypoints, NPCs, enemies, allies and tracked quest places. Places
/// outside the window, or in another zone (routed to the gate toward them),
/// sit on the rim as arrows. Only the local hero builds it; remote mirrors stay bare.
/// </summary>
public sealed class MinimapHud : MonoBehaviour
{
    public const float ViewMeters = 28f;
    public const float SizePx = 220f;

    Canvas canvas;
    RawImage picture;
    RectTransform viewport;
    Text zoneLabel;
    MapIconLayer layer;
    StoryDirector director;
    int pictureZone = -1;
    float iconTick;
    readonly List<MapIcon> icons = new List<MapIcon>();

    /// <summary>True once built (test seam).</summary>
    public bool Built => canvas != null;
    public bool Visible => canvas != null && canvas.enabled;
    public int IconsShown => layer != null ? layer.Shown : 0;

    void Update()
    {
        if (DiabloUIFactory.IsRemoteMirror(this)) { if (canvas != null) canvas.enabled = false; return; }
        if (canvas == null) Build();
        var map = GetComponent<WorldMapUI>();
        bool show = (map == null || !map.IsOpen) && !ClassSelectUI.AnyOpen;
        if (canvas.enabled != show) canvas.enabled = show;
        if (!show) return;

        int zone = ZoneMap.IndexAt(transform.position);
        var z = ZoneMap.Zone(zone);
        if (zone != pictureZone)
        {
            pictureZone = zone;
            var tex = ZoneMap.Picture(zone);
            picture.texture = tex;
            picture.color = tex != null ? Color.white : ZoneMap.Background;
            zoneLabel.text = ActProgress.ZoneName(zone).ToUpperInvariant();
            iconTick = 0f;
        }
        float frac = ViewMeters / ZoneMap.Span(z);
        var heroMap = ZoneMap.ToMap(transform.position, z);
        picture.uvRect = new Rect(heroMap.x - frac * 0.5f, heroMap.y - frac * 0.5f, frac, frac);

        iconTick -= Time.unscaledDeltaTime;
        if (iconTick > 0f) return;
        iconTick = 0.1f;
        if (director == null) director = GetComponent<StoryDirector>();
        MapScene.Gather(zone, transform, director != null ? director.Marks : null, director != null ? director.World : null,
            routeOtherZones: true, withEnemies: true, icons);
        float pxPerUnit = SizePx / frac;
        var half = new Vector2(SizePx * 0.5f, SizePx * 0.5f);
        layer.Draw(icons, w => (ZoneMap.ToMap(w, z) - heroMap) * pxPerUnit, half);
    }

    void Build()
    {
        var canvasGo = new GameObject("MinimapCanvas");
        canvasGo.transform.SetParent(transform, false);
        canvas = DiabloUIFactory.ConfigureOverlayCanvas(canvasGo, sortingOrder: 22, raycaster: true); // sloplike-ui-tooltips: the viewport is a hover target

        // hud-redesign: round map, bronze ring with an ember-gold hairline, zone name below in Cinzel.
        var frame = new GameObject("MinimapFrame", typeof(RectTransform));
        frame.transform.SetParent(canvasGo.transform, false);
        var fr = (RectTransform)frame.transform;
        fr.anchorMin = fr.anchorMax = fr.pivot = new Vector2(1f, 1f);
        fr.sizeDelta = new Vector2(SizePx + 12f, SizePx + 36f);
        fr.anchoredPosition = new Vector2(-28f, -28f);
        var gold = HudChrome.Img(frame.transform, "MinimapGoldRing", HudChrome.Circle(), DiabloPalette.TrimGold);
        HudChrome.Anchor(gold.rectTransform, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(SizePx + 12f, SizePx + 12f));
        var bronze = HudChrome.Img(gold.transform, "MinimapBronzeRing", HudChrome.Circle(), DiabloPalette.PanelEdge);
        HudChrome.Anchor(bronze.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(SizePx + 9f, SizePx + 9f));

        var vpGo = new GameObject("MinimapViewport", typeof(RectTransform));
        vpGo.transform.SetParent(frame.transform, false);
        viewport = (RectTransform)vpGo.transform;
        viewport.anchorMin = viewport.anchorMax = new Vector2(0.5f, 1f);
        viewport.pivot = new Vector2(0.5f, 1f);
        viewport.anchoredPosition = new Vector2(0f, -6f);
        viewport.sizeDelta = new Vector2(SizePx, SizePx);
        var maskImg = vpGo.AddComponent<Image>();
        maskImg.sprite = HudChrome.Circle();
        maskImg.raycastTarget = false;
        vpGo.AddComponent<Mask>().showMaskGraphic = false;

        var picGo = new GameObject("MinimapPicture", typeof(RectTransform));
        picGo.transform.SetParent(viewport, false);
        picture = picGo.AddComponent<RawImage>();
        picture.raycastTarget = false;
        var pr = picture.rectTransform;
        pr.anchorMin = Vector2.zero; pr.anchorMax = Vector2.one;
        pr.offsetMin = pr.offsetMax = Vector2.zero;

        var iconsGo = new GameObject("MinimapIcons", typeof(RectTransform));
        iconsGo.transform.SetParent(viewport, false);
        var ir = (RectTransform)iconsGo.transform;
        ir.anchorMin = ir.anchorMax = ir.pivot = new Vector2(0.5f, 0.5f);
        ir.sizeDelta = Vector2.zero;
        layer = new MapIconLayer(ir);

        zoneLabel = DiabloUIFactory.MakeText(frame.transform, "MinimapZone", "", 16, DiabloPalette.Parchment, TextAnchor.MiddleCenter, font: DiabloUIFactory.DisplayFont);
        zoneLabel.raycastTarget = false;
        var zr = zoneLabel.rectTransform;
        zr.anchorMin = zr.anchorMax = new Vector2(0.5f, 0f);
        zr.pivot = new Vector2(0.5f, 0f);
        zr.anchoredPosition = new Vector2(0f, 4f);
        zr.sizeDelta = new Vector2(SizePx, 22f);

        // sloplike-ui-tooltips: hover the minimap for the zone card with live
        // counts (hover is rare, so the scene lookups here are no hot path).
        maskImg.raycastTarget = true;
        TooltipWiring.Bind(vpGo, gameObject, () =>
        {
            int zone = ZoneMap.IndexAt(transform.position);
            int waypoints = 0, gates = 0, locked = 0, npcs = 0, enemies = 0, quests = 0;
            foreach (var w in Object.FindObjectsByType<WaypointShrine>(FindObjectsSortMode.None))
                if (w != null && w.gameObject.activeInHierarchy && ZoneMap.IndexAt(w.transform.position) == zone) waypoints++;
            foreach (var g in Object.FindObjectsByType<ZoneGate>(FindObjectsSortMode.None))
                if (g != null && g.gameObject.activeInHierarchy && ZoneMap.IndexAt(g.transform.position) == zone)
                { gates++; if (g.Locked) locked++; }
            foreach (var n in Object.FindObjectsByType<StoryNpc>(FindObjectsSortMode.None))
                if (n != null && n.isActiveAndEnabled && ZoneMap.IndexAt(n.transform.position) == zone) npcs++;
            foreach (var e in Object.FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
                if (e != null && e.IsAlive && e.gameObject.activeInHierarchy && ZoneMap.IndexAt(e.transform.position) == zone) enemies++;
            if (director != null && director.Marks != null)
                foreach (var m in director.Marks)
                    if (m.zone == zone) quests++;
            var sb = new System.Text.StringBuilder();
            if (waypoints > 0) sb.Append(Loc.F("map.tip.count.waypoints", waypoints));
            if (gates > 0) sb.Append((sb.Length > 0 ? "  ·  " : "") + Loc.F("map.tip.count.gates", gates, locked));
            if (npcs > 0) sb.Append((sb.Length > 0 ? "  ·  " : "") + Loc.F("map.tip.count.npcs", npcs));
            if (enemies > 0) sb.Append((sb.Length > 0 ? "  ·  " : "") + Loc.F("map.tip.count.enemies", enemies));
            if (quests > 0) sb.Append((sb.Length > 0 ? "  ·  " : "") + Loc.F("map.tip.count.quests", quests));
            return (ActProgress.ZoneName(zone), "", sb.ToString(), Loc.T("map.tip.minimap.hint"));
        });
    }
}
