using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;

public class ZoneStencilsTests
{
    [Test]
    public void OnlyWorldGetsSixSeparateWalkableMarks()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Assert.IsNull(ZoneStencils.Install(scene));
        scene = EditorSceneManager.OpenScene("Assets/Scenes/DiabloZone.unity");
        var marks = ZoneStencils.Install(scene);
        Assert.IsNotNull(marks);
        try
        {
            var paints = marks.GetComponentsInChildren<SpriteRenderer>();
            Assert.AreEqual(6, paints.Length);
            Assert.IsEmpty(marks.GetComponentsInChildren<Collider>());
            for (int i = 0; i < paints.Length; i++)
            {
                // SpriteRenderer pads its culling bounds along the normal. Check the actual quad.
                var vertices = paints[i].sprite.vertices;
                Assert.AreEqual(4, vertices.Length);
                foreach (var vertex in vertices)
                    Assert.That(paints[i].transform.TransformPoint(vertex).y, Is.EqualTo(.024f).Within(.001f));
                for (int j = 0; j < i; j++)
                {
                    Assert.IsFalse(paints[i].sprite.rect.Overlaps(paints[j].sprite.rect));
                    Assert.IsFalse(paints[i].bounds.Intersects(paints[j].bounds));
                }
            }
        }
        finally { Object.DestroyImmediate(marks.gameObject); }
    }
}
