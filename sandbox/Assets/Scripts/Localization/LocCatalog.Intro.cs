/// <summary>
/// Campaign opening and creature dialogue.
/// </summary>
public static partial class LocCatalog
{
    static readonly Entry[] Intro =
    {
        E("intro.beat1.title", "Werbetafel", "Billboard"),
        E("intro.beat1.line", "GeForce 5070 Ti. Ab heute für 700 €.", "GeForce 5070 Ti. On sale today for €700."),
        E("intro.beat2.title", "Du", "You"),
        E("intro.beat2.line", "Und für die Karte bin ich extra früh aufgestanden.", "I got up early for that card."),
        E("intro.beat3.title", "Linus · Funk", "Linus · Radio"),
        E("intro.beat3.line", "Das ist unser Wagen. Laut Lieferdienst sind die Karten angekommen.", "That’s our van. The courier says the cards were delivered."),
        E("intro.beat4.title", "Du", "You"),
        E("intro.beat4.line", "Hier ist keine einzige.", "There’s not a single one here."),
        E("intro.beat5.title", "Linus · Funk", "Linus · Radio"),
        E("intro.beat5.line", "Hol den Fahrtenschreiber aus dem Fahrerhaus. Dann sehen wir, wo der Wagen gehalten hat.", "Get the recorder from the cab. It’ll tell us where the van stopped."),
        E("intro.handoff", "Sprich mit Linus über den Lieferwagen.", "Talk to Linus about the van."),
        E("intro.skip", "Überspringen (Leertaste / Esc / Klick)", "Skip (Space / Esc / Click)"),
        E("intro.banner.new", "SLOPLIKE — INTRO", "SLOPLIKE — INTRO"),
        E("brainrot.tutenfante.name", "Tutenfante Brüllo", "Tutenfante Brullo"),
        E("brainrot.tutenfante.line", "Tröööt, ich bin die Tute, Elefant mit Trompeten-Mute! Tröööt!", "Tooooot, I'm the horn, elephant with a trumpet born! Tooooot!"),
        E("brainrot.krawallina.name", "Kaffeemöwe Krawallina", "Krawallina the Coffee Gull"),
        E("brainrot.krawallina.line", "Schlürf, schlürf, Möwe mit der Tasse, Kaffee-Kreischen, volle Kasse! Schlürf!", "Slurp, slurp, gull with the cup, coffee screech, fill it up! Slurp!"),
        E("brainrot.schlappo.name", "Turnschuhtiger Schlappo", "Schlappo the Sneaker Tiger"),
        E("brainrot.schlappo.line", "Quietsch, quietsch, Tiger-Schuh im Lauf, Sohle platt, ich geb nicht auf! Quietsch!", "Squeak, squeak, tiger shoe on the run, sole worn flat, I never run! Squeak!"),
    };
}

/// <summary>Own lookup for the intro domain (see file doc).</summary>
public static class IntroText
{
    static System.Collections.Generic.Dictionary<string, LocCatalog.Entry> index;

    static void Ensure()
    {
        if (index != null) return;
        index = new System.Collections.Generic.Dictionary<string, LocCatalog.Entry>();
        var f = typeof(LocCatalog).GetField("Intro", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
        var arr = (LocCatalog.Entry[])f.GetValue(null);
        foreach (var e in arr) index[e.key] = e;
    }

    public static string Get(string key, string lang = null)
    {
        Ensure();
        if (key != null && index.TryGetValue(key, out var e))
            return (lang ?? Loc.Language) == Loc.English ? e.en : e.de;
        return Loc.T(key);
    }

    public static string Speaker(int beatIndex) => Get($"intro.beat{beatIndex + 1}.title");

    public static bool HasKey(string key) { Ensure(); return key != null && index.ContainsKey(key); }
    public static int Count { get { Ensure(); return index.Count; } }
}
