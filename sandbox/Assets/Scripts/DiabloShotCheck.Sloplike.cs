using System.Collections;
using UnityEngine;

/// <summary>
/// Shotcheck part (-sloplike-shots): the in-game proofs of the Sloplike goals.
/// Title and main menu with crest (rebrand K4), a new campaign with the
/// Normalo hero (protagonist-evolution K1), the intro cutscene beats
/// (intro-cutscene K4), Musk's tweet card (act-one-musk-fight K2), Altman's
/// three no-fight visits (story-rewrite K4) and Jensen in person and as the
/// Leather Leviathan in the Crucible (act-four K2). -menu-only stops after
/// the menu shot (legacy-save run: nothing is played or saved).
/// </summary>
public sealed partial class DiabloShotCheck
{
    const string SloplikeFlag = "-sloplike-shots";
    const string MenuOnlyFlag = "-menu-only";

    IEnumerator SloplikeShots(DiabloClickController hero)
    {
        keepAlive = hero.GetComponent<PlayerHealth>();
        yield return MenuShots();
        if (HasArg(MenuOnlyFlag))
        {
            keepAlive = null;
            yield break;
        }
        yield return NewCampaignShots(hero);
        yield return MuskTweetShots(hero);
        yield return AltmanVisitShots(hero);
        yield return JensenShots(hero);
        keepAlive = null;
    }

    IEnumerator MenuShots()
    {
        var go = new GameObject("ShotCheckTitle");
        var ui = go.AddComponent<ClassSelectUI>();
        ui.SetOpen(true);
        yield return Wait(1.2f);
        Log($"sloplike menu: product={Application.productName} saved={SaveService.HasSave()} hero={RunProfile.Hero.heroName}");
        yield return Shot("sloplike_title_menu");
        ui.SetOpen(false);
        yield return Wait(0.6f);
        Destroy(go);
        var pauseGo = new GameObject("ShotCheckPause");
        var pause = pauseGo.AddComponent<PauseMenuUI>();
        pause.SetOpen(true);
        yield return Wait(0.4f);
        yield return Shot("sloplike_pause_menu");
        pause.SetOpen(false);
        Destroy(pauseGo);
    }

    IEnumerator NewCampaignShots(DiabloClickController hero)
    {
        float dist = hero.distance, pitch = hero.pitch;
        hero.distance = 6.5f;
        hero.pitch = 22f;
        yield return Wait(0.8f);
        var look = hero.GetComponentInChildren<SkinnedMeshRenderer>();
        Log($"sloplike new campaign: class={RunProfile.ClassId} gender={RunProfile.Hero.gender} mesh={(look != null ? look.sharedMesh?.name : "none")}");
        yield return Shot("new_campaign_normalo");
        hero.distance = dist;
        hero.pitch = pitch;

        IntroCutscene.ResetRun();
        RunProfile.Story?.Flags.Remove(IntroCutscene.SeenFlag);
        bool started = IntroCutsceneView.Begin(resumedFromSave: false);
        Log($"sloplike intro: started={started}");
        if (!started) yield break;
        yield return Wait(1.2f);
        yield return Shot("intro_beat1");
        var view = Object.FindFirstObjectByType<IntroCutsceneView>();
        float until = Time.unscaledTime + 12f;
        while (IntroCutscene.Active && IntroCutscene.BeatIndex < IntroCutsceneView.CreatureBeat && Time.unscaledTime < until) yield return null;
        yield return Wait(1.0f);
        Log($"sloplike intro beat2: creatures={(view != null ? view.CreatureCount : -1)}");
        yield return Shot("intro_beat2_brainrot");
        until = Time.unscaledTime + 12f;
        while (IntroCutscene.Active && IntroCutscene.BeatIndex < 3 && Time.unscaledTime < until) yield return null;
        yield return Wait(1.0f);
        yield return Shot("intro_beat4_vow");
        IntroCutscene.Skip();
        yield return Wait(0.4f);
    }

    IEnumerator MuskTweetShots(DiabloClickController hero)
    {
        RunProfile.Act.Unlock(ActProgress.Kiln);
        var musk = GameObject.Find(MuskBossController.BossName);
        if (musk == null)
        {
            Log("sloplike tweet: FAIL Musk missing");
            yield break;
        }
        var ctrl = musk.GetComponent<MuskBossController>();
        if (ctrl != null) ctrl.enabled = false;
        int flights = MuskTweetCard.FlightShown;
        if (ctrl != null)
        {
            ctrl.TransformToRobot();
            ctrl.TransformToCar(true);
        }
        if (MuskTweetCard.FlightShown == flights) MuskTweetCard.ShowFlightTweet();
        Log($"sloplike tweet: flight={MuskTweetCard.FlightShown} card={MuskTweetCard.FlightVisible}");
        yield return CloseUp(hero, musk, BossForms.Form.Car, "a1_musk_tweet_flight");
        MuskTweetCard.ShowVictoryTweet();
        yield return Wait(0.6f);
        yield return Shot("a1_musk_tweet_victory");
        var card = Object.FindFirstObjectByType<MuskTweetCardView>();
        if (card != null) Destroy(card.gameObject); // keep later shots clear
    }

    IEnumerator AltmanVisitShots(DiabloClickController hero)
    {
        var go = GameObject.Find(AltmanVisitor.ObjectName);
        var visitor = go != null ? go.GetComponent<AltmanVisitor>() : null;
        if (visitor == null)
        {
            Log("sloplike altman: FAIL visitor missing");
            yield break;
        }
        visitor.enabled = false; // driven below, no live poll in between
        var camFwd = Quaternion.Euler(0f, hero.yaw, 0f) * Vector3.forward;
        string[] tags = { "2a", "2b", "2c" };
        Vector3[] spots = { new Vector3(-8f, 1f, 14f), new Vector3(10f, 1f, 4f), new Vector3(2f, 1f, -10f) };
        for (int i = 0; i < tags.Length; i++)
        {
            TeleportHero(hero, BarrensLayout.BarrensOffset + spots[i]);
            Face(hero, camFwd);
            hero.distance = 9f;
            hero.pitch = 26f;
            yield return Wait(0.4f);
            visitor.Appear(i, hero.transform);
            // Frame him beside the hero, facing the lens (the visit spot itself lies ahead, off-screen).
            var camRight = Quaternion.Euler(0f, hero.yaw, 0f) * Vector3.right;
            var spot = hero.transform.position + camRight * 2.4f - camFwd * 0.6f;
            spot.y = 0.05f;
            visitor.transform.position = spot;
            visitor.transform.rotation = Quaternion.LookRotation(-camFwd);
            yield return Wait(1.4f);
            Log($"sloplike altman visit {tags[i]}: visible={visitor.Visible} at={visitor.transform.position}");
            yield return Shot("a2_altman_visit_" + tags[i]);
            visitor.Hide();
        }
    }

    IEnumerator JensenShots(DiabloClickController hero)
    {
        yield return Wait(9f); // let Altman's 2c subtitle run out before the Crucible
        RunProfile.Act = ActProgress.FromSave(ActProgress.Barrens, true, true, null);
        RunProfile.Finale.OpenMoortor(RunProfile.Act);
        RunProfile.Finale.DefeatFinalBoss();
        RunProfile.Finale.Decide(true);
        bool open = RunProfile.Act.TryUnlockCrucible(RunProfile.Finale);
        TeleportHero(hero, ActFourZone.JensenArrival);
        yield return Wait(0.8f);
        Log($"sloplike crucible: open={open} zone={ZoneMap.IndexAt(hero.transform.position)}");
        yield return Shot("a4_crucible_arrival");
        yield return IntroAndCloseUps(hero, 4, JensenBossController.BossName, "a4_jensen");
    }
}
