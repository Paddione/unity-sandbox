using System.Linq;
using NUnit.Framework;
using UnityEngine;

/// <summary>
/// sloplike-audio-mix: six areas (Lantern Hold, Fen, Ossuary, Kiln, Barrens, Crucible) each have
/// their own ambience bed and music loop; the Crucible no longer borrows the Fen loop and Jensen
/// has his own boss track.
/// </summary>
public class AudioZoneMapTests
{
    MusicDirector md;

    [SetUp]
    public void Setup()
    {
        md = new GameObject("MusicDirectorTest").AddComponent<MusicDirector>();
    }

    [TearDown]
    public void TearDown()
    {
        if (md != null) Object.DestroyImmediate(md.gameObject);
    }

    static string[] AreaTracks() => new[]
    {
        MusicDirector.TownTrack,
        MusicDirector.ZoneTrack(ActProgress.Town),
        MusicDirector.ZoneTrack(ActProgress.Ossuary),
        MusicDirector.ZoneTrack(ActProgress.Kiln),
        MusicDirector.ZoneTrack(ActProgress.Barrens),
        MusicDirector.ZoneTrack(ActProgress.Crucible),
    };

    [Test]
    public void SixAreas_PlaySixDifferentLoops()
    {
        var tracks = AreaTracks();
        Assert.AreEqual(6, tracks.Distinct().Count(), string.Join(",", tracks));
        var clips = tracks.Select(t => md.TrackClip(t)).ToArray();
        Assert.IsTrue(clips.All(c => c != null));
        Assert.AreEqual(6, clips.Select(c => c.name).Distinct().Count(), string.Join(",", clips.Select(c => c.name)));
    }

    [Test]
    public void Crucible_NoLongerBorrowsTheFenLoop()
    {
        Assert.AreNotEqual(MusicDirector.ZoneTrack(ActProgress.Town), MusicDirector.ZoneTrack(ActProgress.Crucible));
        Assert.AreEqual("CrucibleLoop", md.TrackClip(MusicDirector.ZoneTrack(ActProgress.Crucible)).name);
    }

    [Test]
    public void Jensen_HasHisOwnBossTrack()
    {
        var bosses = new[] { "Boss", MusicDirector.GlassBossTrack, MusicDirector.JensenTrack };
        Assert.AreEqual(3, bosses.Distinct().Count());
        Assert.AreEqual(3, bosses.Select(b => md.TrackClip(b).name).Distinct().Count());
        Assert.AreEqual("JensenTrack", md.TrackClip(MusicDirector.JensenTrack).name);
    }

    [Test]
    public void SixAreas_HaveSixAmbienceBeds()
    {
        var beds = new[]
        {
            AmbienceBeds.BedFor(ActProgress.Town, inHold: true),
            AmbienceBeds.BedFor(ActProgress.Town, inHold: false),
            AmbienceBeds.BedFor(ActProgress.Ossuary, false),
            AmbienceBeds.BedFor(ActProgress.Kiln, false),
            AmbienceBeds.BedFor(ActProgress.Barrens, false),
            AmbienceBeds.BedFor(ActProgress.Crucible, false),
        };
        Assert.AreEqual(6, beds.Distinct().Count(), string.Join(",", beds));
        CollectionAssert.AreEquivalent(AmbienceBeds.Names, beds);
    }

    [Test]
    public void EveryBed_IsAStereoLoopWithItsOwnSound()
    {
        var firsts = new System.Collections.Generic.List<float[]>();
        foreach (var name in AmbienceBeds.Names)
        {
            var clip = AmbienceBeds.Clip(name);
            Assert.IsNotNull(clip, name);
            Assert.AreEqual(2, clip.channels, name + " stereo");
            Assert.GreaterOrEqual(clip.length, 10f, name + " loop length");
            var data = new float[4096];
            clip.GetData(data, clip.frequency); // one second in, past any fade
            Assert.Greater(data.Max(Mathf.Abs), 0.001f, name + " not silent");
            foreach (var other in firsts)
                Assert.Greater(data.Zip(other, (a, b) => Mathf.Abs(a - b)).Sum(), 1f, name + " differs from the other beds");
            firsts.Add(data);
        }
    }
}
