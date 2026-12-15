using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// sloplike-boss-unique-models: a modelled gear piece from
/// <c>art-src/industrial-gear/boss_unique_models.py</c>, stored as
/// <c>AddressableAssets/GearMeshes/&lt;icon&gt;.bytes</c>. Each part (main,
/// glove.l, shoe.r, ...) is already in its mount's local space and carries
/// one sub-mesh per surface. Meshes are parsed once and shared.
/// </summary>
public sealed class GearMeshAsset
{
    public const string AddressPrefix = "GearMeshes/";
    static readonly byte[] Magic = { (byte)'B', (byte)'U', (byte)'G', (byte)'1' };

    public readonly struct Surface
    {
        public readonly Color Color;
        public readonly float Metallic;
        public readonly float Smoothness;
        public readonly float Emission;
        public Surface(Color color, float metallic, float smoothness, float emission)
        { Color = color; Metallic = metallic; Smoothness = smoothness; Emission = emission; }
    }

    public sealed class Part
    {
        public string Name;
        public Mesh Mesh;
        public Surface[] Surfaces;
    }

    public readonly Part[] Parts;

    GearMeshAsset(Part[] parts) { Parts = parts; }

    public Part Find(string name)
    {
        foreach (var part in Parts)
            if (part.Name == name) return part;
        return null;
    }

    static readonly Dictionary<string, GearMeshAsset> Cache = new Dictionary<string, GearMeshAsset>(StringComparer.Ordinal);

    /// <summary>The modelled piece behind an icon name (Unique_*), or null when none was exported.</summary>
    public static GearMeshAsset Get(string iconName)
    {
        if (string.IsNullOrEmpty(iconName)) return null;
        if (Cache.TryGetValue(iconName, out var hit)) return hit;
        GearMeshAsset asset = null;
        if (Res.TryGet<TextAsset>(AddressPrefix + iconName, out var text) && text != null)
            asset = Parse(text.bytes, iconName);
        Cache[iconName] = asset;
        return asset;
    }

    /// <summary>Reads the exporter's format (little endian, see gear_kit.py).</summary>
    public static GearMeshAsset Parse(byte[] data, string name)
    {
        using var reader = new BinaryReader(new MemoryStream(data));
        var magic = reader.ReadBytes(4);
        for (int i = 0; i < Magic.Length; i++)
            if (magic.Length < 4 || magic[i] != Magic[i]) throw new InvalidDataException($"{name}: not a gear mesh");
        var parts = new Part[reader.ReadInt32()];
        for (int p = 0; p < parts.Length; p++)
        {
            string partName = Encoding.UTF8.GetString(reader.ReadBytes(reader.ReadByte()));
            int subCount = reader.ReadInt32();
            var surfaces = new Surface[subCount];
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var indices = new List<int[]>();
            for (int s = 0; s < subCount; s++)
            {
                var color = new Color(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
                surfaces[s] = new Surface(color, reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
                int offset = vertices.Count;
                int vertexCount = reader.ReadInt32();
                for (int v = 0; v < vertexCount; v++)
                {
                    vertices.Add(new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle()));
                    normals.Add(new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle()));
                }
                var index = new int[reader.ReadInt32()];
                for (int i = 0; i < index.Length; i++) index[i] = reader.ReadInt32() + offset;
                indices.Add(index);
            }
            var mesh = new Mesh { name = name + " " + partName };
            if (vertices.Count > 65535) mesh.indexFormat = IndexFormat.UInt32;
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.subMeshCount = subCount;
            for (int s = 0; s < subCount; s++) mesh.SetTriangles(indices[s], s, false);
            mesh.RecalculateBounds();
            parts[p] = new Part { Name = partName, Mesh = mesh, Surfaces = surfaces };
        }
        return new GearMeshAsset(parts);
    }
}
