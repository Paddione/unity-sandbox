using UnityEngine;

/// <summary>
/// sloplike-hero-boss-redesign D8: an act boss carries its human form and its
/// monster form (Musk also the e-car) as renderer groups bound to the same
/// KayKit Skeleton_Warrior bones (BossFormsBuilder), so the husk animations
/// drive every form. Exactly one group is visible. The spawn intro
/// (<see cref="CutsceneDirector.TryStartSpawnIntro"/>) shows the human form,
/// plays <see cref="spawnLineKey"/> and transforms into the monster form; the
/// fight only ever sees the monster form. Bosses whose intro already played in
/// an earlier session start in <see cref="initial"/> (monster).
/// </summary>
public sealed class BossForms : MonoBehaviour
{
    public enum Form { Human, Monster, Car }

    public Renderer[] human = new Renderer[0];
    public Renderer[] monster = new Renderer[0];
    public Renderer[] car = new Renderer[0];
    /// <summary>Form shown on scene load (fight form unless a controller drives the forms).</summary>
    public Form initial = Form.Monster;
    /// <summary>Loc/voice key the human form says in the spawn intro (empty: no intro line).</summary>
    public string spawnLineKey = "";
    /// <summary>Loc key of the human form's name, shown before the spawn line (F5).</summary>
    public string speakerKey = "";
    /// <summary>Fraction of the spawn intro after which the human form transforms.</summary>
    public float transformAt = 0.45f;

    public Form Current { get; private set; }
    /// <summary>Human-to-monster transforms this run (test seam).</summary>
    public static int Transforms;

    void Awake() => Show(initial);

    public Renderer[] Group(Form f) => f == Form.Human ? human : f == Form.Car ? car : monster;

    /// <summary>Show exactly one form group; the others are hidden.</summary>
    public void Show(Form f)
    {
        Current = f;
        foreach (Form g in System.Enum.GetValues(typeof(Form)))
            foreach (var r in Group(g))
                if (r != null) r.enabled = g == f;
    }

    /// <summary>True when the form has at least one renderer.</summary>
    public bool Has(Form f) => Group(f).Length > 0;

    /// <summary>Spawn intro start: the human form appears.</summary>
    public void BeginIntro()
    {
        if (Has(Form.Human)) Show(Form.Human);
    }

    /// <summary>Spawn intro transform: human into monster. False when already transformed.</summary>
    public bool TransformToMonster()
    {
        if (Current == Form.Monster) return false;
        Show(Form.Monster);
        Transforms++;
        Puff();
        foreach (var l in GetComponents<IBossFormListener>()) l.OnBossTransformed();
        Debug.Log($"[BossForms] {name} transformed.");
        return true;
    }

    void Puff()
    {
        try { DiabloAudio.PlayBossRoar(); } catch { }
        if (!Application.isPlaying) return;
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) return;
        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = "BossFormsPuff";
        Destroy(go.GetComponent<Collider>());
        go.transform.position = transform.position + Vector3.up * 1.2f * transform.localScale.y;
        go.transform.localScale = Vector3.one * 2.5f * transform.localScale.y;
        var m = new Material(shader) { color = new Color(0.75f, 0.55f, 1f) };
        m.EnableKeyword("_EMISSION");
        m.SetColor("_EmissionColor", new Color(0.7f, 0.5f, 1f) * 2f);
        go.GetComponent<Renderer>().sharedMaterial = m;
        Destroy(go, 0.35f);
    }

    public static void ResetRun() => Transforms = 0;
}

/// <summary>Boss brains that fight only in the monster form (Altman, Maude): the spawn
/// intro's transform starts their fight phase.</summary>
public interface IBossFormListener
{
    void OnBossTransformed();
}

/// <summary>Asset paths of the boss forms (art-src/hero-boss-redesign/boss_export.py).</summary>
public static class BossFormAssets
{
    public const string Dir = "Assets/Art/Characters/Bosses/";
    public const string MuskHuman = Dir + "MuskHuman.fbx";
    public const string MuskRobot = Dir + "MuskRobot.fbx";
    public const string MuskCar = Dir + "MuskCar.fbx";
    public const string AltmanHuman = Dir + "AltmanHuman.fbx";
    public const string RamAltman = Dir + "RamAltman.fbx";
    public const string AmodeiHuman = Dir + "AmodeiHuman.fbx";
    public const string Maude = Dir + "Maude.fbx";
    public const string HuangHuman = Dir + "HuangHuman.fbx";
    public const string Leviathan = Dir + "Leviathan.fbx";
    public const string JensenPrefab = Dir + "JensenBoss.prefab";

    public static readonly string[] Models =
        { MuskHuman, MuskRobot, MuskCar, AltmanHuman, RamAltman, AmodeiHuman, Maude, HuangHuman, Leviathan };
}
