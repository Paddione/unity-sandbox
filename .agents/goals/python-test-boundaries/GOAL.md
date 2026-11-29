# Goal: python-test-boundaries

health_goals: none (Einmalige Überführung des Coverage-Befunds in eine Testarchitektur.)
plan_refs: [.agents/plans/python-test-boundaries/tasks.md]

## Objective
Für Python-Änderungen lässt sich vor dem Review bestimmen, welcher Test einen Fehler erkennen kann. Für generierte Assets ist der Übergang von der Dateiprüfung zum Unity-Import benannt.

## Ist-Befunde
- B1 Die pytest-Suite in repo.yaml umfasst 75 erfolgreiche Fälle. Der Branch-Coverage-Lauf erfasste unter scripts/ 1092 von 1983 Anweisungen und 389 von 792 Zweigen.
- B2 Der Scan maß für die 27 Python-Dateien unter art-src/ und docs/ keine ausgeführten Zeilen.

## Entscheidungen
- D1 Python und seine Schnittstellen zu Unity bilden den Umfang.
- D2 Die Abnahme orientiert sich an beobachtbaren Fehlern je Schicht.

## Erfolgskriterien
1. Die Architektur ordnet alle drei Python-Verzeichnisse Prüfarten und Fehlerbeispielen zu. Nachweis: Matrix in docs/python-test-boundaries.md.
2. Die Architektur benennt die Übergabe für Audio und visuelle Assets sowie ausführbare Prüfungen. Nachweis: Ablaufbeispiele und grüner Lauf von pytest und check-meta.py.

## Nicht-Ziele
- Spielweite C#-Architektur, neue CI-Schwellen und Ausbau der Testmenge.

## Abhängigkeiten
- Vorhandene Python- und Unity-Prüfwerkzeuge aus repo.yaml.
