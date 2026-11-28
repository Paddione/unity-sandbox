using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

/// <summary>sloplike-rebrand S3: players see Sloplike everywhere, never Cinderreach.</summary>
public class SloplikeBrandingTests
{
    [Test]
    public void ProductName_IsSloplike()
    {
        Assert.AreEqual("Sloplike", Application.productName);
    }

    [Test]
    public void Catalog_HasNoCinderreach_DE_or_EN()
    {
        var bad = new List<string>();
        foreach (var e in LocCatalog.All())
        {
            if (e.de != null && e.de.Contains("Cinderreach")) bad.Add(e.key + " de");
            if (e.en != null && e.en.Contains("Cinderreach")) bad.Add(e.key + " en");
        }
        Assert.IsEmpty(bad, string.Join("\n", bad));
    }

    [Test]
    public void RegionName_IsSloplike()
    {
        Loc.Language = Loc.German;
        Assert.AreEqual("Sloplike", Loc.T("name.region"));
        Loc.Language = Loc.English;
        Assert.AreEqual("Sloplike", Loc.T("name.region"));
        Loc.Language = Loc.German;
    }

    [Test]
    public void CrestSprite_Loads()
    {
        Assert.IsNotNull(DiabloMenuArt.MenuArtSprite("CrestSloplike"));
    }
}
