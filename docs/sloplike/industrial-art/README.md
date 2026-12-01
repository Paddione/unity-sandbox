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
