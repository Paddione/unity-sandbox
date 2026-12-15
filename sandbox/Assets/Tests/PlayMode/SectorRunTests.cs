using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

/// <summary>
/// sloplike-sector-runs, criteria 1–3: terminal lock, a full run (three waves,
/// D4 scaling, D5 roles and affixes, HUD), the reward chest, and the two
/// no-reward endings (time out, death). Solo authority, no scene.
/// </summary>
public class SectorRunTests
{
    GameObject hero, spawn;

    [SetUp]
    public void Setup()
    {
        RunProfile.Reset();
        SectorRun.ResetRun();
        SectorRun.SaveOnClear = false;
        SectorCache.ItemsSpilled = 0;
        EnemyHealth.ResetRun();
        Summoner.ResetRun();
        Leaper.ResetRun();
        Mender.ResetRun();
        EliteAffix.ResetRun();
        spawn = new GameObject("CoopSpawn_0");
        spawn.transform.position = new Vector3(0f, 0.1f, 11f);
        hero = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        hero.name = DiabloNetworkPlayer.HeroName;
        hero.transform.position = spawn.transform.position;
        hero.AddComponent<CharacterController>();
        hero.AddComponent<PlayerHealth>();
    }

    [TearDown]
    public void TearDown()
    {
        SectorRun.ResetRun();
        SectorRun.SaveOnClear = true;
        DiabloClickController.ExternalDrive = false;
        foreach (var name in new[] { SectorTerminal.ObjectName, SectorCache.ObjectName })
        {
            var go = GameObject.Find(name);
            if (go != null) Object.DestroyImmediate(go);
        }
        foreach (var e in Object.FindObjectsByType<EnemyHealth>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            Object.DestroyImmediate(e.gameObject);
        foreach (var d in Object.FindObjectsByType<LootDrop>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            Object.DestroyImmediate(d.gameObject);
        foreach (var b in Object.FindObjectsByType<AffixBlast>(FindObjectsSortMode.None)) Object.DestroyImmediate(b.gameObject);
        Object.DestroyImmediate(spawn);
        DiabloTestFixture.CleanupTestScene(hero);
        EnemyHealth.ResetRun();
        RunProfile.Reset();
    }

    static void UnlockStory()
    {
        RunProfile.Story = StoryState.FromSave(
            new List<StoryQuestEntry> { new StoryQuestEntry { id = SectorRules.UnlockQuest, status = StoryStatus.Ready } },
            new List<string>());
    }

    static void KillWave(SectorRun run)
    {
        foreach (var e in run.WaveEnemies.ToList())
            if (e != null && !e.IsDead) e.TakeDamage(e.CurrentHP + 999);
    }

    [UnityTest]
    public IEnumerator Terminal_IsLockedBeforeTheJensenKill_AndOpensAfter()
    {
        var terminal = SectorTerminal.Ensure();
        Assert.IsNotNull(terminal, "built next to CoopSpawn_0");
        Assert.AreSame(terminal, SectorTerminal.Ensure(), "one terminal per scene");
        Assert.AreEqual(Loc.T("sector.terminal.locked"), terminal.UseLabel);
        terminal.Use(hero);
        yield return null;
        Assert.IsTrue(terminal.UI.IsOpen);
        Assert.IsNull(terminal.UI.StartSelected(), "locked terminal starts nothing");
        Assert.IsFalse(terminal.UI.transform.Find(SectorTerminalUI.CanvasName + "/SectorPanel/SectorBody/StartSectorButton")
            .GetComponent<Button>().interactable);
        terminal.UI.Close();

        UnlockStory();
        Assert.AreEqual(Loc.T("sector.terminal.use"), terminal.UseLabel);
        Assert.IsTrue(RunProfile.SectorUnlocked, "the unlock latches for later campaigns");
        terminal.Use(hero);
        yield return null;
        Assert.AreEqual(1, terminal.UI.SelectedTier);
        var run = terminal.UI.StartSelected();
        Assert.IsNotNull(run);
        Assert.IsFalse(terminal.UI.IsOpen, "the window closes on start");
        Assert.AreSame(run, SectorRun.Active);
    }

    static void EndRun(SectorRun run)
    {
        foreach (var e in run.WaveEnemies.ToList()) if (e != null) Object.DestroyImmediate(e.gameObject);
        Object.DestroyImmediate(run.gameObject);
    }

    [UnityTest]
    public IEnumerator Terminal_DirectAscentAndRepeatedTier_BothVisitAllThreeArenas()
    {
        UnlockStory();
        RunProfile.RunSeed = 12345;
        var terminal = SectorTerminal.Ensure();
        var ascent = new HashSet<int>();
        for (int tier = 1; tier <= 3; tier++)
        {
            RunProfile.SectorBest = tier - 1;
            terminal.Use(hero);
            yield return null;
            Assert.AreEqual(tier, terminal.UI.SelectedTier, "highest tier preselected");
            var run = terminal.UI.StartSelected();
            Assert.IsNotNull(run);
            ascent.Add(run.Arena);
            EndRun(run);
            yield return null;
        }
        Assert.AreEqual(SectorRules.Arenas.Length, ascent.Count, "direct ascent visits every arena");

        var repeat = new HashSet<int>();
        RunProfile.SectorBest = 4;
        for (int i = 0; i < 3; i++)
        {
            terminal.Use(hero);
            yield return null;
            terminal.UI.SelectTier(2);
            var run = terminal.UI.StartSelected();
            Assert.AreEqual(2, run.Tier);
            repeat.Add(run.Arena);
            EndRun(run);
            yield return null;
        }
        Assert.AreEqual(SectorRules.Arenas.Length, repeat.Count, "repeating a tier visits every arena");
    }

    [UnityTest]
    public IEnumerator Terminal_PagesBackToTierOne_PreviewButtonAndRunAgree([Values(8, 29)] int best)
    {
        UnlockStory();
        RunProfile.SectorBest = best;
        var terminal = SectorTerminal.Ensure();
        terminal.Use(hero);
        yield return null;
        var ui = terminal.UI;
        Assert.AreEqual(best + 1, ui.SelectedTier, "highest tier preselected");
        Assert.IsFalse(ui.CanPageForward);
        Assert.IsTrue(ui.CanPageBack);
        while (ui.CanPageBack) ui.PageBack();
        yield return null;
        Assert.AreEqual(1, ui.FirstVisibleTier);
        var row = ui.transform.Find(SectorTerminalUI.CanvasName + "/SectorPanel/SectorBody/TierRow");
        Assert.IsNotNull(row.Find("Tier1"), "tier 1 chip reachable");
        Assert.IsFalse(row.Find("TierPrev").GetComponent<Button>().interactable);
        Assert.IsTrue(row.Find("TierNext").GetComponent<Button>().interactable);
        ui.SelectTier(1);
        var body = ui.transform.Find(SectorTerminalUI.CanvasName + "/SectorPanel/SectorBody");
        StringAssert.StartsWith(Loc.F("sector.terminal.stakes", 0, 0, Mathf.RoundToInt(SectorRules.TimeLimit),
            SectorRules.ChestItems(1), SectorRules.ChestItemLevel(1), Mathf.RoundToInt(SectorRules.UniqueChance(1) * 100f)),
            body.Find("Stakes").GetComponent<Text>().text);
        Assert.AreEqual(Loc.F("sector.terminal.starttier", 1),
            body.Find("StartSectorButton").GetComponentInChildren<Text>().text);
        var run = ui.StartSelected();
        Assert.IsNotNull(run);
        Assert.AreEqual(1, run.Tier, "the started run uses the previewed tier");
    }

    [UnityTest]
    public IEnumerator Run_ThreeScaledWavesWithRolesAffixesAndHud_ThenChestAndNextTier()
    {
        RunProfile.SectorBest = 2;
        Assert.IsNull(SectorRun.Begin(hero, 4, 99), "tier above best + 1 is refused");
        var run = SectorRun.Begin(hero, 3, 99);
        Assert.IsNotNull(run);
        Assert.IsNull(SectorRun.Begin(hero, 1, 1), "one run at a time");
        Assert.Less(Vector3.Distance(hero.transform.position, SectorRules.ArrivalFor(run.Arena)), 0.01f);
        yield return null;

        int expectedHp = DifficultyProfile.Current.ScaleHP(SectorRules.EnemyHP(3));
        for (int w = 0; w < 3; w++)
        {
            Assert.AreEqual(w, run.Wave);
            var enemies = run.WaveEnemies.ToList();
            int warden = w == 2 ? 1 : 0;
            Assert.AreEqual(SectorRules.WaveSizes[w] + warden, enemies.Count, $"wave {w}");
            int roles = (enemies.Any(e => e.GetComponent<Leaper>() == null && e.GetComponent<Mender>() == null && e.GetComponent<Summoner>() == null) ? 1 : 0)
                + (enemies.Any(e => e.GetComponent<Leaper>() != null) ? 1 : 0)
                + (enemies.Any(e => e.GetComponent<Mender>() != null) ? 1 : 0)
                + (enemies.Any(e => e.GetComponent<Summoner>() != null) ? 1 : 0);
            Assert.GreaterOrEqual(roles, 3, $"wave {w} roles");
            Assert.GreaterOrEqual(enemies.Count(e => e.GetComponent<EliteAffix>() != null), 1, $"wave {w} elite");
            Assert.IsTrue(enemies.Any(e => e.tier == LootTier.Normal && e.maxHP == expectedHp), "D4 hp scaling");
            if (w == 2)
            {
                var ward = enemies.Single(e => e.name == SectorRun.WardenName);
                Assert.AreEqual(2, ward.GetComponents<EliteAffix>().Length, "warden carries two affixes");
            }
            var hud = run.transform.Find(SectorRun.HudName + "/SectorPanel/Title").GetComponent<Text>();
            StringAssert.Contains("3", hud.text);
            var line = run.transform.Find(SectorRun.HudName + "/SectorPanel/Line").GetComponent<Text>();
            StringAssert.Contains($"{w + 1}/3", line.text);
            KillWave(run);
            run.Tick(0.1f);
            yield return null;
        }

        Assert.AreEqual(SectorRun.Phase.Cleared, run.State);
        Assert.AreEqual(3, RunProfile.SectorBest, "clearing tier 3 unlocks tier 4");
        Assert.IsTrue(SectorRules.CanStart(4, RunProfile.SectorBest));
        Assert.IsNotNull(run.Cache);
        Assert.AreEqual(1, SectorRun.Cleared);
    }

    [UnityTest]
    public IEnumerator Chest_SpillsTheRolledItems_ThenTheHeroReturnsHome()
    {
        var run = SectorRun.Begin(hero, 1, 7);
        for (int w = 0; w < 3; w++) { KillWave(run); run.Tick(0.1f); yield return null; }
        var cache = run.Cache;
        Assert.AreEqual(Loc.T("sector.cache.use"), cache.UseLabel);
        cache.Use(hero);
        Assert.IsTrue(cache.Opened);
        Assert.IsNull(cache.UseLabel, "one-shot");
        Assert.AreEqual(SectorRules.ChestItems(1), SectorCache.ItemsSpilled);
        var drops = Object.FindObjectsByType<LootDrop>(FindObjectsSortMode.None);
        Assert.GreaterOrEqual(drops.Length, SectorRules.ChestItems(1));
        Assert.AreEqual(SectorRun.Phase.Looting, run.State, "K4: the chest opens the loot phase, no timer");
        cache.Use(hero);
        Assert.AreEqual(SectorRules.ChestItems(1), SectorCache.ItemsSpilled, "no second spill");

        // Sorting loot takes as long as it takes: no trip home without the player's word.
        float wait = Time.time + SectorRun.ReturnDelay + 1f;
        while (Time.time < wait) { run.Tick(Time.deltaTime); yield return null; }
        Assert.AreEqual(SectorRun.Phase.Looting, run.State);
        Assert.AreSame(run, SectorRun.Active);
        var button = run.transform.Find(SectorRun.HudName + "/" + SectorReturnPrompt.ButtonName).GetComponent<Button>();
        Assert.IsTrue(button.gameObject.activeSelf && button.interactable, "solo: the return button waits for the hero");
        Assert.AreEqual(Loc.T("sector.hud.returnbutton"), button.GetComponentInChildren<Text>().text);
        button.onClick.Invoke();
        Assert.AreEqual(SectorRun.Phase.Returning, run.State);
        Assert.IsFalse(button.gameObject.activeSelf, "one vote");

        float until = Time.time + SectorRun.ReturnDelay + 2f;
        while (SectorRun.Active != null && Time.time < until) yield return null;
        Assert.IsNull(SectorRun.Active);
        Assert.Less(Vector3.Distance(hero.transform.position, spawn.transform.position), 0.01f);
    }

    [UnityTest]
    public IEnumerator Start_SealsTheArena_ZoneEnemiesNearbyLeave_FarOnesStay()
    {
        var centre = SectorRules.Arenas[SectorRules.ArenaIndex(RunProfile.RunSeed, SectorRun.Started)];
        var near = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        near.name = "Zone Husk_near";
        near.transform.position = centre + new Vector3(5f, 0f, 3f);
        near.AddComponent<EnemyHealth>().SetTier(10, LootTier.Normal);
        var far = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        far.name = "Zone Husk_far";
        far.transform.position = centre + new Vector3(SectorRules.SealRadius + 5f, 0f, 0f);
        far.AddComponent<EnemyHealth>().SetTier(10, LootTier.Normal);
        var run = SectorRun.Begin(hero, 1, 11);
        yield return null;
        Assert.AreEqual(1, run.Sealed);
        Assert.IsTrue(near == null, "zone enemy inside the seal radius left");
        Assert.IsTrue(far != null, "zone enemy outside stays");
        Object.DestroyImmediate(far);
    }

    [UnityTest]
    public IEnumerator TimeOut_EndsWithoutReward_AndClearsTheWave()
    {
        var run = SectorRun.Begin(hero, 1, 3);
        yield return null;
        var enemies = run.WaveEnemies.ToList();
        run.Tick(SectorRules.TimeLimit + 1f);
        yield return null;
        Assert.IsNull(SectorRun.Active);
        Assert.AreEqual(1, SectorRun.Failed);
        Assert.AreEqual(0, RunProfile.SectorBest);
        Assert.IsNull(GameObject.Find(SectorCache.ObjectName));
        Assert.IsTrue(enemies.All(e => e == null), "the remaining wave despawns");
        Assert.Less(Vector3.Distance(hero.transform.position, spawn.transform.position), 0.01f);
    }

    [UnityTest]
    public IEnumerator Death_EndsWithoutReward()
    {
        var run = SectorRun.Begin(hero, 1, 5);
        yield return null;
        hero.GetComponent<PlayerHealth>().DieAndRespawn();
        run.Tick(0.1f);
        yield return null;
        Assert.IsNull(SectorRun.Active);
        Assert.AreEqual(1, SectorRun.Failed);
        Assert.AreEqual(0, SectorRun.Cleared);
        Assert.AreEqual(0, RunProfile.SectorBest);
        Assert.IsNull(GameObject.Find(SectorCache.ObjectName));
    }

    /// <summary>K4: a group in the arena returns together once every member is ready;
    /// the HUD shows the readiness and a peer who leaves no longer holds the trip.</summary>
    [UnityTest]
    public IEnumerator Coop_ReturnWaitsForEveryMember_AndShowsTheReadiness()
    {
        SectorRun.VoteMembersOverride = new ulong[] { 0UL, 1UL, 2UL };
        try
        {
            var run = SectorRun.Begin(hero, 1, 7);
            for (int w = 0; w < 3; w++) { KillWave(run); run.Tick(0.1f); yield return null; }
            run.Cache.Use(hero);
            Assert.AreEqual(SectorRun.Phase.Looting, run.State);
            var timer = run.transform.Find(SectorRun.HudName + "/SectorPanel/Timer").GetComponent<Text>();
            Assert.AreEqual(Loc.F("sector.hud.ready", 0, 3), timer.text);

            Assert.IsTrue(run.MarkReady(0UL));
            Assert.IsFalse(run.MarkReady(0UL), "one vote per member");
            Assert.IsFalse(run.MarkReady(9UL), "strangers do not vote");
            Assert.IsTrue(run.MarkReady(1UL));
            Assert.AreEqual(Loc.F("sector.hud.ready", 2, 3), timer.text);
            float wait = Time.time + SectorRun.ReturnDelay + 1f;
            while (Time.time < wait) { run.Tick(Time.deltaTime); yield return null; }
            Assert.AreEqual(SectorRun.Phase.Looting, run.State, "two of three ready: nobody leaves");

            run.DropMember(2UL);
            Assert.AreEqual(SectorRun.Phase.Returning, run.State, "the last one left: the rest go");
            float until = Time.time + SectorRun.ReturnDelay + 2f;
            while (SectorRun.Active != null && Time.time < until) yield return null;
            Assert.IsNull(SectorRun.Active);
        }
        finally { SectorRun.VoteMembersOverride = null; }
    }

    [Test]
    public void ReturnVote_CountsMembersOnly_AndAllReadyNeedsEveryone()
    {
        var vote = new SectorReturnVote(new ulong[] { 4UL, 7UL });
        Assert.IsFalse(vote.AllReady);
        Assert.IsTrue(vote.MarkReady(4UL));
        Assert.IsFalse(vote.AllReady);
        Assert.IsFalse(vote.MarkReady(5UL));
        Assert.IsTrue(vote.MarkReady(7UL));
        Assert.IsTrue(vote.AllReady);
        Assert.IsFalse(new SectorReturnVote(new ulong[0]).AllReady, "an empty vote never fires");
    }

    [Test]
    public void ClientPrompt_ShowsTheGroupReadiness_AndHidesForOutsiders()
    {
        try
        {
            SectorReturnPrompt.ShowClient(new ulong[] { 1UL, 2UL }, new ulong[] { 2UL }, false, 1UL);
            Assert.IsNotNull(SectorReturnPrompt.Client);
            Assert.AreEqual(Loc.F("sector.hud.ready", 1, 2), SectorReturnPrompt.Client.Status.text);
            Assert.IsTrue(SectorReturnPrompt.Client.Button.interactable, "not yet ready: may vote");
            SectorReturnPrompt.ShowClient(new ulong[] { 1UL, 2UL }, new ulong[] { 1UL, 2UL }, true, 1UL);
            Assert.IsFalse(SectorReturnPrompt.Client.Button.gameObject.activeSelf, "leaving: no button");
            SectorReturnPrompt.ShowClient(new ulong[] { 2UL }, new ulong[0], false, 1UL);
            Assert.IsNull(SectorReturnPrompt.Client, "a peer outside the arena sees nothing");
        }
        finally { SectorReturnPrompt.HideClient(); }
    }
}
