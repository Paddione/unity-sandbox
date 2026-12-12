---
goal: sloplike-audio-mix
health_goals: [G-DIABLO03, G-DIABLO07]
branch: feature/sloplike-audio-mix
---

# Plan: sloplike-audio-mix

All six AudioSource factories are runtime code (`DiabloAudio`, `StoryVoice`, `MusicDirector`,
`DiabloAmbience`, `IntroCutsceneView`, `BossIntroTimeline`); scene and prefabs carry none. Volume
today is a per-source factor from `DiabloSettings`. The mixer replaces that factor where it is
routed; the headless path (no mixer loaded) keeps the factor. Music and beds are synthesized in
C#; to measure loudness with `ffmpeg ebur128` they are baked to WAV assets by an editor step and
the runtime prefers the baked clip (synth stays the fallback).

ffmpeg: not on PATH; `imageio_ffmpeg` ships a static ffmpeg 7 with `ebur128`. The loudness
script takes `ffmpeg` from PATH, else from `imageio_ffmpeg`.

## File Structure

| File | Change |
|---|---|
| `sandbox/Assets/Editor/AudioMixerBuilder.cs` | new: builds `Assets/Resources/Audio/SloplikeMixer.mixer` (groups Master/Music/Ambience/SFX/Voice, exposed `MasterVolume`, `MusicVolume`, `AmbienceVolume`, `SfxVolume`, `VoiceVolume`) via the internal `AudioMixerController` API (reflection) |
| `sandbox/Assets/Scripts/Audio/SloplikeAudioMix.cs` | new: loads the mixer, `Route(AudioSource, Bus)`, `ApplySettings()` (linear → dB), duck envelope (−8 dB, attack 0.2 s, release 0.6 s) driven by `StoryVoice.Speaking` and cutscenes |
| `sandbox/Assets/Scripts/{DiabloAudio,DiabloAmbience,Story/StoryVoice,Story/IntroCutsceneView,Story/BossIntroTimeline}.cs`, `Audio/MusicDirector.cs` | route every source; drop the settings factor when routed |
| `sandbox/Assets/Scripts/DiabloSettings.cs` | apply → `SloplikeAudioMix.ApplySettings` |
| `sandbox/Assets/Scripts/Audio/AmbienceBeds.cs` | new: six synthesized stereo beds (Hold, Fen, Ossuary, Kiln, Barrens, Crucible), bed per zone with Hold/Fen split via `SkillVariantCatalog.IsInLanternHold`, two-source crossfade |
| `sandbox/Assets/Scripts/Audio/MusicDirector.cs` | `CrucibleLoop` (Zone5), `JensenTrack`; `ZoneTrack(Crucible)`; baked-clip lookup `Music/<name>` |
| `sandbox/Assets/Scripts/Bosses/JensenBossController.cs` | Leviathan phase plays `JensenTrack`, death returns to the zone loop |
| `sandbox/Assets/Editor/AudioBake.cs` | new: bakes all music loops and beds to `Assets/AddressableAssets/{Music,Ambience}/*.wav`, gain-normalized to the targets |
| `docs/sloplike/audio-targets.json`, `scripts/audio_loudness.py`, `scripts/test_audio_loudness.py` | targets per category, ebur128 measurement, `--check`, report `docs/sloplike/audio-mix/loudness.json` |
| `docs/audio/manifest.json` | new tracks |
| tests | EditMode `AudioMixerRoutingTests`, `AudioZoneMapTests`; PlayMode `AudioDuckingPlayTests`; update `AudioRoutingTests.SfxGain_MatchesSettingsLayer` |

## Tasks

1. RED: `AudioMixerRoutingTests` (mixer groups and exposed params exist; each factory's sources carry the matching group after `Ensure`; settings change moves the exposed params; source scan: every file with `AddComponent<AudioSource>` calls `SloplikeAudioMix.Route`), `AudioZoneMapTests` (six distinct beds, six distinct loops, Crucible not `Zone1`, Jensen track), `AudioDuckingPlayTests` (Music ≥ 6 dB down while a voice line runs, back within 1 s after it ends), `scripts/test_audio_loudness.py`. Commit `test(red): …`.
2. `AudioMixerBuilder` + `SloplikeAudioMix`; route all six factories; settings path; ducking.
3. Beds and loops: `AmbienceBeds`, `CrucibleLoop`, `JensenTrack`, Jensen wiring, manifest entries; `AudioBake` writes the WAVs; runtime prefers baked clips.
4. `audio_loudness.py` + targets; bake normalizes to targets; report.
5. Windows build, stage `Games\sloplike-wip`, autoplay `-seed 0`; no audio warnings in the player log; log to `docs/sloplike/audio-mix/`.
6. Gates: `python3 ~/scripts/unity-verify.py <worktree> --tests all`, `python3 -m pytest scripts -q`, `python3 scripts/check-meta.py`, `python3 scripts/check-audio-manifest.py`, `python3 scripts/check-voice-lines.py`, `KayKitAssets.Verify`; PROGRESS 100 %, fold into `SLOPLIKE.md`, archive goal, land.
