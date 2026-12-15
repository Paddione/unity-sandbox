using System.Collections;
using System.Linq;
using UnityEngine;

/// <summary>
/// Shotcheck part (-sector-shots, sloplike-sector-runs criterion 5): terminal
/// window, a running tier with HUD and elite, the cleared arena with the chest,
/// and the spilled reward. The hero is kept alive; waves are cleared by script.
/// </summary>
public sealed partial class DiabloShotCheck
{
    IEnumerator SectorShots(DiabloClickController hero)
    {
        SectorRun.SaveOnClear = false;
        RunProfile.SectorUnlocked = true;
        RunProfile.SectorBest = 30; // K2/K4: tier 30 unlocked, paging back to tier 1, loot phase at tier 30
        keepAlive = hero.GetComponent<PlayerHealth>();
        var terminal = SectorTerminal.Ensure();
        if (terminal == null) { Log("FAIL no sector terminal"); yield break; }
        ZoneTravel.TeleportHero(hero.gameObject, terminal.transform.position + new Vector3(2f, 0.1f, -1.5f));
        yield return Wait(1.0f);
        yield return Shot("sector_terminal_world");
        terminal.Use(hero.gameObject);
        yield return Wait(0.4f);
        yield return Shot("sector_terminal_panel");
        while (terminal.UI.CanPageBack) { terminal.UI.PageBack(); yield return Wait(0.2f); }
        terminal.UI.SelectTier(1);
        yield return Wait(0.3f);
        Log($"sector terminal first={terminal.UI.FirstVisibleTier} selected={terminal.UI.SelectedTier}");
        yield return Shot("sector_terminal_tier1");
        while (terminal.UI.CanPageForward) { terminal.UI.PageForward(); yield return Wait(0.1f); }
        terminal.UI.SelectTier(30);
        yield return Wait(0.3f);
        yield return Shot("sector_terminal_tier30");

        var run = terminal.UI.StartSelected();
        if (run == null) { Log("FAIL sector run did not start"); yield break; }
        yield return Wait(0.3f); // tier 30 kills within a frame: keepAlive heals once per frame
        yield return Shot("sector_wave1");
        for (int w = 0; w < 2; w++)
        {
            foreach (var e in run.WaveEnemies.ToList())
                if (e != null && !e.IsDead) e.TakeDamage(e.CurrentHP + 999);
            yield return Wait(0.2f);
        }
        yield return Wait(0.3f);
        yield return Shot("sector_wave3_warden");
        foreach (var e in run.WaveEnemies.ToList())
            if (e != null && !e.IsDead) e.TakeDamage(e.CurrentHP + 999);
        yield return Wait(1.5f);
        if (run.Cache == null) { Log("FAIL sector not cleared"); yield break; }
        ZoneTravel.TeleportHero(hero.gameObject, run.Cache.transform.position + new Vector3(0f, 0.6f, 2.5f));
        yield return Wait(1.0f);
        yield return Shot("sector_cleared_chest");
        run.Cache.Use(hero.gameObject);
        yield return Wait(1.0f);
        yield return Shot("sector_chest_loot");
        Log($"sector tier={run.Tier} best={RunProfile.SectorBest} spilled={SectorCache.ItemsSpilled}");
        yield return Wait(SectorRun.ReturnDelay + 1f);
        // K4: the loot phase waits for the player; nobody is sent home by a timer.
        Log($"sector loot state={run.State}");
        yield return Shot("sector_loot_return_button");
        SectorRun.RequestReturnLocal();
        yield return Wait(SectorRun.ReturnDelay + 1f);
        yield return Shot("sector_back_home");
        keepAlive = null;
    }
}
