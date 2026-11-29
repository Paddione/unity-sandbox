using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class IndustrialRobotTests
{
    GameObject body, hero, wall;
    float oldScale;

    [SetUp]
    public void SetUp()
    {
        oldScale = Time.timeScale;
        Time.timeScale = 3;
        body = new GameObject("Test machine");
        body.transform.position = new Vector3(135,0,135);
        body.AddComponent<EnemyHealth>().SetTier(18, LootTier.Normal);
        hero = new GameObject("Test operator");
        hero.transform.position = body.transform.position + Vector3.forward*3;
        hero.AddComponent<PlayerHealth>();
    }

    IndustrialRobot StartJob(RobotJob job)
    {
        var robot = body.AddComponent<IndustrialRobot>();
        robot.job = job;
        robot.machine = new GameObject("Machine").transform;
        robot.machine.SetParent(body.transform, false);
        robot.tool = new GameObject("Tool").transform;
        robot.tool.SetParent(robot.machine,false);
        robot.cargo = new GameObject("Rack").transform;
        robot.cargo.SetParent(robot.machine,false);
        robot.armor = robot.lamps = new Renderer[0];
        return robot;
    }

    [TearDown]
    public void TearDown()
    {
        Time.timeScale = oldScale;
        Object.DestroyImmediate(body);
        Object.DestroyImmediate(hero);
        if (wall) Object.DestroyImmediate(wall);
    }

    [UnityTest]
    public IEnumerator HaulerCrossesLaneAndHitsOnlyOnce()
    {
        StartJob(RobotJob.Haul);
        var hp = hero.GetComponent<PlayerHealth>();
        float before = hp.CurrentHP;
        yield return new WaitForSeconds(2.65f);
        Assert.That(body.transform.position.z, Is.GreaterThan(139));
        Assert.That(hp.CurrentHP, Is.EqualTo(before-DifficultyProfile.Current.ScaleDamage(3)));
    }

    [UnityTest]
    public IEnumerator SortingTargetStaysLockedWhenHeroStepsAside()
    {
        StartJob(RobotJob.Sort);
        yield return new WaitForSeconds(.5f);
        Assert.IsTrue(body.GetComponentInChildren<LineRenderer>().enabled);
        var hp = hero.GetComponent<PlayerHealth>();
        float before = hp.CurrentHP;
        hero.transform.position += Vector3.right*2;
        yield return new WaitForSeconds(1.8f);
        Assert.AreEqual(before,hp.CurrentHP);
    }

    [UnityTest]
    public IEnumerator InspectionNeedsSightToAlertAnotherEnemy()
    {
        StartJob(RobotJob.Inspect);
        wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.transform.position = body.transform.position + new Vector3(0,1,1.5f);
        var observer = wall.AddComponent<EnemyAttack>();
        observer.enabled = false;
        yield return new WaitForSeconds(1.6f);
        Assert.IsNull(wall.GetComponent<ThreatTable>());
        wall.transform.position += Vector3.right*3;
        yield return new WaitForSeconds(.5f);
        Assert.AreEqual(hero.transform,wall.GetComponent<ThreatTable>().TopSource());
    }

    [UnityTest]
    public IEnumerator BoxerFacesTargetAndHitsTheFirstSector()
    {
        StartJob(RobotJob.Boxer);
        hero.transform.position = body.transform.position + Vector3.left*2f;
        var hp = hero.GetComponent<PlayerHealth>();
        float before = hp.CurrentHP;
        yield return new WaitForSeconds(2.6f);
        Assert.That(hp.CurrentHP, Is.EqualTo(before-DifficultyProfile.Current.ScaleDamage(3)));
    }

    [UnityTest]
    public IEnumerator BoxerMissesWhoStepsBehindItsLockedFacing()
    {
        StartJob(RobotJob.Boxer);
        hero.transform.position = body.transform.position + Vector3.forward*2f;
        var hp = hero.GetComponent<PlayerHealth>();
        float before = hp.CurrentHP;
        yield return new WaitForSeconds(.5f);
        hero.transform.position = body.transform.position - Vector3.forward*2f;
        yield return new WaitForSeconds(2.6f);
        Assert.AreEqual(before, hp.CurrentHP);
    }

    [UnityTest]
    public IEnumerator HoundCircleMustBeLeftBeforeStomp()
    {
        StartJob(RobotJob.Hound);
        hero.transform.position = body.transform.position + Vector3.forward*4f;
        var hp = hero.GetComponent<PlayerHealth>();
        float before = hp.CurrentHP;
        yield return new WaitForSeconds(4.2f);
        Assert.AreEqual(before, hp.CurrentHP);
        hero.transform.position = body.transform.position + Vector3.forward*1f;
        yield return new WaitForSeconds(6f);
        Assert.That(hp.CurrentHP, Is.EqualTo(before-DifficultyProfile.Current.ScaleDamage(3)));
    }

    [UnityTest]
    public IEnumerator DroneRingHitsWhoStaysInFront()
    {
        StartJob(RobotJob.Drone);
        hero.transform.position = body.transform.position + Vector3.forward*3.5f;
        var hp = hero.GetComponent<PlayerHealth>();
        float before = hp.CurrentHP;
        yield return new WaitForSeconds(3f);
        Assert.That(hp.CurrentHP, Is.EqualTo(before-DifficultyProfile.Current.ScaleDamage(3)));
    }

    [UnityTest]
    public IEnumerator DroneGapBehindTheLockedFacingShelters()
    {
        StartJob(RobotJob.Drone);
        hero.transform.position = body.transform.position + Vector3.forward*3.5f;
        var hp = hero.GetComponent<PlayerHealth>();
        float before = hp.CurrentHP;
        yield return new WaitForSeconds(.5f);
        hero.transform.position = body.transform.position - Vector3.forward*3.5f;
        yield return new WaitForSeconds(2.6f);
        Assert.AreEqual(before, hp.CurrentHP);
    }

    [UnityTest]
    public IEnumerator RackCanBeInterruptedThenPlacesCoverOnNextOrder()
    {
        var robot = StartJob(RobotJob.Stack);
        yield return new WaitForSeconds(.4f);
        body.GetComponent<EnemyHealth>().TakeDamage(1);
        yield return new WaitForSeconds(1.8f);
        Assert.IsFalse(robot.cargo.gameObject.activeSelf);
        yield return new WaitForSeconds(3.6f);
        Assert.IsTrue(robot.cargo.gameObject.activeSelf);
    }
}
