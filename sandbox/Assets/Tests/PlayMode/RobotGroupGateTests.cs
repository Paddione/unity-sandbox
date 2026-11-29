using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class RobotGroupGateTests
{
    GameObject pack;
    RobotGroupGate gate;
    readonly List<GameObject> singles = new();
    readonly List<GameObject> members = new();

    [SetUp]
    public void SetUp()
    {
        pack = new GameObject("Robot Pack");
        gate = pack.AddComponent<RobotGroupGate>();
        foreach (var job in new[] { RobotJob.Boxer, RobotJob.Hound, RobotJob.Drone })
        {
            var single = new GameObject("Single " + job);
            single.transform.position = new Vector3(135, 0, 120 + singles.Count * 10);
            single.AddComponent<EnemyHealth>().SetTier(18, LootTier.Normal);
            var robot = single.AddComponent<IndustrialRobot>();
            robot.job = job;
            robot.machine = new GameObject("Machine").transform;
            robot.machine.SetParent(single.transform, false);
            robot.armor = robot.lamps = new Renderer[0];
            singles.Add(single);
            gate.singles.Add(robot);
            // Saved active like the scene; the gate hides it on its first frame.
            var member = new GameObject(job + " \u00b7 Rudel");
            members.Add(member);
            gate.members.Add(member);
        }
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(pack);
        foreach (var single in singles) Object.DestroyImmediate(single);
        foreach (var member in members) Object.DestroyImmediate(member);
        singles.Clear();
        members.Clear();
    }

    [UnityTest]
    public IEnumerator MembersActivateOnlyAfterAllSinglesDie()
    {
        yield return new WaitForSeconds(.5f);
        foreach (var member in members) Assert.IsFalse(member.activeSelf);
        singles[0].GetComponent<EnemyHealth>().TakeDamage(999);
        yield return new WaitForSeconds(.5f);
        foreach (var member in members) Assert.IsFalse(member.activeSelf);
        singles[1].GetComponent<EnemyHealth>().TakeDamage(999);
        singles[2].GetComponent<EnemyHealth>().TakeDamage(999);
        yield return new WaitForSeconds(.5f);
        foreach (var member in members) Assert.IsTrue(member.activeSelf);
        Assert.IsTrue(gate.Open);
    }
}
