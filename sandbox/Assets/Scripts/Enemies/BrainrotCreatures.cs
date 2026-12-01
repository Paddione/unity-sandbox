using UnityEngine;

/// <summary>
/// Three original Tier-Objekt-Mischwesen (sloplike-intro-cutscene, D1): Blender-style
/// low-poly builds from Unity primitives, no third-party clips. Each has a
/// fantasy name and a sing-sang line (see LocCatalog.Intro).
/// </summary>
public static class BrainrotCreatures
{
    public struct Creature
    {
        public string id;
        public string nameKey;
        public string lineKey;
        public string bodyColor;
    }

    public static readonly Creature[] All =
    {
        new Creature { id = "brainrot.tutenfante", nameKey = "brainrot.tutenfante.name", lineKey = "brainrot.tutenfante.line", bodyColor = "#8fa3bf" },
        new Creature { id = "brainrot.krawallina", nameKey = "brainrot.krawallina.name", lineKey = "brainrot.krawallina.line", bodyColor = "#e8e2d4" },
        new Creature { id = "brainrot.schlappo", nameKey = "brainrot.schlappo.name", lineKey = "brainrot.schlappo.line", bodyColor = "#d88f2c" },
    };

    public static string DisplayName(string id)
    {
        foreach (var c in All) if (c.id == id) return IntroText.Get(c.nameKey);
        return id;
    }

    public static string SingSangLine(string id)
    {
        foreach (var c in All) if (c.id == id) return IntroText.Get(c.lineKey);
        return "";
    }

    /// <summary>Builds a primitive-composite stand-in (headless-safe) for the intro stage.</summary>
    public static GameObject Spawn(string id, Vector3 at)
    {
        Creature found = All[0];
        bool ok = false;
        foreach (var c in All) if (c.id == id) { found = c; ok = true; }
        if (!ok) return null;
        var root = new GameObject("Brainrot_" + id);
        root.transform.position = at;
        // Owner-approved Blender models (art-src/intro, Addressables "Brainrot/brainrot_<name>");
        // the primitive stand-in stays for headless runs and stripped builds.
        if (Application.isPlaying && Res.TryGet<GameObject>(ModelAddress(id), out var model) && model != null)
        {
            var body = Object.Instantiate(model, root.transform, false);
            body.name = "Model";
            body.transform.localScale = Vector3.one * 1.4f;
            foreach (var c in body.GetComponentsInChildren<Collider>()) Object.Destroy(c);
            return root;
        }
        Color col = Color.gray;
        ColorUtility.TryParseHtmlString(found.bodyColor, out col);
        AddPart(root.transform, "Body", PrimitiveType.Sphere, new Vector3(0f, 1f, 0f), Vector3.one, col);
        AddPart(root.transform, "Prop", PrimitiveType.Cylinder, PropOffset(id), PropScale(id), Color.white);
        AddPart(root.transform, "Feet", PrimitiveType.Cube, new Vector3(0f, 0.15f, 0f), new Vector3(1.2f, 0.3f, 0.8f), Color.black);
        return root;
    }

    /// <summary>Addressables key of a creature's model: "brainrot.tutenfante" → "Brainrot/brainrot_tutenfante".</summary>
    public static string ModelAddress(string id) => "Brainrot/" + id.Replace('.', '_');

    static Vector3 PropOffset(string id)
    {
        if (id.EndsWith("tutenfante")) return new Vector3(0f, 2.1f, 0.3f);   // trumpet over the trunk
        if (id.EndsWith("krawallina")) return new Vector3(0.7f, 1.4f, 0f);   // coffee cup under the wing
        return new Vector3(0f, 0.6f, 0.9f);                                  // sneaker soles forward
    }

    static Vector3 PropScale(string id)
    {
        if (id.EndsWith("tutenfante")) return new Vector3(0.3f, 1.2f, 0.3f);
        if (id.EndsWith("krawallina")) return new Vector3(0.4f, 0.5f, 0.4f);
        return new Vector3(1.1f, 0.25f, 0.6f);
    }

    static void AddPart(Transform parent, string name, PrimitiveType type, Vector3 local, Vector3 scale, Color col)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = local;
        go.transform.localScale = scale;
        var r = go.GetComponent<Renderer>();
        if (r != null)
        {
            // URP project: the built-in Standard shader renders magenta in the player.
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            if (shader != null) // dedicated server: shaders stripped, keep the primitive tint
            {
                var m = new Material(shader);
                m.color = col;
                if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", col); // URP Lit tint
                r.sharedMaterial = m;
            }
        }
        var collider = go.GetComponent<Collider>();
        if (collider != null) Object.Destroy(collider);
    }
}
