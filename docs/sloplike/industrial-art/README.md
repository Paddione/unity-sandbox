# Sloplike · Industrieller Konzern-Cyberpunk

Die [Assetliste](../../sloplike-asset-inventory.tsv) ordnet Dateien den aktivierten Szenen und dynamischen Ladepfaden zu. Die folgende Übersicht erfasst auch zur Laufzeit zusammengesetzte Modelle.

| Im Spiel | Gestaltung und Prüfung |
| --- | --- |
| Startmenü, Inventar, Klassen und Fertigkeiten | Die Serverhalle bildet das Titelmotiv. Neuroband, Kreditchip, Druckkartusche und Wegpunktbake haben eigene Silhouetten. Vier Porträts und zwanzig Aktionspiktogramme sind zusammen auf der [Inventartafel](inventory.webp) zu sehen. |
| Boden, Wände und Übergänge | 18 Zonenoberflächen mit Fugen, Lüftungsschlitzen, Kabelkanälen oder Leiterbahnen. Für die beleuchteten Übergänge stammen Albedo, Relief und Leuchtmaske aus demselben Blender-Entwurf. |
| Weltobjekte und Beute | Terminals, Antennen, Wärmetauscher, Lastkisten und Sperren ersetzen die früheren Grabsteine, Baumstämme und Feuerstellen. Die [Modelltafel](fixtures.webp) zeigt die 24 Szenenrequisiten und die separat geladenen Kisten- und Anzeigenmodelle. Die zwei Blutspuren dienen als Trefferfeedback. |
| Klassen, Gegner und Dungeon-Bauteile | 27 KayKit-Modelle tragen neue Platten, Optiken und Maschinengehäuse. Die bestehenden Animationsskelette bewegen die neuen Meshes. Sieben Paare aus Farbatlas und Oberflächenmaske steuern Farbe, Metallanteil und Glätte. |
| Storyfiguren und Roboter | Normalo, die drei Brainrot-Figuren, die vier Konzernchefs und ihre Maschinenformen gehören zum Sloplike-Entwurf. Der Gluthund trägt eine segmentierte Außenhaut mit türkisfarbenen Anzeigen. Glutläufer und Moorbastion erhielten Teleskopglieder und gepanzerte Gehäuse. Ein FBX-Rückimport verglich ihre Bewegungen an acht Animationsframes mit den Originalen. Die größte Abweichung eines Transform-Matrixelements lag unter 0,000001. |
| Angelegte Ausrüstung und Questfunde | Die Ausrüstungsmodelle entstehen aus dem Klassenkatalog. Lieferlisten und Tafeln haben Displayrahmen, türkisfarbene Datenzeilen und Statusfelder. Questobjekte verwenden weiterhin die bestehenden Aufnahmetrigger. |
| Treffer, Projektile und Bodenwarnungen | Der Emitter, die Chemiekartusche und die achteckige Impulszelle kommen aus Blender. Reichweitenringe, gerichtete Bögen, Rauch und Funken vermitteln Wirkungsbereich und Trefferzeitpunkt. |
| HUD, Karte und Dialog | Die Aktionsleiste verwendet die neuen Symbole. Lebensanzeige, Zielmarker, Text und Signalformen bleiben während des Kampfes lesbar. |

## Blender

Die [Werkhalle](../../../art-src/industrial-zones/werkhalle.blend) enthält die 24 Weltrequisiten als einzeln auswählbare Objekte. Farbtexturen sind gepackt. Die Exportquellen für Unity liegen unter [industrial-zones](../../../art-src/industrial-zones) und [industrial-gear](../../../art-src/industrial-gear). Die stabilen Modellnamen verbinden die neuen Meshes mit den bestehenden Szeneninstanzen.

Beim Vergleich mit dem Stand vor der Migration wurden die 51 geänderten BloodMoor-, Moorbrut- und KayKit-FBX-Dateien erneut in Blender importiert. Objektnamen, Mesh-Namen, Materialreihenfolge und Skeletthierarchien stimmten für alle 51 Dateien überein. Die neu gewichteten Meshes besaßen pro Vertex normierte Knochengewichte.

## Spielnachweise (finaler Linux-Player)

Der finale Build (`SandboxBuilder.BuildDiabloZoneBuild`, Succeeded, 182 MB) lief zwei Shotcheck-Durchgänge ohne FAIL: 16 Sloplike-Aufnahmen und 11 Bossform-Aufnahmen. Die Auswahl unter [shots](shots) zeigt alle vier Akte im Konzern-Cyberpunk.

| Akt | Aufnahme |
| --- | --- |
| Titel und Kampagnenstart | [Titelmenü mit Serverhalle](shots/01_sloplike_title_menu.png), [Normalo zum Kampagnenstart](shots/03_new_campaign_normalo.png) |
| Akt I · Musk | [Frachtflug mit Roboterträgern](shots/07_a1_musk_tweet_flight.png) |
| Akt II · Altman | [Quotengreifer-Maschinenform](shots/07_a2_altman_monster.png) |
| Akt III · Amodei | [Prüfläufer-Maschinenform auf Paneeldeck](shots/11_a3_amodei_monster.png) |
| Akt IV · Jensen | [Racksetzer-Halle mit Leviathan-Mech](shots/16_a4_jensen_monster.png) |

Verifikation auf Commit `d177021`: `agent-workspace check` still, `pytest scripts` 79 bestanden, `check-meta` OK, KayKit-Verifikation (ForestNature 105, Dungeon 211, Adventurers 6, Skeletons 4, CharacterAnimations 8 Modelle, URP Lit + Atlas), EditMode 844/844 und PlayMode 503/503 (`docs/test-runs.jsonl`). Der BloodMoor-Neuexport nutzt die Original-FBX-Einstellungen (Units, Achsen, eingebackene Transforms); die Alcove-Brazier-Kollider sind wieder 0,7 × 1,3 m statt 70 × 130 m.

## Werkhalle im Spiel

Die [Vergleichstafel](werkhalle-vergleich.webp) zeigt drei Ausschnitte aus der Unity-Szene DiabloZone. Oben stehen die bisherigen Modelle, unten die überarbeiteten. Kamera, Instanzpositionen und Materialien sind je Bildpaar gleich. Die Terminals haben geneigte Pulte mit Kantenschutz, die Wärmetauscher gestaffelte Kühlrippen mit seitlichem Rücklauf und die Sperren einen freien Durchblick unter dem Querträger. Beide Varianten jeder Familie sind in der Werkhalle und als Spielmodell enthalten.
