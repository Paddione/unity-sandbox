# Sloplike · Gegnerinventar der Roboter

goal: sloplike-robot-roster

Dieses Planinventar ist die verbindliche Designreferenz für die sieben regulären Robotertypen. Die ersten vier Fundorte sind spielbar. Die letzten drei und der Mischkampf sind geplant. Der Typ bleibt bei einem späteren Gruppeneinsatz derselbe.

| Typ (HUD DE / EN) | Fundort der Einzelvariante | Erkennung aus der Spielkamera | Angriff und Gegenreaktion |
|---|---|---|---|
| Taktschlepper / Shift Hauler | Glutofen, Nordwesten | Niedriger Zug mit zwei Frachtwagen | Zwei parallele Linien zeigen die Fahrt. Hinter dem letzten Wagen die Spur queren. |
| Quotengreifer / Quota Picker | Glasbrache, östlich der Mitte | Heller Mast mit Saugtellern und Paket | Ein Quadrat rastet ein. Nach der Zielwahl seitlich aus dem Ablagefeld gehen. |
| Prüfläufer / Audit Walker | Glasbrache, südwestlich am Moortor | Schmaler Vierbeiner, rundes Objektiv | Vor dem Prüffächer hinter den Schaltschrank treten, sonst zieht man Gegner auf sich. |
| Racksetzer / Rack Stacker | Glasbrache, Südosten, vorläufig bis Akt IV | Schwarzer Hubmast und hohes Rack | Bodenklammern zeigen den Ablageort. Während des Vorzeichens treffen, um den Hub abzubrechen. |
| Taktmeister / Shift Boxer | Glutofen, Nordwestflanke | Aufrechter Montagehumanoid, breite Schultern, orange Handschuhe | Zwei Schläge in aufeinanderfolgenden Sektoren. Hinter den Rücken ausweichen oder nach dem ersten Schlag die Seite wechseln. |
| Lastenriese / Load Hound | Glutofen, Südostflanke | Schwerer vierbeiniger Lastenträger mit Packkisten und breiten Füßen | Er senkt den Rumpf. Den geschlossenen Bodenkreis vor dem Aufstampfen verlassen, danach wieder herantreten. |
| Pulsdrohne / Pulse Drone | Glasbrache, Nordwestflanke | Schwebender Dreiring mit leuchtendem Kern | Der offene Energiering wächst nach außen. Durch die sichtbare Lücke gehen oder die Welle passieren lassen. |

## Einführung und Mischkampf

Die drei neuen Einzelmodelle stehen außerhalb der gegenseitigen Aktivierungsreichweite. Sobald alle drei gefallen sind, wird die Gruppe im Nordosten der Glasbrache aktiv. Dort kann der Spieler zwischen den Schlagsektoren, dem kleinen geschlossenen Stampfkreis und dem großen offenen Drohnenring unterscheiden. Die Namen erscheinen im vorhandenen Zielbalken.

## Umsetzung und Abnahme

1. Drei Modelle in den Szenen-Builder aufnehmen und die Kampagnenszene speichern.
2. Warngeometrie, Treffer, Gegenreaktionen und Freischaltung mit EditMode und PlayMode prüfen.
3. Abgelöste Konzeptstände anhand der Freigaben bereinigen. Maßgeblich sind Musk-Mensch v3, Auto-Roboter v2, die Menschformen von Altman, Amodei und Huang v2 sowie Maude v2. Zur späteren Entfernung vorgesehen sind die sieben Vorgänger: Musk-Mensch v1 und v2, Auto-Roboter v1, die Menschformen von Altman, Amodei und Huang v1 sowie Maude v1. Bestehende Spielmodelle wie der Moorbrut-Hund haben weiterhin konkrete Nutzer in Szene und Builder.
