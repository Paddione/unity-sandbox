using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>One flush floor advert per district. Atlas cells run left to right from the bottom.</summary>
[ExecuteAlways]
public sealed class ZoneStencils : MonoBehaviour
{
    /// <summary>Fixed advert stops: anchor plus deck-local offset (across, ahead) at 45°.</summary>
    public static readonly (Vector3 anchor, float across, float ahead)[] Stops =
    {
        (SkillVariantCatalog.TownCenter, -7.6f, 4.6f),
        (new Vector3(-22, 0, -18), -3.7f, 2.4f),
        (KilnLayout.OssuaryOffset + Vector3.forward * 6, -8.6f, 2.2f),
        (KilnLayout.KilnArrival, -3.2f, 2.4f),
        (BarrensLayout.BarrensArrival, -3.2f, 2.4f),
        (ActFourZone.JensenArrival, -3.2f, 2.4f)
    };
    readonly Sprite[] sprites = new Sprite[Stops.Length];

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Register()
    {
        SceneManager.sceneLoaded -= OnLoaded;
        SceneManager.sceneLoaded += OnLoaded;
    }

    static void OnLoaded(Scene scene, LoadSceneMode mode)
    {
        if (SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null)
            Install(scene);
    }

    public static ZoneStencils Install(Scene scene)
    {
        if (scene.name != "DiabloZone") return null;
        var atlas = Resources.Load<Texture2D>("ZoneStencils");
        if (!atlas) return null;
        var root = new GameObject("District floor paint");
        SceneManager.MoveGameObjectToScene(root, scene);
        var owner = root.AddComponent<ZoneStencils>();
        var bearing = Quaternion.Euler(0, 45, 0);
        for (int i = 0; i < Stops.Length; i++)
        {
            var cell = new Rect(i % 2 * 512, i / 2 * 256, 512, 256);
            var sprite = Sprite.Create(atlas, cell, Vector2.one * .5f, 100, 0, SpriteMeshType.FullRect);
            owner.sprites[i] = sprite;
            var paint = new GameObject("Stencil " + i);
            paint.transform.SetParent(root.transform, false);
            var (anchor, across, ahead) = Stops[i];
            var at = anchor + bearing * new Vector3(across, 0, ahead);
            at.y = .024f;
            paint.transform.SetPositionAndRotation(at, bearing * Quaternion.Euler(90, 0, 0));
            paint.AddComponent<SpriteRenderer>().sprite = sprite;
        }
        return owner;
    }

    void OnDestroy()
    {
        foreach (var sprite in sprites)
            if (sprite)
            {
                if (Application.isPlaying) Destroy(sprite);
                else DestroyImmediate(sprite);
            }
    }
}
