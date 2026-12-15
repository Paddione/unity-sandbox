/// <summary>Player text, domain 'contract' (sloplike-deutsch-story).</summary>
public static partial class LocCatalog
{
    static readonly Entry[] Contract =
    {
        E("contract.line.offer", "{0}  —  {1}  —  {2} Gold", "{0} — zone {1} — {2} gold"),
        E("contract.line.active", "{0}  —  {1}  —  {2} Gold  —  {3}", "{0} — zone {1} — {2} gold — {3}"),
        E("contract.status.active", "offen", "Active"),
        E("contract.status.complete", "erledigt", "Complete"),
        E("contract.status.claimed", "abgeholt", "Claimed"),
        // sloplike-ui-tooltips
        E("contract.tip.hunt.body", "Besiege das markierte Ziel im Sektor {0} — die Prämie wartet am Brett.", "Defeat the marked target in sector {0} — the reward waits at the board."),
        E("contract.tip.recovery.body", "Finde das Ziel im Sektor {0} und untersuche es — die Prämie wartet am Brett.", "Find and examine the target in sector {0} — the reward waits at the board."),
        E("contract.tip.claim.body", "{0} Gold bei Abgabe am Brett.", "{0} gold on hand-in at the board."),
    };
}
