using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public sealed class BossIntroTimeline : MonoBehaviour
{
    public const string VoiceKey = "dlg.h2.offer.2";
    public bool Finished { get; private set; }
    CinemachineBrain brain;
    bool createdBrain;
    PlayableDirector director;

    public static BossIntroTimeline StartIntro(Camera camera, Transform boss, Vector3 hero)
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-director-only") >= 0)
            return null;
        var timeline = Res.Get<TimelineAsset>("Cutscene_BossIntro");
        if (!timeline) return null;
        var host = new GameObject("Abbot intro");
        var intro = host.AddComponent<BossIntroTimeline>();
        var brain = camera.GetComponent<CinemachineBrain>();
        intro.createdBrain = !brain;
        intro.brain = brain ? brain : camera.gameObject.AddComponent<CinemachineBrain>();
        var director = intro.director = host.AddComponent<PlayableDirector>();
        director.playableAsset = timeline;
        director.timeUpdateMode = DirectorUpdateMode.UnscaledGameTime;
        // The intro can outlast the timeline (slam at the line end, then the title card holds):
        // keep the last shot instead of handing the camera back mid-intro.
        director.extrapolationMode = DirectorWrapMode.Hold;
        intro.actor = boss;
        intro.renderers = boss.GetComponentsInChildren<Renderer>(true);
        intro.lens = camera;
        foreach (var track in timeline.GetOutputTracks())
        {
            if (track is CinemachineTrack)
            {
                director.SetGenericBinding(track, intro.brain);
                int i = 0;
                foreach (var clip in track.GetClips())
                {
                    var shot = new GameObject(clip.displayName);
                    shot.transform.SetParent(host.transform);
                    var vcam = shot.AddComponent<CinemachineCamera>();
                    intro.shots.Add(vcam);
                    intro.Frame(vcam, i++ != 0);
                    director.SetReferenceValue(((CinemachineShot)clip.asset).VirtualCamera.exposedName, vcam);
                }
            }
            else if (track is AudioTrack)
            {
                var source = host.AddComponent<AudioSource>();
                source.playOnAwake = false;
                SloplikeAudioMix.Route(source, AudioBus.Voice);
                source.volume = StoryVoice.Active ? SloplikeAudioMix.SourceGain(AudioBus.Voice) : 0;
                double end = 0;
                foreach (var clip in track.GetClips()) end = System.Math.Max(end, clip.end);
                if (StoryVoice.Active) StoryVoice.MarkSpeaking((float)end);
                director.SetGenericBinding(track, source);
            }
            else if (track is AnimationTrack) director.SetGenericBinding(track, boss.GetComponentInChildren<Animator>());
            else if (track is SignalTrack)
            {
                var receiver = host.AddComponent<SignalReceiver>();
                foreach (var marker in track.GetMarkers())
                {
                    if (!(marker is SignalEmitter emitter)) continue;
                    var reaction = new UnityEngine.Events.UnityEvent();
                    reaction.AddListener(() => intro.Finished = true);
                    receiver.AddReaction(emitter.asset, reaction);
                }
                director.SetGenericBinding(track, receiver);
            }
        }
        director.Play();
        return intro;
    }

    Camera lens;
    Transform actor;
    Renderer[] renderers;
    readonly System.Collections.Generic.List<CinemachineCamera> shots = new System.Collections.Generic.List<CinemachineCamera>();

    void Frame(CinemachineCamera shot, bool action)
    {
        CutsceneDirector.FrameShot(lens, shot.transform, actor, CutsceneDirector.VisibleBounds(actor, renderers),
            action, 0.5f, out var size);
        var settings = LensSettings.FromCamera(lens);
        settings.OrthographicSize = size;
        shot.Lens = settings;
    }

    void Update()
    {
        if (!actor || !lens) return;
        for (int i = 0; i < shots.Count; i++) Frame(shots[i], i != 0);
    }

    public void Release()
    {
        director.Stop();
        gameObject.SetActive(false);
        if (createdBrain && brain)
        {
            brain.enabled = false;
            Destroy(brain);
        }
        Destroy(gameObject);
    }
}
