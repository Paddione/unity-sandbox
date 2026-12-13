using UnityEngine;

/// <summary>Scenery around the first quest pickup. The open cab leaves its trigger accessible.</summary>
public sealed class DeliveryWreck : MonoBehaviour
{
    Transform rearDoor;
    Quaternion doorRest;
    static Material paint;

    /// <summary>
    /// Shared URP Lit base for the van's primitives: CreatePrimitive's built-in default material
    /// is stripped from player builds and rendered magenta (sloplike-feel-polish shots).
    /// </summary>
    static Material Paint()
    {
        if (paint != null) return paint;
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) return null; // dedicated server builds ship no shaders
        paint = new Material(shader) { name = "DeliveryWreckPaint", enableInstancing = true };
        return paint;
    }

    public static void PlaceAtCab(Transform recorder)
    {
        var root = new GameObject("Delivery van");
        root.transform.SetParent(recorder.parent, true);
        root.transform.position = recorder.position + new Vector3(1.05f, -0.5f, 1.65f);
        root.transform.rotation = Quaternion.Euler(0f, 0f, -8f);
        var van = root.AddComponent<DeliveryWreck>();
        van.Build();
    }

    void Build()
    {
        Color metal = new Color(.41f, .49f, .52f);
        Color rubber = new Color(.065f, .075f, .08f);
        Color trim = new Color(.76f, .39f, .11f);
        // Open-backed load bay. Corrugations catch the light inside the empty shell.
        Part("Floor", new Vector3(0,.52f,.2f), new Vector3(1.8f,.14f,3.8f), rubber);
        foreach (float side in new[] {-1f, 1f})
        {
            Part("CargoWall", new Vector3(side*.87f,1.22f,.65f), new Vector3(.10f,1.45f,2.7f), metal);
            Part("RubStrip", new Vector3(side*.93f,.96f,.65f), new Vector3(.04f,.09f,2.7f), trim);
            foreach (float axle in new[] {-1.25f,1.27f})
            {
                var wheel = Part("Wheel", new Vector3(side*.86f,.39f,axle), new Vector3(.72f,.13f,.72f), rubber, PrimitiveType.Cylinder);
                wheel.localRotation = Quaternion.Euler(0,0,90);
            }
        }
        Part("Roof", new Vector3(0,1.97f,.15f), new Vector3(1.86f,.13f,3.65f), metal);
        Part("Bulkhead", new Vector3(0,1.22f,-.65f), new Vector3(1.7f,1.4f,.08f), rubber);
        for (int i = 0; i < 6; i++)
            Part("FloorRib", new Vector3(0,.61f,-.42f+i*.41f), new Vector3(1.65f,.035f,.055f), metal);
        var cabDoor = Part("OpenCabDoor", new Vector3(-1.22f,1f,-1.34f), new Vector3(.10f,.68f,.89f), metal);
        cabDoor.localRotation = Quaternion.Euler(0, -55f, 0);
        Part("Hood", new Vector3(0,.83f,-1.62f), new Vector3(1.7f,.5f,.64f), metal);
        Part("CabSeat", new Vector3(-.4f,.85f,-1.03f), new Vector3(.56f,.3f,.6f), rubber);
        Part("CabLamp", new Vector3(-.66f,1.88f,-1.28f), new Vector3(.31f,.06f,.15f), new Color(1f,.77f,.31f));
        var lamp = new GameObject("Cab light").AddComponent<Light>();
        lamp.transform.SetParent(transform, false);
        lamp.transform.localPosition = new Vector3(-.64f,1.68f,-1.22f);
        lamp.color = new Color(1f,.61f,.22f);
        lamp.range = 2.8f;
        lamp.intensity = 2f;
        rearDoor = new GameObject("Loose rear hinge").transform;
        rearDoor.SetParent(transform, false);
        rearDoor.localPosition = new Vector3(.87f,1.22f,2f);
        var panel = Part("RearDoor", Vector3.zero, new Vector3(.86f,1.39f,.08f), metal);
        panel.SetParent(rearDoor, false);
        panel.localPosition = new Vector3(-.43f,0f,0f);
        doorRest = Quaternion.Euler(0,116f,0);
        rearDoor.localRotation = doorRest;

        var post = Part("BentBillboardPost", new Vector3(1.38f,1.9f,.3f), new Vector3(.13f,3.8f,.14f), metal);
        post.localRotation = Quaternion.Euler(0f,0f,-9f);
        var board = Part("RoadsideBillboard", new Vector3(1.48f,3.55f,.34f), new Vector3(.13f,1.22f,2.7f), rubber);
        var sign = new GameObject("Price").AddComponent<TextMesh>();
        sign.transform.SetParent(transform, false);
        sign.transform.localPosition = board.localPosition - Vector3.right * .08f;
        sign.transform.localRotation = Quaternion.Euler(0f,90f,0f);
        sign.anchor = TextAnchor.MiddleCenter;
        sign.alignment = TextAlignment.Center;
        sign.characterSize = .05f;
        sign.fontSize = 64;
        sign.text = "5070 Ti\n700 €";
        sign.color = new Color(1f,.81f,.36f);
    }

    Transform Part(string label, Vector3 position, Vector3 size, Color tint, PrimitiveType shape = PrimitiveType.Cube)
    {
        var part = GameObject.CreatePrimitive(shape);
        part.name = label;
        part.transform.SetParent(transform,false);
        part.transform.localPosition = position;
        part.transform.localScale = size;
        var col = part.GetComponent<Collider>();
        col.enabled = false;
        Destroy(col);
        var tintBlock = new MaterialPropertyBlock();
        tintBlock.SetColor("_BaseColor", tint);
        tintBlock.SetColor("_Color", tint);
        var renderer = part.GetComponent<Renderer>();
        var mat = Paint();
        if (mat != null) renderer.sharedMaterial = mat;
        renderer.SetPropertyBlock(tintBlock);
        return part.transform;
    }

    void Update()
    {
        rearDoor.localRotation = doorRest * Quaternion.Euler(0f, 5f * Mathf.Sin(Time.time * 1.6f), 0f);
    }
}
