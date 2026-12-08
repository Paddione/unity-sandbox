using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

/// <summary>
/// sloplike-combat-feel K1: every enemy attack that damages the hero is in
/// <see cref="TelegraphCatalog"/> and warns at least
/// <see cref="TelegraphCatalog.MinWindup"/> seconds before the impact.
/// </summary>
public class TelegraphCatalogTests
{
    static readonly string[] ScannedRoots = { "Enemies", "Bosses" };
    static readonly string[] ScannedFiles = { "EnemyAttack.cs", "DiabloProjectile.cs" };

    [Test]
    public void EveryWindup_IsAtLeastTheMinimum()
    {
        Assert.IsNotEmpty(TelegraphCatalog.All);
        foreach (var e in TelegraphCatalog.All)
        {
            Assert.GreaterOrEqual(e.windup, TelegraphCatalog.MinWindup, $"{e.file} {e.attack}");
            Assert.IsFalse(string.IsNullOrEmpty(e.marker), $"{e.file} {e.attack} names its marker");
        }
    }

    [Test]
    public void EveryHeroDamageSource_IsCatalogued()
    {
        string scripts = Path.Combine(Application.dataPath, "Scripts");
        var files = new List<string>();
        foreach (var root in ScannedRoots)
            files.AddRange(Directory.GetFiles(Path.Combine(scripts, root), "*.cs", SearchOption.AllDirectories));
        foreach (var f in ScannedFiles) files.Add(Path.Combine(scripts, f));
        var catalogued = new HashSet<string>(TelegraphCatalog.All.Select(e => e.file));
        var missing = new List<string>();
        foreach (var path in files)
        {
            string src = File.ReadAllText(path);
            if (!src.Contains("PlayerHealth") || !src.Contains(".TakeDamage(")) continue;
            if (Path.GetFileName(path) == "TelegraphCatalog.cs") continue;
            string rel = path.Substring(scripts.Length + 1).Replace('\\', '/');
            if (!catalogued.Contains(rel)) missing.Add(rel);
        }
        Assert.IsEmpty(missing, "hero-damage sources without a catalogued telegraph: " + string.Join(", ", missing));
    }

    [Test]
    public void CataloguedFiles_Exist()
    {
        string scripts = Path.Combine(Application.dataPath, "Scripts");
        foreach (var e in TelegraphCatalog.All)
            Assert.IsTrue(File.Exists(Path.Combine(scripts, e.file)), e.file);
    }

    [Test]
    public void HuskWindup_MatchesCatalog()
    {
        Assert.AreEqual(EnemyAttack.Windup, TelegraphCatalog.All[0].windup);
        Assert.AreEqual(TelegraphCatalog.MinWindup, EnemyAttack.Windup, 0.0001f, "husks sit exactly at the floor");
    }
}
