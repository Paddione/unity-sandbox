using System.Linq;
using NUnit.Framework;
using UnityEngine;
using B = BossUniqueCatalog;

/// <summary>sloplike-boss-unique-models: every boss piece wears its own modelled mesh.</summary>
public sealed class BossUniqueModelTests
{
    static ItemSlot SlotOf(string id) => ItemDatabase.CreateUnique(id).slot;

    [Test]
    public void EveryPiece_HasAMeshAssetWithItsSlotParts()
    {
        foreach (var id in B.All)
        {
            var asset = GearMeshAsset.Get(B.IconName(id));
            Assert.IsNotNull(asset, id);
            var slot = SlotOf(id);
            var expected = HeroGearModels.ModelledParts(slot, true).Concat(HeroGearModels.ModelledParts(slot, false)).Distinct().ToArray();
            CollectionAssert.AreEquivalent(expected, asset.Parts.Select(p => p.Name).ToArray(), id);
            int vertices = 0;
            foreach (var part in asset.Parts)
            {
                Assert.Greater(part.Surfaces.Length, 0, $"{id} {part.Name}");
                Assert.AreEqual(part.Surfaces.Length, part.Mesh.subMeshCount, $"{id} {part.Name}");
                Assert.IsTrue(part.Mesh.normals.Length == part.Mesh.vertexCount, $"{id} {part.Name} normals");
                vertices += part.Mesh.vertexCount;
            }
            Assert.GreaterOrEqual(vertices, 300, $"{id} is a modelled piece, not a primitive");
        }
    }

    [Test]
    public void Parts_StayInsideTheirMountFrame()
    {
        foreach (var id in B.All)
        {
            var slot = SlotOf(id);
            // Mount-local extents: hand-held pieces reach about a metre, worn
            // shells hug the body around the mount (helmets in the scaled helmet root).
            float reach = slot == ItemSlot.Weapon ? 1.1f : slot == ItemSlot.Armor ? .75f : slot == ItemSlot.Helmet ? .7f : .6f;
            foreach (var part in GearMeshAsset.Get(B.IconName(id)).Parts)
            {
                var b = part.Mesh.bounds;
                Assert.Less(Mathf.Max(Mathf.Abs(b.min.x), Mathf.Abs(b.max.x), Mathf.Abs(b.min.y), Mathf.Abs(b.max.y),
                    Mathf.Abs(b.min.z), Mathf.Abs(b.max.z)), reach, $"{id} {part.Name} {b}");
                Assert.Greater(b.size.magnitude, .1f, $"{id} {part.Name} {b}");
            }
        }
    }

    [Test]
    public void WornPieces_BuildTheModelledMeshOnTheirMount()
    {
        foreach (var id in B.All)
        {
            var slot = SlotOf(id);
            if (HeroGearModels.IsLimbSlot(slot)) continue;
            var mount = new GameObject("mount");
            try
            {
                var model = HeroGearModels.Create(id, slot, mount.transform);
                Assert.IsNotNull(model, id);
                var filter = model.GetComponentInChildren<MeshFilter>();
                Assert.AreSame(GearMeshAsset.Get(B.IconName(id)).Find("main").Mesh, filter.sharedMesh, id);
                Assert.IsTrue(filter.GetComponent<MeshRenderer>().sharedMaterials.All(m => m != null), id);
            }
            finally { Object.DestroyImmediate(mount); }
        }
    }

    [Test]
    public void LimbPieces_PutEachSideOnItsOwnBone()
    {
        foreach (var id in B.All)
        {
            var slot = SlotOf(id);
            if (!HeroGearModels.IsLimbSlot(slot)) continue;
            var rig = new GameObject("rig");
            try
            {
                Transform Bone(string name) { var t = new GameObject(name).transform; t.SetParent(rig.transform, false); return t; }
                var asset = GearMeshAsset.Get(B.IconName(id));
                Mesh MeshOn(Transform bone) => bone.GetComponentsInChildren<MeshFilter>().Select(f => f.sharedMesh).Single();
                if (slot == ItemSlot.Gloves)
                {
                    Transform l = Bone("wrist.l"), r = Bone("wrist.r");
                    Assert.IsNotNull(HeroGearModels.CreateGlovePair(id, l, r), id);
                    Assert.AreSame(asset.Find("glove.l").Mesh, MeshOn(l), id);
                    Assert.AreSame(asset.Find("glove.r").Mesh, MeshOn(r), id);
                }
                else if (slot == ItemSlot.Boots)
                {
                    Transform ll = Bone("lowerleg.l"), fl = Bone("foot.l"), lr = Bone("lowerleg.r"), fr = Bone("foot.r");
                    Assert.IsNotNull(HeroGearModels.CreateBootPair(id, ll, fl, lr, fr), id);
                    Assert.AreSame(asset.Find("shaft.l").Mesh, MeshOn(ll), id);
                    Assert.AreSame(asset.Find("shoe.l").Mesh, MeshOn(fl), id);
                    Assert.AreSame(asset.Find("shaft.r").Mesh, MeshOn(lr), id);
                    Assert.AreSame(asset.Find("shoe.r").Mesh, MeshOn(fr), id);
                }
                else
                {
                    var hips = Bone("hips");
                    Assert.IsNotNull(HeroGearModels.CreateBelt(id, hips, Vector3.forward), id);
                    Assert.AreSame(asset.Find("belt").Mesh, MeshOn(hips), id);
                }
            }
            finally { Object.DestroyImmediate(rig); }
        }
    }

    [Test]
    public void Parse_RejectsForeignData()
    {
        Assert.Throws<System.IO.InvalidDataException>(() => GearMeshAsset.Parse(new byte[] { 1, 2, 3, 4, 0, 0, 0, 0 }, "junk"));
    }
}
