# sloplike-audio-mix — Ergebnis (2026-12-13)

## Mix-Architektur

- `sandbox/Assets/Resources/Audio/SloplikeMixer.mixer` (gebaut von `AudioMixerBuilder.Build`):
  Master → Music, Ambience, SFX, Voice, UI; exponiert `MasterVolume`, `MusicVolume`,
  `AmbienceVolume`, `SfxVolume`, `VoiceVolume`, `UiVolume`.
- `SloplikeAudioMix.Route` hängt jede Laufzeitquelle an ihren Bus (`DiabloAudio`, `DiabloAudioUI`,
  `MusicDirector`, `DiabloAmbience`, `StoryVoice`, `BossIntroTimeline`, `IntroCutsceneView`).
  Quellen spielen mit Gain 1, die Regler wirken als dB-Fader (`20·log10(v)`, Boden −80 dB).
  Ohne Mixer-Asset bleibt der alte Gain pro Quelle aktiv.
- Ducking: Solange `StoryVoice.Speaking` gilt, fallen Music und Ambience um −8 dB.
  Attack 0,2 s, Release 0,6 s, linear in dB, Takt durch `SloplikeAudioMixDriver` (unscaled time).
- Betten: `AmbienceBeds` liefert sechs Stereo-Loops à 20 s (Hold, Fen, Ossuary, Kiln, Barrens,
  Crucible). Die Wahl folgt der Heldenposition, gewechselt wird per 2,5-s-Equal-Power-Crossfade.
- Musik: neu `CrucibleLoop` (Zone 5, vorher Fen-Loop) und `JensenTrack` (Leviathan-Phase).
  Alle zehn Loops und sechs Betten sind gebacken (`AudioBake.BakeAll`), die Synthese bleibt Fallback.
- Import-Regeln 1.2: kein Unity-`normalize` mehr, Musik und Betten `DecompressOnLoad`,
  Betten bleiben stereo.

## Lautheit (`python3 scripts/audio_loudness.py --check`, Exit 0)

Ziele: `docs/sloplike/audio-targets.json`. Report: `loudness.json`.

| Bus | Dateien | Median I (LUFS) | max TP (dBTP) | Band | außerhalb |
|---|---|---|---|---|---|
| music | 10 | −18,0 | −4,6 | −20…−16 | 0 |
| ambience | 7 | −19,0 | −1,3 | −21…−17 | 0 |
| sfx | 72 | −16,4 | −1,0 | −22…−12 (≥ 0,5 s) | 0 |
| voice | 289 | −19,9 | −1,0 | −22…−17 | 0 |

Vorher: 24 SFX über 0 dBTP (bis +2,9), 4 Voice-Dateien über 0 dBTP, Voice-Spreizung −25,2…−14,3 LUFS,
das einzige Bett bei −26,8 LUFS. Unity peak-normalisierte zudem jeden Voice-, SFX- und Musik-Clip
beim Import.

## Windows-Autoplay

`autoplay-windows-seed0.log`: Build des Branch-Stands, RTX 3060 Ti, `-seed 0`.
Ergebnis: `DONE phases=15 … exceptions=0 quests=39/39`, `exit=0`.
Keine Warnung mit Audio-, Mixer- oder `[Res]`-Bezug. Die einzigen Warnzeilen sind Curl-Fehler
der Unity-Cloud-Dienste (offline).
