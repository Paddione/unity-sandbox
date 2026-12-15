using Unity.Netcode;
using UnityEngine;

/// <summary>
/// Sector return vote relay (sloplike-run-review-polish K4). The host runs the
/// sector and the vote; clients in the arena vote through their player object,
/// see the group's readiness and travel home on their own machine.
/// </summary>
public sealed partial class DiabloNetworkPlayer
{
    /// <summary>Client: vote to leave the sector (no-op solo and on the host).</summary>
    public static void RequestSectorReturn()
    {
        var relay = LocalRelay();
        if (relay != null && !relay.IsServer) relay.SubmitSectorReturnServerRpc();
    }

    [ServerRpc]
    void SubmitSectorReturnServerRpc()
    {
        if (SectorRun.Active != null) SectorRun.Active.MarkReady(OwnerClientId);
    }

    /// <summary>Host → everyone: vote members, ready members, trip started.</summary>
    public void SendSectorVote(ulong[] members, ulong[] ready, bool leaving)
    {
        if (!IsServer || !IsSpawned) return;
        SectorVoteClientRpc(members, ready, leaving);
    }

    [ClientRpc]
    void SectorVoteClientRpc(ulong[] members, ulong[] ready, bool leaving)
    {
        if (IsServer) return; // the host shows the vote in its own sector HUD
        SectorReturnPrompt.ShowClient(members, ready, leaving, NetworkManager.Singleton.LocalClientId);
    }

    /// <summary>Host → one member: the group is ready, travel home now.</summary>
    public void SendSectorReturnHome(ulong clientId)
    {
        if (!IsServer || !IsSpawned) return;
        SectorReturnHomeClientRpc(new ClientRpcParams
        {
            Send = new ClientRpcSendParams { TargetClientIds = new[] { clientId } },
        });
    }

    [ClientRpc]
    void SectorReturnHomeClientRpc(ClientRpcParams rpcParams = default)
    {
        SectorReturnPrompt.HideClient();
        var hero = GameObject.Find(HeroName);
        var spawn = GameObject.Find("CoopSpawn_0");
        if (hero != null) ZoneTravel.TeleportHero(hero, spawn != null ? spawn.transform.position : new Vector3(0f, 0.1f, 11f));
    }
}
