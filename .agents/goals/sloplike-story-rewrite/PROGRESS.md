# Progress: sloplike-story-rewrite

Prozent: 80 %

## Erledigt

- `sandbox/Assets/Scripts/Story/StoryModel.cs`: `StoryFlags` neu (Boss je Akt:
  musk/altman/amodei/huang, `AltmanVisits` 2a/2b/2c, `ActuallyIndians`,
  `AmodeiSiTwist`, `BossForAct`). Katalog unverändert (IDs/Mechanik/Save-Vertrag
  stabil, D3).
- `sandbox/Assets/Scripts/Localization/LocCatalog.Story.cs`: Questtitel und
  -summaries auf Sloplike umgeschrieben; Bossziele h4/h8/h12 nennen
  Musk/Altman/Maude. Neu: `npc.musk/altman/maude/huang`, `story.act1-4.name`,
  `bark.altman.2a/2b/2c`, `bark.altman.reveal`, `bark.maude.3d/3e/3f`
  (exakt GOAL D4/D5/D6), `story.twist.indians/si`.
- `scripts/voice/voice_lines.py`: `STATIC_LINES` mit den 7 neuen Beats.
- `docs/audio/voices.json`: generische Parodiestimmen `altman`, `maude`.
- `docs/story-bible.md`: auf Sloplike umgeschrieben (beide Wendungen, D2).
- `sandbox/Assets/Tests/EditMode/StoryModelTests.cs`: neu, 6 Tests.
- Satire-Guard D2 eingehalten.

## Belege

- EditMode 81/81 grün (`StoryModelTests, StoryStateTests, LocalizationTests,
  StoryVoiceTests, Akt1/2/3ModellTests, CutsceneDirectorTests`):
  `/tmp/opencode/editmode-story.log` (EXIT=0; `StoryModelTests` 6/6 auch
  einzeln: `/tmp/opencode/editmode-storymodel.log`).
- `python3 scripts/loc_sync.py`: pending 0, unlisted 0, stale allow 0.
- Voice-Render CPU-only `--only` 7 Keys fehlerfrei (7/7 Clips + 2 Refs);
  `qa_transcribe.py`: 7 Clips, mittlere CER 0,004, 0 über 0,25
  (`/tmp/opencode/qa-transcribe.log`, EXIT=0).
- Autoplay `-seed 0`: Exit 0 bis `complete`, 34/34 Quests, Bosse fallen zuletzt
  (`1:Kilnmother:- 2:Glasswright:- 3:Thewes:-`), 0 Exceptions
  (`artifacts/autoplay/2026-11-29/autoplay-result.json`,
  Log `/tmp/opencode/autoplay-seed0.log`). FPS-Gate fällt auf llvmpipe wie
  erwartet (advisory; Perf-Gate ist der Windows-GPU-Shotcheck).

- 2026-11-29 (Paket `sloplike-boss-fixes`, Beleg zu Kriterium 3): Im Spiel bucht Altmans Niederlage `ActuallyIndians` mit `bark.altman.reveal`, Maudes Niederlage `AmodeiSiTwist`; Autoplay `-seed 0` Log `[Altman] slain, reveal booked.` und `[Maude] slain, SI twist booked.` (`artifacts/autoplay/2026-11-29/autoplay-player.log`, Commit `101543e`). Die drei Altman-Auftritte 2a–2c (Kriterium 4) sind weiterhin nicht in der Szene verdrahtet.

## Offene Punkte (Fremd-Scope)

- Eigner-Abnahme der Questtexte/Bibel (Kriterium 1) am 2026-11-29 erteilt („freigabe erteilt“), am 2026-11-29 nach Ketten-Abschluss bestätigt („abnahme erteilt“): Texte, Bibel und Clips sind abgenommen.
- `LocCatalog.Dialog.cs` spricht teils noch alte Namen — separater Dialog-Pass.
- PlayMode-Staging (Altman-3×-Auftritte, SI-Wende) und Windows-Shots gehören
  den Staging-Paketen (`CutsceneDirector` u.a.); Flags, Texte, Clips liegen hier.

## Nichts zu tun

- Build-Artefakte (`addressables_content_state.bin`, `link.xml`) bewusst nicht
  committet (vgl. 7d8171c).
