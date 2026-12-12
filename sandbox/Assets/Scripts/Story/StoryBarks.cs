using System.Collections.Generic;
using UnityEngine;

/// <summary>One voiced line outside the dialog window: boss words in a fight, narration on a story beat.</summary>
public sealed class StoryBark
{
    public readonly string id;
    /// <summary>Speaker id (npc.&lt;id&gt;.name) or "n" for narration.</summary>
    public readonly string speaker;
    readonly string key;

    /// <param name="key">Catalog/voice key when it is not "bark." + id (boss beats such as intro.jensen.4b).</param>
    public StoryBark(string id, string speaker, string key = null)
    {
        this.id = id;
        this.speaker = speaker;
        this.key = key;
    }

    public string Key => key ?? "bark." + id;
}

/// <summary>
/// Barks (sloplike-story-voice): the bosses speak the lines the story bible
/// gives them, and two story beats without a talk get a narrated line. Callers
/// fire <see cref="Say"/>; the local <see cref="StoryDirector"/> shows the
/// subtitle and plays the clip. The same bark repeats at most every
/// <see cref="RepeatSeconds"/>, so a phase change replicated twice stays one line.
/// </summary>
public static class StoryBarks
{
    public const string Abbot = "abbot", Glasswright = "glasswright";
    public const float RepeatSeconds = 20f;

    public static readonly StoryBark[] All =
    {
        new StoryBark("abbot.phase2", Abbot),
        new StoryBark("abbot.death", Abbot),
        new StoryBark("glasswright.phase2", Glasswright),
        new StoryBark("glasswright.death", Glasswright),
        new StoryBark("h4.start", "n"),
        new StoryBark("h7.done", "n"),
        // Akt I Vertiefung S3: Ofen/Wacht — Erzähler bei Jorins Strang (Spitzen,
        // Knechte). Laufen über OnKill, gedrosselt wie Bossrufe.
        new StoryBark("lancer.fall", "n"),
        new StoryBark("thrall.fall", "n"),
        // Akt II Vertiefung S2: Brache — Erzähler bei H18/H19-Aktivierung (R4/R5-Funde).
        new StoryBark("sehglas.find", "n"),
        new StoryBark("scherben.find", "n"),
        // sloplike-story-throughline: Linus liest die Allokationsscheine per Funk (H23 erledigt).
        new StoryBark("h23.done", "ottilie"),
        // sloplike-story-rewrite D4/D5/D6 + sloplike-act-four D4: the CEO bosses speak in the fight.
        // Callers pass the full catalog key; Get matches id or key.
        new StoryBark("altman.2a", "altman"),
        new StoryBark("altman.2b", "altman"),
        new StoryBark("altman.2c", "altman"),
        new StoryBark("altman.reveal", "altman"),
        new StoryBark("maude.3d", "maude"),
        new StoryBark("maude.3e", "maude"),
        new StoryBark("maude.3f", "maude"),
        new StoryBark("jensen.4b", "jensen", "intro.jensen.4b"),
        new StoryBark("jensen.4c", "jensen", "boss.jensen.4c"),
        new StoryBark("jensen.4d", "jensen", "pointe.jensen.4d"),
        // sloplike-boss-signature-fights: one line per boss signature, said on its first use.
        new StoryBark("abbot.grind", Abbot),
        new StoryBark("abbot.swap", Abbot),
        new StoryBark("musk.fsd", "musk"),
        new StoryBark("musk.tweets", "musk"),
        new StoryBark("altman.hoard", "altman"),
        new StoryBark("altman.pillars", "altman"),
        new StoryBark("maude.slow", "maude"),
        new StoryBark("maude.wall", "maude"),
        new StoryBark("jensen.keynote", "jensen"),
        new StoryBark("jensen.ramp", "jensen"),
    };

    static readonly Queue<StoryBark> pending = new Queue<StoryBark>();
    static readonly Dictionary<string, float> lastSaid = new Dictionary<string, float>();

    /// <summary>Test counter: barks accepted by <see cref="Say"/>.</summary>
    public static int said;

    public static StoryBark Get(string id)
    {
        foreach (var b in All) if (b.id == id || b.Key == id) return b;
        return null;
    }

    /// <summary>
    /// Co-op seam (sloplike-group-quest-map): set by the network layer, called
    /// for every bark this process accepts; the host forwards it to all clients,
    /// so everyone hears the boss, not only who received the phase event.
    /// </summary>
    public static System.Action<string> Relay;

    /// <summary>Queues bark <paramref name="id"/> unless it was said within <see cref="RepeatSeconds"/>.</summary>
    public static bool Say(string id)
    {
        if (!Accept(id)) return false;
        Relay?.Invoke(id);
        return true;
    }

    /// <summary>A bark the host relayed: queued like <see cref="Say"/> but never sent on.</summary>
    public static bool SayRemote(string id)
    {
        relayed++;
        Debug.Log($"[Story] bark {id} relayed by the host.");
        return Accept(id);
    }

    /// <summary>Test counter: barks that arrived from the host.</summary>
    public static int relayed;

    static bool Accept(string id)
    {
        var bark = Get(id);
        if (bark == null) return false;
        float now = Time.realtimeSinceStartup;
        if (lastSaid.TryGetValue(id, out var t) && now - t < RepeatSeconds) return false;
        lastSaid[id] = now;
        said++;
        if (pending.Count < 4) pending.Enqueue(bark);
        return true;
    }

    /// <summary>Death bark for a boss kill target (<see cref="StoryIds.KillTarget"/> form).</summary>
    public static void OnKill(string killTarget)
    {
        if (killTarget == StoryIds.Abbot) Say("abbot.death");
        else if (killTarget == StoryIds.Glasswright) Say("glasswright.death");
        else if (killTarget == StoryIds.AshLancer) Say("lancer.fall");
        else if (killTarget == StoryIds.CinderThrall) Say("thrall.fall");
    }

    public static bool TryTake(out StoryBark bark)
    {
        if (pending.Count > 0) { bark = pending.Dequeue(); return true; }
        bark = null;
        return false;
    }

    public static void ResetForTests()
    {
        pending.Clear();
        lastSaid.Clear();
        said = 0;
        relayed = 0;
    }
}
