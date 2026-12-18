using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

/// <summary>
/// sloplike-hero-boss-redesign K4/K6: boss forms (human, monster, car) on the
/// Skeleton_Warrior rig, the spawn-intro transform and the Jensen prefab.
/// </summary>
public class BossFormsTests
{
    GameObject hero;
    GameObject boss;
    System.Collections.Generic.HashSet<GameObject> before;
    readonly System.Collections.Generic.List<GameObject> hidden = new System.Collections.Generic.List<GameObject>();

    [SetUp]
    public void Setup()
    {
        CutsceneDirector.ResetRun();
        BossForms.ResetRun();
        RunProfile.Reset();
        before = new System.Collections.Generic.HashSet<GameObject>(
            Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None));
        hero = new GameObject("Player");
        hero.AddComponent<PlayerHealth>();
    }

    [TearDown]
    public void Teardown()
    {
        Object.DestroyImmediate(hero);
        if (boss != null) Object.DestroyImmediate(boss);
        foreach (var h in hidden) if (h != null) h.SetActive(true);
        hidden.Clear();
        CutsceneDirector.ResetRun();
        // Showcase casts (lance telegraphs, puffs) linger in EditMode: drop everything this test made.
        foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (go != null && go.transform.parent == null && !before.Contains(go)) Object.DestroyImmediate(go);
        BossForms.ResetRun();
        RunProfile.Reset();
    }

    static Renderer Part(GameObject parent, string name)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        Object.DestroyImmediate(go.GetComponent<Collider>());
        go.transform.SetParent(parent.transform, false);
        return go.GetComponent<Renderer>();
    }

    BossForms Boss(string name, string line)
    {
        // The full suite may leave an opened zone scene with the real anchor: hide it so
        // CutsceneDirector's GameObject.Find lands on this test's boss.
        for (var other = GameObject.Find(name); other != null; other = GameObject.Find(name))
        {
            other.SetActive(false);
            hidden.Add(other);
        }
        boss = new GameObject(name);
        boss.transform.position = Vector3.forward * 8f;
        var forms = boss.AddComponent<BossForms>();
        forms.human = new[] { Part(boss, "H0"), Part(boss, "H1") };
        forms.monster = new[] { Part(boss, "M0") };
        forms.spawnLineKey = line;
        forms.Show(BossForms.Form.Monster);
        return forms;
    }

    [Test]
    public void Show_EnablesExactlyOneGroup()
    {
        var forms = Boss("FormsProbe", "");
        forms.car = new[] { Part(boss, "C0") };
        foreach (BossForms.Form f in System.Enum.GetValues(typeof(BossForms.Form)))
        {
            forms.Show(f);
            Assert.AreEqual(f, forms.Current);
            foreach (BossForms.Form g in System.Enum.GetValues(typeof(BossForms.Form)))
                Assert.IsTrue(forms.Group(g).All(r => r.enabled == (g == f)), $"{g} while {f}");
        }
    }

    [Test]
    public void SpawnIntro_ShowsHumanWithLineThenTransformsOnce()
    {
        var forms = Boss(GlasswrightController.BossName, "boss.altman.spawn");
        Assert.IsTrue(CutsceneDirector.TryStartSpawnIntro("intro.glasswright", 0f));
        Assert.AreEqual(BossForms.Form.Human, forms.Current, "human form first");
        StringAssert.Contains(Loc.T("boss.altman.spawn"), CutsceneDirector.BannerText);
        forms.speakerKey = "npc.altman.name";
        CutsceneDirector.Tick(1f);
        Assert.AreEqual(BossForms.Form.Human, forms.Current, "still talking");
        CutsceneDirector.Tick(9f * forms.transformAt * CutsceneDirector.Pace + 0.1f);
        Assert.AreEqual(BossForms.Form.Monster, forms.Current, "transformed mid-intro");
        Assert.AreEqual(1, BossForms.Transforms);
        CutsceneDirector.Tick(20f);
        Assert.IsFalse(CutsceneDirector.Active);
        Assert.AreEqual(1, BossForms.Transforms, "exactly once");
    }

    [Test]
    public void SpawnIntroCaption_NamesTheSpeaker()
    {
        var forms = Boss(GlasswrightController.BossName, "boss.altman.spawn");
        forms.speakerKey = "npc.altman.name";
        Assert.IsTrue(CutsceneDirector.TryStartSpawnIntro("intro.glasswright", 0f));
        StringAssert.Contains(Loc.T("name.enemy.glasswright"), CutsceneDirector.BannerText);
        StringAssert.Contains(Loc.T("npc.altman.name") + ": „" + Loc.T("boss.altman.spawn"), CutsceneDirector.BannerText);
    }

    [Test]
    public void SpawnTransform_StartsTheAltmanAndMaudeFightPhase()
    {
        var forms = Boss(GlasswrightController.BossName, "boss.altman.spawn");
        var altman = boss.AddComponent<AltmanBossController>();
        forms.BeginIntro();
        Assert.AreEqual(AltmanBossController.Phase.Human, altman.Current);
        forms.TransformToMonster();
        Assert.AreEqual(AltmanBossController.Phase.Ram, altman.Current, "RAM Altman fights after the transform");
        Object.DestroyImmediate(boss);
        var maudeForms = Boss(StoryIds.Thewes, "boss.amodei.spawn");
        var maude = boss.AddComponent<MaudeBossController>();
        maudeForms.BeginIntro();
        maudeForms.TransformToMonster();
        Assert.AreEqual(MaudeBossController.Phase.Beast, maude.Current);
        maude.TransformToBeast();
        Assert.AreEqual(BossForms.Form.Monster, maudeForms.Current);
    }

    [Test]
    public void SpawnIntroEndingInOneFrame_StillEndsInMonsterForm()
    {
        var forms = Boss(StoryIds.Thewes, "boss.amodei.spawn");
        Assert.IsTrue(CutsceneDirector.TryStartSpawnIntro("intro.thewes", 0f));
        Assert.AreEqual(BossForms.Form.Human, forms.Current);
        CutsceneDirector.Tick(30f);
        Assert.IsFalse(CutsceneDirector.Active);
        Assert.AreEqual(BossForms.Form.Monster, forms.Current);
        Assert.AreEqual(1, BossForms.Transforms);
    }

    [Test]
    public void BossWithoutIntroLine_StaysInFightForm()
    {
        var forms = Boss(GlasswrightController.BossName, "");
        Assert.IsTrue(CutsceneDirector.TryStartSpawnIntro("intro.glasswright", 0f));
        Assert.AreEqual(BossForms.Form.Monster, forms.Current);
        CutsceneDirector.Tick(30f);
        Assert.AreEqual(0, BossForms.Transforms);
    }

    [TestCase("boss.altman.spawn")]
    [TestCase("boss.amodei.spawn")]
    [TestCase("musk.line.1d")]
    public void SpawnLines_HaveGermanEnglishAndVoice(string key)
    {
        Assert.IsTrue(LocCatalog.TryGet(key, "de", out var de) && de.Length > 10, key + " de");
        Assert.IsTrue(LocCatalog.TryGet(key, "en", out var en) && en.Length > 10, key + " en");
        Assert.AreNotEqual(de, en);
        Assert.IsNotNull(StoryVoice.Clip(key), key + " voiced");
    }

    [Test]
    public void FormModels_ImportOnTheSkeletonRig()
    {
        foreach (var path in BossFormAssets.Models)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            Assert.IsNotNull(model, path);
            if (path == BossFormAssets.MuskCar)
            {
                Assert.Greater(model.GetComponentsInChildren<MeshRenderer>(true).Length, 5, path);
                continue;
            }
            var skins = model.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            Assert.Greater(skins.Length, 10, path);
            var bones = skins.SelectMany(s => s.bones).Where(b => b != null).Select(b => b.name).ToHashSet();
            Assert.IsTrue(bones.Contains("head") && bones.Contains("hips"), path + " bound to KayKit bones");
            Assert.IsNotNull(model.transform.Find("Rig_Medium"), path + " keeps the KayKit armature name");
            AssertUnitBones(model, path);
        }
    }

    /// <summary>Bones at scale 1 like the KayKit rigs: the bind poses then fit the rig the parts
    /// are rebound to (a Blender unit scale of 100 shrinks rebound parts to centimetres).</summary>
    static void AssertUnitBones(GameObject model, string path)
    {
        var hips = model.GetComponentsInChildren<Transform>(true).First(t => t.name == "hips");
        Assert.AreEqual(1f, hips.lossyScale.x, 0.01f, path + " hips scale");
    }

    /// <summary>F1 guard: every own model under Assets/Art that carries KayKit bone names
    /// (rebound onto KayKit rigs by ClassAppearance or BossFormsBuilder) imports with
    /// unit-scale bones; Blender's default FBX unit scale (100) shrinks rebound parts.</summary>
    [Test]
    public void ArtModelsOnKayKitBones_HaveUnitScaleBones()
    {
        int checkedModels = 0;
        foreach (var guid in AssetDatabase.FindAssets("t:Model", new[] { "Assets/Art" }))
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (model == null || !model.GetComponentsInChildren<Transform>(true).Any(t => t.name == "hips")) continue;
            AssertUnitBones(model, path);
            checkedModels++;
        }
        Assert.GreaterOrEqual(checkedModels, 10, "Normalo boy/girl and the eight rigged boss forms");
    }

    /// <summary>F4 guard: the committed player prefab must carry every hero component and no
    /// missing script (a Library copied without rebinding saved Wallet as a missing script).</summary>
    [TestCase("Assets/AddressableAssets/NetworkPlayerDiablo.prefab")]
    [TestCase(BossFormAssets.JensenPrefab)]
    public void BuiltPrefabs_HaveNoMissingScripts(string path)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        Assert.IsNotNull(prefab, path);
        var missing = prefab.GetComponentsInChildren<Transform>(true)
            .Where(t => t.GetComponents<Component>().Any(c => c == null)).Select(t => t.name).ToArray();
        Assert.IsEmpty(missing, path + " has missing scripts on: " + string.Join(", ", missing));
        if (path.Contains("NetworkPlayerDiablo")) Assert.IsNotNull(prefab.GetComponent<Wallet>(), "hero purse");
    }

    [Test]
    public void JensenPrefab_CarriesHumanAndLeviathanWithIntroLine()
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(BossFormAssets.JensenPrefab);
        Assert.IsNotNull(prefab);
        var forms = prefab.GetComponent<BossForms>();
        Assert.IsNotNull(forms);
        Assert.Greater(forms.human.Length, 10);
        Assert.Greater(forms.monster.Length, 10);
        Assert.AreEqual(BossForms.Form.Monster, forms.initial);
        Assert.AreEqual("intro.jensen.4a", forms.spawnLineKey);
        Assert.IsTrue(forms.human.Concat(forms.monster).All(r => r != null && r.transform.IsChildOf(prefab.transform)));
        var go = Object.Instantiate(prefab);
        try
        {
            var live = go.GetComponent<BossForms>();
            live.BeginIntro();
            Assert.AreEqual(BossForms.Form.Human, live.Current);
            Assert.IsTrue(live.TransformToMonster());
            Assert.IsTrue(live.monster.All(r => r.enabled) && live.human.All(r => !r.enabled));
        }
        finally { Object.DestroyImmediate(go); }
    }

    [Test]
    public void SpawnIntro_LongLineEndsExactlyOnTheTitleCardSlam()
    {
        const string key = "boss.altman.spawn";
        float line = CutsceneDirector.LineSeconds(key);
        Assert.Greater(line, CutsceneDirector.SlamAt, "rendered clip outlasts the base slam");
        Boss(GlasswrightController.BossName, key);
        Assert.IsTrue(CutsceneDirector.TryStartSpawnIntro("intro.glasswright", 0f));
        Assert.AreEqual(key, StoryVoice.lastKey, "line starts with the intro");
        Assert.AreEqual(0f, CutsceneDirector.IntroLineStart);
        Assert.AreEqual(line, CutsceneDirector.SlamTime, 1e-4f, "slam on the line end");
        Assert.AreEqual(9f + line - CutsceneDirector.SlamAt, CutsceneDirector.RunDuration, 1e-4f, "card holds as long as before");
        CutsceneDirector.Tick(CutsceneDirector.SlamTime - 0.05f);
        Assert.IsFalse(CutsceneDirector.Frozen);
        Assert.IsFalse(BossTitleCard.Visible);
        StringAssert.Contains(Loc.T(key), CutsceneDirector.BannerText, "quote runs until the slam");
        CutsceneDirector.Tick(CutsceneDirector.SlamTime + 0.01f);
        Assert.IsTrue(CutsceneDirector.Frozen);
        Assert.IsTrue(BossTitleCard.Visible);
        Assert.AreEqual(Loc.T("name.enemy.glasswright"), CutsceneDirector.BannerText, "quote leaves with the slam");
        CutsceneDirector.Tick(CutsceneDirector.RunDuration - 0.05f);
        Assert.IsTrue(CutsceneDirector.Active);
        CutsceneDirector.Tick(CutsceneDirector.RunDuration + 0.05f);
        Assert.IsFalse(CutsceneDirector.Active);
    }

    [Test]
    public void SpawnIntro_ShortLineStartsLateAndEndsOnTheSlam()
    {
        const string key = "intro.jensen.4a";
        float line = CutsceneDirector.LineSeconds(key);
        Assert.That(line, Is.InRange(0.5f, CutsceneDirector.SlamAt), "rendered clip shorter than the base slam");
        Boss(JensenBossController.BossName, key);
        StoryVoice.lastKey = "";
        Assert.IsTrue(CutsceneDirector.TryStartSpawnIntro("intro.jensen", 0f));
        Assert.AreEqual(CutsceneDirector.SlamAt, CutsceneDirector.SlamTime, "base slam kept");
        Assert.AreEqual(CutsceneDirector.SlamAt - line, CutsceneDirector.IntroLineStart, 1e-4f);
        Assert.AreNotEqual(key, StoryVoice.lastKey, "silent before the line is due");
        Assert.IsFalse(CutsceneDirector.BannerText.Contains(Loc.T(key)), "no quote before the line");
        CutsceneDirector.Tick(CutsceneDirector.IntroLineStart + 0.01f);
        Assert.AreEqual(key, StoryVoice.lastKey, "line starts so it ends on the slam");
        StringAssert.Contains(Loc.T(key), CutsceneDirector.BannerText);
        CutsceneDirector.Tick(CutsceneDirector.SlamTime + 0.01f);
        Assert.IsTrue(CutsceneDirector.Frozen);
        Assert.IsFalse(CutsceneDirector.BannerText.Contains(Loc.T(key)), "quote leaves with the slam");
    }

    [Test]
    public void BossIntroLines_AllEndOnTheSlam()
    {
        foreach (var key in new[] { "musk.line.1d", "boss.amodei.spawn", "boss.altman.spawn", "intro.jensen.4a", BossIntroTimeline.VoiceKey })
        {
            float line = CutsceneDirector.LineSeconds(key);
            Assert.Greater(line, 0f, key + " rendered");
            Assert.AreEqual(Mathf.Max(CutsceneDirector.SlamAt, line), CutsceneDirector.SlamFor(line), 1e-4f, key);
        }
    }
}
