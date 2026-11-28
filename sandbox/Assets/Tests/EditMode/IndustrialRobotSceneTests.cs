using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;

public class IndustrialRobotSceneTests
{
    [Test]
    public void CampaignContainsFourDistinctTargetableMachines()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/DiabloZone.unity", OpenSceneMode.Single);
        var jobs = new HashSet<RobotJob>();
        foreach (var robot in Object.FindObjectsByType<IndustrialRobot>(FindObjectsSortMode.None))
        {
            Assert.IsTrue(jobs.Add(robot.job), robot.name);
            Assert.IsTrue(robot.CompareTag("Husk"), robot.name);
            Assert.IsNotNull(robot.GetComponent<EnemyHealth>(), robot.name);
            Assert.IsNotNull(robot.GetComponent<Collider>(), robot.name);
            Assert.IsNotEmpty(robot.armor);
            Assert.IsNotEmpty(robot.lamps);
            Assert.IsNotNull(robot.machine);
            if (robot.job == RobotJob.Stack)
                Assert.IsNotNull(robot.cargo.GetComponent<Collider>());
        }
        CollectionAssert.AreEquivalent(System.Enum.GetValues(typeof(RobotJob)), jobs);
    }
}
