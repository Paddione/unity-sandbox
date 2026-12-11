# Goal: sloplike-story-throughline

health_goals: [G-DIABLO03, G-DIABLO07, G-QUESTCOVER01]
plan_refs: [.agents/plans/sloplike-story-throughline/tasks.md]

## Objective
Akt I–IV fühlen sich beim Spielen wie eine fortschreitende Geschichte an: jede Hauptquest übergibt sichtbar an die nächste, jeder Akt kündigt seinen Boss an und endet mit einem Haken zum nächsten, und der Lieferwagen-/5070-Ti-Faden aus H1 wird im Finale aufgelöst. Bosse treten so auf, wie ihr öffentliches Profil (als Parodie) es erwarten lässt.

## Ist-Befunde
- B1 SSOT `docs/story-bible.md`: 36 Quests (Akt I H1–H5, H14–H17, N1–N3, N8–N11; Akt II H6–H9, H18, H19, N4, N5, N12–N15; Akt III H10–H13, N6, N7; Akt IV H20, H21); Regeln in `docs/quest-inventory.json`.
- B2 Der Lieferwagen-/Fahrtenschreiber-Faden existiert nur in `LocCatalog.Intro.cs`, `quest.h1.*`, `dlg.h1.*`; keine spätere Zeile greift ihn wieder auf.
- B3 Akt IV: H20/H21 ohne Auftraggeber und ohne NPC-Dialog, nur Jensen-Zeilen 4a–4d (`LocCatalog.ActFour.cs`).
- B4 Akt III: 4 Haupt-, 2 Nebenquests; H10 sind nur Gespräche; die H13-Entscheidung (`H13ChoiceUI`) hat in Akt IV keine erzählte Folge.
- B5 Boss-Gating `Story/ActBossGate.cs` Z. 34–37; Altman-Vorauftritte 2a–2c; Maude erscheint erst im H9-Abschluss, Jensen wird vor Akt IV nicht angekündigt.
- B6 Save v19 (Sektor-Runs); Story-Flags laufen ohne eigenes Save-Feld (Präzedenz `bossspawn.<akt>`).

## Entscheidungen
- D1 Eigner (2026-12-12): Texte + Questkette inklusive neuer Brückenquests und Neuvertonung.
- D2 Zuerst Beatsheet `docs/sloplike/story-throughline/beatsheet.md`: je Quest Vorgänger/Nachfolger, Boss-Vorahnung, offene Fäden; dazu eine Boss-Profiltabelle (öffentliches Profil → Akt-Thema → Kampfsignatur) als Eingabe für `sloplike-boss-signature-fights`.
- D3 Neue Quests mit neuen IDs (`h22+`, `n16+`); bestehende IDs und `StoryIds` unverändert. Flags über Story-Flags; Save-Migration v19→v20 nur, wenn ein neues Feld unvermeidbar ist.
- D4 Satire-Leitplanke D2 der Bibel gilt; Boss-Eigenheiten nur aus öffentlich bekannten Auftritten/Memes, keine erfundenen Tatsachenbehauptungen.
- D5 Bestehende CEO-Boss-Zeilen bleiben; neue Zeilen kommen hinzu, eine Änderung bestehender Boss-Zeilen nur mit Begründung im Beatsheet.
- D6 Geänderte/neue Zeilen per `scripts/voice/render_voices.py` vertont und per `scripts/voice/qa_transcribe.py` geprüft (Verfahren wie `sloplike-tech-satire-dialogues`).

## Erfolgskriterien
1. Das Beatsheet deckt alle Quests ab; jede Hauptquest nennt Vorgänger/Nachfolger, jede Aktgrenze eine Boss-Vorahnung — Nachweis: `python3 -m pytest scripts/test_story_throughline.py -q` gleicht das Beatsheet gegen `docs/quest-inventory.json` ab.
2. Der Lieferwagen-Faden ist in Akt IV aufgelöst (mindestens eine Quest mit Fahrtenschreiber/Ladung) — Nachweis: Eintrag in `docs/quest-inventory.json` + `QuestJourneyTests`-Fall.
3. Akt IV hat einen Auftraggeber und mindestens eine Brückenquest, Akt III mindestens eine zusätzliche Quest, und die H13-Entscheidung hat eine erzählte Folge in Akt IV — Nachweis: `python3 scripts/quest_inventory.py --check` Exit 0, `python3 scripts/check-quest-coverage.py` 0 offen, Journey-Tests der neuen Quests.
4. Vertonung vollständig — Nachweis: `python3 scripts/check-voice-lines.py` 0 problems, `qa_transcribe.py --max-cer 0.25` Exit 0, Bericht `docs/sloplike/voice-qa-story-throughline.json`.
5. Gates grün — Nachweis: Autoplay `-seed 0` Exit 0 bis `boss5` + `quests` mit allen Quests, `python3 ~/scripts/unity-verify.py <worktree> --tests all` pass, `python3 -m pytest scripts -q` grün, `python3 scripts/check-meta.py` OK.
6. Eigner-Abnahme (Playtest „Story fühlt sich fortschreitend an“) im Abschlussbericht vermerkt.

## Nicht-Ziele
- Boss-Kampfmechaniken (Goal `sloplike-boss-signature-fights`).
- Neue Zonen, Szenen-Neubauten oder 3D-Modelle; Platzierungen von NPCs und Pickups sind erlaubt.
- Änderungen an Sektor-Runs und an der Intro-Cutscene.

## Abhängigkeiten
- `sloplike-tech-satire-dialogues` (Textbasis; dessen Eigner-Playtest bleibt offen).
- Lokale TTS-/STT-Venvs (`~/unsloth-boxes/voice-tts/.venv`, `~/models/voice/stt-server/.venv`).
