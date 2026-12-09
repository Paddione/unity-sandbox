using NUnit.Framework;
using UnityEngine;

/// <summary>sloplike-balance-progression: autoplay warps never land on a zone gate trigger.</summary>
public class AutoplayNavGateTests
{
    GameObject gate;

    [TearDown]
    public void Teardown()
    {
        if (gate != null) Object.DestroyImmediate(gate);
    }

    [Test]
    public void NearGate_SeesGateTriggerOnlyWithinClearance()
    {
        gate = new GameObject("TestGate");
        gate.transform.position = new Vector3(500f, 0f, 500f);
        var box = gate.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.size = new Vector3(2f, 2f, 2f);
        gate.AddComponent<ZoneGate>();
        Physics.SyncTransforms();
        Assert.IsTrue(AutoplayNav.NearGate(new Vector3(500f, 0f, 500f)), "on the trigger");
        Assert.IsTrue(AutoplayNav.NearGate(new Vector3(502.5f, 0f, 500f)), "within clearance of the trigger edge");
        Assert.IsFalse(AutoplayNav.NearGate(new Vector3(500f + 1f + AutoplayNav.GateClearance + 1f, 0f, 500f)), "clear of the gate");
    }
}
