goal: sloplike-sector-runs

# Plan: Sektor-Runs

1. `Endgame/SectorRules.cs`: reine Regeln (Freischaltung, Stufenbereich, Skalierung, Wellen, Zonenwahl, Truhen-Rolls) mit EditMode-Tests.
2. Save v19: `SaveGame.sectorBest`, Migration v18 → v19, `RunProfile.SectorBest`, EditMode-Roundtrip.
3. `Endgame/SectorRun.cs`: Laufzeit-Direktor (Teleport, Wellen-Spawn mit Rollen/Affixen, Timer, Erfolg/Abbruch, Truhe, Rückkehr) plus HUD-Zeile.
4. `Endgame/SectorTerminal.cs` + `SectorTerminalUI.cs`: Terminal am Stadtanker, Panel mit Stufen-Chips und Start, Loc-Schlüssel DE/EN.
5. PlayMode-Tests `SectorRunTests` für Kriterien 1–3.
6. Shotcheck `-sector-shots`, Windows-Shots nach `docs/sloplike/sector-runs/`.
7. Volle Suiten, Playtest-Abschnitt, SLOPLIKE.md, PROGRESS auf 100 %, land.
