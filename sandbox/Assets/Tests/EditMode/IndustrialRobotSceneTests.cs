using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;

public class IndustrialRobotSceneTests
{
    [Test]
    public void CampaignContainsSevenRobotJobsPlusPack()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/DiabloZone.unity", OpenSceneMode.Single);
        var all = Object.FindObjectsByType<IndustrialRobot>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        Assert.AreEqual(10, all.Length);
        var jobs = new HashSet<RobotJob>();
        var singles = new List<IndustrialRobot>();
        var pack = new List<IndustrialRobot>();
        foreach (var robot in all)
        {
            jobs.Add(robot.job);
            Assert.IsTrue(robot.CompareTag("Husk"), robot.name);
            Assert.IsNotNull(robot.GetComponent<EnemyHealth>(), robot.name);
            Assert.IsNotNull(robot.GetComponent<Collider>(), robot.name);
            Assert.IsNotEmpty(robot.armor, robot.name);
            Assert.IsNotEmpty(robot.lamps, robot.name);
            Assert.IsNotNull(robot.machine, robot.name);
            if (robot.job == RobotJob.Stack)
                Assert.IsNotNull(robot.cargo.GetComponent<Collider>(), robot.name);
            if (robot.name.Contains("Rudel")) pack.Add(robot);
            else singles.Add(robot);
        }
        CollectionAssert.AreEquivalent(System.Enum.GetValues(typeof(RobotJob)), jobs);
        // One single per job, each outside the 8 m activation range of the others.
        Assert.AreEqual(7, singles.Count);
        for (int i = 0; i < singles.Count; i++)
            for (int j = i + 1; j < singles.Count; j++)
            {
                var a = singles[i].transform.position;
                var b = singles[j].transform.position;
                a.y = b.y = 0;
                Assert.Greater(Vector3.Distance(a, b), 8f, singles[i].name + " vs " + singles[j].name);
            }
        // The north-east Barrens pack mirrors the three new jobs; it is saved active so NGO spawns it,
        // and RobotGroupGate hides it at runtime.
        Assert.AreEqual(3, pack.Count);
        var packJobs = new HashSet<RobotJob>();
        foreach (var robot in pack)
        {
            Assert.IsTrue(packJobs.Add(robot.job), robot.name);
            Assert.IsTrue(robot.gameObject.activeSelf, robot.name);
            Assert.AreEqual("Robot Pack", robot.transform.parent.name, robot.name);
        }
        CollectionAssert.AreEquivalent(new[] { RobotJob.Boxer, RobotJob.Hound, RobotJob.Drone }, packJobs);
        var gate = Object.FindObjectsByType<RobotGroupGate>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        Assert.AreEqual(1, gate.Length);
        Assert.AreEqual(3, gate[0].singles.Count);
        Assert.AreEqual(3, gate[0].members.Count);
    }
}
