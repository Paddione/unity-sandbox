---
goal: sloplike-boss-intro-spektakel
health_goals: [G-DIABLO07, G-DIABLO03]
branch: feature/sloplike-boss-intro-spektakel
status: completed
---

# Plan: sloplike-boss-intro-spektakel

Boss-Spawn-Intros bekommen eine Vorstellungs-Sequenz mit Schnitten, Freeze-Frame,
einschlagender Titelkarte (gemalter Name je Boss und Sprache + Untertitel) und
eigenem Action-Sound. Phase 2 zeigt einen Mini-Stinger. Koop-Gate, Skip-Pfad und
der Test-Seam `CutsceneDirector.BannerText` bleiben unverändert.

## Entscheidungen der Planung

- P1 Titelgrafik offline per `scripts/make_boss_titles.py` (Pillow): OFL-Display-Schrift
  (Bangers), Ink-Verfremdung (Rauschmaske, Pinselkanten), Kontur, versetzter Schatten,
  Farbspritzer. Je Boss und Sprache eine PNG unter
  `sandbox/Assets/AddressableAssets/BossTitles/<boss>_<de|en>.png`. Grund: lokal ist
  kein Bildmodell geladen, und Bildmodelle buchstabieren lange Namen unzuverlässig
  (vermerkt als D6 im Goal). Der Generator ist deterministisch (fester Seed).
- P2 Vier neue SFX-Cues über die bestehende Pipeline `scripts/audio/render_sfx.py`
  (Stable-Audio-3-Small-SFX, Lock-Hash, Mastering ≤ −1 dBTP): `IntroWhoosh`,
  `IntroRiser`, `TitleSlam`, `TitleStinger`. Tonale Cues, die das Modell nicht trifft,
  über `synth_events` (wie `Gate`/`Heal`).
- P3 Zeitachse des 9-s-Intros: 0 s Establishing + Whoosh, 1,8 s Schnitt 2 + Whoosh,
  4,4 s Schnitt 3 (Nahaufnahme nach der Verwandlung), 4,1 s Riser, 5,4 s Freeze (Boss-Animator speed 0,
  Farbflut-Overlay, Weißblitz) + TitleSlam + TitleStinger + Screenshake, Titelkarte
  bis 8,6 s, dann Ausblendung. Showcase-Casts verteilen sich vor dem Freeze.
- P4 Phase 2: `BossTitleCard.ShowMini` 1,4 s am oberen Rand, nur `TitleSlam`, keine Sperre.
- P5 Fallback ohne Textur: Cinzel-Text in derselben Karte (Batchmode/Tests).

## Tasks

### T1 Titelgrafiken
- Datei: `scripts/make_boss_titles.py`, `scripts/test_make_boss_titles.py`,
  `sandbox/Assets/AddressableAssets/BossTitles/*.png` (+ `.meta`), Font-Lizenz
  `docs/sloplike/boss-intro-spektakel/FONT-LICENSE.txt`.
- Namen aus `LocCatalog` (DE/EN) als Eingabe-Tabelle im Skript.
- Verify: `python3 -m pytest scripts/test_make_boss_titles.py -q` grün (Größe,
  Alpha-Anteil, eine Datei je Boss×Sprache); Sichtprüfung der 10 PNGs.

### T2 Sounds
- Datei: `docs/audio/manifest.json` (4 Cues), `scripts/audio/render_sfx.py` (Kategorie),
  `sandbox/Assets/AddressableAssets/Sfx/{IntroWhoosh,IntroRiser,TitleSlam,TitleStinger}.wav`,
  `docs/audio/sfx.lock.json`, `sandbox/Assets/Scripts/DiabloAudio.cs` (Cues mit
  Synth-Fallback, Zähler `IntroCueCount`).
- Verify: `python3 scripts/check-sfx-clips.py` Exit 0, `python3 scripts/audio_loudness.py`
  ohne Befund für die neuen Dateien, `python3 -m pytest scripts -q` grün.

### T3 Titelkarte
- Datei: `sandbox/Assets/Scripts/Story/BossTitleCard.cs` (neu), Loc-Keys
  `cutscene.title.<boss>.sub` DE/EN in `LocCatalog.Story.cs`.
- Seams: `Visible`, `Mini`, `HasArt`, `TitleArtName`, `Subtitle`, `ShowFull(idx, now)`,
  `ShowMini(idx, now)`, `Tick(now)`, `Hide()`.

### T4 Sequenz im CutsceneDirector
- Datei: `sandbox/Assets/Scripts/Story/CutsceneDirector.cs`, ggf. `BossIntroTimeline.cs`.
- Drei Kamera-Einstellungen, Freeze, Schnitt-Sounds, Titelkarte, Mini-Stinger in Phase 2,
  Aufräumen in `End`/`ResetRun` (Animator-Speed zurück, Karte aus).

### T5 Tests
- Datei: `sandbox/Assets/Tests/EditMode/BossTitleCardTests.cs`,
  `sandbox/Assets/Tests/PlayMode/BossIntroSpectaclePlayTests.cs`; bestehende
  Timing-Asserts in `CutsceneDirectorTests` an P3 anpassen, falls nötig.
- Kriterien 1–4 des Goals als Asserts.

### T6 Verify und Belege
- `python3 ~/scripts/unity-verify.py <worktree> --tests all` Exit 0, Volllauf in
  `docs/test-runs.jsonl`; `G-DIABLO07`-Probe ohne Befund.
- Windows-Shotcheck: Titelkarte aller 5 Bosse nach
  `docs/sloplike/boss-intro-spektakel/`.
- `SLOPLIKE.md` Abschnitt Boss-Intros nachtragen, PROGRESS.md fortschreiben, `land`.
