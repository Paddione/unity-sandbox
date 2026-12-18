# Goal: sloplike-boss-intro-spektakel

Angelegt: 2026-12-18. Herkunft: Eigner-Anfrage (`/setgoal`): Boss-Intros so spannend wie Borderlands-Boss-Intros, mit gemalter Namensgrafik und Action-Sound. Alle Empfehlungen der Fragerunde übernommen.

health_goals: [G-DIABLO07, G-DIABLO03]
plan_refs: [.agents/plans/sloplike-boss-intro-spektakel/tasks.md]

## Objective

Jeder der fünf Boss-Spawn-Intros (Abt, Musk, Altman, Amodei, Jensen) wirkt wie eine actionreiche Vorstellungs-Sequenz: schnelle Schnitte auf den Boss, ein Freeze-Frame mit gemalter Titelgrafik des Bossnamens, die einschlägt, darunter ein witziger Untertitel, unterlegt mit Riser, Impact-Slam und Musik-Stinger. Phase-2-Wechsel zeigen einen kurzen Titel-Stinger, ohne den Kampffluss zu bremsen. Der Look ist eigenständig: Genre-Anleihe, keine Kopie von Borderlands-Schrift oder -Assets.

## Ist-Befunde

- B1 `CutsceneDirector.BossIntros` (`sandbox/Assets/Scripts/Story/CutsceneDirector.cs:48`) definiert 5 Intros (je 9 s) und 5 Phase-2-Showcases (je 4 s); der Bossname läuft über `bannerKey` → `ShowLetterbox(banner)` als reiner Text.
- B2 Ton beim Intro: nur `DiabloAudio.PlayBossRoar()`; der Abt hat zusätzlich `Resources/Cutscene_BossIntro` (Timeline mit 2 Cinemachine-Shots + Voice-Track, `BossIntroTimeline.cs`).
- B3 Die Kamera nutzt zwei Einstellungen über `FrameActor(…, action, t)`; Schnittwechsel bei der Hälfte der Dauer.
- B4 Vorhandene Fonts: `Resources/Fonts/{Cinzel-Bold,AlegreyaSans-*}.ttf`; keine Titelgrafiken.
- B5 Mixer `SloplikeMixer` (Bus SFX/Music/Voice/UI), Lautheitsziele `docs/sloplike/audio-targets.json`, Messung `scripts/audio_loudness.py`; Ducking bei `StoryVoice.Speaking`.
- B6 Das Koop-Gate (`DiabloNetworkPlayer.BossIntro.cs`) hält Schaden, bis alle Spieler das Intro bestätigt haben; die Intro-Dauer bestimmt die Wartezeit.
- B7 Ist-Belege: `docs/sloplike/boss-intros/boss-intros.webp`; Tests `CutsceneDirectorTests`, `BossIntroPlaybackTests`; Health `G-DIABLO07` (Cutscene-Vertrag) in `~/scripts/health_probes/diablo_unity.py`.

## Entscheidungen

- D1 Umfang: 5 Spawn-Intros voll, Phase 2 nur kurzer Titel-Stinger (≤ 1,5 s Overlay, keine Eingabesperre).
- D2 Bossname als gemalte, freigestellte Titelgrafik je Boss (generiert, Ink/Pinsel-Stil, eigener Look) plus Untertitel als Loc-Key (DE/EN) als Laufzeit-Text.
- D3 Sound lokal generiert (`studio_generate_audio`): Riser, Titel-Slam/Impact, Musik-Stinger, Whoosh für Schnitte; gebacken auf die SFX-Lautheitsziele, geroutet über `SloplikeAudioMix`.
- D4 Ablauf je Intro (Eigenentscheidung): Establishing → 2–3 schnelle Schnitte inkl. Showcase-Cast → Freeze-Frame (Entsättigung, Farbblitz) mit Titel-Slam und Screenshake → Untertitel → Rückkehr. Gesamtdauer bleibt ≤ 9 s, damit das Koop-Gate (B6) nicht länger wartet.
- D6 (2026-12-18, Planung) Die Titelgrafik entsteht per Offline-Generator (`scripts/make_boss_titles.py`, OFL-Schrift mit Ink-Verfremdung) statt per Bildmodell: lokal ist kein Bildmodell geladen, und Bildmodelle buchstabieren lange Namen wie „Lederjacken-Leviathan“ unzuverlässig. Der Name ist je Sprache verschieden, also eine Grafik je Boss und Sprache.
- D7 (2026-12-18, Eigner-Entscheidung) Der Dialog endet genau im Titel-Slam: `CutsceneDirector.SlamTime` = max(5,4 s, Länge der deutschen Intro-Zeile). Längere Zeilen schieben Slam und Schnitte proportional nach hinten (`Pace`), kürzere setzen um `SlamAt − Länge` verzögert ein. Die Karte steht danach wie bisher 3,6 s, die Zitatzeile verschwindet mit dem Slam aus dem Banner. Damit ersetzt D7 die 9-s-Obergrenze aus D4: Die Intros dauern 9 s (Jensen) bis 13,4 s (Altman/Glasswright), und das Koop-Gate wartet entsprechend länger. Gemessen wird in jeder Sprache am deutschen Clip, damit Koop-Clients gleich lange warten.
- D5 Ohne Asset (Batchmode, fehlende Textur) fällt die Titelkarte auf Cinzel-Text zurück; Tests laufen damit deterministisch.

## Erfolgskriterien

1. Alle 5 Spawn-Intros zeigen eine Titelkarte mit Boss-Titelgrafik und Untertitel. — Nachweis: PlayMode-Test prüft je Intro aktive Titelkarte mit nicht-leerer Textur und Loc-Untertitel (DE/EN).
2. Phase-2-Wechsel zeigt den Titel-Stinger ≤ 1,5 s ohne Eingabesperre. — Nachweis: PlayMode-Test (Dauer, Bewegung aktiv).
3. Riser, Slam und Stinger erklingen synchron zum Freeze-Frame auf den richtigen Bussen. — Nachweis: PlayMode-Test zählt die Cues je Intro; `scripts/audio_loudness.py` hält die SFX-Ziele für die neuen Dateien (≤ −1 dBTP).
4. Koop-Gate und Skip-Pfad bleiben intakt. — Nachweis: `BossIntroPlaybackTests`, `CutsceneDirectorTests` grün, `G-DIABLO07` ohne Befund.
5. Verify-Gate grün. — Nachweis: `python3 ~/scripts/unity-verify.py <worktree> --tests all` Exit 0, Volllauf in `docs/test-runs.jsonl`.
6. Sichtbeleg je Boss. — Nachweis: Windows-Shotcheck-Screenshots der Titelkarte aller 5 Bosse unter `docs/sloplike/boss-intro-spektakel/`.
7. Eigner-Abnahme „so spannend wie gewünscht“. — Nachweis: Eigner-Playtest (Eigner-Abnahme).

## Nicht-Ziele

- Neue Boss-Modelle, Animationen oder Voice-Lines.
- Umbau des Koop-Gates oder des Story-Ablaufs.
- Übernahme von Borderlands-Schrift, -Grafiken oder -Sounds.

## Abhängigkeiten

- Studio-Generierung (Bild/Audio) auf der lokalen GPU.
- Windows-Shotcheck-Stage (`Games\sloplike-wip`).
