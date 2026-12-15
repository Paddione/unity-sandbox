using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.TestTools;
using UnityEngine.UI;

/// <summary>
/// sloplike-ui-tooltips in play: every hoverable surface that used to be
/// silent — life globe, flask, XP bar, target/boss bar, party frames,
/// minimap, world map controls and legend, contract cards, settings
/// controls — shows the shared InfoTooltip card with live data and hides
/// again on pointer exit.
/// </summary>
public sealed class HudTooltipPlayTests
{
    GameObject hero;
    GameObject eventSys;
    readonly List<GameObject> spawned = new List<GameObject>();

    [SetUp]
    public void SetUp()
    {
        RunProfile.Reset();
        MapScene.ResetCache();
        if (EventSystem.current == null)
            eventSys = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
    }

    [UnityTearDown]
    public IEnumerator TearDown()
    {
        DiabloClickController.ExternalDrive = false;
        DiabloMelee.LastStruck = null;
        foreach (var go in spawned) if (go != null) Object.Destroy(go);
        spawned.Clear();
        if (hero != null) Object.Destroy(hero);
        hero = null;
        if (eventSys != null) Object.Destroy(eventSys);
        RunProfile.Reset();
        yield return null;
    }

    GameObject MakeHero()
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        go.name = DiabloNetworkPlayer.HeroName;
        go.transform.position = new Vector3(0f, 1f, 8f);
        go.AddComponent<Equipment>();
        go.AddComponent<Inventory>();
        go.AddComponent<Wallet>();
        go.AddComponent<PlayerHealth>();
        go.AddComponent<DiabloProgression>();
        go.AddComponent<DiabloSkills>();
        go.AddComponent<StoryDirector>();
        spawned.Add(go);
        return go;
    }

    static PointerEventData Pointer() => new PointerEventData(EventSystem.current);

    static RectTransform Find(GameObject root, string name) =>
        root.GetComponentsInChildren<RectTransform>(true).FirstOrDefault(r => r.name == name);

    [UnityTest]
    public IEnumerator GlobeFlaskXpAndPartyFrames_HoverShowLiveVitals()
    {
        hero = MakeHero();
        RunProfile.Story.Refresh(RunProfile.Act);
        DiabloLifeGlobe.Ensure();
        var globeGo = DiabloLifeGlobe.Instance.gameObject;
        yield return DiabloTestFixture.WaitSeconds(0.5f);

        // Life globe: title, exact "cur / max" meta, hides on exit.
        var rim = Find(globeGo, "GlobeGoldRim");
        Assert.IsNotNull(rim, "life globe exists");
        Assert.IsTrue(rim.GetComponent<Graphic>().raycastTarget, "globe rim is hoverable");
        ExecuteEvents.Execute(rim.gameObject, Pointer(), ExecuteEvents.pointerEnterHandler);
        var tip = globeGo.GetComponent<InfoTooltip>();
        Assert.IsNotNull(tip, "globe hosts an InfoTooltip");
        Assert.IsTrue(tip.IsVisible);
        Assert.AreEqual(Loc.T("hud.globe.life"), tip.TitleText);
        StringAssert.Contains("20 / 20", tip.MetaText, "naked hero: Equipment.BaseMaxHP");
        ExecuteEvents.Execute(rim.gameObject, Pointer(), ExecuteEvents.pointerExitHandler);
        Assert.IsFalse(tip.IsVisible);

        // Flask slot: charges and heal line.
        var flask = Find(globeGo, "FlaskFrame");
        Assert.IsNotNull(flask, "flask frame exists");
        Assert.IsTrue(flask.GetComponent<Graphic>().raycastTarget, "flask is hoverable");
        ExecuteEvents.Execute(flask.gameObject, Pointer(), ExecuteEvents.pointerEnterHandler);
        Assert.IsTrue(tip.IsVisible);
        Assert.AreEqual(Loc.T("hud.flask.name"), tip.TitleText);
        ExecuteEvents.Execute(flask.gameObject, Pointer(), ExecuteEvents.pointerExitHandler);
        Assert.IsFalse(tip.IsVisible);

        // XP bar: level title and the amount meta from the progression.
        var xpBack = Find(hero, "XpBack");
        Assert.IsNotNull(xpBack, "xp bar exists");
        Assert.IsTrue(xpBack.GetComponent<Graphic>().raycastTarget, "xp bar is hoverable");
        ExecuteEvents.Execute(xpBack.gameObject, Pointer(), ExecuteEvents.pointerEnterHandler);
        var heroTip = hero.GetComponent<InfoTooltip>();
        Assert.IsNotNull(heroTip, "hero hosts an InfoTooltip");
        Assert.IsTrue(heroTip.IsVisible);
        var prog = hero.GetComponent<DiabloProgression>();
        Assert.AreEqual(Loc.F("hud.xp.level", prog.Level), heroTip.TitleText);
        Assert.AreEqual(DiabloProgression.XpAmountText(prog.Level, prog.Xp), heroTip.MetaText);
        ExecuteEvents.Execute(xpBack.gameObject, Pointer(), ExecuteEvents.pointerExitHandler);
        Assert.IsFalse(heroTip.IsVisible);

        // Own party frame: class + level meta and a life line.
        var party = Find(globeGo, "PartyFrameOwn");
        Assert.IsNotNull(party, "own party frame exists");
        Assert.IsTrue(party.GetComponent<Graphic>().raycastTarget, "party frame is hoverable");
        ExecuteEvents.Execute(party.gameObject, Pointer(), ExecuteEvents.pointerEnterHandler);
        Assert.IsTrue(tip.IsVisible);
        Assert.AreEqual(Loc.T("map.legend.you"), tip.TitleText, "nameless local hero shows 'Du'");
        StringAssert.Contains(Loc.F("hud.tip.party.hp", "100"), tip.BodyText, "body carries a life line");
        ExecuteEvents.Execute(party.gameObject, Pointer(), ExecuteEvents.pointerExitHandler);
        Assert.IsFalse(tip.IsVisible);
    }

    [UnityTest]
    public IEnumerator TargetBar_HoverShowsNameTierAndLife()
    {
        hero = MakeHero();
        var barGo = new GameObject("DTargetBar");
        barGo.AddComponent<DiabloTargetBar>();
        spawned.Add(barGo);
        var enemy = GameObject.CreatePrimitive(PrimitiveType.Cube);
        enemy.name = "Ash Elite_0";
        enemy.transform.position = hero.transform.position + new Vector3(3f, 0f, 0f);
        enemy.AddComponent<EnemyHealth>().tier = LootTier.Elite;
        spawned.Add(enemy);
        DiabloMelee.LastStruck = enemy;
        DiabloMelee.LastStruckTime = Time.time;
        yield return DiabloTestFixture.WaitSeconds(0.3f);

        var hit = Find(barGo, "TargetHoverHit");
        Assert.IsNotNull(hit, "target bar has a hover hit area");
        Assert.IsTrue(hit.GetComponent<Graphic>().raycastTarget, "hit area is hoverable");
        ExecuteEvents.Execute(hit.gameObject, Pointer(), ExecuteEvents.pointerEnterHandler);
        var tip = barGo.GetComponent<InfoTooltip>();
        Assert.IsNotNull(tip, "target bar hosts an InfoTooltip");
        Assert.IsTrue(tip.IsVisible);
        StringAssert.Contains(DiabloTargetBar.DisplayName(enemy.gameObject), tip.TitleText);
        StringAssert.Contains(Loc.T("hud.tier.elite"), tip.MetaText, "elite plaque text in the meta line");
        ExecuteEvents.Execute(hit.gameObject, Pointer(), ExecuteEvents.pointerExitHandler);
        Assert.IsFalse(tip.IsVisible);
    }

    [UnityTest]
    public IEnumerator MinimapAndWorldMap_HoverShowsZoneCardAndControlHelp()
    {
        hero = MakeHero();
        RunProfile.Story.Refresh(RunProfile.Act);
        yield return DiabloTestFixture.WaitSeconds(0.5f);

        // Minimap: the zone card over the viewport.
        var viewport = Find(hero, "MinimapViewport");
        Assert.IsNotNull(viewport, "minimap exists");
        Assert.IsTrue(viewport.GetComponent<Graphic>().raycastTarget, "minimap is hoverable");
        ExecuteEvents.Execute(viewport.gameObject, Pointer(), ExecuteEvents.pointerEnterHandler);
        var tip = hero.GetComponent<InfoTooltip>();
        Assert.IsNotNull(tip, "hero hosts an InfoTooltip");
        Assert.IsTrue(tip.IsVisible);
        Assert.AreEqual(ActProgress.ZoneName(ZoneMap.IndexAt(hero.transform.position)), tip.TitleText);
        ExecuteEvents.Execute(viewport.gameObject, Pointer(), ExecuteEvents.pointerExitHandler);
        Assert.IsFalse(tip.IsVisible);

        // World map: zone cycle button and one legend filter row.
        var map = hero.GetComponent<WorldMapUI>();
        Assert.IsNotNull(map);
        map.SetOpen(true);
        yield return null;
        var prev = Find(hero, "MapPrev");
        Assert.IsNotNull(prev, "zone cycle button exists");
        ExecuteEvents.Execute(prev.gameObject, Pointer(), ExecuteEvents.pointerEnterHandler);
        Assert.IsTrue(tip.IsVisible);
        Assert.AreEqual(Loc.T("map.tip.prev"), tip.TitleText);
        ExecuteEvents.Execute(prev.gameObject, Pointer(), ExecuteEvents.pointerExitHandler);
        Assert.IsFalse(tip.IsVisible);

        var filter = Find(hero, "MapFilter_" + MapCategory.Quests);
        Assert.IsNotNull(filter, "legend filter row exists");
        ExecuteEvents.Execute(filter.gameObject, Pointer(), ExecuteEvents.pointerEnterHandler);
        Assert.IsTrue(tip.IsVisible);
        StringAssert.Contains(Loc.T("map.filter.quests"), tip.TitleText, "filter name as the title");
        ExecuteEvents.Execute(filter.gameObject, Pointer(), ExecuteEvents.pointerExitHandler);
        Assert.IsFalse(tip.IsVisible);
        map.SetOpen(false);
    }

    [UnityTest]
    public IEnumerator ContractCards_HoverExplainTypeZoneAndReward()
    {
        hero = MakeHero();
        var ui = hero.AddComponent<DiabloContractUI>();
        ui.SetOpen(true);
        yield return null;
        Assert.IsNotEmpty(ui.ShownOffers, "seeded run shows contract offers");
        var card = Find(hero, "Offer_0");
        Assert.IsNotNull(card, "offer card exists");
        Assert.IsTrue(card.GetComponent<Graphic>().raycastTarget, "offer card is hoverable");
        ExecuteEvents.Execute(card.gameObject, Pointer(), ExecuteEvents.pointerEnterHandler);
        var tip = hero.GetComponent<InfoTooltip>();
        Assert.IsNotNull(tip, "contract UI host carries the tooltip");
        Assert.IsTrue(tip.IsVisible);
        var offer = ui.ShownOffers[0];
        StringAssert.Contains(ActProgress.ZoneName(offer.zone), tip.MetaText, "target zone in the meta line");
        StringAssert.Contains(Loc.F("contract.tip.claim.body", DiabloLifeGlobe.FormatGold(offer.gold)), tip.BodyText,
            "the frozen gold reward is in the body");
        ExecuteEvents.Execute(card.gameObject, Pointer(), ExecuteEvents.pointerExitHandler);
        Assert.IsFalse(tip.IsVisible);
        ui.SetOpen(false);
    }

    [UnityTest]
    public IEnumerator SettingsControls_HoverShowLabelAndHint()
    {
        var canvasGo = new GameObject("SettingsCanvas", typeof(Canvas));
        canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var refreshes = new List<UnityEngine.Events.UnityAction>();
        var panel = MenuSettingsPanel.Build(canvasGo.transform, "SettingsPanel", refreshes, () => { });
        panel.Root.SetActive(true);
        yield return null;

        var slider = Find(panel.Root, "MasterSlider");
        Assert.IsNotNull(slider, "master slider exists");
        ExecuteEvents.Execute(slider.gameObject, Pointer(), ExecuteEvents.pointerEnterHandler);
        var tip = panel.Root.GetComponent<InfoTooltip>();
        Assert.IsNotNull(tip, "settings panel hosts an InfoTooltip");
        Assert.IsTrue(tip.IsVisible);
        Assert.AreEqual(Loc.T("settings.master"), tip.TitleText);
        StringAssert.Contains(Loc.T("settings.master.hint"), tip.BodyText);
        ExecuteEvents.Execute(slider.gameObject, Pointer(), ExecuteEvents.pointerExitHandler);
        Assert.IsFalse(tip.IsVisible);

        // Quality chips sit on the display page: switch tabs first, as a player must.
        panel.ShowTab(1);
        yield return null;
        var chip = Find(panel.Root, "Quality2");
        Assert.IsNotNull(chip, "quality chip exists");
        ExecuteEvents.Execute(chip.gameObject, Pointer(), ExecuteEvents.pointerEnterHandler);
        Assert.IsTrue(tip.IsVisible);
        StringAssert.Contains(Loc.T("settings.quality.hint"), tip.BodyText);
        ExecuteEvents.Execute(chip.gameObject, Pointer(), ExecuteEvents.pointerExitHandler);
        Assert.IsFalse(tip.IsVisible);
        Object.Destroy(canvasGo);
    }
}
