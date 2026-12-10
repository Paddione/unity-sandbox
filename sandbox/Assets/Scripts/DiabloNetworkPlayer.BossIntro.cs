using Unity.Netcode;
using UnityEngine;

public sealed partial class DiabloNetworkPlayer
{
    // Each connected owner gets the same encounter ticket. The server alone clears it
    // after receiving matching receipts from everyone still in the session.
    readonly NetworkVariable<Vector2Int> bossIntro = new NetworkVariable<Vector2Int>();
    static Vector2Int encounter;
    static int sequence;
    static DiabloNetworkPlayer localIntroOwner;
    Vector2Int receipt;
    Vector2Int watching;
    Vector2Int playingTicket;
    bool reported;

    public static bool GroupIntroHeld => Diablo.NetcodeListening() && (encounter != Vector2Int.zero ||
        (localIntroOwner != null && localIntroOwner.IsSpawned && localIntroOwner.bossIntro.Value != Vector2Int.zero));

    public static bool BeginGroupIntro(int index)
    {
        var nm = NetworkManager.Singleton;
        if (nm == null || !nm.IsServer || encounter != Vector2Int.zero || nm.ConnectedClientsIds.Count == 0) return false;
        encounter = new Vector2Int(++sequence, index + 1);
        PollGroupIntro();
        return true;
    }

    public static void PollGroupIntro()
    {
        var nm = NetworkManager.Singleton;
        if (nm == null || !nm.IsListening || !nm.IsServer || encounter == Vector2Int.zero) return;
        bool finished = true;
        foreach (var client in nm.ConnectedClientsList)
        {
            var owner = client.PlayerObject != null ? client.PlayerObject.GetComponent<DiabloNetworkPlayer>() : null;
            if (owner == null || !owner.IsSpawned) { finished = false; continue; }
            owner.bossIntro.Value = encounter;
            if (owner.receipt != encounter) finished = false;
        }
        if (!finished) return;
        if (nm.ConnectedClientsIds.Count == 0) return; // resume the encounter on the next join
        CutsceneDirector.GroupWatched(CutsceneDirector.BossIntros[encounter.y - 1].id);
        foreach (var p in Live)
            if (p && p.IsSpawned) p.bossIntro.Value = Vector2Int.zero;
        encounter = Vector2Int.zero;
    }

    internal static void ResetGroupIntro()
    {
        encounter = Vector2Int.zero;
        localIntroOwner = null;
        if (!Diablo.NetcodeListening() || !NetworkManager.Singleton.IsServer) return;
        foreach (var p in Live)
            if (p && p.IsSpawned) p.bossIntro.Value = Vector2Int.zero;
    }

    void TickOwnedIntro()
    {
        localIntroOwner = this;
        var ticket = bossIntro.Value;
        if (watching != ticket)
        {
            watching = ticket;
            reported = false;
        }
        if (ticket == Vector2Int.zero || reported || CutsceneDirector.Active) return;
        playingTicket = ticket;
        CutsceneDirector.PlayGroupIntro(ticket.y - 1, Time.unscaledTime);
    }

    internal static void WatchedGroupIntro()
    {
        var owner = localIntroOwner;
        if (!owner || !owner.IsSpawned || owner.playingTicket == Vector2Int.zero || owner.playingTicket != owner.bossIntro.Value) return;
        owner.reported = true;
        owner.WatchedIntroServerRpc(owner.playingTicket);
    }

    [ServerRpc]
    void WatchedIntroServerRpc(Vector2Int ticket)
    {
        if (ticket == Vector2Int.zero || ticket != encounter || ticket != bossIntro.Value || receipt == ticket) return;
        receipt = ticket;
        Debug.Log($"[BossIntro] {CutsceneDirector.BossIntros[ticket.y - 1].id} watched by {OwnerClientId} (encounter {ticket.x}).");
        PollGroupIntro();
    }
}
