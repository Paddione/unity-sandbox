# Progress: sloplike-audio-mix

Prozent: 100 %

## Erledigt
- 2026-12-13: Kriterium 1 — Beleg: `AudioMixerRoutingTests` (EditMode: Gruppen, exponierte Parameter, Quellscan aller `AddComponent<AudioSource>`-Fabriken) und `AudioMixerRoutingPlayTests` (Fabriken auf ihrem Bus, Regler → dB-Fader) grün im Volllauf (EditMode 904/904 `64802c2`, PlayMode 526/526 `b2e1291`). Szene und Prefabs tragen keine AudioSource (Ist-Befund B1).
- 2026-12-13: Kriterium 2 — Beleg: `AudioDuckingPlayTests.Voice_DucksMusicAndAmbience_ThenReleases` grün (Music und Ambience ≥ 6 dB tiefer 0,5 s nach Zeilenstart, 1 s nach `Stop` auf ±0,5 dB zurück).
- 2026-12-13: Kriterium 3 — Beleg: `AudioZoneMapTests` grün (sechs verschiedene Loops und Betten, Schmelze = `CrucibleLoop`, Jensen = `JensenTrack`, Betten stereo, ≥ 10 s, verschieden).
- 2026-12-13: Kriterium 4 — Beleg: `python3 scripts/audio_loudness.py --check` Exit 0 (music 10, ambience 7, sfx 72, voice 289 Dateien, 0 außerhalb), Bericht `docs/sloplike/audio-mix/loudness.json`, `scripts/test_audio_loudness.py` 10 passed.
- 2026-12-13: Kriterium 5 — Beleg: `docs/sloplike/audio-mix/autoplay-windows-seed0.log` (Build `b2e1291`, RTX 3060 Ti, `DONE phases=15 exceptions=0 quests=39/39`, `exit=0`, keine Audio-/Mixer-/`[Res]`-Warnung).
- 2026-12-13: Kriterium 6 — Beleg: `unity-verify.py --tests all` (Compile pass, PlayMode 526/526; EditMode nach Allowlist-Fix `unity-verify.py --tests editmode` pass 904/904 auf `64802c2`), `python3 -m pytest scripts -q` 106 passed, `check-meta.py` OK, `check-voice-lines.py` 0 problems, `check-sfx-clips.py` 0 problems, `check-audio-manifest.py` OK (43 cues, 10 tracks).

## Nächste Schritte
- Keine.

## Offene Punkte
- Keine.
