/// <summary>
/// Sloplike intro cutscene text (sloplike-intro-cutscene). Own domain file so
/// <c>LocCatalog.Story.cs</c> (story packet) stays untouched. All strings are
/// Sloplike (no Cinderreach terms) for rebrand-clean. Lookup: <see cref="IntroText"/>
/// carries its own index because <c>LocCatalog.Domains()</c> is owned by the
/// story packet and must not be edited here.
/// Narration follows the GOAL Objective verbatim; the 5070-Ti-fuer-700-Euro
/// beat follows D4 verbatim ("freudiges Detail zu Beginn").
/// </summary>
public static partial class LocCatalog
{
    static readonly Entry[] Intro =
    {
        E("intro.beat1.title", "DIE VIER OVERLORDS", "THE FOUR OVERLORDS"),
        E("intro.beat1.line", "Vier Overlords sichern sich mit KI-Geld je ein Reich. Sie nennen Klickarbeit Intelligenz und verkaufen sie als Wunder.", "Four overlords claim one realm each with AI money. They call click-work intelligence and sell it as a miracle."),
        E("intro.beat2.title", "DIE BILDSCHIRME", "THE SCREENS"),
        E("intro.beat2.line", "Die Massen hängen an Bildschirmen voller Italian Brainrot und singen mit: Tröte, Tasse, Turnschuh.", "The masses hang on screens full of Italian Brainrot and sing along: trumpet, cup, sneaker."),
        E("intro.beat3.title", "DIE KLICKER", "THE CLICKERS"),
        E("intro.beat3.line", "Hinter den Bildschirmen sitzen ganz normale Leute und klicken. Sie sind müde, sie sind freundlich, und sie bekommen zu wenig Geld.", "Behind the screens sit perfectly ordinary people, clicking. They are tired, they are kind, and they are paid too little."),
        E("intro.beat4.title", "DIE WAHRHEIT", "THE TRUTH"),
        E("intro.beat4.line", "Nur der Protagonist sieht die Wahrheit: Kein Wunder, nur Arbeit. Kein Geist, nur Hände.", "Only the protagonist sees the truth: no miracle, just work. No ghost, just hands."),
        E("intro.beat5.title", "DER SCHWUR", "THE OATH"),
        E("intro.beat5.line", "Freudiges Detail zu Beginn: Der Protagonist bekommt die 5070 Ti für nur 700 Euro. Darauf schwört er: Zum Release kauft er sie. Für 700 Euro.", "A joyful detail at the start: the protagonist gets the 5070 Ti for only 700 euros. That is his oath: at release, he buys it. For 700 euros."),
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
            return lang == Loc.English ? e.en : e.de;
        return Loc.T(key);
    }

    public static bool HasKey(string key) { Ensure(); return key != null && index.ContainsKey(key); }
    public static int Count { get { Ensure(); return index.Count; } }
}
