using System.Collections;
using UnityEngine;

/// <summary>
/// Shotcheck part (-boss-signature-shots, sloplike-boss-signature-fights):
/// one shot per boss signature. Each act boss is copied in place (the copy
/// carries the real forms but is no gate anchor, so no spawn cutscene and no
/// gate hides it), the hero stands in front, and the signature fires through
/// its headless seam while the boss brain keeps running.
/// </summary>
public sealed partial class DiabloShotCheck
{
    const string BossSignatureFlag = "-boss-signature-shots";

    /// <summary>Cutscenes (boss intro, phase-two showcase) own the camera and drop damage: wait them out.</summary>
    IEnumerator WaitCombatUnlocked(float maxSeconds = 12f)
    {
        float until = Time.unscaledTime + maxSeconds;
        while (CutsceneDirector.CombatLocked && Time.unscaledTime < until) yield return Wait(0.05f);
        yield return Wait(0.2f);
    }

    IEnumerator BossSignatureShots(DiabloClickController hero)
    {
        keepAlive = hero.GetComponent<PlayerHealth>();
        hero.distance = 13f;
        hero.pitch = 55f;

        var abbot = Stage(BossController.BossName, hero, 6f);
        if (abbot != null)
        {
            var c = abbot.GetComponent<BossController>();
            yield return WaitCombatUnlocked(); // the boss intro owns the camera first
            for (int i = 0; i < BossController.GrindRotation; i++) c.CountGrindSlam(Time.time);
            yield return Wait(0.4f);
            Log($"boss-signature: abbot afk={c.Afk(Time.time)} windows={BossController.AfkWindows}");
            yield return Shot("sig_abbot_grind");
            c.EnterPhaseTwo();
            yield return Wait(0.3f);
            yield return WaitCombatUnlocked(); // phase-two showcase
            c.TickSwap(Time.time, hero.transform);
            yield return Wait(0.5f);
            Log($"boss-signature: abbot swaps={BossController.Swaps} decoys={AccountDecoy.Shown}");
            yield return Shot("sig_abbot_swap");
            Object.Destroy(abbot);
        }

        var musk = Stage(MuskBossController.BossName, hero, 9f);
        if (musk != null)
        {
            var c = musk.GetComponent<MuskBossController>();
            c.TransformToRobot();
            c.TransformToCar(true);
            yield return WaitCombatUnlocked(); // the car showcase owns the camera and holds the boss
            // Phase 1 (full HP): the next tweet salvo lands after the Mars ping.
            int salvos = MuskBossController.TweetSalvos;
            float until = Time.unscaledTime + MuskBossController.TweetInterval + 0.5f;
            while (MuskBossController.TweetSalvos == salvos && Time.unscaledTime < until) yield return Wait(0.02f);
            if (MuskBossController.TweetSalvos == salvos) c.TickTweets(Time.time, 1f, hero.transform);
            yield return Wait(MuskBossController.MarsPing * 0.6f);
            Log($"boss-signature: musk salvos={MuskBossController.TweetSalvos}");
            yield return Shot("sig_musk_tweets");
            // Phase 2 (below 60 %): the FSD ram drifts off its blue lane.
            yield return WaitCombatUnlocked();
            var mhp = musk.GetComponent<EnemyHealth>();
            if (mhp != null) mhp.TakeDamage(Mathf.CeilToInt(mhp.maxHP * 0.5f));
            Log($"boss-signature: musk hp={(mhp != null ? mhp.HPFraction() : -1f):0.00} phaseTwo={c.PhaseTwo}");
            until = Time.unscaledTime + 8f;
            while (!c.FsdOff && Time.unscaledTime < until) yield return Wait(0.02f);
            yield return Wait(0.15f);
            Log($"boss-signature: musk fsd={c.FsdOff} disengages={MuskBossController.FsdDisengages}");
            yield return Shot("sig_musk_fsd");
            Object.Destroy(musk);
        }

        var altman = Stage(GlasswrightController.BossName, hero, 7f);
        if (altman != null)
        {
            var c = altman.GetComponent<AltmanBossController>();
            c.TransformToRam();
            c.TickSignatures(Time.time, 1f, hero.transform);
            yield return Wait(AltmanBossController.HoardWindup * 0.6f);
            yield return Shot("sig_altman_hoard");
            c.TickSignatures(Time.time, 0.4f, hero.transform);
            yield return Wait(0.4f);
            Log($"boss-signature: altman pillars={c.LivePillars} scale={altman.transform.localScale.x:F2}");
            yield return Shot("sig_altman_pillars");
            foreach (var p in GameObject.FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
                if (p.name.StartsWith(AltmanBossController.PillarPrefix)) Object.Destroy(p.gameObject);
            Object.Destroy(altman);
        }

        var maude = Stage(StoryIds.Thewes, hero, 7f);
        if (maude != null)
        {
            var c = maude.GetComponent<MaudeBossController>();
            c.TransformToBeast();
            c.TickSignatures(Time.time, 0.9f, hero.transform);
            yield return Wait(MaudeBossController.SlowWindup + 0.3f);
            Log($"boss-signature: maude slow={HeroDebuffs.MoveFactor(hero.gameObject):F2}");
            yield return Shot("sig_maude_slow");
            yield return Wait(MaudeBossController.SlowLinger);
            c.TickSignatures(Time.time, 0.4f, hero.transform);
            yield return Wait(MaudeBossController.WallWindup + 0.3f);
            Log($"boss-signature: maude skillsLocked={HeroDebuffs.SkillsLocked(hero.gameObject)}");
            yield return Shot("sig_maude_wall");
            Object.Destroy(maude);
        }

        var jensen = Stage(JensenBossController.BossName, hero, 7f);
        if (jensen != null)
        {
            var c = jensen.GetComponent<JensenBossController>();
            c.TickSignatures(Time.time, hero.transform);
            yield return Wait(JensenBossController.KeynoteWindup * 0.6f);
            yield return Shot("sig_jensen_keynote");
            c.PopGpu();
            c.CheckTransform(0.4f);
            var forms = jensen.GetComponent<BossForms>();
            if (forms != null) forms.Show(BossForms.Form.Monster);
            for (int i = 0; i < 18; i++) c.Filter(5, jensen.transform.position + jensen.transform.forward);
            yield return Wait(JensenBossController.RampInterval);
            c.TickSignatures(Time.time, hero.transform);
            yield return Wait(JensenBossController.RampWindup * 0.6f);
            Log($"boss-signature: jensen gpus={c.GpusLeft} pulses={JensenBossController.RampPulses}");
            yield return Shot("sig_jensen_ramp");
            Object.Destroy(jensen);
        }
        keepAlive = null;
    }

    /// <summary>Copy the named boss in place (also when the gate hid it) and put the hero in front of it.</summary>
    GameObject Stage(string anchor, DiabloClickController hero, float distance)
    {
        GameObject original = null;
        foreach (var t in Resources.FindObjectsOfTypeAll<EnemyHealth>())
            if (t.name == anchor && t.gameObject.scene.IsValid()) { original = t.gameObject; break; }
        if (original == null)
        {
            Log("boss-signature: FAIL no boss " + anchor);
            return null;
        }
        var copy = Object.Instantiate(original, original.transform.position, original.transform.rotation);
        copy.name = anchor + " (signature shot)";
        copy.SetActive(true);
        var dir = copy.transform.forward;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.01f) dir = Vector3.forward;
        TeleportHero(hero, copy.transform.position + dir.normalized * distance);
        Face(hero, -dir);
        Log("boss-signature: staged " + anchor);
        return copy;
    }
}
