# Python-Testgrenzen in Unity Sandbox

Wähle die Prüfung nach dem ersten Ort, an dem der Fehler beobachtbar ist. Wenn Python eine Datei für Unity erzeugt, haben Produzent und Konsument je einen eigenen Vertrag.

| Bereich | Verhalten | Abnahme bei Änderungen |
|---|---|---|
| scripts/ – Validatoren, Inventare, Lokalisierung und Reports | Eingaben parsen, Entscheidungen treffen, Fehler melden | pytest mit kleinstem gültigen und gezielt fehlerhaftem Beispiel. Bei schreibenden Werkzeugen in einem temporären Verzeichnis Ausgabe, Exitcode und Erhalt bestehender Daten prüfen. |
| scripts/audio, scripts/voice und Medienrenderer | Ereignisse zuordnen, Dateien erzeugen, externe Programme aufrufen | Zuordnung isoliert prüfen. Für Formatänderungen eine kleine Datei mit dem echten Writer erzeugen und unabhängig einlesen. Externe Modelle oder Renderer an der Prozessgrenze ersetzen, wenn nur Fehlerbehandlung geprüft wird. |
| art-src/ – Figuren und Intro | Generatoren erzeugen Geometrie und Szeneninhalte | Reine Transformationen mit pytest prüfen. Änderungen am Export mit dem vorgesehenen Generator ausführen und ein repräsentatives Ergebnis auf Geometrie, Namen und Materialzuordnung prüfen. |
| docs/ – Menü-, Welt- und VFX-Art | Generatoren erzeugen Texturen, Meshes und Bildfolgen | Dimensionen, Transparenz, Bildfolge oder Mesh-Struktur am erzeugten Artefakt prüfen. Für sichtbare Änderungen eine repräsentative Szene im Editor ansehen. |

## Übergabe an Unity

**Audio.** Bei geändertem WAV-Export prüft der Python-Test am erzeugten Clip etwa Kanalzahl, Abtastrate und positive Framezahl. Ändert sich der Ablageort oder eine Importoption, den Clip im Editor importieren und prüfen, dass die vorgesehene Referenz als AudioClip auflösbar ist. Betrifft die Änderung die Ereignisauslösung, gehört die Zuordnung von Spielaktion zu Clip in einen PlayMode-Fall.

**Visuelle Assets.** Bei einem geänderten Flipbook prüft der Produzent die Bildanzahl und die erwarteten Abmessungen. Für Änderungen am Atlas oder Material prüft EditMode die importierte Textur und deren Materialreferenz. Bei geändertem Timing oder Shaderverhalten den Effekt in einer repräsentativen Szene auslösen und die Bildfolge beobachten.

## Prüfungen aus dem Repo-Root

- Python-Verhalten und vorhandene Integrationsfälle: `python3 -m pytest scripts -q`.
- Asset-Dateien und Metadaten: `python3 scripts/check-meta.py`. Erfolgreicher Import und auflösbare Referenzen brauchen einen Editorlauf.
- Unity-Tests: `PLATFORMS=EditMode bash scripts/run-unity-tests.sh` bzw. `PLATFORMS=PlayMode bash scripts/run-unity-tests.sh`. Für die Abnahme den Fall angeben, der genau den betroffenen Konsumenten prüft. Fehlt dieser Fall, die konkrete Editorprüfung und ihr Ergebnis dokumentieren.
- Build oder Szenenverifikation bei Änderungen an Paketierung oder Szeneneinbindung: `bash scripts/run-unity-build.sh`.

## Coverage lesen

Der Ausgangslauf mit 75 erfolgreichen pytest-Fällen erreichte in scripts/ 55,1 % Zeilen- und 49,1 % Zweigabdeckung. Für art-src/ und docs/ wurden null Python-Zeilen gemessen. Diese Zahlen beschreiben die beobachtete Ausführung unter pytest. Für einen Generator sind Dateivertrag, Import und sichtbares Verhalten eigenständige Nachweise. Bei der Auswahl neuer Tests haben Fehler mit dauerhaften Auswirkungen Vorrang, etwa eine Lokalisierungsänderung, die bestehende Einträge überschreibt.
