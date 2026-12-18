using NUnit.Framework;
using UnityEngine;

/// <summary>sloplike-boss-intro-spektakel: title card, freeze, cuts and action cues of the boss intros.</summary>
public class BossTitleCardTests
{
    GameObject hero;
    GameObject boss;
    string language;
    bool muted;

    [SetUp]
    public void Setup()
    {
        language = Loc.Language;
        muted = DiabloAudio.MutePlayback;
        // Earlier suites can leave objects with the hero or boss names behind; Find must hit ours.
        foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
        {
            if (go == null) continue;
            string n;
            try { n = go.name; } catch { continue; }
            if (n == "Player" || System.Array.IndexOf(AnchorNames, n) >= 0) Object.DestroyImmediate(go);
        }
        CutsceneDirector.ResetRun();
        DiabloAudio.ResetRun();
        DiabloAudio.MutePlayback = true;
        RunProfile.Reset();
        RunProfile.Story.Refresh(RunProfile.Act);
        hero = new GameObject("Player");
        hero.AddComponent<PlayerHealth>();
        hero.transform.position = new Vector3(5f, 0f, 0f);
    }

    [TearDown]
    public void Teardown()
    {
        Object.DestroyImmediate(hero);
        if (boss != null) Object.DestroyImmediate(boss);
        boss = null;
        // Showcase casts leave visual-only telegraphs behind in EditMode (no Update ticks).
        foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
        {
            if (go == null) continue;
            string n;
            try { n = go.name; } catch { continue; }
            if (n == "ShardLance") Object.DestroyImmediate(go);
        }
        CutsceneDirector.ResetRun();
        DiabloAudio.ResetRun();
        DiabloAudio.MutePlayback = muted;
        BossTitleCard.ForceTextFallback = false;
        Loc.Language = language;
        RunProfile.Reset();
        if (SaveService.HasSave()) SaveService.DeleteSave();
    }

    void SpawnBoss(string name)
    {
        boss = new GameObject(name);
        boss.transform.position = new Vector3(10f, 0f, 0f);
        boss.AddComponent<Animator>();
    }

    static readonly string[] AnchorNames =
    {
        BossController.BossName, KilnLayout.ActBossName, GlasswrightController.BossName,
        StoryIds.Thewes, JensenBossController.BossName,
    };

    [Test]
    public void ArtKeys_AlignWithBossIntros()
    {
        Assert.AreEqual(CutsceneDirector.BossIntros.Length, BossTitleCard.Bosses.Length);
        for (int i = 0; i < BossTitleCard.Bosses.Length; i++)
        {
            Assert.AreEqual("intro." + BossTitleCard.Bosses[i], CutsceneDirector.BossIntros[i].id);
            Assert.AreEqual(AnchorNames[i], CutsceneDirector.BossIntros[i].anchorName);
        }
    }

    [Test]
    public void Subtitles_ExistInBothLanguages()
    {
        for (int i = 0; i < BossTitleCard.Bosses.Length; i++)
        {
            string key = BossTitleCard.SubtitleKey(i);
            Assert.IsTrue(LocCatalog.TryGet(key, Loc.German, out var de) && de.Length > 0, key);
            Assert.IsTrue(LocCatalog.TryGet(key, Loc.English, out var en) && en.Length > 0, key);
        }
    }

    [Test]
    public void PaintedArt_LoadsForEveryBossAndLanguage()
    {
        foreach (var lang in new[] { Loc.German, Loc.English })
            for (int i = 0; i < BossTitleCard.Bosses.Length; i++)
            {
                string address = BossTitleCard.SpriteAddress(i, lang);
                Assert.IsTrue(Res.TryGet<Sprite>(address, out var sprite), address);
                Assert.Greater(sprite.texture.width, 512, address);
            }
    }

    [Test]
    public void FullIntro_EveryBossSlamsTitleCardWithArtAndSubtitle(
        [Values(0, 1, 2, 3, 4)] int index, [Values("de", "en")] string lang)
    {
        Loc.Language = lang;
        var intro = CutsceneDirector.BossIntros[index];
        SpawnBoss(intro.anchorName);
        var animator = boss.GetComponent<Animator>();
        Assert.IsTrue(CutsceneDirector.TryStartBossIntro(intro.id, 10f), intro.id);
        Assert.AreEqual(0, CutsceneDirector.CurrentShot);
        Assert.IsFalse(BossTitleCard.Visible, "no card before the freeze");

        CutsceneDirector.Tick(10f + CutsceneDirector.SlamTime - 0.01f);
        Assert.AreEqual(2, CutsceneDirector.CurrentShot, "third cut before the freeze");
        Assert.IsFalse(CutsceneDirector.Frozen);

        CutsceneDirector.Tick(10f + CutsceneDirector.SlamTime + 0.6f);
        Assert.IsTrue(CutsceneDirector.Frozen);
        Assert.AreEqual(0f, animator.speed, "boss frozen under the card");
        Assert.IsTrue(BossTitleCard.Visible);
        Assert.IsFalse(BossTitleCard.Mini);
        Assert.IsTrue(BossTitleCard.HasArt, "painted name sprite on the card");
        StringAssert.Contains(BossTitleCard.Bosses[index] + "_" + lang, BossTitleCard.TitleTexture.name);
        Assert.AreEqual(LocCatalog.TryGet(BossTitleCard.SubtitleKey(index), lang, out var sub) ? sub : null,
            BossTitleCard.Subtitle);
        Assert.Greater(BossTitleCard.WashAlpha, 0.2f, "colour wash of the freeze frame");

        CutsceneDirector.Tick(10f + CutsceneDirector.RunDuration + 0.1f);
        Assert.IsFalse(CutsceneDirector.Active);
        Assert.IsFalse(BossTitleCard.Visible, "card leaves with the intro");
        Assert.IsFalse(CutsceneDirector.Frozen);
        Assert.AreEqual(1f, animator.speed, "animator speed restored");
    }

    [Test]
    public void FullIntro_ActionCuesFireOnceInOrder()
    {
        SpawnBoss(BossController.BossName);
        Assert.IsTrue(CutsceneDirector.TryStartBossIntro("intro.abbot", 10f));
        Assert.AreEqual(1, DiabloAudio.soundedIntroWhoosh, "opening whoosh");
        CutsceneDirector.Tick(10f + CutsceneDirector.CutTwoTime + 0.05f);
        Assert.AreEqual(2, DiabloAudio.soundedIntroWhoosh, "whoosh on the second cut");
        Assert.AreEqual(1, CutsceneDirector.CurrentShot);
        Assert.AreEqual(0, DiabloAudio.soundedIntroRiser);
        CutsceneDirector.Tick(10f + CutsceneDirector.SlamTime - CutsceneDirector.RiserLead + 0.01f);
        Assert.AreEqual(1, DiabloAudio.soundedIntroRiser, "riser leads into the slam");
        CutsceneDirector.Tick(10f + CutsceneDirector.CutThreeTime + 0.05f);
        Assert.AreEqual(3, DiabloAudio.soundedIntroWhoosh, "whoosh on the third cut");
        Assert.AreEqual(2, CutsceneDirector.CurrentShot);
        Assert.AreEqual(0, DiabloAudio.soundedTitleSlam);
        CutsceneDirector.Tick(10f + CutsceneDirector.SlamTime + 0.01f);
        Assert.AreEqual(1, DiabloAudio.soundedTitleSlam, "slam with the freeze");
        Assert.AreEqual(1, DiabloAudio.soundedTitleStinger, "stinger with the freeze");
        CutsceneDirector.Tick(10f + CutsceneDirector.RunDuration - 1f);
        CutsceneDirector.Tick(10f + CutsceneDirector.RunDuration + 0.5f);
        Assert.AreEqual(3, DiabloAudio.soundedIntroWhoosh);
        Assert.AreEqual(1, DiabloAudio.soundedIntroRiser);
        Assert.AreEqual(1, DiabloAudio.soundedTitleSlam);
        Assert.AreEqual(1, DiabloAudio.soundedTitleStinger);
    }

    [Test]
    public void FullIntro_ShowcaseCastsLandBeforeTheFreeze()
    {
        SpawnBoss(BossController.BossName);
        Assert.IsTrue(CutsceneDirector.TryStartBossIntro("intro.abbot", 10f));
        CutsceneDirector.Tick(10f + CutsceneDirector.SlamTime - 0.01f);
        Assert.AreEqual(2, CutsceneDirector.ShowcaseCasts, "both phase-1 casts before the title card");
    }

    [Test]
    public void PhaseTwo_ShowsMiniStingerWithoutLockingTheHero()
    {
        SpawnBoss(BossController.BossName);
        var tpc = hero.AddComponent<ThirdPersonController>();
        Assert.IsTrue(CutsceneDirector.TryStartPhaseTwoShowcase("intro.abbot", 20f));
        Assert.IsTrue(BossTitleCard.Visible);
        Assert.IsTrue(BossTitleCard.Mini);
        Assert.AreEqual("", BossTitleCard.Subtitle, "mini card is name only");
        Assert.AreEqual(1, DiabloAudio.soundedTitleSlam);
        Assert.AreEqual(0, DiabloAudio.soundedTitleStinger, "no stinger in the mini card");
        Assert.IsTrue(tpc.enabled, "hero keeps control");
        Assert.IsFalse(CutsceneDirector.CombatLocked);
        Assert.IsFalse(CutsceneDirector.Frozen);
        CutsceneDirector.Tick(20f + BossTitleCard.MiniSeconds - 0.05f);
        Assert.IsTrue(BossTitleCard.Visible);
        CutsceneDirector.Tick(20f + BossTitleCard.MiniSeconds + 0.01f);
        Assert.IsFalse(BossTitleCard.Visible, "mini card gone within 1.5 s");
        Assert.LessOrEqual(BossTitleCard.MiniSeconds, 1.5f);
        Assert.IsTrue(CutsceneDirector.Active, "showcase itself keeps running");
    }

    [Test]
    public void ResetRun_DuringFreeze_RestoresAnimatorAndHidesCard()
    {
        SpawnBoss(KilnLayout.ActBossName);
        var animator = boss.GetComponent<Animator>();
        Assert.IsTrue(CutsceneDirector.TryStartBossIntro("intro.musk", 10f));
        CutsceneDirector.Tick(10f + CutsceneDirector.SlamTime + 0.2f);
        Assert.AreEqual(0f, animator.speed);
        CutsceneDirector.ResetRun();
        Assert.AreEqual(1f, animator.speed);
        Assert.IsFalse(BossTitleCard.Visible);
        Assert.IsFalse(CutsceneDirector.Frozen);
    }

    [Test]
    public void TextFallback_ShowsBossNameWhenArtIsMissing()
    {
        BossTitleCard.ForceTextFallback = true;
        BossTitleCard.ShowFull(3, 0f);
        BossTitleCard.Tick(1f);
        Assert.IsTrue(BossTitleCard.Visible);
        Assert.IsFalse(BossTitleCard.HasArt);
        Assert.AreEqual(Loc.T("name.enemy.thewes").ToUpperInvariant(), BossTitleCard.NameText);
        Assert.AreEqual(Loc.T(BossTitleCard.SubtitleKey(3)), BossTitleCard.Subtitle);
    }
}
