using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

/// <summary>
/// sloplike-story-throughline: the vehicle-recorder thread through real
/// triggers. H22 (Steve's offer window, hold-notice pickup trigger, turn-in
/// window), the H13 homecoming window that never existed before (a click on
/// Linus opened nothing, so Act IV was reachable only by autoplay), H23
/// (three allocation-slip triggers in the Crucible) and the H24 delivery
/// window with the H13 outcome line.
///
/// quest:h22 quest:h23 quest:h24 quest:h13
/// placement:DiabloZone:StoryPickup_sperrvermerk_0
/// placement:DiabloZone:StoryPickup_allokation_0
/// placement:DiabloZone:StoryPickup_allokation_1
/// placement:DiabloZone:StoryPickup_allokation_2
/// </summary>
public class StoryThroughlineJourneyTests
{
    GameObject hero;
    string savePath;

    static readonly Vector3 B = BarrensLayout.BarrensOffset;
    static readonly Vector3 C = ActFourZone.ZoneOffset;
    // Same spots as TownBuilder.SpawnStoryPickups (story-throughline part).
    static readonly Vector3 SperrPos = B + new Vector3(-1f, 0.7f, -13f);
    static readonly Vector3[] SlipPos =
    {
        C + new Vector3(-6f, 0.7f, 8.5f), C + new Vector3(6f, 0.7f, 8.5f), C + new Vector3(0f, 0.7f, -3.5f),
    };

    [SetUp]
    public void Setup()
    {
        RunProfile.Reset();
        StoryDirector.ResetFinaleForTests();
        StoryBarks.ResetForTests();
        CutsceneDirector.ResetRun();
        Wallet.ResetRun();
        DiabloProgression.ResetRun();
        EnemyHealth.ResetRun();
        ZoneGate.ResetRun();
        ActBossGate.ResetRun();
        DiabloClickController.ExternalDrive = false;
        savePath = Path.Combine(Path.GetTempPath(), "sloplike-throughline-test.json");
        if (File.Exists(savePath)) File.Delete(savePath);

        hero = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        hero.name = DiabloNetworkPlayer.HeroName;
        hero.transform.position = new Vector3(600f, 1f, 40f);
        hero.AddComponent<CharacterController>();
        hero.AddComponent<DiabloProgression>();
        hero.AddComponent<Equipment>();
        hero.AddComponent<Inventory>();
        hero.AddComponent<Wallet>();
        hero.AddComponent<PlayerHealth>();

        var eventSys = new GameObject("EventSystem");
        eventSys.AddComponent<UnityEngine.EventSystems.EventSystem>();
        eventSys.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        var listener = new GameObject("TestAudioListener");
        listener.AddComponent<AudioListener>();
    }

    [TearDown]
    public void TearDown()
    {
        var choice = GameObject.Find(H13ChoiceUI.ObjectName);
        if (choice != null) Object.DestroyImmediate(choice);
        DiabloTestFixture.CleanupTestScene(hero);
        var listener = GameObject.Find("TestAudioListener");
        if (listener != null) Object.DestroyImmediate(listener);
        var eventSys = GameObject.Find("EventSystem");
        if (eventSys != null) Object.DestroyImmediate(eventSys);
        RunProfile.Reset();
        StoryDirector.ResetFinaleForTests();
        StoryBarks.ResetForTests();
        CutsceneDirector.ResetRun();
        ActBossGate.ResetRun();
        Wallet.ResetRun();
        DiabloProgression.ResetRun();
        ZoneGate.ResetRun();
        DiabloClickController.ExternalDrive = false;
        if (savePath != null && File.Exists(savePath)) File.Delete(savePath);
        if (SaveService.HasSave()) SaveService.DeleteSave();
    }

    static StoryState S() => RunProfile.Story;

    static GameObject MakePickup(string itemId, int index, Vector3 pos)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = $"StoryPickup_{itemId}_{index}";
        go.transform.position = pos;
        go.transform.localScale = new Vector3(0.45f, 0.12f, 0.6f);
        var col = go.GetComponent<BoxCollider>();
        col.isTrigger = true;
        col.size = new Vector3(2.4f, 2f, 2.4f);
        go.AddComponent<StoryPickup>().itemId = itemId;
        return go;
    }

    /// <summary>Act II done, Moortor open, H9 and H10 talked through: H11 runs, H22 waits for Steve.</summary>
    void DriveToActThree()
    {
        Assert.IsTrue(RunProfile.Act.Unlock(ActProgress.Kiln));
        Assert.IsTrue(RunProfile.Act.CompleteAct());
        Assert.IsTrue(RunProfile.Act.DefeatZoneBoss());
        Assert.IsTrue(RunProfile.Finale.OpenMoortor(RunProfile.Act));
        S().Refresh(RunProfile.Act);
        StoryDirector.BookTalk(StoryIds.Merle, hero);
        StoryDirector.BookTalk(StoryIds.Ottilie, hero);
        Assert.AreEqual(StoryStatus.Done, S().Status("h9"));
        S().Refresh(RunProfile.Act);
        Assert.IsTrue(S().Accept("h10"));
        StoryDirector.BookTalk(StoryIds.Ottilie, hero);
        StoryDirector.BookTalk(StoryIds.Merle, hero);
        StoryDirector.BookTalk(StoryIds.Ilsabe, hero);
        StoryDirector.BookTalk(StoryIds.Jorin, hero);
        StoryDirector.BookTalk(StoryIds.Ottilie, hero);
        Assert.AreEqual(StoryStatus.Done, S().Status("h10"));
        S().Refresh(RunProfile.Act);
        Assert.AreEqual(StoryStatus.Available, S().Status("h22"));
    }

    /// <summary>Opens the talk window like a click on the NPC and reads it to the end (books on close).</summary>
    string TalkThrough(string npc)
    {
        Assert.IsTrue(StoryDirector.TryOpenTalk(hero, npc), $"talk window for {npc} opens");
        var ui = hero.GetComponent<StoryDialogUI>();
        Assert.IsTrue(ui.IsOpen);
        string id = StoryDialogs.Plan(S(), npc).dialog.id;
        for (int i = 0; i < 16 && ui.IsOpen; i++) ui.Advance();
        Assert.IsFalse(ui.IsOpen, "the window closes after the last line");
        return id;
    }

    IEnumerator Touch(Vector3 pos)
    {
        DiabloTestFixture.TeleportHero(hero, pos + new Vector3(0.2f, 0f, 0f));
        Physics.SyncTransforms();
        yield return DiabloTestFixture.WaitSeconds(0.5f);
        DiabloTestFixture.TeleportHero(hero, pos + new Vector3(12f, 0f, 0f));
        Physics.SyncTransforms();
        yield return null;
    }

    [UnityTest]
    public IEnumerator H22_SteveOffer_HoldNoticeTrigger_TurnIn()
    {
        DriveToActThree();
        // Steve offers his older quests first (catalog order); take them so H22 is next.
        foreach (var q in StoryCatalog.All)
            if (q.giver == StoryIds.Jorin && q.id != "h22" && S().Status(q.id) == StoryStatus.Available)
                Assert.IsTrue(S().Accept(q.id), q.id);
        Assert.AreEqual("h22.offer", TalkThrough(StoryIds.Jorin));
        Assert.AreEqual(StoryStatus.Active, S().Status("h22"));
        var pick = MakePickup(StoryIds.Sperrvermerk, 0, SperrPos);
        try
        {
            yield return Touch(SperrPos);
            Assert.IsFalse(pick.activeSelf, "counted find despawns");
            Assert.AreEqual(StoryStatus.Ready, S().Status("h22"));
            Assert.AreEqual("h22.done", TalkThrough(StoryIds.Jorin));
            Assert.AreEqual(StoryStatus.Done, S().Status("h22"));
            CollectionAssert.Contains(ActBossGate.RequiredQuests(3), "h22", "Maude waits for the hold notice");
        }
        finally
        {
            Object.DestroyImmediate(pick);
        }
    }

    [UnityTest]
    public IEnumerator H13_Homecoming_OpensWindow_ThenChoice_ThenH23H24()
    {
        DriveToActThree();
        for (int i = 0; i < 3; i++) Assert.IsTrue(StoryDirector.BookCollect(StoryIds.Glutspur));
        StoryDirector.BookKill(StoryIds.Thewes);
        Assert.AreEqual(StoryStatus.Active, S().Status("h13"));
        // The regression: before this goal the plan had no dialog and the click did nothing.
        Assert.AreEqual("h13.talk.ottilie", TalkThrough(StoryIds.Ottilie));
        Assert.AreEqual(StoryStatus.Done, S().Status("h13"));
        Assert.IsTrue(H13ChoiceUI.Due(), "the choice follows the homecoming talk");
        Assert.IsNotNull(H13ChoiceUI.TryOpen());
        Assert.IsTrue(H13ChoiceUI.Choose(false));
        Assert.IsTrue(S().Flags.Contains("h13.hold"));
        S().Refresh(RunProfile.Act);
        Assert.AreEqual(StoryStatus.Active, S().Status("h23"), "h23 starts by itself after h13");

        StoryDirector.BookEnter(StoryIds.ZoneCrucible);
        Assert.AreEqual(StoryStatus.Done, S().Status("h20"));
        Assert.IsFalse(ActBossGate.Ready(S(), 4), "Jensen waits for the allocation slips");
        var picks = new GameObject[3];
        for (int i = 0; i < 3; i++) picks[i] = MakePickup(StoryIds.Allokation, i, SlipPos[i]);
        try
        {
            for (int i = 0; i < 3; i++) yield return Touch(SlipPos[i]);
            for (int i = 0; i < 3; i++) Assert.IsFalse(picks[i].activeSelf, $"slip {i} counted");
            Assert.AreEqual(StoryStatus.Done, S().Status("h23"), "no turn-in: Linus reads along by radio");
            Assert.IsTrue(ActBossGate.Ready(S(), 4));

            StoryDirector.BookKill(StoryIds.Jensen);
            Assert.AreEqual(StoryStatus.Done, S().Status("h21"));
            S().Refresh(RunProfile.Act);
            Assert.AreEqual(StoryStatus.Active, S().Status("h24"));
            Assert.AreEqual("h24.talk.ottilie", TalkThrough(StoryIds.Ottilie));
            Assert.AreEqual(StoryStatus.Done, S().Status("h24"));
            foreach (var q in StoryCatalog.All)
                if (q.act == 4)
                    Assert.AreEqual(StoryStatus.Done, S().Status(q.id), q.id);
        }
        finally
        {
            foreach (var p in picks) if (p != null) Object.DestroyImmediate(p);
        }
    }
}
