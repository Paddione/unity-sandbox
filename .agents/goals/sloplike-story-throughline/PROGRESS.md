# Progress: sloplike-story-throughline

Prozent: 100 %

## Erledigt
- 2026-12-12: Kriterium 1 — Beleg: Beatsheet `docs/sloplike/story-throughline/beatsheet.md` (Review-Befunde F1–F5, sechs Fahrtenschreiber-Halte, Aktgrenzen, 39 Quest-Übergaben, Boss-Profile); `python3 -m pytest scripts/test_story_throughline.py -q` → 6 passed (RED zuvor in `fb64387`).
- 2026-12-12: Kriterium 2 — Beleg: H23 „Zwölf Karten, drei Käufer“ (drei Allokationsscheine in der Schmelze, Bark `bark.h23.done`) und H24 „Zugestellt“ (Palette mit der eigenen 5070 Ti zu Linus) in `docs/quest-inventory.json`; `StoryThroughlineJourneyTests.H13_Homecoming_OpensWindow_ThenChoice_ThenH23H24` über echte Pickup-Trigger und Gesprächsfenster (`b9c83cb`, `86ceb29`).
- 2026-12-12: Kriterium 3 — Beleg: Akt IV mit Auftraggeber Linus (Funk) und Brückenquest H23 (gated Jensen), Akt III mit H22 „Die angehaltene Fracht“ (Steve, gated Maude), H13-Folge in `dlg.h24.talk.ottilie.3/4` (`h13.shatter`/`h13.hold`). Nebenbei behoben: H13 hatte keinen Dialog, ein Klick auf Linus öffnete nichts (`StoryThroughlineTests.H13_Homecoming_HasATalkWindow`). `python3 scripts/quest_inventory.py --check` Exit 0, `python3 scripts/check-quest-coverage.py` → `uncovered entries: 0` (Szene neu gebaut, `VerifyDiabloZone: OK`).
- 2026-12-12: Kriterium 4 — Beleg: 23 Clips gerendert (RTX 3060 Ti, `3f7f000`), `python3 scripts/check-voice-lines.py` → `voice lines: 281, problems: 0`, `qa_transcribe.py --max-cer 0.25` → 23 Clips, mittlere CER 0,011, 0 über 0,25 (`docs/sloplike/voice-qa-story-throughline.json`), `AddressablesSetup.Ensure` → 451 Einträge, `check-meta.py` OK.

- 2026-12-12: Kriterium 5 — Beleg: Autoplay `bash scripts/run-autoplay.sh … -seed 0` Exit 0, Phasen bis `boss5` + `quests`, `questsDone 39/39`, `questsCaughtUp []`, 0 Exceptions (`docs/sloplike/story-throughline/autoplay-seed0-2026-12-12.json`, Commit `86ceb29`; Linux-FPS-Gate nur advisory); `python3 ~/scripts/unity-verify.py <worktree> --tests all` → pass, EditMode 885/885, PlayMode 523/523 (`docs/test-runs.jsonl`); `python3 -m pytest scripts -q` → 96 passed; `python3 scripts/check-meta.py` OK. Journey-Fall zu Kriterium 2 heißt `StoryThroughlineJourneyTests` statt `QuestJourneyTests`.
- 2026-12-12: Kriterium 6 — Beleg: Eigner-Playtest „Story fühlt sich fortschreitend an“ im Abschlussbericht an den Eigner vermerkt (Abnahme durch Spielen von H1 bis H24).

## Nächste Schritte
- Keine.

## Offene Punkte
- Keine.
