using System.Collections;
using UnityEngine;

/// <summary>
/// Shotcheck part (-boss-form-shots, sloplike-hero-boss-redesign K5/K6): per
/// act boss the spawn intro in human form, the same intro after the
/// transform, then close-ups of every form. Musk (A1) switches human, robot
/// and car through his controller.
/// </summary>
public sealed partial class DiabloShotCheck
{
    IEnumerator BossIntroShots(DiabloClickController hero)
    {
        keepAlive = hero.GetComponent<PlayerHealth>();
        var network = Unity.Netcode.NetworkManager.Singleton;
        bool pair = HasArg("-boss-intro-pair");
        if (pair && network.IsServer)
        {
            float until = Time.unscaledTime + 60f;
            while (network.ConnectedClientsIds.Count < 2 && Time.unscaledTime < until) yield return null;
            if (network.ConnectedClientsIds.Count < 2) yield break;
            yield return Wait(2f);
        }
        foreach (var intro in CutsceneDirector.BossIntros)
        {
            foreach (var boss in ActBossGate.Bosses)
            {
                if ((pair && !network.IsServer) || boss.introId != intro.id) continue;
                var quests = new System.Collections.Generic.List<string>();
                foreach (string quest in ActBossGate.RequiredQuests(boss.act))
                    quests.Add(quest + ":" + StoryStatus.Done + ":");
                RunProfile.Story.Merge(string.Join(";", quests));
                RunProfile.Story.TakeChanges();
                ActBossGate.Tick(Time.unscaledTime);
            }
            if ((!pair || network.IsServer) && !ActBossGate.IsGated(intro.id))
                CutsceneDirector.TryStartBossIntro(intro.id, Time.unscaledTime);
            float startDeadline = Time.unscaledTime + (pair ? 60f : 5f);
            while (CutsceneDirector.ActiveId != intro.id && Time.unscaledTime < startDeadline) yield return null;
            if (CutsceneDirector.ActiveId != intro.id)
            {
                Debug.Log("[ShotCheck] FAIL intro did not start: " + intro.id);
                yield break;
            }
            // sloplike-boss-intro-spektakel: one shot per beat (wide opening, close-up, title card).
            float started = Time.unscaledTime;
            yield return Wait(1.3f);
            yield return Shot(intro.id + "_opening");
            while (CutsceneDirector.CurrentShot < 2 && CutsceneDirector.ActiveId == intro.id) yield return null;
            yield return Wait(0.7f);
            if (CutsceneDirector.ActiveId != intro.id) yield break;
            yield return Shot(intro.id + "_closeup");
            while (Time.unscaledTime - started < CutsceneDirector.SlamTime + 0.9f && CutsceneDirector.ActiveId == intro.id) yield return null;
            if (CutsceneDirector.ActiveId != intro.id) yield break;
            Debug.Log($"[ShotCheck] title card {intro.id} visible={BossTitleCard.Visible} art={BossTitleCard.HasArt} frozen={CutsceneDirector.Frozen}");
            yield return Shot(intro.id + "_title");
            EnemyHealth health = null;
            if (pair && network.IsServer)
            {
                health = GameObject.Find(intro.anchorName)?.GetComponent<EnemyHealth>();
                if (!health || !CheckIntroDamage(health, locked: true)) yield break;
            }
            float deadline = started + CutsceneDirector.RunDuration + 1f;
            while (CutsceneDirector.Active && Time.unscaledTime < deadline) yield return null;
            if (CutsceneDirector.Active) yield break;
            if (pair)
            {
                Debug.Log($"[ShotCheck] local finish {intro.id} groupHeld={DiabloNetworkPlayer.GroupIntroHeld}");
                if (health && DiabloNetworkPlayer.GroupIntroHeld && !CheckIntroDamage(health, locked: true)) yield break;
                while (DiabloNetworkPlayer.GroupIntroHeld && Time.unscaledTime < deadline) yield return null;
                if (DiabloNetworkPlayer.GroupIntroHeld) yield break;
                if (health && !CheckIntroDamage(health, locked: false)) yield break;
                Debug.Log($"[ShotCheck] combat released {intro.id}");
            }
            yield return Wait(0.2f);
            yield return Shot(intro.id + "_return");
        }
        keepAlive = null;
    }

    static bool CheckIntroDamage(EnemyHealth health, bool locked)
    {
        int before = health.CurrentHP;
        health.TakeDamage(1);
        bool passed = health.CurrentHP == before - (locked ? 0 : 1);
        Debug.Log($"[ShotCheck] damage probe {health.name}: locked={locked}, HP={before}->{health.CurrentHP}, passed={passed}");
        return passed;
    }

    IEnumerator BossFormShots(DiabloClickController hero)
    {
        keepAlive = hero.GetComponent<PlayerHealth>();
        RunProfile.Act.Unlock(ActProgress.Kiln);
        var musk = GameObject.Find(MuskBossController.BossName);
        if (musk != null)
        {
            var forms = musk.GetComponent<BossForms>();
            var ctrl = musk.GetComponent<MuskBossController>();
            if (ctrl != null) ctrl.enabled = false; // stand still for the close-ups; phases driven below
            yield return CloseUp(hero, musk, BossForms.Form.Human, "a1_musk_human");
            if (ctrl != null) ctrl.TransformToRobot();
            yield return CloseUp(hero, musk, BossForms.Form.Monster, "a1_musk_robot");
            if (ctrl != null) ctrl.TransformToCar(true);
            yield return CloseUp(hero, musk, BossForms.Form.Car, "a1_musk_car");
        }
        else Debug.Log("[ShotCheck] FAIL boss-form: Musk missing");
        RunProfile.Act.CompleteAct();
        yield return IntroAndCloseUps(hero, 2, GlasswrightController.BossName, "a2_altman");
        yield return IntroAndCloseUps(hero, 3, StoryIds.Thewes, "a3_amodei");
        keepAlive = null;
    }

    IEnumerator IntroAndCloseUps(DiabloClickController hero, int act, string anchor, string id)
    {
        var parts = new System.Collections.Generic.List<string>();
        foreach (var q in ActBossGate.RequiredQuests(act)) parts.Add(q + ":" + StoryStatus.Done + ":");
        RunProfile.Story.Merge(string.Join(";", parts));
        RunProfile.Story.TakeChanges();
        ActBossGate.Tick(Time.unscaledTime);
        var boss = GameObject.Find(anchor);
        var forms = boss != null ? boss.GetComponent<BossForms>() : null;
        if (forms == null || !CutsceneDirector.Active)
        {
            Debug.Log($"[ShotCheck] FAIL boss-form: {id} no forms/intro (boss={boss != null} active={CutsceneDirector.Active})");
            yield break;
        }
        yield return Wait(1.4f);
        Debug.Log($"[ShotCheck] boss-form {id}: intro form={forms.Current} banner={CutsceneDirector.BannerText.Replace('\n', '|')}");
        yield return Shot(id + "_intro_human");
        float until = Time.unscaledTime + 8f;
        while (forms.Current != BossForms.Form.Monster && Time.unscaledTime < until) yield return null;
        yield return Wait(0.5f);
        Debug.Log($"[ShotCheck] boss-form {id}: after transform form={forms.Current} transforms={BossForms.Transforms}");
        yield return Shot(id + "_intro_monster");
        yield return new WaitWhile(() => CutsceneDirector.Active);
        yield return Wait(0.3f);
        foreach (var b in boss.GetComponents<MonoBehaviour>())
            if (!(b is BossForms) && !(b is Unity.Netcode.NetworkObject) && !(b is EnemyHealth)) b.enabled = false;
        yield return CloseUp(hero, boss, BossForms.Form.Human, id + "_human");
        yield return CloseUp(hero, boss, BossForms.Form.Monster, id + "_monster");
    }

    IEnumerator CloseUp(DiabloClickController hero, GameObject boss, BossForms.Form form, string shot)
    {
        var forms = boss.GetComponent<BossForms>();
        if (forms != null) forms.Show(form);
        float size = Mathf.Max(1f, boss.transform.lossyScale.y);
        // The camera trails the hero along its yaw: stand the hero just in front of and beside
        // the boss on that axis and turn the boss toward the lens, so the boss fills the frame.
        var camFwd = Quaternion.Euler(0f, hero.yaw, 0f) * Vector3.forward;
        var camRight = Quaternion.Euler(0f, hero.yaw, 0f) * Vector3.right;
        boss.transform.rotation = Quaternion.LookRotation(-camFwd);
        TeleportHero(hero, boss.transform.position - camFwd * (0.6f * size) + camRight * (1.1f * size) + Vector3.up);
        Face(hero, boss.transform.position - hero.transform.position);
        hero.distance = 5f + 2.6f * size;
        hero.pitch = 24f;
        yield return Wait(0.8f);
        Debug.Log($"[ShotCheck] boss-form {shot}: form={(forms != null ? forms.Current.ToString() : "none")} scale={size:F1}");
        yield return Shot(shot);
    }
}
