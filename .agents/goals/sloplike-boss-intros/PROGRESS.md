# Progress: sloplike-boss-intros

Prozent: 100 %

## Erledigt
- 2026-12-10: Lokalen Start- und Freigabepfad in CutsceneDirector untersucht.

- 2026-12-10: Sichtprüfung der vorhandenen Aufnahmen unter `docs/hero-boss-redesign` (33, 34, 37, 38) und `docs/sloplike/shots-2026-12-01` (13, 14). Altman, Amodei und Jensen überwiegend von hinten, Altmans Monsterkopf am oberen Kinobalken.
- 2026-12-10: Frontal versetzte Einstellungen und Freigabe über serverseitig bestätigte Wiedergabe in `f031561`, vollständige Offline-Wiedergabe in `83094b6`. Testlauf im Worktree: 89 Python-Tests bestanden, Asset-Metadaten, Goal-Lint und Workspace-Check grün.

- 2026-12-10: Kriterium 2 — zwei eigenständige Host-/Client-Paare, fünf Intros pro Paar. Beim Abt bestätigten im ersten Lauf Host und dann Client, im zweiten Client und dann Host. Pro Lauf fünf erfolgreiche Schadensproben nach Freigabe und unveränderte HP während der Sperre. Beleg: `docs/sloplike/boss-intros/koop.log.txt`.

- 2026-12-10: Kriterium 1 — 15 Aufnahmen im Linux-Player aus DiabloZone auf 960 × 540, Auftritt, Aktionsaufnahme und Rückkehr für Abt, Musk, Altman, Amodei und Jensen. Visuell geprüft nach der Korrektur verdeckender Gegner, HUD und Untertitel. Beleg: `docs/sloplike/boss-intros/boss-intros.webp`.

- 2026-12-10: Kriterium 3 — Unity-Verify gegen `dc79bbf`: pass, 878/878 EditMode und 521/521 PlayMode, Beleg in `docs/test-runs.jsonl`. Unity meldete nach Schreiben des erfolgreichen PlayMode-Ergebnisses beim Beenden SIGFPE. KayKitAssets.Verify erfolgreich, 89 Python-Tests und check-meta grün.

## Nächste Schritte
- Keine.

## Offene Punkte
- Keine.
