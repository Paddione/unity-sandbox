using UnityEngine;
using Unity.Netcode;

/// <summary>
/// Co-op fan-out for boss signatures (sloplike-boss-signature-fights D5): the
/// brain runs on the authority, zones and visual events reach the clients per
/// ClientRpc. Without a spawned relay (solo, tests) everything stays local.
/// </summary>
public sealed class BossSignatureRelay : NetworkBehaviour
{
    /// <summary>Does this peer decide the boss's signatures?</summary>
    public static bool Authority(GameObject boss)
    {
        var r = boss != null ? boss.GetComponent<BossSignatureRelay>() : null;
        if (r != null && r.IsSpawned) return r.IsServer;
        return Diablo.IsLocalAuthority();
    }

    /// <summary>Spawn the zone here and on every client.</summary>
    public static SignatureZone Cast(GameObject boss, SignatureSpec spec)
    {
        var r = boss != null ? boss.GetComponent<BossSignatureRelay>() : null;
        if (r != null && r.IsSpawned && r.IsServer) r.ZoneClientRpc(spec);
        return SignatureZone.Spawn(spec);
    }

    /// <summary>Send a visual event (swap, growth, GPU pop) to the clients' <see cref="ISignatureEventSink"/>.</summary>
    public static void Event(GameObject boss, byte code, Vector3 a, Vector3 b, Vector3 c)
    {
        var r = boss != null ? boss.GetComponent<BossSignatureRelay>() : null;
        if (r != null && r.IsSpawned && r.IsServer) r.EventClientRpc(code, a, b, c);
    }

    [ClientRpc]
    void ZoneClientRpc(SignatureSpec spec)
    {
        if (IsServer) return;
        SignatureZone.Spawn(spec);
    }

    [ClientRpc]
    void EventClientRpc(byte code, Vector3 a, Vector3 b, Vector3 c)
    {
        if (IsServer) return;
        foreach (var s in GetComponents<ISignatureEventSink>()) s.OnSignatureEvent(code, a, b, c);
    }
}
