#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// sloplike-audio-mix D4/D5: renders every synthesized music loop and ambience bed to 16-bit WAV
/// under <c>Assets/AddressableAssets/{Music,Ambience}/</c>, so ffmpeg can measure them and the
/// runtime loads them instead of synthesizing on first play. Loudness is set afterwards by
/// <c>python3 scripts/audio_loudness.py --normalize music ambience</c>.
/// Batch: <c>bash scripts/run-unity-build.sh AudioBake.BakeAll "[AudioBake] Done" 900</c>.
/// </summary>
public static class AudioBake
{
    public const string MusicDir = "Assets/AddressableAssets/Music";
    public const string AmbienceDir = "Assets/AddressableAssets/Ambience";

    public static readonly string[] Tracks =
    {
        "Menu", MusicDirector.TownTrack, "Zone1", "Zone2", "Zone3", "Zone4", MusicDirector.CrucibleTrack,
        "Boss", MusicDirector.GlassBossTrack, MusicDirector.JensenTrack,
    };

    [MenuItem("Sloplike/Audio/Bake Music and Beds")]
    public static void BakeAll()
    {
        Directory.CreateDirectory(MusicDir);
        Directory.CreateDirectory(AmbienceDir);
        bool musicBaked = MusicDirector.PreferBaked, bedsBaked = AmbienceBeds.PreferBaked;
        MusicDirector.PreferBaked = false;
        AmbienceBeds.PreferBaked = false;
        var go = new GameObject("AudioBake");
        int files = 0;
        try
        {
            var md = go.AddComponent<MusicDirector>();
            foreach (var track in Tracks)
            {
                var clip = md.TrackClip(track);
                var data = new float[clip.samples * clip.channels];
                clip.GetData(data, 0);
                WriteWav(Path.Combine(MusicDir, clip.name + ".wav"), data, clip.channels, clip.frequency);
                files++;
            }
            foreach (var bed in AmbienceBeds.Names)
            {
                WriteWav(Path.Combine(AmbienceDir, bed + ".wav"), AmbienceBeds.Render(bed), 2, AmbienceBeds.SampleRate);
                files++;
            }
        }
        finally
        {
            Object.DestroyImmediate(go);
            MusicDirector.PreferBaked = musicBaked;
            AmbienceBeds.PreferBaked = bedsBaked;
        }
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        AddressablesSetup.Ensure();
        AssetDatabase.SaveAssets();
        Debug.Log($"[AudioBake] Done: {files} files under {MusicDir} and {AmbienceDir}");
    }

    public static void WriteWav(string path, float[] interleaved, int channels, int rate)
    {
        using var fs = new FileStream(path, FileMode.Create, FileAccess.Write);
        using var w = new BinaryWriter(fs);
        int bytes = interleaved.Length * 2;
        w.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
        w.Write(36 + bytes);
        w.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
        w.Write(16);
        w.Write((short)1);
        w.Write((short)channels);
        w.Write(rate);
        w.Write(rate * channels * 2);
        w.Write((short)(channels * 2));
        w.Write((short)16);
        w.Write(System.Text.Encoding.ASCII.GetBytes("data"));
        w.Write(bytes);
        foreach (var x in interleaved)
            w.Write((short)Mathf.RoundToInt(Mathf.Clamp(x, -1f, 1f) * 32767f));
    }
}
#endif
