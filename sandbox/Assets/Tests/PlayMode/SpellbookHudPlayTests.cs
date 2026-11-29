using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Skill = DiabloSkills.Skill;

/// <summary>
/// sloplike-spellbook-hud K1/K2 + Öffnungsmoment: book lists all skills with
/// rank and lock state, drag &amp; drop assigns/swaps/clears the 12 slots, and
/// the Act I kill opens the book once. Two bars share the HUD slot optics.
/// </summary>
public sealed class SpellbookHudPlayTests
{
    GameObject eventSys;
    GameObject hero;
    bool hadSaveBackup;
    byte[] saveBackup;

    [UnitySetUp]
    public IEnumerator SetUp()
    {
        RunProfile.Reset();
        SpellbookGate.ConsumeJustOpened();
        var path = SaveService.DefaultPath;
        hadSaveBackup = File.Exists(path);
        saveBackup = hadSaveBackup ? File.ReadAllBytes(path) : null;
        if (EventSystem.current == null)
            eventSys = new GameObject("EventSystem", typeof(EventSystem));
        hero = new GameObject(DiabloNetworkPlayer.HeroName);
        hero.AddComponent<DiabloProgression>();
        hero.AddComponent<Equipment>();
        hero.AddComponent<Inventory>();
        hero.AddComponent<Wallet>();
        hero.AddComponent<PlayerHealth>();
        hero.AddComponent<DiabloSkills>();
        hero.AddComponent<SpellbookUI>();
        yield return null;
    }

    [UnityTearDown]
    public IEnumerator TearDown()
    {
        if (hero != null) Object.Destroy(hero);
        if (eventSys != null) Object.Destroy(eventSys);
        SpellbookGate.ConsumeJustOpened();
        RunProfile.Reset();
        var path = SaveService.DefaultPath;
        if (hadSaveBackup && saveBackup != null) File.WriteAllBytes(path, saveBackup);
        else if (File.Exists(path)) File.Delete(path);
        yield return null;
    }

    static int LevelOf(GameObject h) => h.GetComponent<DiabloProgression>().Level;

    [UnityTest]
    public IEnumerator Book_ListsAllSkills_WithRankAndLock()
    {
        var book = hero.GetComponent<SpellbookUI>();
        book.EnsureBuilt();
        book.SetOpen(true);
        yield return null;

        var tiles = SpellbookUI.AllSkills;
        Assert.AreEqual(20, tiles.Length, "4 start + 16 ladder skills");
        CollectionAssert.AreEquivalent(
            new List<Skill>(SkillUnlocks.StartSkills).ConvertAll(s => (int)s),
            tiles.Take(4).Select(s => (int)s).ToList());

        // Before Act I only the start skills are usable at level 1.
        RunProfile.SpellbookOpen = false;
        foreach (var s in SkillUnlocks.StartSkills)
            Assert.IsTrue(book.IsUnlocked(s), s + " is a start skill");
        Assert.IsFalse(book.IsUnlocked(Skill.MireHook), "ladder stays locked before Act I");
        Assert.IsNotEmpty(book.LockReason(Skill.MireHook));

        // High level + open book: everything usable.
        RunProfile.SpellbookOpen = true;
        var prog = hero.GetComponent<DiabloProgression>();
        prog.SetState(DiabloProgression.MaxLevel, 0, 0, 5, 0, 0, 0, null);
        foreach (var s in tiles)
            Assert.IsTrue(book.IsUnlocked(s), s + " unlocked at max level");
        Assert.AreEqual("", book.LockReason(Skill.MireHook));
        Assert.AreEqual(LevelOf(hero), DiabloProgression.MaxLevel);
    }

    [UnityTest]
    public IEnumerator DragDrop_AssignsSwapsAndClears_AllTwelveSlots()
    {
        var book = hero.GetComponent<SpellbookUI>();
        book.EnsureBuilt();
        RunProfile.SpellbookOpen = true;
        hero.GetComponent<DiabloProgression>().SetState(DiabloProgression.MaxLevel, 0, 0, 5, 0, 0, 0, null);
        yield return null;

        // Locked skills are rejected.
        RunProfile.SpellbookOpen = false;
        Assert.IsFalse(book.Assign(0, Skill.PowderKeg));
        RunProfile.SpellbookOpen = true;

        // Assign bottom + top bar via the test seam (same path as a drop).
        Assert.IsTrue(book.Assign(0, Skill.Cleave));
        Assert.IsTrue(book.Assign(11, Skill.PowderKeg));
        Assert.AreEqual(Skill.Cleave, RunProfile.Loadout.Get(0));
        Assert.AreEqual(Skill.PowderKeg, RunProfile.Loadout.Get(11));

        // Drag state: book tile -> bar slot.
        book.BeginDragSkill(Skill.Wisps, Vector2.zero);
        Assert.AreEqual(Skill.Wisps, book.DraggedSkill);
        book.DropOnSlot(6);
        Assert.AreEqual(Skill.Wisps, RunProfile.Loadout.Get(6));

        // Bar slot -> bar slot swaps.
        book.BeginDragSlot(0, Vector2.zero);
        Assert.AreEqual(0, book.DraggedSlot);
        book.DropOnSlot(6);
        Assert.AreEqual(Skill.Wisps, RunProfile.Loadout.Get(0));
        Assert.AreEqual(Skill.Cleave, RunProfile.Loadout.Get(6));

        // Right-click path clears (same as SpellbookBarDrop.OnPointerClick).
        book.ClearSlot(6);
        Assert.IsNull(RunProfile.Loadout.Get(6));

        // Every slot accepts an unlocked skill.
        int i = 0;
        foreach (var s in SpellbookUI.AllSkills.Take(12))
            Assert.IsTrue(book.Assign(i++, s), "slot " + (i - 1) + " takes " + s);
        for (int slot = 0; slot < 12; slot++)
            Assert.IsTrue(RunProfile.Loadout.Get(slot).HasValue, "slot " + slot + " bound");
        yield return null;
    }

    [UnityTest]
    public IEnumerator Bars_HaveTwoRowsWithHudOptics_AndOpeningMomentOpensTheBook()
    {
        var book = hero.GetComponent<SpellbookUI>();
        book.EnsureBuilt();
        RunProfile.SpellbookOpen = true;
        hero.GetComponent<DiabloProgression>().SetState(DiabloProgression.MaxLevel, 0, 0, 5, 0, 0, 0, null);
        book.Assign(0, Skill.Fireball);
        book.Assign(6, Skill.Arrow);
        // Drive the HUD build (DiabloSkills.Update needs input; UpdateHud is enough).
        typeof(DiabloSkills).GetMethod("UpdateHud", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .Invoke(hero.GetComponent<DiabloSkills>(), null);
        yield return null;
        Canvas.ForceUpdateCanvases();

        var drops = hero.GetComponentsInChildren<SpellbookBarDrop>(true);
        Assert.AreEqual(12, drops.Length, "two bars with 12 drop targets");
        var names = new HashSet<string>(drops.Select(d => d.gameObject.name));
        Assert.IsTrue(names.Any(n => n.StartsWith("SkillSlot_")), "HUD slot optics kept");

        var bottom = hero.GetComponentsInChildren<RectTransform>(true).FirstOrDefault(r => r.name == "SkillSlotsRow");
        var top = hero.GetComponentsInChildren<RectTransform>(true).FirstOrDefault(r => r.name == "SkillSlotsRowTop");
        Assert.IsNotNull(bottom, "bottom bar Q/E/R/Space/F/G");
        Assert.IsNotNull(top, "top bar 1-6");
        Assert.Greater(top.anchoredPosition.y, bottom.anchoredPosition.y, "top bar sits above the plate");
        Assert.GreaterOrEqual(top.rect.width, 6 * HudLayout.SlotSize, "top bar fits six 72-px slots");

        // Öffnungsmoment: the Act I kill opens the book once.
        book.SetOpen(false);
        RunProfile.SpellbookOpen = false;
        Assert.IsTrue(SpellbookGate.OnActOneComplete());
        Assert.IsTrue(SpellbookGate.JustOpened);
        yield return null; // SpellbookUI.Update consumes the flag and opens
        yield return null;
        Assert.IsTrue(book.IsOpen, "book opens automatically after the Act I boss");
        Assert.IsFalse(SpellbookGate.JustOpened, "opening moment is consumed");
    }

    [UnityTest]
    public IEnumerator Keys_CastBoundSkills_BottomAndTopBar()
    {
        var book = hero.GetComponent<SpellbookUI>();
        var skills = hero.GetComponent<DiabloSkills>();
        book.EnsureBuilt();
        RunProfile.SpellbookOpen = true;
        hero.GetComponent<DiabloProgression>().SetState(DiabloProgression.MaxLevel, 0, 0, 5, 0, 0, 0, null);
        int level = hero.GetComponent<DiabloProgression>().Level;
        yield return null;

        // Key contract of the two bars (D1): bottom Q/E/R/Space/F/G, top 1-6.
        string[] want = { "Q", "E", "R", "Space", "F", "G", "1", "2", "3", "4", "5", "6" };
        CollectionAssert.AreEqual(want, HeroLoadout.Keys);

        // Same gate as the key branch in DiabloSkills (slot -> skill -> CanUse -> Cast).
        Assert.IsTrue(book.Assign(0, Skill.Fireball), "Q takes Fireball");
        Assert.IsTrue(book.Assign(6, Skill.Arrow), "1 takes Arrow");
        foreach (int slot in new[] { 0, 6 })
        {
            var bound = RunProfile.Loadout.Get(slot);
            Assert.IsTrue(bound.HasValue, "slot " + slot + " bound");
            Assert.IsTrue(RunProfile.CanUse(bound.Value, level),
                "slot " + slot + " (" + HeroLoadout.KeyLabel(slot) + ") may cast " + bound.Value);
        }

        // Locked skills stay off the bars and fail the cast gate.
        RunProfile.SpellbookOpen = false;
        var prog = hero.GetComponent<DiabloProgression>();
        prog.SetState(1, 0, 0, 5, 0, 0, 0, null);
        Assert.IsFalse(book.Assign(1, Skill.PowderKeg), "locked skill rejected");
        Assert.IsFalse(RunProfile.CanUse(Skill.PowderKeg, prog.Level), "locked skill fails the key gate");
        RunProfile.SpellbookOpen = true;
        prog.SetState(DiabloProgression.MaxLevel, 0, 0, 5, 0, 0, 0, null);
        book.Assign(0, Skill.Fireball);
        book.Assign(6, Skill.Arrow);
        string line = skills.HudLine();
        StringAssert.Contains(DiabloSkills.SkillName(Skill.Fireball), line, "Q binding in the HUD line");
        StringAssert.Contains(DiabloSkills.SkillName(Skill.Arrow), line, "1 binding in the HUD line");
        yield return null;
    }
}
