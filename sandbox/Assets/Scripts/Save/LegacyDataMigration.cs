using System.IO;
using UnityEngine;

/// <summary>
/// One-time move of Cinderreach player data to Sloplike names (sloplike-rebrand D4).
/// Runs once <see cref="RuntimeInitializeLoadType.BeforeSceneLoad"/>, before
/// <see cref="SaveService"/>, <see cref="GameSettings"/> and
/// <see cref="PlayerAccount"/> read anything: the old folder
/// (<c>persistentDataPath</c> ending in <c>Cinderreach</c>, from the old
/// <c>productName</c>) copies <c>cinderreach-save.json</c> →
/// <c>sloplike-save.json</c> and <c>cinderreach-settings.json</c> →
/// <c>sloplike-settings.json</c>, plus any <c>-save-file</c> variant whose
/// name still starts with <c>cinderreach-</c>. PlayerPrefs
/// <c>cinderreach.*</c> move to <c>sloplike.*</c>. Legacy files are deleted
/// only after the copy; existing targets are never overwritten, so a second
/// run is a no-op. Idempotent: safe to call twice.
/// </summary>
public static class LegacyDataMigration
{
    public const string LegacySaveFileName = "cinderreach-save.json";
    public const string LegacySettingsFileName = "cinderreach-settings.json";
    public const string LegacyPrefix = "cinderreach-";
    public const string LegacyPrefsPrefix = "cinderreach.";
    /// <summary>Old <c>persistentDataPath</c> leaf (productName Cinderreach), sibling of the Sloplike folder.</summary>
    public const string LegacyFolderName = "Cinderreach";

    static readonly string[] PrefsKeys = { "playerName", "smokeId" };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void MigrateOnBoot() => Migrate();

    /// <summary>Test seam: dir null = <see cref="Application.persistentDataPath"/>.</summary>
    public static void Migrate(string dir = null)
    {
        string target = dir ?? Application.persistentDataPath;
        // The rename moved persistentDataPath (…/Cinderreach → …/Sloplike): real
        // legacy saves sit in the sibling folder, so read them from there first.
        string legacyDir = LegacyDirFor(target);
        if (legacyDir != null)
        {
            MigrateFile(legacyDir, target, LegacySaveFileName, SaveService.FileName);
            MigrateFile(legacyDir, target, LegacySettingsFileName, GameSettings.FileName);
        }
        MigrateFile(target, LegacySaveFileName, SaveService.FileName);
        MigrateFile(target, LegacySettingsFileName, GameSettings.FileName);
        MigrateSaveFileVariants(target);
        MigratePrefs();
    }

    /// <summary>The old-product sibling folder of <paramref name="target"/>, null when absent or the same.</summary>
    public static string LegacyDirFor(string target)
    {
        try
        {
            string parent = Path.GetDirectoryName(Path.GetFullPath(target).TrimEnd('/', '\\'));
            if (string.IsNullOrEmpty(parent)) return null;
            string legacy = Path.Combine(parent, LegacyFolderName);
            if (!Directory.Exists(legacy)) return null;
            if (string.Equals(Path.GetFullPath(legacy).TrimEnd('/', '\\'), Path.GetFullPath(target).TrimEnd('/', '\\'),
                    System.StringComparison.OrdinalIgnoreCase)) return null;
            return legacy;
        }
        catch { return null; }
    }

    static void MigrateFile(string dir, string legacyName, string newName) => MigrateFile(dir, dir, legacyName, newName);

    static void MigrateFile(string fromDir, string dir, string legacyName, string newName)
    {
        try
        {
            string legacy = Path.Combine(fromDir, legacyName);
            if (!File.Exists(legacy)) return;
            Directory.CreateDirectory(dir);
            string fresh = Path.Combine(dir, newName);
            if (!File.Exists(fresh)) File.Copy(legacy, fresh);
            if (File.Exists(fresh)) File.Delete(legacy);
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"[Migration] {legacyName} -> {newName} failed: {e.Message}");
        }
    }

    /// <summary>
    /// <c>-save-file cinderreach-foo.json</c> runs keep their file after the
    /// rename; map the legacy prefix onto the new one (never overwrite).
    /// </summary>
    static void MigrateSaveFileVariants(string dir)
    {
        string[] args;
        try { args = System.Environment.GetCommandLineArgs(); }
        catch { return; }
        string name = SaveService.FileNameFor(args);
        if (name == null || !name.StartsWith(LegacyPrefix)) return;
        string fresh = "sloplike-" + name.Substring(LegacyPrefix.Length);
        MigrateFile(dir, name, fresh);
    }

    static void MigratePrefs()
    {
        try
        {
            foreach (string key in PrefsKeys)
            {
                string legacy = LegacyPrefsPrefix + key;
                if (!PlayerPrefs.HasKey(legacy)) continue;
                string fresh = "sloplike." + key;
                if (!PlayerPrefs.HasKey(fresh))
                    PlayerPrefs.SetString(fresh, PlayerPrefs.GetString(legacy, ""));
                PlayerPrefs.DeleteKey(legacy);
            }
            PlayerPrefs.Save();
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"[Migration] PlayerPrefs move failed: {e.Message}");
        }
    }
}
