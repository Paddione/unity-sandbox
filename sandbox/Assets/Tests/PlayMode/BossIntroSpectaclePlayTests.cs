using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

/// <summary>sloplike-boss-intro-spektakel: a full intro in real time with a real camera:
/// three distinct framings, the freeze with the painted title card, clean release.</summary>
public class BossIntroSpectaclePlayTests
{
    [UnityTest]
    public IEnumerator MuskIntro_CutsThreeTimesThenSlamsTitleCard()
    {
        CutsceneDirector.ResetRun();
        DiabloAudio.ResetRun();
        bool muted = DiabloAudio.MutePlayback;
        DiabloAudio.MutePlayback = true;
        var cam = new GameObject("Main Camera", typeof(Camera)) { tag = "MainCamera" };
        cam.transform.position = new Vector3(0f, 20f, -20f);
        var hero = new GameObject("Player");
        hero.AddComponent<PlayerHealth>();
        hero.transform.position = new Vector3(5f, 0f, 0f);
        var boss = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        boss.name = KilnLayout.ActBossName;
        boss.transform.position = new Vector3(10f, 1f, 0f);
        var animator = boss.AddComponent<Animator>();
        try
        {
            float t0 = Time.unscaledTime;
            Assert.IsTrue(CutsceneDirector.TryStartBossIntro("intro.musk", t0));
            var shots = new Vector3[3];
            var seen = new bool[3];
            bool cardWithArt = false;
            while (CutsceneDirector.Active && Time.unscaledTime - t0 < 12f)
            {
                CutsceneDirector.Tick(Time.unscaledTime);
                int shot = CutsceneDirector.CurrentShot;
                if (shot >= 0 && !CutsceneDirector.Frozen) { shots[shot] = cam.transform.position; seen[shot] = true; }
                if (BossTitleCard.Visible && BossTitleCard.HasArt && animator.speed == 0f) cardWithArt = true;
                yield return null;
            }
            Assert.IsFalse(CutsceneDirector.Active, "intro ends on its own");
            Assert.IsTrue(seen[0] && seen[1] && seen[2], "all three framings shown");
            Assert.Greater(Vector3.Distance(shots[0], shots[1]), 0.5f, "cut 1 → 2 moves the camera");
            Assert.Greater(Vector3.Distance(shots[1], shots[2]), 0.5f, "cut 2 → 3 moves the camera");
            Assert.IsTrue(cardWithArt, "painted title card over the frozen boss");
            Assert.IsFalse(BossTitleCard.Visible);
            Assert.AreEqual(1f, animator.speed);
            Assert.AreEqual(1, DiabloAudio.soundedTitleSlam);
            Assert.AreEqual(1, DiabloAudio.soundedTitleStinger);
            Assert.AreEqual(3, DiabloAudio.soundedIntroWhoosh);
            Assert.AreEqual(1, DiabloAudio.soundedIntroRiser);
        }
        finally
        {
            CutsceneDirector.ResetRun();
            DiabloAudio.MutePlayback = muted;
            Object.Destroy(boss);
            Object.Destroy(hero);
            Object.Destroy(cam);
        }
    }
}
