using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

/// <summary>
/// sloplike-feel-polish: every catalogued channel of every event runs, the life globe, target bar
/// and boss bar glide with a chip trail, and the level-up sequence has flash, banner overshoot,
/// burst and refill.
/// </summary>
public class FeelPlayTests
{
    GameObject floor;
    GameObject player;
    GameObject cam;
    GameObject hud;

    [SetUp]
    public void Setup()
    {
        HitStop.Enabled = false;
        RunProfile.Reset();
        EnemyHealth.ResetRun();
        DiabloMelee.ResetRun();
        DiabloAudio.ResetRun();
        DiabloJuice.ResetRun();
        DiabloProgression.ResetRun();
        Feel.ResetRun();
        floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "TestFloor";
        cam = new GameObject("TestCam", typeof(Camera));
        cam.tag = "MainCamera";
        player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = DiabloNetworkPlayer.HeroName;
        player.transform.position = new Vector3(0f, 1.05f, 0f);
        player.AddComponent<Equipment>();
        player.AddComponent<PlayerHealth>();
        player.AddComponent<CharacterController>();
        player.AddComponent<DiabloClickController>();
        player.AddComponent<DiabloMelee>();
        if (player.GetComponent<DiabloProgression>() == null) player.AddComponent<DiabloProgression>();
    }

    [TearDown]
    public void TearDown()
    {
        DiabloTestFixture.CleanupTestScene(player);
        if (floor != null) Object.DestroyImmediate(floor);
        if (cam != null) Object.DestroyImmediate(cam);
        if (hud != null) Object.DestroyImmediate(hud);
        var globe = DiabloLifeGlobe.Instance;
        if (globe != null) Object.DestroyImmediate(globe.gameObject);
        EnemyHealth.ResetRun();
        DiabloMelee.ResetRun();
        DiabloJuice.ResetRun();
        DiabloProgression.ResetRun();
        Feel.ResetRun();
        HitStop.Enabled = true;
    }

    static GameObject SpawnHusk(Vector3 pos, int hp, LootTier tier = LootTier.Normal)
    {
        var husk = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        husk.name = "TestHusk";
        husk.tag = "Husk";
        husk.transform.position = pos;
        husk.AddComponent<EnemyHealth>().SetTier(hp, tier);
        return husk;
    }

    [UnityTest]
    public IEnumerator EveryCatalogChannel_RunsWhenItsEventFires()
    {
        yield return null;
        foreach (var entry in FeelCatalog.All)
        {
            Feel.ResetRun();
            var husk = SpawnHusk(new Vector3(0f, 1.05f, 3f), 100);
            var subject = entry.evt == FeelEvent.Hit || entry.evt == FeelEvent.EnemyDeath || entry.evt == FeelEvent.RareDrop
                ? husk : player;
            Feel.Fire(entry.evt, subject.transform.position, subject, 12f);
            yield return new WaitForSecondsRealtime(0.15f);
            foreach (var ch in FeelCatalog.Channels)
                if ((entry.channels & ch) != 0)
                    Assert.Greater(Feel.Count(entry.evt, ch), 0, $"{entry.evt} must run its {ch} channel");
            Object.Destroy(husk);
            yield return new WaitForSecondsRealtime(0.5f);
        }
    }

    [UnityTest]
    public IEnumerator LifeGlobe_GlidesWithAChipTrail()
    {
        DiabloLifeGlobe.Ensure();
        var hp = player.GetComponent<PlayerHealth>();
        yield return null;
        yield return null;
        var globe = DiabloLifeGlobe.Instance;
        Assert.AreEqual(1f, globe.ShownFill, 1e-3f);
        hp.TakeDamage(hp.MaxHP * 0.5f);
        yield return new WaitForSecondsRealtime(0.1f);
        Assert.Greater(globe.ShownFill, 0.52f, "still gliding after 0.1 s");
        Assert.Less(globe.ShownFill, 0.98f, "already moving after 0.1 s");
        Assert.Greater(globe.ChipFill, 0.97f, "the chip holds the old life");
        yield return new WaitForSecondsRealtime(1.2f);
        Assert.AreEqual(0.5f, globe.ShownFill, 0.01f);
        Assert.AreEqual(0.5f, globe.ChipFill, 0.01f);
    }

    [UnityTest]
    public IEnumerator TargetAndBossBars_GlideWithAChipTrail()
    {
        hud = new GameObject("TestTargetBar");
        var bar = hud.AddComponent<DiabloTargetBar>();
        var husk = SpawnHusk(new Vector3(0f, 1.05f, 3f), 100);
        var boss = SpawnHusk(new Vector3(4f, 1.05f, 6f), 1000, LootTier.Boss);
        DiabloMelee.LastStruck = husk;
        DiabloMelee.LastStruckTime = Time.time;
        yield return new WaitForSecondsRealtime(0.7f); // boss scan interval 0.5 s
        Assert.AreEqual(1f, bar.TargetShown, 1e-3f);
        Assert.AreEqual(1f, bar.BossShown, 1e-3f);

        husk.GetComponent<EnemyHealth>().TakeDamage(50);
        boss.GetComponent<EnemyHealth>().TakeDamage(500);
        DiabloMelee.LastStruckTime = Time.time;
        yield return new WaitForSecondsRealtime(0.1f);
        Assert.Greater(bar.TargetShown, 0.52f); Assert.Less(bar.TargetShown, 0.98f);
        Assert.Greater(bar.BossShown, 0.52f); Assert.Less(bar.BossShown, 0.98f);
        Assert.Greater(bar.TargetChip, 0.97f);
        Assert.Greater(bar.BossChip, 0.97f);
        yield return new WaitForSecondsRealtime(1.2f);
        DiabloMelee.LastStruckTime = Time.time;
        yield return null;
        Assert.AreEqual(0.5f, bar.TargetShown, 0.01f);
        Assert.AreEqual(0.5f, bar.BossChip, 0.01f);
        Object.Destroy(husk);
        Object.Destroy(boss);
    }

    [UnityTest]
    public IEnumerator LevelUp_FlashesOvershootsBurstsAndRefills()
    {
        yield return null;
        var prog = player.GetComponent<DiabloProgression>();
        prog.AddXp(DiabloProgression.XpToNext(1) + DiabloProgression.XpToNext(2) / 2); // half a bar to refill
        yield return new WaitForSecondsRealtime(0.1f);
        Assert.Greater(DiabloProgression.LastFlashPeak, 0.3f, "screen flash");
        Assert.Greater(Feel.Count(FeelEvent.LevelUp, FeelChannel.Vfx), 0, "burst");
        yield return new WaitForSecondsRealtime(0.45f);
        Assert.Greater(DiabloProgression.LastBannerPeakScale, 1.05f, "banner overshoots before it settles");
        float a = prog.ShownFill;
        yield return new WaitForSecondsRealtime(0.12f);
        float b = prog.ShownFill;
        Assert.Greater(b, a, "the bar refills from empty");
    }
}
