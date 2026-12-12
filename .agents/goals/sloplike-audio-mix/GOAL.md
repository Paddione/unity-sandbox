# Goal: sloplike-audio-mix

health_goals: [G-DIABLO03, G-DIABLO07]
plan_refs: [.agents/plans/sloplike-audio-mix/tasks.md]

## Objective
Sloplike klingt in jeder Zone eigen und ist abgemischt: Musik, Ambience, Effekte und Stimmen laufen über einen AudioMixer, Dialoge sind immer verständlich, und jede der sechs Zonen hat ein eigenes Klangbett und einen eigenen Musik-Loop im Konzern-Cyberpunk-Ton.

## Ist-Befunde
- B1 Es gibt kein `.mixer`-Asset; Pegel laufen über statische Faktoren aus `DiabloSettings` (`Scripts/Audio/MusicDirector.cs:7`, `DiabloAudio.MusicGain`).
- B2 Musik ist synthetisiert (`MusicDirector.TrackClip`, `SynthLoop`); die Schmelze (`ActProgress.Crucible`) fällt auf den Fen-Loop `Zone1` zurück (`MusicDirector.cs:597-600`), Jensen hat keinen eigenen Boss-Track (nur `BossTrack`, `GlasswrightTrack`). Loop-Namen tragen noch Cinderreach-Namen (`AshenFenLoop`, `OssuaryLoop`).
- B3 Ein einziges Ambient (`AddressableAssets/Sfx/Ambient.wav`, mono, 5,5 s) für alle Zonen; Zonen unterscheiden sich nur in der Lautstärke (`DiabloAmbience.BedVolumeForZone`).
- B4 Kein Ducking: `grep -ri duck sandbox/Assets/Scripts` ergibt 0 Treffer; Stimmen laufen über `StoryVoice` gegen volle Musik.
- B5 70 SFX-WAVs unter `AddressableAssets/Sfx/`, Stimmen als OGG unter `AddressableAssets/Voice/`; Einstellungsseite hat Regler Master/Musik/SFX/Stimme (`Menu/MenuSettingsPanel.cs:127-130`).

## Entscheidungen
- D1 Eigner (2026-12-12): Abnahme über Messwerte; Hören durch den Eigner ist Zusatz.
- D2 Ein `SloplikeMixer.mixer` mit Gruppen Master/Music/Ambience/SFX/Voice und exponierten Parametern; die vorhandenen Einstellungsregler steuern diese Parameter (Mixer-Handshake aus `craft-game-floors/references/game-audio.md`). Der headless-Pfad bleibt lauffähig.
- D3 Ducking per Code (Snapshot oder Parameter-Hülle): Music und Ambience −8 dB, solange Stimme oder Cutscene läuft, Attack 0,2 s, Release 0,6 s.
- D4 Je Zone ein eigenes Ambience-Bett (6) und ein eigener Musik-Loop, plus ein Jensen-Boss-Track. Erzeugung lokal (Synthese oder vorhandene Audio-Pipeline), keine Fremd-Downloads.
- D5 Lautheitsziele je Kategorie in `docs/sloplike/audio-targets.json`, gemessen mit `ffmpeg ebur128` über ein neues Skript.
- D6 (2026-12-13, Umsetzung): zusätzliche Gruppe `UI` mit `UiVolume`, weil der vorhandene UI-Regler sonst keinen eigenen Fader hätte (`DiabloAudio` spielte UI und SFX über dieselbe Quelle). Ducking-Auslöser ist `StoryVoice.Speaking` (Sprachzeile oder Boss-Intro-Timeline mit Stimme); Cutscenes ohne Stimme ducken nicht.
- D7 (2026-12-13, Messbefund): 24 von 72 SFX lagen über 0 dBTP (bis +2,9), 4 Voice-Dateien über 0 dBTP, Voice streute 11 LU. Korrektur nur ins Band (`normalize: minimal`), Musik und Betten auf die Bandmitte (`centre`); Decke einheitlich −1 dBTP. Die Bett-Trims `BedVolumeForZone` bleiben als Laufzeit-Mischung.
- D8 (2026-12-13, Umsetzung): Das Bett folgt der Heldenposition (Zone plus Lantern-Hold-Radius), weil Wegpunktreisen `ApplyZone` nicht aufrufen; Wechsel per 2,5-s-Equal-Power-Crossfade.

## Erfolgskriterien
1. Jede AudioSource in Szene, Prefabs und Laufzeit-Fabriken hängt an einer Mixer-Gruppe, die Regler ändern die exponierten Parameter — Nachweis: EditMode-/PlayMode-Tests `AudioMixerRoutingTests` grün.
2. Ducking greift: während `StoryVoice` spielt, liegt die Music-Gruppe ≥ 6 dB tiefer und ist 1 s nach Ende zurück — Nachweis: PlayMode-Test `AudioDuckingPlayTests`.
3. Sechs Zonen mit verschiedenen Ambience-Betten und Loops, Schmelze nicht mehr auf dem Fen-Loop, Jensen mit eigenem Track — Nachweis: EditMode-Zuordnungstest.
4. Lautheit in den Zielbändern — Nachweis: `python3 scripts/audio_loudness.py --check` Exit 0 (pytest-gedeckt), Bericht `docs/sloplike/audio-mix/loudness.json`.
5. Windows-Autoplay `-seed 0` Exit 0 ohne Audio-Warnungen im Player-Log — Nachweis: Log unter `docs/sloplike/audio-mix/`.
6. Repo-Gates grün — Nachweis: `unity-verify.py --tests all`, `python3 -m pytest scripts -q`, `check-meta.py`, `check-voice-lines.py` 0 problems.

## Nicht-Ziele
- Neue Sprachaufnahmen oder Textänderungen.
- Neue SFX für Fähigkeiten (abgeschlossen in `sloplike-cyberpunk-abilities`).

## Abhängigkeiten
- `ffmpeg` lokal (PATH oder das statische Binary aus `imageio_ffmpeg`, Stand 2026-12-13 nur dieses); Windows-Player-Stage für Kriterium 5.
