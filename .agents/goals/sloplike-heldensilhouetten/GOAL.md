# Goal: sloplike-heldensilhouetten

health_goals: none (Einmalige gestalterische Überarbeitung mit Bildvergleich.)
plan_refs: [.agents/plans/sloplike-heldensilhouetten/tasks.md]

## Objective
Die spielbare Figur und ihre getragenen Gegenstände erhalten aus der Spielkamera erkennbare Konturen. Kleidung, Haare und Einkaufstasche greifen die Alltagserzählung der Kampagne auf.

## Ist-Befunde
- B1 ClassCatalog.All enthält einen Helden. ClassAppearance verwendet NormaloBoy und NormaloGirl.
- B2 art-src/hero-boss-redesign/normalo.py modelliert Kleidung, Tasche und Grafikkarton auf dem Spielrig.

## Entscheidungen
- D1 Spielbare Figuren und sichtbare Ausrüstung mit markanter Silhouette, vom Eigner bestätigt.
- D2 Beide Körpervarianten und die Einkaufstasche mit Grafikkarton im Kampagnenlook überarbeiten. Als ausrüstbare Gegenstände erhalten Emberbrand Blade und Lantern of the Hold jeweils eine neue Kontur.

## Erfolgskriterien
1. Beide Heldenvarianten und ihre getragenen Gegenstände haben unterscheidbare Konturen — Nachweis: BlenderMCP-Export und Vergleich der Modellansichten.
2. Die Überarbeitung ist in der Spielkamera sichtbar — Nachweis: gepaarte Unity-Aufnahmen.
3. Die Modelle importieren und die Projektprüfungen bestehen — Nachweis: Unity-Verify und Repo-Verify.

## Nicht-Ziele
- Bosse, Begleiter und Änderungen am Kampfsystem.

## Abhängigkeiten
- BlenderMCP und Unity 6000.0.85f2.
