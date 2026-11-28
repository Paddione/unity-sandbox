using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public enum RobotJob { Haul, Sort, Inspect, Stack }

/// <summary>The server locks a work order. All peers animate the same order against server time.</summary>
public sealed class IndustrialRobot : NetworkBehaviour
{
    public RobotJob job;
    public Transform machine, tool, cargo;
    public Renderer[] armor, lamps;
    readonly NetworkVariable<Vector3> destination = new();
    readonly NetworkVariable<double> started = new(-100);
    readonly HashSet<Transform> struck = new();
    readonly List<LineRenderer> lines = new();
    Material ink;
    double localStart = -100;
    Vector3 localDestination;
    Vector3 home;
    int startingHP;
    bool deposited;
    float nextLook;
    List<Transform> participants;
    EnemyHealth health;
    const float Warning = 1.25f, Work = 1.5f, Rest = 2.5f;

    void Start()
    {
        home = transform.position;
        health = GetComponent<EnemyHealth>();
        var shell = job switch
        {
            RobotJob.Sort => new Color(.76f, .70f, .58f),
            RobotJob.Inspect => new Color(.43f, .49f, .52f),
            RobotJob.Stack => new Color(.15f, .14f, .18f),
            _ => new Color(.50f, .34f, .19f)
        };
        Tint(armor, shell);
        Tint(lamps, new Color(1f,.60f,.24f));
        var shader = Shader.Find("Sprites/Default");
        if (shader) ink = new Material(shader);
        for (int i = 0; i < 4; i++)
        {
            var line = new GameObject("Work outline").AddComponent<LineRenderer>();
            line.transform.SetParent(transform, false);
            line.sharedMaterial = ink;
            line.startColor = line.endColor = new Color(1,.60f,.24f);
            line.startWidth = line.endWidth = .09f;
            line.enabled = false;
            lines.Add(line);
        }
    }

    static void Tint(Renderer[] parts, Color color)
    {
        var block = new MaterialPropertyBlock();
        block.SetColor("_BaseColor", color);
        block.SetColor("_Color", color);
        foreach (var part in parts) part.SetPropertyBlock(block);
    }

    public override void OnDestroy()
    {
        if (ink != null) Destroy(ink);
        base.OnDestroy();
    }

    void Update()
    {
        bool authority = !IsSpawned || IsServer;
        double now = IsSpawned ? NetworkManager.ServerTime.Time : Time.timeAsDouble;
        double begin = IsSpawned ? started.Value : localStart;
        float age = (float)(now - begin);
        Vector3 spot = IsSpawned ? destination.Value : localDestination;
        if (age >= Warning + Work + Rest)
        {
            Pose(0, spot, false);
            if (!authority || Time.time < nextLook) return;
            nextLook = Time.time + .35f;
            Transform target = null;
            float nearest = 8f;
            participants = HeroLocator.AllHeroes();
            foreach (var hero in participants)
            {
                float distance = Vector3.Distance(hero.position, transform.position);
                if (distance >= nearest || KilnLayout.PlazaSafe(hero.position) || BarrensLayout.PlazaSafe(hero.position)) continue;
                target = hero;
                nearest = distance;
            }
            if (!target) return;
            localDestination = Destination(target.position);
            localStart = now;
            startingHP = health.CurrentHP;
            struck.Clear();
            deposited = false;
            if (IsSpawned) { destination.Value = localDestination; started.Value = now; }
            return;
        }
        if (authority && job == RobotJob.Stack && age < Warning && health.CurrentHP < startingHP)
        {
            localStart = now - Warning - Work;
            if (IsSpawned) started.Value = localStart;
            // A cancelled order never creates cover in its recovery phase.
            localDestination = transform.position;
            if (IsSpawned) destination.Value = localDestination;
            return;
        }
        bool active = age >= Warning && age < Warning + Work;
        Pose(age, spot, true);
        if (!authority || !active || participants == null) return;
        if (job == RobotJob.Stack || job == RobotJob.Sort)
        {
            if (deposited || age < Warning + Work * .5f) return;
            deposited = true;
        }
        foreach (var hero in participants)
        {
            if (!hero || !hero.gameObject.activeInHierarchy || struck.Contains(hero) || !Hits(hero.position, spot)) continue;
            struck.Add(hero);
            if (job == RobotJob.Inspect)
            {
                foreach (var enemy in Physics.OverlapSphere(transform.position, 10))
                    if (enemy.TryGetComponent<EnemyAttack>(out var attacker))
                        ThreatTable.BookDamage(attacker.gameObject, hero, 12);
            }
            else hero.GetComponent<PlayerHealth>().TakeDamage(DifficultyProfile.Current.ScaleDamage(3), machine.position);
        }
    }

    Vector3 Destination(Vector3 target)
    {
        Vector3 origin = transform.position;
        target.y = origin.y;
        if (job == RobotJob.Haul) return origin + transform.forward * 6;
        if (job == RobotJob.Stack) return origin + transform.right * (Vector3.Dot(target-origin, transform.right) < 0 ? -2.4f : 2.4f);
        if (job == RobotJob.Inspect) return origin + (target-origin).normalized * 8;
        return target;
    }

    bool Hits(Vector3 hero, Vector3 spot)
    {
        hero.y = spot.y;
        if (job == RobotJob.Haul) return (hero-machine.position).sqrMagnitude < 1.7f;
        if (job != RobotJob.Inspect) return Mathf.Abs(hero.x-spot.x) < 1 && Mathf.Abs(hero.z-spot.z) < 1;
        var delta = hero-transform.position;
        if (delta.magnitude > 8 || Vector3.Angle(spot-transform.position, delta) > 25) return false;
        return !Physics.Raycast(transform.position + Vector3.up, delta.normalized, out var hit, delta.magnitude,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) || hit.collider.GetComponentInParent<PlayerHealth>() != null;
    }

    void Pose(float age, Vector3 spot, bool order)
    {
        var origin = home;
        bool warn = order && age < Warning;
        float work = Mathf.Clamp01((age-Warning)/Work);
        float recovery = Mathf.Clamp01((age-Warning-Work)/Rest);
        float reach = order ? Mathf.Sin(Mathf.PI * work) : 0;
        if (job == RobotJob.Haul)
            transform.position = Vector3.Lerp(origin, spot, order ? work * (1-recovery) : 0);
        if (job == RobotJob.Sort || job == RobotJob.Stack)
            tool.position = Vector3.Lerp(origin + Vector3.up*2, spot + Vector3.up*.7f, reach);
        if (job == RobotJob.Stack)
        {
            bool placed = order && work >= .5f && (spot-origin).sqrMagnitude > 1;
            cargo.gameObject.SetActive(placed);
            if (placed) cargo.position = spot + Vector3.up*.7f;
        }
        if (job == RobotJob.Inspect && order && (spot-origin).sqrMagnitude > .01f)
            machine.rotation = Quaternion.LookRotation(spot-origin);
        foreach (var line in lines) line.enabled = false;
        if (!warn && !(job == RobotJob.Inspect && order && work < 1)) return;
        Vector3 up = Vector3.up*.08f;
        if (job == RobotJob.Haul)
        {
            for (int i=0;i<2;i++) {
                var side = transform.right*(i==0 ? -.9f : .9f);
                Stroke(i, origin+side+up, spot+side+up);
            }
        }
        else if (job == RobotJob.Inspect)
        {
            var left = Quaternion.Euler(0,-25,0)*(spot-origin);
            var right = Quaternion.Euler(0,25,0)*(spot-origin);
            Stroke(0, origin+up, ScanEdge(origin,left)+up, ScanEdge(origin,spot-origin)+up, ScanEdge(origin,right)+up, origin+up);
        }
        else
        {
            for (int i=0;i<4;i++)
            {
                Vector3 x = Vector3.right*(i%2==0 ? 1 : -1);
                Vector3 z = Vector3.forward*(i<2 ? 1 : -1);
                float arm = job == RobotJob.Sort ? 1 : .45f;
                Stroke(i,spot+up+x+z*(1-arm),spot+up+x+z,spot+up+x*(1-arm)+z);
            }
        }
    }

    static Vector3 ScanEdge(Vector3 origin, Vector3 ray)
    {
        if (Physics.Raycast(origin + Vector3.up, ray.normalized, out var hit, ray.magnitude,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) &&
            !hit.collider.GetComponentInParent<PlayerHealth>())
            return origin + ray.normalized * hit.distance;
        return origin + ray;
    }

    void Stroke(int index, params Vector3[] points)
    {
        var line = lines[index];
        line.enabled = true;
        line.positionCount = points.Length;
        line.SetPositions(points);
    }
}
