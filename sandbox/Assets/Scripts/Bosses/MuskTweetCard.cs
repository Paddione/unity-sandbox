using UnityEngine;

/// <summary>
/// Parody tweet card for the Act-I Musk fight (sloplike-act-one-musk-fight D2/D4).
/// An X-style card with an own mark (<see cref="LogoGlyph"/>): no real X logo,
/// no invented factual claims about the person. The flight card brags about the
/// Sloplike ladder (a joke on the known account-boosting story) plus mocking
/// retweets; the victory card is the "ratio" reply. Headless-friendly: static
/// state only, no scene objects, so PlayMode tests assert without UI.
/// </summary>
public static class MuskTweetCard
{
    /// <summary>Own card mark (single glyph, never the X logo).</summary>
    public const string LogoGlyph = "S";

    /// <summary>Flight cards shown this run (test seam: 1g/1h trigger).</summary>
    public static int FlightShown;
    /// <summary>Victory cards shown this run (test seam: 1i trigger).</summary>
    public static int VictoryShown;
    /// <summary>Flight card currently up (dismissed on victory).</summary>
    public static bool FlightVisible;
    /// <summary>Victory card currently up.</summary>
    public static bool VictoryVisible;
    /// <summary>Resolved flight text of the last card (test seam).</summary>
    public static string LastFlightText = "";
    /// <summary>Resolved victory text of the last card (test seam).</summary>
    public static string LastVictoryText = "";

    /// <summary>Flight card body in the active language (D4 1g).</summary>
    public static string FlightText() => Loc.T("musk.tweet.flight");

    /// <summary>Mocking retweets in the active language (D4 1h).</summary>
    public static string[] FlightRetweets() => new[]
    {
        Loc.T("musk.tweet.reply.0"),
        Loc.T("musk.tweet.reply.1"),
        Loc.T("musk.tweet.reply.2"),
    };

    /// <summary>Victory card body in the active language (D4 1i).</summary>
    public static string VictoryText() => Loc.T("musk.tweet.victory");

    /// <summary>Boss drives off: show the bragging card (D4 1g + 1h).</summary>
    public static void ShowFlightTweet()
    {
        if (Application.isPlaying) MuskTweetCardView.Ensure(); // before the count moves, so the view draws it
        FlightShown++;
        FlightVisible = true;
        LastFlightText = FlightText();
        Debug.Log("[Musk] flight tweet shown.");
    }

    /// <summary>Boss at 0 HP: dismiss flight, show the ratio card (D4 1i).</summary>
    public static void ShowVictoryTweet()
    {
        if (Application.isPlaying) MuskTweetCardView.Ensure();
        VictoryShown++;
        FlightVisible = false;
        VictoryVisible = true;
        LastVictoryText = VictoryText();
        Debug.Log("[Musk] victory tweet shown.");
    }

    /// <summary>Reset run state (scene load / headless tests).</summary>
    public static void ResetRun()
    {
        FlightShown = 0;
        VictoryShown = 0;
        FlightVisible = false;
        VictoryVisible = false;
        LastFlightText = "";
        LastVictoryText = "";
    }
}
