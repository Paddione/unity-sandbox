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

    static readonly string[] PrefsKeys = { "playerName", "smokeId" };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void MigrateOnBoot() => Migrate();

    /// <summary>Test seam: dir null = <see cref="Application.persistentDataPath"/>.</summary>
    public static void Migrate(string dir = null)
    {
        string target = dir ?? Application.persistentDataPath;
        MigrateFile(target, LegacySaveFileName, SaveService.FileName);
        MigrateFile(target, LegacySettingsFileName, GameSettings.FileName);
        MigrateSaveFileVariants(target);
        MigratePrefs();
    }

    static void MigrateFile(string dir, string legacyName, string newName)
    {
        try
        {
            string legacy = Path.Combine(dir, legacyName);
            if (!File.Exists(legacy)) return;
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
