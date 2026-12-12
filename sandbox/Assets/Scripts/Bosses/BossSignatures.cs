using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;

/// <summary>Footprint of a signature zone.</summary>
public enum SignatureShape : byte { Ring, Cone, Wall }

/// <summary>What a signature zone does to the hero standing in it.</summary>
public enum SignatureEffect : byte { Damage, Slow, FlaskLock, SkillLock }

/// <summary>
/// sloplike-boss-signature-fights: one telegraphed boss signature zone. The
/// authority decides it, <see cref="BossSignatureRelay"/> fans it out, and
/// every peer resolves it against its own hero (Glasswright pattern).
/// </summary>
public struct SignatureSpec : INetworkSerializable
{
    public SignatureShape shape;
    public SignatureEffect effect;
    public Vector3 center;
    /// <summary>Ring: unused. Cone: aim. Wall: normal (boss toward hero), the wall runs across it.</summary>
    public Vector3 dir;
    /// <summary>Ring radius, cone length or wall length.</summary>
    public float size;
    /// <summary>Cone half-angle in degrees or wall thickness.</summary>
    public float width;
    public float windup;
    /// <summary>Seconds the zone keeps applying its effect after the windup (0: one-shot).</summary>
    public float linger;
    public int damage;
    /// <summary>Slow: move factor. FlaskLock/SkillLock: seconds locked.</summary>
    public float strength;

    public void NetworkSerialize<T>(BufferSerializer<T> s) where T : IReaderWriter
    {
        s.SerializeValue(ref shape);
        s.SerializeValue(ref effect);
        s.SerializeValue(ref center);
        s.SerializeValue(ref dir);
        s.SerializeValue(ref size);
        s.SerializeValue(ref width);
        s.SerializeValue(ref windup);
        s.SerializeValue(ref linger);
        s.SerializeValue(ref damage);
        s.SerializeValue(ref strength);
    }

    public static SignatureSpec Ring(Vector3 at, float radius, float windup, int damage,
        SignatureEffect effect = SignatureEffect.Damage, float strength = 0f, float linger = 0f) =>
        new SignatureSpec
        {
            shape = SignatureShape.Ring, effect = effect, center = at, dir = Vector3.forward, size = radius,
            windup = windup, damage = damage, strength = strength, linger = linger,
        };

    public static SignatureSpec Cone(Vector3 from, Vector3 aim, float length, float halfAngle, float windup, int damage) =>
        new SignatureSpec
        {
            shape = SignatureShape.Cone, effect = SignatureEffect.Damage, center = from, dir = Flat(aim), size = length,
            width = halfAngle, windup = windup, damage = damage,
        };

    public static SignatureSpec Wall(Vector3 at, Vector3 normal, float length, float thickness, float windup, int damage,
        SignatureEffect effect, float strength, float linger) =>
        new SignatureSpec
        {
            shape = SignatureShape.Wall, effect = effect, center = at, dir = Flat(normal), size = length,
            width = thickness, windup = windup, damage = damage, strength = strength, linger = linger,
        };

    public static Vector3 Flat(Vector3 v)
    {
        v.y = 0f;
        return v.sqrMagnitude < 0.0001f ? Vector3.forward : v.normalized;
    }

    /// <summary>Pure rule: is <paramref name="p"/> inside the zone footprint?</summary>
    public bool Contains(Vector3 p)
    {
        var d = p - center;
        d.y = 0f;
        switch (shape)
        {
            case SignatureShape.Ring:
                return d.magnitude <= size;
            case SignatureShape.Cone:
                if (d.magnitude > size) return false;
                if (d.sqrMagnitude < 0.0001f) return true;
                return Vector3.Angle(dir, d) <= width;
            default:
                var across = Vector3.Cross(Vector3.up, dir);
                return Mathf.Abs(Vector3.Dot(d, dir)) <= width * 0.5f && Mathf.Abs(Vector3.Dot(d, across)) <= size * 0.5f;
        }
    }
}

/// <summary>
/// A spawned <see cref="SignatureSpec"/>: telegraph for its windup, then resolve
/// once against the local hero (damage plus effect); lingering zones keep
/// refreshing their effect on a hero inside them.
/// </summary>
public sealed class SignatureZone : MonoBehaviour
{
    public static int Spawned;
    public static int HeroHits;
    public static readonly Dictionary<SignatureEffect, int> Applied = new Dictionary<SignatureEffect, int>();
    /// <summary>Last spawned spec (test seam).</summary>
    public static SignatureSpec Last;

    public SignatureSpec Spec { get; private set; }
    float bornAt;
    bool fired;
    Transform visual;

    public static SignatureZone Spawn(SignatureSpec spec, float now = -1f)
    {
        Spawned++;
        Last = spec;
        var go = new GameObject("SignatureZone_" + spec.shape + "_" + spec.effect);
        go.transform.position = new Vector3(spec.center.x, spec.center.y + 0.06f, spec.center.z);
        var z = go.AddComponent<SignatureZone>();
        z.Spec = spec;
        z.bornAt = now >= 0f ? now : Time.time;
        if (Application.isPlaying) z.visual = BuildVisual(go.transform, spec);
        return z;
    }

    void Update() => Tick(Time.time, HeroLocator.Solo());

    /// <summary>Headless-callable step. True on the frame the zone resolves.</summary>
    public bool Tick(float now, Transform hero)
    {
        float age = now - bornAt;
        if (visual != null)
        {
            float t = Spec.windup > 0f ? Mathf.Clamp01(age / Spec.windup) : 1f;
            visual.localScale = new Vector3(visual.localScale.x, Mathf.Lerp(0.004f, 0.02f, t), visual.localScale.z);
        }
        if (age < Spec.windup) return false;
        bool resolvedNow = false;
        if (!fired)
        {
            fired = true;
            resolvedNow = true;
            if (hero != null && Spec.Contains(hero.position)) Resolve(hero, true);
            DiabloJuice.OnBlast(Spec.center);
        }
        else if (Spec.linger > 0f && hero != null && Spec.Contains(hero.position))
            Resolve(hero, false);
        if (age >= Spec.windup + Spec.linger)
        {
            if (Application.isPlaying) Destroy(gameObject, 0.1f);
            else DestroyImmediate(gameObject);
        }
        return resolvedNow;
    }

    void Resolve(Transform hero, bool impact)
    {
        var hp = hero.GetComponent<PlayerHealth>();
        if (hp == null || hp.CurrentHP <= 0f) return;
        if (impact && Spec.damage > 0)
        {
            int dmg = DifficultyProfile.Current.ScaleDamage(Spec.damage);
            hp.TakeDamage(dmg, Spec.center);
            HeroHits++;
            DiabloJuice.OnPlayerHurt(hero.position, dmg);
        }
        if (Spec.effect == SignatureEffect.Damage) return;
        // Lingering zones refresh a short effect while the hero stands inside.
        float seconds = Spec.effect == SignatureEffect.Slow ? (impact ? 0.6f : 0.3f)
            : impact ? Spec.strength : 0.3f;
        if (impact) Applied[Spec.effect] = (Applied.TryGetValue(Spec.effect, out int n) ? n : 0) + 1;
        HeroDebuffs.Apply(hero.gameObject, Spec.effect, Spec.strength, seconds);
    }

    static readonly Color DamageColor = new Color(1f, 0.35f, 0.12f);

    public static Color ColorFor(SignatureEffect e)
    {
        switch (e)
        {
            case SignatureEffect.Slow: return new Color(0.35f, 0.55f, 1f);
            case SignatureEffect.FlaskLock: return new Color(0.45f, 1f, 0.35f);
            case SignatureEffect.SkillLock: return new Color(1f, 0.95f, 0.75f);
            default: return DamageColor;
        }
    }

    static Transform BuildVisual(Transform parent, SignatureSpec s)
    {
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        GameObject go;
        if (s.shape == SignatureShape.Cone)
        {
            go = new GameObject("ConeTelegraph");
            go.AddComponent<MeshFilter>().sharedMesh = FanMesh(s.size, s.width);
            go.AddComponent<MeshRenderer>();
            go.transform.SetParent(parent, false);
            go.transform.rotation = Quaternion.LookRotation(s.dir);
        }
        else
        {
            go = GameObject.CreatePrimitive(s.shape == SignatureShape.Ring ? PrimitiveType.Cylinder : PrimitiveType.Cube);
            go.name = s.shape == SignatureShape.Ring ? "RingTelegraph" : "WallTelegraph";
            Object.Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            if (s.shape == SignatureShape.Ring)
                go.transform.localScale = new Vector3(s.size * 2f, 0.004f, s.size * 2f);
            else
            {
                go.transform.rotation = Quaternion.LookRotation(s.dir);
                go.transform.localScale = new Vector3(s.size, 0.004f, s.width);
            }
        }
        var r = go.GetComponent<Renderer>();
        if (r != null && shader != null)
        {
            var c = ColorFor(s.effect);
            var m = new Material(shader) { color = c };
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", c * 1.4f);
            r.sharedMaterial = m;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        return go.transform;
    }

    static Mesh FanMesh(float length, float halfAngle)
    {
        const int Segments = 12;
        var verts = new Vector3[Segments + 2];
        var tris = new int[Segments * 3];
        verts[0] = Vector3.zero;
        for (int i = 0; i <= Segments; i++)
        {
            float a = Mathf.Lerp(-halfAngle, halfAngle, i / (float)Segments) * Mathf.Deg2Rad;
            verts[i + 1] = new Vector3(Mathf.Sin(a) * length, 0f, Mathf.Cos(a) * length);
        }
        for (int i = 0; i < Segments; i++)
        {
            tris[i * 3] = 0;
            tris[i * 3 + 1] = i + 1;
            tris[i * 3 + 2] = i + 2;
        }
        var mesh = new Mesh { name = "SignatureCone", vertices = verts, triangles = tris };
        mesh.RecalculateNormals();
        return mesh;
    }

    public static void ResetRun()
    {
        Spawned = 0;
        HeroHits = 0;
        Applied.Clear();
        Last = default;
    }
}

/// <summary>
/// Hero-side signature debuffs: slow (Maude's fields), flask lock (Altman's
/// hoard) and skill lock (Maude's safety walls). Applied on the peer that owns
/// the hero, read by <see cref="DiabloClickController"/>,
/// <see cref="HealingFlask"/> and <see cref="DiabloSkills"/>.
/// </summary>
public sealed class HeroDebuffs : MonoBehaviour
{
    public static int FlaskRefused;
    public static int CastsRefused;

    float slowUntil = float.NegativeInfinity;
    float slowFactor = 1f;
    float flaskLockUntil = float.NegativeInfinity;
    float skillLockUntil = float.NegativeInfinity;

    public static void Apply(GameObject hero, SignatureEffect effect, float strength, float seconds, float now = -1f)
    {
        if (hero == null || effect == SignatureEffect.Damage) return;
        var d = hero.GetComponent<HeroDebuffs>();
        if (d == null) d = hero.AddComponent<HeroDebuffs>();
        if (now < 0f) now = Time.time;
        float until = now + seconds;
        switch (effect)
        {
            case SignatureEffect.Slow:
                d.slowFactor = Mathf.Clamp(strength, 0.2f, 1f);
                d.slowUntil = Mathf.Max(d.slowUntil, until);
                break;
            case SignatureEffect.FlaskLock:
                d.flaskLockUntil = Mathf.Max(d.flaskLockUntil, until);
                break;
            case SignatureEffect.SkillLock:
                d.skillLockUntil = Mathf.Max(d.skillLockUntil, until);
                break;
        }
    }

    public float MoveFactorAt(float now) => now < slowUntil ? slowFactor : 1f;
    public bool FlaskLockedAt(float now) => now < flaskLockUntil;
    public bool SkillsLockedAt(float now) => now < skillLockUntil;

    public static float MoveFactor(GameObject hero)
    {
        var d = hero != null ? hero.GetComponent<HeroDebuffs>() : null;
        return d != null ? d.MoveFactorAt(Time.time) : 1f;
    }

    public static bool FlaskLocked(GameObject hero)
    {
        var d = hero != null ? hero.GetComponent<HeroDebuffs>() : null;
        return d != null && d.FlaskLockedAt(Time.time);
    }

    public static bool SkillsLocked(GameObject hero)
    {
        var d = hero != null ? hero.GetComponent<HeroDebuffs>() : null;
        return d != null && d.SkillsLockedAt(Time.time);
    }

    public static void ResetRun()
    {
        FlaskRefused = 0;
        CastsRefused = 0;
    }
}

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

/// <summary>Boss brains that mirror authority-side signature visuals on clients.</summary>
public interface ISignatureEventSink
{
    void OnSignatureEvent(byte code, Vector3 a, Vector3 b, Vector3 c);
}

/// <summary>
/// The ten boss signatures (Goal D2): two per boss, one per form or phase.
/// <see cref="family"/> names the core mechanic; no two bosses share one
/// (EditMode guard <c>BossSignatureCatalogTests</c>). The bark id is the
/// signature id and plays the first time the signature fires in a fight.
/// </summary>
public static class BossSignatureCatalog
{
    public struct Entry
    {
        public string boss;
        public int slot;
        public string id;
        public string family;
        public string when;

        public Entry(string boss, int slot, string id, string family, string when)
        {
            this.boss = boss;
            this.slot = slot;
            this.id = id;
            this.family = family;
            this.when = when;
        }
    }

    public static readonly Entry[] All =
    {
        new Entry("Abbot", 1, "abbot.grind", "rigid-rotation", "phase 1: slam, slam, slam, then an AFK window taking extra damage"),
        new Entry("Abbot", 2, "abbot.swap", "decoy-swap", "phase 2: account switch to one of three spots, two decoys"),
        new Entry("Musk", 1, "musk.fsd", "drifting-ram", "car form: the ram disengages and drifts off the lane"),
        new Entry("Musk", 2, "musk.tweets", "delayed-barrage", "car form below 60 %: tweet salvos land after a Mars ping"),
        new Entry("Altman", 1, "altman.hoard", "flask-lock", "RAM form: hoard ring locks the flask"),
        new Entry("Altman", 2, "altman.pillars", "growth-pillars", "below 50 %: memory-stick pillars make him grow"),
        new Entry("Maude", 1, "maude.slow", "slow-field", "above 50 %: please-slower fields"),
        new Entry("Maude", 2, "maude.wall", "skill-lock-wall", "below 50 %: safety-report walls refuse skills"),
        new Entry("Jensen", 1, "jensen.keynote", "heat-cone", "human form: keynote heat cone from the back GPUs"),
        new Entry("Jensen", 2, "jensen.ramp", "hit-ramp-pulse", "Leviathan: the-more-you-buy pulse grows with hits taken"),
    };

    /// <summary>First use per fight: bark once (StoryBarks throttles repeats anyway).</summary>
    public static void Announce(HashSet<string> said, string id)
    {
        if (said.Add(id)) StoryBarks.Say(id);
    }
}
