using UnityEngine;

/// <summary>
/// Marker on the runtime summon prefab (<see cref="DiabloNetworkBootstrap.SummonPrefabName"/>):
/// counts every summoned husk that appears on this peer, so a co-op client can
/// prove the host's spawns reach it (sloplike-enemy-variety).
/// </summary>
public sealed class SummonedMinion : MonoBehaviour
{
    public static int Seen;

    public static void ResetRun() => Seen = 0;

    void Start()
    {
        Seen++;
        Debug.Log($"[Summon] {name} appeared (seen={Seen}).");
    }
}
