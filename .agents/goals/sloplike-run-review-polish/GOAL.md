# Goal: sloplike-run-review-polish

Angelegt: 2026-12-15. Herkunft: Eigner-Anfrage (`/setgoal`), Umfang „alle fünf Empfehlungen“ per Rückfrage festgelegt.

health_goals: [G-DIABLO03, G-DIABLO05]

## Objective

Die fünf Empfehlungen aus `docs/sloplike/run-review.md` sind im Spiel umgesetzt. Beim Aufstieg
wechseln die Arenen. Das Finale verlangt messbar mehr Entscheidungen. Die Heldenerstellung zeigt
die Figur von vorne. Nach dem Sieg bleibt Zeit für die Beute. Frühere Sektorstufen lassen sich
wieder wählen.

## Ist-Befunde

- B1 Arenawahl: `SectorRules.cs` (Stufe + Seed mod 3) zusammen mit dem Seed aus `SectorTerminalUI.cs` (RunSeed + 31 × Stufe + Starts). Bei direktem Aufstieg kann dieselbe Arena wiederkehren (Review §1).
- B2 Schaden pro Minute (Anteil des maximalen Lebens) auf Normal: zone3 0,80/0,65, boss4 0,13/0,14, boss5 0,19/0,14 (`docs/sloplike/balance/after/n0.json`, `n1.json`). Die letzten Bossphasen fordern kaum (Review §2).
- B3 `HeroPreviewView.cs` nimmt 180° als Frontansicht an und schwenkt nur ±25°. Die Windows-Aufnahme `look-scorecard/after/menu_02_menu_create.jpg` zeigt den Hinterkopf (Review §3).
- B4 `SectorRun.cs` startet den Rücktransport sechs Sekunden nach dem Öffnen der Truhe. Auf Stufe 30 legt die Truhe zwölf Gegenstände ab (Review §4).
- B5 `SectorTerminalUI.cs` zeigt nur die letzten acht freigeschalteten Stufen. `SectorRules.cs` erlaubt alle (Review §5).
- B6 Die Testbasis ist grün: EditMode 946/946, PlayMode 574/574 (`8d62010`, `docs/test-runs.jsonl`).

## Entscheidungen

- D1 Alle fünf Empfehlungen, in der Reihenfolge 1, 5, 3, 4, 2: erst die kleinen Regeln, dann die Koop-Abstimmung, zuletzt die Messung (Eigner, 2026-12-15).
- D2 Spielerreaktionen bleiben Hypothesen. Abnahme per Test, Autoplay-Messung und Windows-Shotcheck. Ein Eigner-Playtest ist kein Kriterium dieses Goals.
- D3 `health_goals: [G-DIABLO03, G-DIABLO05]`: Die Test-Suites und die Windows-Stage müssen nach der Umsetzung grün bleiben.

## Erfolgskriterien

1. Arenen rotieren: Der erste Schauplatz kommt aus dem Profilseed und schaltet pro Start weiter, der Beuteseed bleibt unverändert. Sowohl bei drei direkten Aufstiegen als auch bei drei Wiederholungen derselben Stufe kommen alle drei Arenen vor. — Nachweis: PlayMode- oder EditMode-Integrationstest über den Terminalpfad.
2. Stufen blättern: Das Terminal wählt die höchste Stufe vor und blättert per Pfeilen bis Stufe 1, auch bei 9 und 30 freigeschalteten Stufen. Vorschau, Startknopf und gestarteter Lauf zeigen dieselbe Stufe. — Nachweis: Test, Windows-Shotcheck des Terminals bei Stufe 1 mit 30 freigeschalteten Stufen.
3. Heldenvorschau von vorne: Jedes wählbare Modell zeigt beim Öffnen und nach einem Frisurwechsel Gesicht und Haaransatz, Drehen per Ziehen ist möglich. — Nachweis: Test der Startausrichtung je Modell, Windows-Shotcheck je Modell.
4. Beutezeit: Solo startet der Rücktransport erst über die Aktion „Zurück nach Lantern Hold“. Im Koop zeigt das Spiel die Bereitschaft der Gruppe und versetzt erst, wenn alle bereit sind. Niemand wird beim Sichten versetzt. — Nachweis: PlayMode-Tests für Solo und Zweiergruppe, Windows-Shotcheck auf Stufe 30.
5. Finale: Für boss4 und boss5 werden Ausweichen, Treffer und Leerlauf getrennt erfasst. Nach der Abstimmung liegt der Schaden pro Minute auf Normal in boss4 und boss5 bei mindestens 0,25 und alle Läufe bestehen den Balancecheck. — Nachweis: Autoplay auf denselben Seeds vor und nach der Änderung, `balance-targets.json`-Check, Messdateien unter `docs/sloplike/balance/`.
6. Verify-Gate und Volllauf: `python3 ~/scripts/unity-verify.py <worktree> --tests all` endet mit Exit 0. `docs/test-runs.jsonl` enthält ungefilterte Volläufe ohne Fehler. `repo.yaml:verify` ist grün. `run-review.md` und `SLOPLIKE.md` vermerken die Umsetzung. — Nachweis: JSON-Urteil, Zeilen in `test-runs.jsonl`, Commits.

## Nicht-Ziele

- Keine neuen Arenen, Bosse oder Beutetabellen.
- Keine Save-Migration.
- Keine Änderungen am Agent-Board. Die stehen im dotfiles-Goal `agent-board-unity-spielstand`.

## Abhängigkeiten

- Windows-Shotcheck über die WIP-Stage `Games\sloplike-wip` (`stage-windows.sh`).
- Autoplay- und Balance-Werkzeuge aus `docs/sloplike/balance/`.
