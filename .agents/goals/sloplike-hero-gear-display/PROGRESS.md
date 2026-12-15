# Progress: sloplike-hero-gear-display

Prozent: 100 %

## Erledigt
- 2026-12-15: Kriterium 1 — Beleg: PlayMode `HeroEquipmentAppearanceTests.EveryBodyBaseIsVisibleAtItsBoneAndClearsOnUnequip` grün (alle Rüstungs-/Helmbasen × Magic/Rare und alle Rüstungs-/Helm-Uniques: Renderer vorhanden und aktiv, Bounds am Knochen, Ablegen entfernt das Modell), PlayMode 569/569 (`bd498fa`, `docs/test-runs.jsonl`); Implementierung `bd498fa`.
- 2026-12-15: Kriterium 2 — Beleg: EditMode `HeroGearVisualKeyTests.NetworkMirrorKeyMatchesTheLocalKey` (`DiabloNetworkPlayer.VisualId` == `HeroGearModels.BodyVisualKey` je Basis, Rarität und Unique) grün in EditMode 945/945 (`bd498fa`).
- 2026-12-15: Kriterium 3 — Beleg: Windows-Shotcheck `-hero-gear-shots` auf `Games\sloplike-wip` (Build `bd498fa`, 255 Shots, Exit 0): numerischer Pixelvergleich aller 228 getragenen Aufnahmen gegen die Nackt-Referenz (alles sichtbar), 3D-Sitzmessung `[GearFit]` aus dem PlayMode-Lauf (Offsets/Bounds je Teil innerhalb 0,45 × Körperhöhe), VL-Sichtung aller 69 Zeilen-Kontaktstreifen plus Vollbild-Nachprüfung der Verdachtsfälle — kein Schweben, kein Clipping, keine Unsichtbarkeit; Plan-Task 4 (Sitzkorrekturen) entfiel mit Beleg. Kontaktbögen und Befundliste unter `docs/sloplike/hero-gear-display/`.
- 2026-12-15: Kriterium 4 — Beleg: `python3 ~/scripts/unity-verify.py <worktree> --tests all` Exit 0 (compile pass, EditMode 945/945, PlayMode 569/569, ungefiltert in `docs/test-runs.jsonl` für `bd498fa`); `loc-allowlist.txt` um die neuen Objektnamen/Diagnosezeilen erweitert (deckt zudem die ungedeckten Patch-Diagnosezeilen aus `e33e278`); Repo-Verify (KayKitAssets.Verify, pytest scripts, check-meta) über `agent-workspace.py land`.
- 2026-12-15: Doku — Abschnitt „Sechs Ausrüstungsplätze" in `.agents/goals/SLOPLIKE.md` ergänzt, Eintrag unter „Abgeschlossene Ziele vom 15. Dezember", `docs/sloplike/hero-gear-display/README.md` mit Befundliste.

## Nächste Schritte
- Keine.

## Offene Punkte
- Keine.
