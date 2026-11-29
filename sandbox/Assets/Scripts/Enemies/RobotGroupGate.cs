using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Opens the Barrens robot pack once the three single robots have fallen.
/// The members stay active in the saved scene, because NGO only finds active
/// in-scene NetworkObjects. The gate hides them at runtime, on a co-op client
/// only after they spawned (<see cref="ActBossGate.MayHide"/>). Every peer
/// decides on its own: a fallen single is destroyed everywhere.
/// </summary>
public sealed class RobotGroupGate : MonoBehaviour
{
    public List<IndustrialRobot> singles = new();
    public List<GameObject> members = new();
    bool open;

    public bool Open => open;

    static bool Down(IndustrialRobot single)
    {
        if (single == null || !single.gameObject.activeInHierarchy) return true;
        var health = single.GetComponent<EnemyHealth>();
        return health == null || health.CurrentHP <= 0;
    }

    void Update()
    {
        if (!open)
        {
            open = true;
            foreach (var single in singles)
                if (!Down(single)) { open = false; break; }
        }
        foreach (var member in members)
        {
            if (member == null) continue;
            if (open) { if (!member.activeSelf) member.SetActive(true); }
            else if (member.activeSelf && ActBossGate.MayHide(member)) member.SetActive(false);
        }
    }
}
