using UnityEngine;

/// <summary>
/// sloplike-act-four scaffold: Jensen's realm layout constants (Act IV),
/// shared by the editor-side ActFourBuilder and runtime/tests. Zone 5 —
/// the silicon crucible past the Moortor — sits at +900 m X: a black wafer
/// floor, green server-rack rows and humming fan walls. All names are
/// Sloplike-only.
/// </summary>
public static class ActFourZone
{
    public const int ActFour = 5;
    public static readonly Vector3 ZoneOffset = new Vector3(900f, 0f, 0f);
    public const string RootName = "JensenRealmRoot";
    public const string DisplayName = "Jensen's Crucible";
    public const string ShrineId = "Jensen";
    /// <summary>Half-extent of the wafer floor (plane scale 8 = 80 m).</summary>
    public const float Extent = 40f;

    /// <summary>
    /// Moortor-side gate: the crucible mouth stands in the Barrens' south lane
    /// past the Moortor (Thewes' ground), so the hero walks there after H13.
    /// </summary>
    public static readonly Vector3 JensenGatePos = new Vector3(608f, 1f, -24f);
    /// <summary>Arrival at the north edge of the crucible.</summary>
    public static readonly Vector3 JensenArrival = ZoneOffset + new Vector3(0f, 1f, 13f);
    /// <summary>Return gate in the north-west corner.</summary>
    public static readonly Vector3 JensenReturnPos = ZoneOffset + new Vector3(-6f, 1f, 17f);
    /// <summary>Back at the Moortor 3.5 m north of the crucible gate (no bounce).</summary>
    public static readonly Vector3 MoortorReturnArrival = new Vector3(608f, 1f, -20.5f);
    /// <summary>Jensen waits at the south end, behind the fan walls.</summary>
    public static readonly Vector3 JensenPos = ZoneOffset + new Vector3(0f, 0.05f, -14f);
    /// <summary>Waypoint shrine position (north edge, like BarrensLayout).</summary>
    public static readonly Vector3 ShrinePos = ZoneOffset + new Vector3(4.5f, 0f, 12f);

    // ---- Encounters: Silicon Husks (melee packs), Fan Wardens (elites) ----
    public const int HuskCount = 8;
    public const int WardenCount = 2;
    public const string HuskPrefix = "Silicon Husk_";
    public const string WardenPrefix = "Fan Warden_";
    public const int ServerRacks = 8;
    public const int FanWalls = 4;
    const float Y = 0.05f;

    static readonly Vector2[] HuskBase =
    {
        new Vector2(-1.5f, 2f), new Vector2(0f, 2.5f), new Vector2(1.5f, 2f),
        new Vector2(-7f, -3f), new Vector2(-5.5f, -4f), new Vector2(-8.5f, -4.5f),
        new Vector2(9f, -2f), new Vector2(10.5f, -3f),
    };
    static readonly Vector2[] WardenBase = { new Vector2(-3f, -11f), new Vector2(3f, -11f) };

    public static Vector3 HuskAnchor(int i) => ZoneOffset + new Vector3(HuskBase[i].x, Y, HuskBase[i].y);
    public static Vector3 WardenAnchor(int i) => ZoneOffset + new Vector3(WardenBase[i].x, Y, WardenBase[i].y);

    /// <summary>Server-rack row anchors: two facing rows of four, lanes stay open north/south.</summary>
    public static Vector3 RackAnchor(int i)
    {
        int row = i / 4, k = i % 4;
        return ZoneOffset + new Vector3(-9f + k * 6f, 0f, row == 0 ? 6f : -6f);
    }

    /// <summary>
    /// Entry rule: Act III is done (H13 decided) and the Moortor stands open.
    /// Pure and flag-driven (headless-callable); the parameterless overload
    /// reads the live run state.
    /// </summary>
    public static bool EntryOpen(bool h13Decided, bool moortorOpen) => h13Decided && moortorOpen;

    /// <summary>Live entry rule: the H13 decision opens the Crucible.</summary>
    public static bool EntryOpen()
    {
        var finale = RunProfile.Finale;
        if (finale == null) return false;
        return EntryOpen(finale.Decision != ActProgressAkt3.NoDecision, finale.MoortorOpen);
    }

    // ---- Fair-fights arrival plaza (BarrensLayout pattern) ----
    public const float ArrivalPlazaRadius = 5f;
    static bool plazaBreached;

    /// <summary>Waypoint arrival point (shrine + forward offset).</summary>
    public static Vector3 WaypointArrival => ShrinePos + Vector3.up * 0.55f + Vector3.forward * 2f;

    static bool InPlaza(Vector3 heroPos, Vector3 center)
    {
        var d = heroPos - center;
        d.y = 0f;
        return d.magnitude <= ArrivalPlazaRadius;
    }

    /// <summary>True while the hero may stand safely in the crucible entry (headless-callable; latches on exit).</summary>
    public static bool PlazaSafe(Vector3 heroPos)
    {
        var local = heroPos - ZoneOffset;
        if (Mathf.Abs(local.x) > Extent + 5f || Mathf.Abs(local.z) > Extent + 5f) return false;
        if (InPlaza(heroPos, JensenArrival) || InPlaza(heroPos, WaypointArrival))
            return !plazaBreached;
        plazaBreached = true;
        return false;
    }

    /// <summary>Re-arm the plaza (crucible entry, run reset, headless tests).</summary>
    public static void ResetPlaza() => plazaBreached = false;

    public static bool PlazaBreached => plazaBreached;
}
