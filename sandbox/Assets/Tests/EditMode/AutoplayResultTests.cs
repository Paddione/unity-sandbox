using System.IO;
using NUnit.Framework;
using UnityEngine;

/// <summary>loop-guard S1: autoplay result contract (schema 1) consumed by G-DIABLO06.</summary>
public class AutoplayResultTests
{
    string dir;

    [SetUp]
    public void Setup() =>
        dir = Path.Combine(Path.GetTempPath(), $"sloplike-autoplay-{System.Guid.NewGuid():N}");

    [TearDown]
    public void Teardown()
    {
        if (Directory.Exists(dir)) Directory.Delete(dir, true);
    }

    static readonly string[] BossesLast = { "1:Musk:-", "2:Glasswright:-", "3:Thewes:-" };

    static AutoplayResult FullRun()
    {
        var r = new AutoplayResult { commit = "abc123", started = "2026-11-18T03:30:00Z", duration_s = 73.5f };
        foreach (var p in AutoplayResult.RequiredPhases) r.Reach(p);
        r.actBossKills.AddRange(BossesLast);
        r.fps_windows.Add(45f);
        r.fps_windows.Add(52.5f);
        return r;
    }

    [Test]
    public void Json_CarriesAllSchemaFields()
    {
        var r = FullRun();
        r.exit = r.ComputeExit();
        string json = r.ToJson();
        foreach (var key in new[] { "schema", "commit", "started", "duration_s", "phases", "exceptions", "fps_windows", "exit" })
            StringAssert.Contains($"\"{key}\"", json, key);
        var back = AutoplayResult.FromJson(json);
        Assert.AreEqual(2, back.schema);
        Assert.AreEqual("abc123", back.commit);
        Assert.AreEqual(73.5f, back.duration_s, 0.001f);
        CollectionAssert.AreEqual(AutoplayResult.RequiredPhases, back.phases);
        CollectionAssert.AreEqual(new[] { 45f, 52.5f }, back.fps_windows);
        Assert.AreEqual(0, back.exit);
    }

    [Test]
    public void PhaseMetrics_RecordDeltasSincePreviousPhase()
    {
        var r = new AutoplayResult();
        r.RecordPhase("town", new AutoplayResult.MetricSnapshot { t = 10f, damageTaken = 0f, damageDealt = 5, deaths = 0, heroLevel = 1, potions = 1, burstPeak = 0.1f });
        r.RecordPhase("zone1", new AutoplayResult.MetricSnapshot { t = 70f, damageTaken = 30f, damageDealt = 205, deaths = 0, heroLevel = 3, potions = 2, burstPeak = 0.4f, maxHP = 60f });
        r.RecordPhase("zone1", new AutoplayResult.MetricSnapshot { t = 99f, damageTaken = 99f }); // first reach wins
        Assert.AreEqual(2, r.phase_metrics.Count);
        var z = r.phase_metrics[1];
        Assert.AreEqual("zone1", z.phase);
        Assert.AreEqual(60f, z.duration_s, 0.001f);
        Assert.AreEqual(30f, z.damage_taken, 0.001f);
        Assert.AreEqual(200, z.damage_dealt);
        Assert.AreEqual(3, z.hero_level);
        Assert.AreEqual(1, z.potions);
        Assert.AreEqual(0.4f, z.burst_peak, 0.001f);
        Assert.AreEqual(0.5f, z.hp_lost_per_min, 0.001f); // 30 dmg / 60 max HP / 1 min
        var back = AutoplayResult.FromJson(r.ToJson());
        Assert.AreEqual(2, back.phase_metrics.Count);
        Assert.AreEqual(200, back.phase_metrics[1].damage_dealt);
    }

    [Test]
    public void PhaseMetrics_SplitHitsDodgesAndIdleTime()
    {
        var r = new AutoplayResult();
        r.RecordPhase("zone4", new AutoplayResult.MetricSnapshot { t = 10f, hits = 4, attacks = 10, dodges = 5, fightSeconds = 8f, idleSeconds = 2f });
        r.RecordPhase("boss4", new AutoplayResult.MetricSnapshot { t = 50f, hits = 7, attacks = 22, dodges = 12, fightSeconds = 38f, idleSeconds = 11f, maxHP = 100f });
        var b = r.phase_metrics[1];
        Assert.AreEqual(3, b.hits_taken);
        Assert.AreEqual(12, b.attacks);
        Assert.AreEqual(7, b.dodges);
        Assert.AreEqual(30f, b.fight_s, 0.001f);
        Assert.AreEqual(9f, b.idle_s, 0.001f);
        var back = AutoplayResult.FromJson(r.ToJson());
        Assert.AreEqual(7, back.phase_metrics[1].dodges);
        Assert.AreEqual(9f, back.phase_metrics[1].idle_s, 0.001f);
    }

    [Test]
    public void Json_CarriesPartyFields()
    {
        var r = FullRun();
        r.partyRoles = new System.Collections.Generic.List<string> { "fenwalker", "lanternbearer", "rogue" };
        r.huskKills = 22;
        r.healsCast = 7;
        r.hpRestored = 84f;
        var back = AutoplayResult.FromJson(r.ToJson());
        CollectionAssert.AreEqual(new[] { "fenwalker", "lanternbearer", "rogue" }, back.partyRoles);
        Assert.AreEqual(22, back.huskKills);
        Assert.AreEqual(7, back.healsCast);
        Assert.AreEqual(84f, back.hpRestored, 0.001f);
    }

    [Test]
    public void RequiredPhases_AreTheElevenContractPhases()
    {
        CollectionAssert.AreEqual(
            new[] { "town", "zone1", "gate", "zone2", "boss", "zone3", "actboss", "zone4", "boss3", "complete", "boss4" },
            AutoplayResult.RequiredPhases);
    }

    [Test]
    public void Phases_IncompleteWithoutBossKill()
    {
        var r = new AutoplayResult();
        r.Reach(AutoplayResult.PhaseTown);
        r.Reach(AutoplayResult.PhaseZone1);
        r.Reach(AutoplayResult.PhaseGate);
        r.Reach(AutoplayResult.PhaseZone2);
        Assert.IsFalse(r.AllPhasesReached());
        Assert.AreEqual(1, r.ComputeExit());
        r.Reach(AutoplayResult.PhaseBoss);
        r.Reach(AutoplayResult.PhaseComplete);
        Assert.IsFalse(r.AllPhasesReached(), "act-one: the Kiln and the Kilnmother are part of a full run");
        r.Reach(AutoplayResult.PhaseZone3);
        r.Reach(AutoplayResult.PhaseActBoss);
        Assert.IsFalse(r.AllPhasesReached(), "act-two-opening: the Barrens and the Glasswright are part of a full run");
        r.Reach(AutoplayResult.PhaseZone4);
        r.Reach(AutoplayResult.PhaseBoss3);
        Assert.IsFalse(r.AllPhasesReached(), "act-boss-gating: Thewes is part of a full run");
        r.Reach(AutoplayResult.PhaseFinalBoss);
        Assert.IsFalse(r.AllPhasesReached(), "act-boss-gating: the kill order must be proven");
        r.actBossKills.AddRange(BossesLast);
        Assert.IsTrue(r.AllPhasesReached());
        Assert.AreEqual(0, r.ComputeExit());
    }

    [Test]
    public void ActBossKills_FailWhenABossFellBeforeItsActQuests()
    {
        var r = FullRun();
        Assert.IsTrue(r.ActBossesFellLast());
        r.actBossKills[1] = "2:Glasswright:n13";
        Assert.IsFalse(r.ActBossesFellLast());
        Assert.AreEqual(1, r.ComputeExit());
        r.actBossKills.RemoveAt(1);
        Assert.IsFalse(r.ActBossesFellLast(), "every act boss must fall");
        var back = AutoplayResult.FromJson(FullRun().ToJson());
        CollectionAssert.AreEqual(BossesLast, back.actBossKills);
    }

    [Test]
    public void Reach_IsIdempotentAndKeepsOrder()
    {
        var r = new AutoplayResult();
        r.Reach("town");
        r.Reach("zone1");
        r.Reach("town");
        r.Reach("");
        CollectionAssert.AreEqual(new[] { "town", "zone1" }, r.phases);
    }

    [Test]
    public void Exceptions_FailTheRun()
    {
        var r = FullRun();
        r.exceptions = 1;
        Assert.AreEqual(1, r.ComputeExit());
    }

    [Test]
    public void ExceptionCounter_CountsOnlyExceptions()
    {
        Assert.IsTrue(AutoplayResult.CountsAsException(LogType.Exception));
        Assert.IsFalse(AutoplayResult.CountsAsException(LogType.Error));
        Assert.IsFalse(AutoplayResult.CountsAsException(LogType.Warning));
        Assert.IsFalse(AutoplayResult.CountsAsException(LogType.Log));
        Assert.IsFalse(AutoplayResult.CountsAsException(LogType.Assert));
    }

    [Test]
    public void WriteTo_CreatesDirectoryAndOverwrites()
    {
        var r = FullRun();
        string path = r.WriteTo(dir);
        Assert.AreEqual(Path.Combine(dir, AutoplayResult.FileName), path);
        r.commit = "def456";
        r.WriteTo(dir);
        Assert.AreEqual("def456", AutoplayResult.FromJson(File.ReadAllText(path)).commit);
        Assert.IsFalse(File.Exists(path + ".tmp"));
    }

    [Test]
    public void FpsReporter_WindowsListIsReadOnlyView()
    {
        Assert.IsNotNull(FpsReporter.Windows);
        Assert.IsFalse(FpsReporter.Windows is System.Collections.Generic.List<float>,
            "callers must not get the mutable backing list");
    }
}
