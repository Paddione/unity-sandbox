using System.Text;
using UnityEngine;

/// <summary>
/// sloplike-feel-polish: one entry point per player-facing moment. <see cref="Fire"/> plays the
/// channels <see cref="FeelCatalog"/> lists for the event and counts every channel it ran, so
/// tests and the (team) autoplay can prove the feedback reached each machine. Channels played
/// somewhere else (a client's mirrored hit reaction) report through <see cref="Note"/>.
/// </summary>
public static class Feel
{
    static readonly int EventCount = System.Enum.GetValues(typeof(FeelEvent)).Length;
    static readonly int[,] counts = new int[EventCount, FeelCatalog.Channels.Length];

    public const float HitTrauma = 0.22f;
    public const float CritTrauma = 0.4f;
    public const float LevelUpTrauma = 0.25f;
    public const float RareDropTrauma = 0.15f;
    public const float DeathTrauma = 0.7f;

    static int Index(FeelChannel ch)
    {
        for (int i = 0; i < FeelCatalog.Channels.Length; i++)
            if (FeelCatalog.Channels[i] == ch) return i;
        return -1;
    }

    public static int Count(FeelEvent e, FeelChannel ch)
    {
        int i = Index(ch);
        return i < 0 ? 0 : counts[(int)e, i];
    }

    /// <summary>All events' runs of one channel.</summary>
    public static int Total(FeelChannel ch)
    {
        int i = Index(ch), n = 0;
        if (i < 0) return 0;
        for (int e = 0; e < EventCount; e++) n += counts[e, i];
        return n;
    }

    /// <summary>A channel of <paramref name="e"/> ran outside <see cref="Fire"/>.</summary>
    public static void Note(FeelEvent e, FeelChannel ch)
    {
        int i = Index(ch);
        if (i >= 0) counts[(int)e, i]++;
    }

    public static void ResetRun() => System.Array.Clear(counts, 0, counts.Length);

    /// <summary>"vfx=12 sound=9 motion=3 ui=7 camera=4 | Hit=V40,U40,M38,C40 …" for the autoplay log.</summary>
    public static string Summary()
    {
        var sb = new StringBuilder();
        foreach (var ch in FeelCatalog.Channels)
            sb.Append(ch.ToString().ToLowerInvariant()).Append('=').Append(Total(ch)).Append(' ');
        sb.Append('|');
        foreach (var entry in FeelCatalog.All)
        {
            sb.Append(' ').Append(entry.evt).Append('=');
            bool first = true;
            foreach (var ch in FeelCatalog.Channels)
            {
                if ((entry.channels & ch) == 0) continue;
                if (!first) sb.Append(',');
                sb.Append(ch.ToString()[0]).Append(Count(entry.evt, ch));
                first = false;
            }
        }
        return sb.ToString();
    }

    /// <summary>
    /// Play <paramref name="e"/> at <paramref name="at"/>. <paramref name="subject"/> is the
    /// thing it happened to (struck husk, levelling hero; may be null), <paramref name="amount"/>
    /// the damage, gold or zone index, <paramref name="label"/> an optional caption.
    /// </summary>
    public static void Fire(FeelEvent e, Vector3 at, GameObject subject = null, float amount = 0f,
        bool crit = false, string label = null)
    {
        switch (e)
        {
            case FeelEvent.Pickup:
                Sound(e, DiabloAudio.PlayLoot);
                Vfx(e, () => DiabloJuice.Glint(at + Vector3.up, 10, 2.2f));
                Ui(e, () => DiabloJuice.ShowText(at + Vector3.up * 2.1f, string.IsNullOrEmpty(label) ? "+" : label,
                    DiabloPalette.Parchment, 0.8f));
                break;
            case FeelEvent.Gold:
                Sound(e, DiabloAudio.PlayGold);
                Vfx(e, () => DiabloJuice.Glint(at + Vector3.up * 0.6f, 8, 1.8f));
                Ui(e, () =>
                {
                    DiabloJuice.ShowText(at + Vector3.up * 2.0f, Loc.F("hud.gold.gain", Mathf.RoundToInt(amount)), DiabloPalette.TrimGold);
                    DiabloLifeGlobe.PopGold();
                });
                break;
            case FeelEvent.RareDrop:
            {
                var tint = LootDrop.ColorFor((ItemRarity)Mathf.RoundToInt(amount)); // amount = rarity
                Sound(e, DiabloAudio.PlayRareDrop);
                Vfx(e, () => DiabloJuice.Glint(at + Vector3.up * 0.4f, 26, 3.2f));
                Ui(e, () => FeelHud.Flash(new Color(tint.r, tint.g, tint.b, 1f), 0.16f, 0.45f));
                Shake(e, at, RareDropTrauma);
                break;
            }
            case FeelEvent.Hit:
            {
                // Numbers, spray, ring and trauma share DiabloJuice's tuned recipe.
                int dmg = Mathf.RoundToInt(amount);
                DiabloJuice.OnEnemyHit(at, dmg, crit);
                Note(e, FeelChannel.Vfx);
                if (DiabloSettings.ShowDamageNumbers) Note(e, FeelChannel.Ui);
                Note(e, FeelChannel.Camera);
                var eh = subject != null ? subject.GetComponent<EnemyHealth>() : null;
                if (eh != null && !eh.IsDead && eh.CurrentHP > 0)
                {
                    eh.PlayHitReaction();
                    Note(e, FeelChannel.Motion);
                }
                break;
            }
            case FeelEvent.EnemyDeath:
                Sound(e, DiabloAudio.PlayDeath);
                DiabloJuice.OnEnemyDeath(at);
                Note(e, FeelChannel.Vfx);
                Note(e, FeelChannel.Camera);
                break;
            case FeelEvent.PlayerHurt:
                if (PlayerHealth.EvadedThisFrame) return; // the dash swallowed it: no feedback at all
                Sound(e, DiabloAudio.PlayHurt);
                DiabloJuice.OnPlayerHurt(at, amount);
                Note(e, FeelChannel.Vfx);
                if (DiabloSettings.ShowDamageNumbers) Note(e, FeelChannel.Ui);
                Note(e, FeelChannel.Camera);
                break;
            case FeelEvent.LevelUp:
            {
                Sound(e, DiabloAudio.PlayLevelUp);
                Vfx(e, () =>
                {
                    DiabloAmbience.LevelPillar(at);
                    DiabloJuice.Glint(at + Vector3.up * 1.2f, 28, 3.6f);
                });
                var prog = subject != null ? subject.GetComponent<DiabloProgression>() : null;
                if (prog != null && prog.PlayLevelUpMoment()) Note(e, FeelChannel.Ui);
                Shake(e, at, LevelUpTrauma);
                break;
            }
            case FeelEvent.QuestComplete:
                Sound(e, DiabloAudio.PlayQuest);
                Vfx(e, () => DiabloJuice.Glint(at + Vector3.up * 1.4f, 18, 2.8f));
                Ui(e, () => FeelHud.Flash(DiabloPalette.GoldBright, 0.14f, 0.6f));
                break;
            case FeelEvent.ZoneChange:
                Sound(e, DiabloAudio.PlayGate);
                Vfx(e, () => DiabloJuice.Dust(at, 18));
                Ui(e, () =>
                {
                    FeelHud.Flash(Color.black, 1f, 0.45f);
                    FeelHud.Banner(label ?? ActProgress.ZoneName(Mathf.RoundToInt(amount)));
                });
                break;
            case FeelEvent.WaypointTravel:
                Sound(e, DiabloAudio.PlayShrine);
                Vfx(e, () => DiabloJuice.Glint(at + Vector3.up, 20, 2.6f));
                Ui(e, () =>
                {
                    FeelHud.Flash(Color.black, 1f, 0.45f);
                    if (!string.IsNullOrEmpty(label)) FeelHud.Banner(label);
                });
                break;
            case FeelEvent.PlayerDeath:
                Sound(e, DiabloAudio.PlayPlayerDeath);
                Vfx(e, () =>
                {
                    DiabloJuice.Dust(at + Vector3.up * 0.8f, 26);
                    DiabloJuice.Spray(at + Vector3.up, 28);
                });
                Ui(e, () => FeelHud.Flash(DiabloPalette.Blood, 0.45f, 0.8f));
                Shake(e, at, DeathTrauma);
                break;
            case FeelEvent.Respawn:
                Sound(e, DiabloAudio.PlayHeal);
                Vfx(e, () => DiabloJuice.Glint(at + Vector3.up, 22, 2.4f));
                Ui(e, () => FeelHud.Flash(Color.black, 1f, 0.7f));
                break;
        }
    }

    static void Sound(FeelEvent e, System.Action play)
    {
        play();
        Note(e, FeelChannel.Sound);
    }

    static void Vfx(FeelEvent e, System.Action play)
    {
        if (!Application.isPlaying) return;
        play();
        Note(e, FeelChannel.Vfx);
    }

    static void Ui(FeelEvent e, System.Action play)
    {
        if (!Application.isPlaying) return;
        play();
        Note(e, FeelChannel.Ui);
    }

    static void Shake(FeelEvent e, Vector3 at, float trauma)
    {
        DiabloJuice.AddTrauma(at, trauma);
        Note(e, FeelChannel.Camera);
    }
}
