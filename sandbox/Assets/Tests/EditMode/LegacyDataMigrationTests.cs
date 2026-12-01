using System.IO;
using NUnit.Framework;
using UnityEngine;

/// <summary>sloplike-rebrand S2: old Cinderreach player data moves once to Sloplike names.</summary>
public class LegacyDataMigrationTests
{
    string dir;

    [SetUp]
    public void SetUp()
    {
        dir = Path.Combine(Path.GetTempPath(), "sloplike-migration-" + System.Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        PlayerPrefs.DeleteKey("cinderreach.playerName");
        PlayerPrefs.DeleteKey("cinderreach.smokeId");
        PlayerPrefs.DeleteKey("sloplike.playerName");
        PlayerPrefs.DeleteKey("sloplike.smokeId");
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(dir)) Directory.Delete(dir, true);
        PlayerPrefs.DeleteKey("cinderreach.playerName");
        PlayerPrefs.DeleteKey("cinderreach.smokeId");
        PlayerPrefs.DeleteKey("sloplike.playerName");
        PlayerPrefs.DeleteKey("sloplike.smokeId");
    }

    [Test]
    public void MigratesSaveAndSettings_DeletesLegacy()
    {
        File.WriteAllText(Path.Combine(dir, "cinderreach-save.json"), "{\"level\":3}");
        File.WriteAllText(Path.Combine(dir, "cinderreach-settings.json"), "{\"master\":0.5}");
        LegacyDataMigration.Migrate(dir);
        Assert.AreEqual("{\"level\":3}", File.ReadAllText(Path.Combine(dir, "sloplike-save.json")));
        Assert.AreEqual("{\"master\":0.5}", File.ReadAllText(Path.Combine(dir, "sloplike-settings.json")));
        Assert.IsFalse(File.Exists(Path.Combine(dir, "cinderreach-save.json")));
        Assert.IsFalse(File.Exists(Path.Combine(dir, "cinderreach-settings.json")));
    }

    [Test]
    public void ReadsTheOldProductFolder_BesideTheNewOne()
    {
        // productName Cinderreach → Sloplike moved persistentDataPath to a sibling folder.
        string parent = dir;
        string oldDir = Path.Combine(parent, LegacyDataMigration.LegacyFolderName);
        string newDir = Path.Combine(parent, "Sloplike");
        Directory.CreateDirectory(oldDir);
        File.WriteAllText(Path.Combine(oldDir, "cinderreach-save.json"), "{\"level\":7}");
        LegacyDataMigration.Migrate(newDir);
        Assert.AreEqual("{\"level\":7}", File.ReadAllText(Path.Combine(newDir, "sloplike-save.json")));
        Assert.IsFalse(File.Exists(Path.Combine(oldDir, "cinderreach-save.json")), "old copy goes after the move");
        Assert.IsNull(LegacyDataMigration.LegacyDirFor(oldDir), "the old folder never migrates into itself");
    }

    [Test]
    public void DoesNotOverwriteExistingTarget()
    {
        File.WriteAllText(Path.Combine(dir, "cinderreach-save.json"), "{\"level\":3}");
        File.WriteAllText(Path.Combine(dir, "sloplike-save.json"), "{\"level\":9}");
        LegacyDataMigration.Migrate(dir);
        Assert.AreEqual("{\"level\":9}", File.ReadAllText(Path.Combine(dir, "sloplike-save.json")));
    }

    [Test]
    public void SecondRun_IsNoOp()
    {
        File.WriteAllText(Path.Combine(dir, "cinderreach-save.json"), "{\"level\":3}");
        LegacyDataMigration.Migrate(dir);
        LegacyDataMigration.Migrate(dir);
        Assert.AreEqual("{\"level\":3}", File.ReadAllText(Path.Combine(dir, "sloplike-save.json")));
    }

    [Test]
    public void MigratesPlayerPrefs_DeletesLegacy()
    {
        PlayerPrefs.SetString("cinderreach.playerName", "Mira");
        PlayerPrefs.SetString("cinderreach.smokeId", "abc123");
        PlayerPrefs.Save();
        LegacyDataMigration.Migrate(dir);
        Assert.AreEqual("Mira", PlayerPrefs.GetString("sloplike.playerName", ""));
        Assert.AreEqual("abc123", PlayerPrefs.GetString("sloplike.smokeId", ""));
        Assert.IsFalse(PlayerPrefs.HasKey("cinderreach.playerName"));
        Assert.IsFalse(PlayerPrefs.HasKey("cinderreach.smokeId"));
    }

    [Test]
    public void DoesNotOverwriteExistingPrefs()
    {
        PlayerPrefs.SetString("cinderreach.playerName", "Old");
        PlayerPrefs.SetString("sloplike.playerName", "New");
        PlayerPrefs.Save();
        LegacyDataMigration.Migrate(dir);
        Assert.AreEqual("New", PlayerPrefs.GetString("sloplike.playerName", ""));
    }
}
