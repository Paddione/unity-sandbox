using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

/// <summary>
/// sloplike-hero-boss-redesign K6: in play mode the spawn intro shows the
/// human form, then the boss transforms into the monster form while frames
/// run; Musk's phases switch his three forms.
/// </summary>
public class BossFormsPlayTests
{
    GameObject hero;
    GameObject boss;

    [SetUp]
    public void Setup()
    {
        RunProfile.Reset();
        CutsceneDirector.ResetRun();
        BossForms.ResetRun();
        MuskBossController.ResetRun();
        MuskTweetCard.ResetRun();
        hero = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        hero.name = DiabloNetworkPlayer.HeroName;
        hero.transform.position = new Vector3(0f, 1f, 0f);
        hero.AddComponent<PlayerHealth>();
    }

    [TearDown]
    public void TearDown()
    {
        if (boss != null) Object.DestroyImmediate(boss);
        CutsceneDirector.ResetRun();
        DiabloTestFixture.CleanupTestScene(hero);
        BossForms.ResetRun();
        MuskBossController.ResetRun();
        MuskTweetCard.ResetRun();
        RunProfile.Reset();
    }

#if UNITY_EDITOR
    [UnityTest]
    public IEnumerator JensenPrefabAsActBoss_SpawnIntroTransformsWhileFramesRun()
    {
        var prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(BossFormAssets.JensenPrefab);
        Assert.IsNotNull(prefab);
        boss = Object.Instantiate(prefab, new Vector3(0f, 0f, 12f), Quaternion.identity);
        boss.name = GlasswrightController.BossName; // borrow the act-2 intro slot (intro.jensen lands with Act IV)
        boss.AddComponent<EnemyHealth>().SetTier(100, LootTier.Boss);
        var forms = boss.GetComponent<BossForms>();
        // intro.jensen.4a is voiced with the Act-IV package; borrow a voiced line for the slot.
        forms.spawnLineKey = "boss.altman.spawn";
        yield return null;
        Assert.AreEqual(BossForms.Form.Monster, forms.Current, "fight form on load");
        Assert.IsTrue(forms.monster.OfType<SkinnedMeshRenderer>().All(s => s.rootBone != null && s.rootBone.IsChildOf(boss.transform)),
            "parts stay bound to the boss's own bones");

        Assert.IsTrue(CutsceneDirector.TryStartSpawnIntro("intro.glasswright", Time.unscaledTime));
        Assert.AreEqual(BossForms.Form.Human, forms.Current);
        Assert.IsTrue(forms.human.All(r => r.enabled) && forms.monster.All(r => !r.enabled));
        float start = Time.unscaledTime;
        while (CutsceneDirector.Active && Time.unscaledTime - start < 15f)
        {
            CutsceneDirector.Tick(Time.unscaledTime);
            yield return null;
        }
        Assert.IsFalse(CutsceneDirector.Active, "intro ended");
        Assert.AreEqual(BossForms.Form.Monster, forms.Current);
        Assert.AreEqual(1, BossForms.Transforms);
        Assert.IsTrue(forms.monster.All(r => r.enabled) && forms.human.All(r => !r.enabled));
        // Skin the parts on the boss's bones (BakeMesh works without a graphics device) and
        // measure in world space: proves the bind poses fit the Skeleton_Warrior rig.
        float minY = float.MaxValue, maxY = float.MinValue;
        var baked = new Mesh();
        foreach (var s in forms.monster.OfType<SkinnedMeshRenderer>())
        {
            s.BakeMesh(baked, true);
            foreach (var v in baked.vertices)
            {
                float y = s.transform.TransformPoint(v).y;
                minY = Mathf.Min(minY, y);
                maxY = Mathf.Max(maxY, y);
            }
        }
        Object.Destroy(baked);
        TestContext.WriteLine($"leviathan world height {maxY - minY:F2} (feet {minY:F2})");
        Assert.That(maxY - minY, Is.InRange(1.2f, 4f), "monster form stands at body size on the rig");
    }
#endif

    static Renderer Part(Transform parent, string name)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        Object.Destroy(go.GetComponent<Collider>());
        go.transform.SetParent(parent, false);
        return go.GetComponent<Renderer>();
    }

    [UnityTest]
    public IEnumerator MuskPhases_ShowHumanRobotAndCarForms()
    {
        boss = new GameObject(MuskBossController.BossName);
        boss.transform.position = new Vector3(0f, 0f, 30f);
        boss.AddComponent<EnemyHealth>().SetTier(MuskBossController.MaxHP, LootTier.ActBoss);
        var forms = boss.AddComponent<BossForms>();
        forms.human = new[] { Part(boss.transform, "H") };
        forms.monster = new[] { Part(boss.transform, "R") };
        forms.car = new[] { Part(boss.transform, "C") };
        forms.Show(BossForms.Form.Human);
        var ctrl = boss.AddComponent<MuskBossController>();
        yield return null;
        Assert.AreEqual(BossForms.Form.Human, forms.Current);
        ctrl.TransformToRobot();
        Assert.AreEqual(BossForms.Form.Monster, forms.Current);
        Assert.IsTrue(forms.monster[0].enabled && !forms.human[0].enabled && !forms.car[0].enabled);
        ctrl.TransformToCar(true);
        Assert.AreEqual(BossForms.Form.Car, forms.Current);
        Assert.IsTrue(forms.car[0].enabled && !forms.monster[0].enabled);
    }

    [UnityTest]
    public IEnumerator BossLoadedInMonsterForm_FightsAtOnce()
    {
        // Spawn intro played in an earlier session: the boss wakes in the monster form.
        boss = new GameObject(AltmanBossController.BossName);
        boss.transform.position = new Vector3(0f, 0f, 30f);
        boss.AddComponent<EnemyHealth>().SetTier(AltmanBossController.MaxHP, LootTier.Boss);
        var forms = boss.AddComponent<BossForms>();
        forms.human = new[] { Part(boss.transform, "H") };
        forms.monster = new[] { Part(boss.transform, "M") };
        var altman = boss.AddComponent<AltmanBossController>();
        yield return null;
        Assert.AreEqual(BossForms.Form.Monster, forms.Current);
        Assert.AreEqual(AltmanBossController.Phase.Ram, altman.Current);
    }
}
