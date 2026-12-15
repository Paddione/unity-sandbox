using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Shotcheck part: the shared hover tooltip pinned over every surface that
/// gained one (-tooltip-shots, sloplike-ui-tooltips): life globe, flask,
/// party frame, XP bar, target bar, minimap, world map controls and one
/// tip-bearing map icon, contract card, settings slider and chip. Enters and
/// exits the <see cref="HoverInfoSource"/> directly and pins the card at a
/// fixed screen point, so the shots do not depend on the mouse position.
/// </summary>
public sealed partial class DiabloShotCheck
{
    const string TooltipFlag = "-tooltip-shots";

    bool tooltipShotsMissing;

    /// <summary>Pins the host's tooltip, hovers the target, shoots, unhovers.</summary>
    IEnumerator HoverShot(GameObject host, GameObject target, string shotName)
    {
        var hover = target != null ? target.GetComponent<HoverInfoSource>() : null;
        if (hover == null)
        {
            Log($"FAIL no hover target for {shotName}");
            tooltipShotsMissing = true;
            yield break;
        }
        var tip = InfoTooltip.For(host);
        tip.PinnedScreen = new Vector2(Screen.width * 0.58f, Screen.height * 0.45f);
        var ped = new PointerEventData(EventSystem.current);
        hover.OnPointerEnter(ped);
        Log($"hover {shotName}: visible={tip.IsVisible} title='{tip.TitleText}'"); // sloplike-ui-tooltips diagnostics
        yield return Wait(0.35f);
        yield return Shot(shotName);
        hover.OnPointerExit(ped);
        tip.PinnedScreen = null;
    }

    static GameObject FindIn(GameObject root, string name)
    {
        if (root == null) return null;
        foreach (var t in root.GetComponentsInChildren<Transform>(true))
            if (t.name == name) return t.gameObject;
        return null;
    }

    IEnumerator TooltipShots(DiabloClickController hero)
    {
        tooltipShotsMissing = false;
        var heroGo = hero.gameObject;

        var globe = DiabloLifeGlobe.Instance != null ? DiabloLifeGlobe.Instance.gameObject : null;
        if (globe == null) { Log("FAIL no life globe"); tooltipShotsMissing = true; }
        else
        {
            yield return HoverShot(globe, FindIn(globe, "GlobeGoldRim"), "tip_globe");
            yield return HoverShot(globe, FindIn(globe, "FlaskFrame"), "tip_flask");
            yield return HoverShot(globe, FindIn(globe, "PartyFrameOwn"), "tip_party_own");
        }

        yield return HoverShot(heroGo, FindIn(heroGo, "XpBack"), "tip_xp");

        // Target bar: a struck enemy close by, via the same melee hook as the tests.
        var enemy = GameObject.CreatePrimitive(PrimitiveType.Cube);
        enemy.name = "Ash Elite_0";
        enemy.transform.position = hero.transform.position + hero.transform.forward * 3f;
        enemy.AddComponent<EnemyHealth>().tier = LootTier.Elite;
        DiabloMelee.LastStruck = enemy;
        DiabloMelee.LastStruckTime = Time.time;
        var bar = GameObject.Find("DTargetBar") != null ? GameObject.Find("DTargetBar").GetComponent<DiabloTargetBar>() : null;
        yield return Wait(0.5f);
        Log($"target bar shown={(bar != null && bar.TestBarShown)} cubeAlive={(enemy != null ? enemy.GetComponent<EnemyHealth>().IsAlive : false)} dist={(bar != null && enemy != null ? (enemy.transform.position - hero.transform.position).magnitude : -1f)}");
        yield return HoverShot(bar != null ? bar.gameObject : null, FindIn(bar != null ? bar.gameObject : null, "TargetHoverHit"), "tip_target");
        Object.Destroy(enemy);
        DiabloMelee.LastStruck = null;

        yield return HoverShot(heroGo, FindIn(heroGo, "MinimapViewport"), "tip_minimap");

        var map = heroGo.GetComponent<WorldMapUI>();
        if (map == null) { Log("FAIL no world map"); tooltipShotsMissing = true; }
        else
        {
            map.SetOpen(true);
            yield return Wait(0.8f); // redraw tick
            yield return HoverShot(heroGo, FindIn(heroGo, "MapPrev"), "tip_map_prev");
            yield return HoverShot(heroGo, FindIn(heroGo, "MapZoomIn"), "tip_map_zoom");
            yield return HoverShot(heroGo, FindIn(heroGo, "MapModeButton"), "tip_map_mode");
            yield return HoverShot(heroGo, FindIn(heroGo, "MapFilter_" + MapCategory.Quests), "tip_map_filter");
            // One pinned map icon (gate, waypoint, contact or ticket), if the zone has any.
            var icons = FindIn(heroGo, "MapIcons");
            GameObject pinned = null;
            if (icons != null)
                foreach (var img in icons.GetComponentsInChildren<Image>(true))
                    if (img.enabled && img.raycastTarget) { pinned = img.gameObject; break; }
            if (pinned != null) yield return HoverShot(heroGo, pinned, "tip_map_icon");
            else Log("no tip-bearing map icon in this zone (skipped)");
            map.SetOpen(false);
        }

        // Contract board offers.
        var contracts = heroGo.GetComponent<DiabloContractUI>();
        if (contracts == null) contracts = heroGo.AddComponent<DiabloContractUI>();
        contracts.SetOpen(true);
        yield return Wait(0.5f);
        yield return HoverShot(heroGo, FindIn(heroGo, "Offer_0"), "tip_contract");
        contracts.SetOpen(false);

        // Settings controls on the start screen panel.
        var menuGo = new GameObject("ShotCheckTooltipMenus");
        var menu = menuGo.AddComponent<ClassSelectUI>();
        menu.SetOpen(true);
        menu.ShowSettings(true);
        yield return Wait(0.5f);
        var panel = menuGo.transform.Find("ClassSelectCanvas/StartupSettingsPanel");
        if (panel == null) { Log("FAIL no settings panel"); tooltipShotsMissing = true; }
        else
        {
            yield return HoverShot(panel.gameObject, FindIn(panel.gameObject, "MasterSlider"), "tip_settings_slider");
            yield return HoverShot(panel.gameObject, FindIn(panel.gameObject, "Quality2"), "tip_settings_chip");
        }
        menu.ShowSettings(false);
        menu.SetOpen(false);
        Object.Destroy(menuGo);

        Log(tooltipShotsMissing ? "FAIL tooltip shots incomplete" : $"DONE {index} tooltip shots");
        DiabloClickController.ExternalDrive = false;
        Quit(tooltipShotsMissing ? 2 : 0);
    }
}
