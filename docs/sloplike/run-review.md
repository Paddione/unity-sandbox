# Sloplike vom ersten Helden bis Sektor 30

Review vom 14.12.2026 auf `eab9f3a`. Grundlage sind Spielcode, Windows-Aufnahmen und drei archivierte Autoplay-Läufe. Spielerreaktionen sind Hypothesen. Die Prüfungen am Ende jedes Abschnitts sind Vorschläge für die Umsetzung. Die Reihenfolge gewichtet Reichweite, Belegstärke und geschätzten Aufwand.

## 1. Die drei Arenen beim Aufstieg wirklich wechseln lassen

**Beleg.** Das [Terminal](../../sandbox/Assets/Scripts/Endgame/SectorTerminalUI.cs#L90) setzt den Seed auf RunSeed + 31 × Stufe + bisherige Starts. Der [Lauf](../../sandbox/Assets/Scripts/Endgame/SectorRun.cs#L71) erhöht den Zähler einmal. Die [Arenawahl](../../sandbox/Assets/Scripts/Endgame/SectorRules.cs#L52) addiert die Stufe und nimmt den Rest bei Division durch drei. Bei jedem direkten Aufstieg steigt die Summe um 33. Damit bleibt die Arena gleich, solange der vorzeichenlose Wert nicht überläuft. Für Startseeds 0, 1 und 2 ergab die Nachrechnung über Stufe 1 bis 30 jeweils ausschließlich Arena 2, 0 bzw. 1. Der [Rotationstest](../../sandbox/Assets/Tests/EditMode/SectorRulesTests.cs#L64) hält den Seed konstant und verpasst den Effekt.

**Wirkung.** Wer besonders gut spielt, sieht womöglich nur einen der drei Schauplätze. Auch die Gegnerrollen folgen pro Welle derselben Reihenfolge.

**Vorschlag.** Den ersten Schauplatz aus dem Profilseed bestimmen und danach pro Start weiterschalten. Den Beuteseed unverändert lassen. **Aufwand gering**, eine Auswahlregel und ein Integrationstest.

**Prüfung.** Über den Terminalpfad dreimal direkt aufsteigen und dreimal dieselbe Stufe wiederholen. In beiden Serien müssen alle drei Arenen vorkommen.

**Umsetzung.** Die Arena kommt aus Profilseed plus Startzähler, der Beuteseed bleibt. `SectorRunTests.Terminal_DirectAscentAndRepeatedTier_BothVisitAllThreeArenas` prüft beide Serien über den Terminalpfad.

**Status.** umgesetzt (f3e3c15)

## 2. Den Spannungsabfall im Finale prüfen

**Beleg.** Erlittener Schaden pro Minute in Anteilen des maximalen Lebens, gerundet aus `phase_metrics.hp_lost_per_min`.

| Lauf | zone3 | zone4 | boss4 | boss5 |
|---|---:|---:|---:|---:|
| [Normal 0](balance/after/n0.json) | 0,80 | 0,46 | 0,13 | 0,19 |
| [Normal 1](balance/after/n1.json) | 0,65 | 0,59 | 0,14 | 0,14 |
| [Kindled 0](balance/after/k0.json) | 1,32 | 0,77 | 0,68 | 0,48 |

Alle drei Läufe bestehen den [Balancecheck](balance-targets.json). Auf Normal bleibt der Held ab zone4 auf Level 7 und verbraucht in den letzten beiden Bossphasen keinen Trank. Das ist eine kleine historische Stichprobe. Ein Bot kann Angriffen anders ausweichen als ein Mensch.

**Wirkung.** Das Finale könnte weniger Entscheidungen verlangen als der Weg dorthin. Ein starker Build darf sich trotzdem auszahlen.

**Vorschlag.** Im laufenden Bossprojekt für die letzten Kämpfe erfolgreiche Ausweichmanöver, Treffer und Leerlauf getrennt erfassen. Nur bei langen Angriffspausen die Erholung verkürzen. **Aufwand mittel** für Messung und Abstimmung.

**Prüfung.** Dieselben Seeds vor und nach den Signaturangriffen mit identischer Ausrüstung vergleichen. In einer Aufzeichnung kontrollieren, ob geringer Schaden auf aktives Ausweichen zurückgeht.

**Umsetzung.** Die Phasen führen Treffer, Ausweichen und Leerlauf getrennt. Der Druck fiel nicht durch Pausen ab, sondern durch 11–12 s kurze Kämpfe. Thewes 660 und Jensen 850 HP, stärkere Signaturen. Normal boss4/boss5 jetzt 0,27–0,29 bzw. 0,32–0,41 HP/min, alle Läufe bestehen den Balancecheck ([Messung](balance/finale/README.md)).

**Status.** umgesetzt (30cb549)

## 3. Die Figur beim Erstellen von vorne zeigen

**Beleg.** Die [Windows-Aufnahme](look-scorecard/after/menu_02_menu_create.jpg) zeigt beim Ändern der Frisur den Hinterkopf. Die [Vorschau](../../sandbox/Assets/Scripts/Menu/HeroPreviewView.cs#L29) nimmt 180° als Front an und schwenkt nur um ±25°. Das Bild belegt den Fall für diese Figur. Andere Modelle können anders ausgerichtet sein.

**Wirkung.** Die erste persönliche Entscheidung fällt schwerer, wenn Gesicht und Frisur von vorne verborgen bleiben.

**Vorschlag.** Die Blickrichtung pro Modell prüfen, die Startpose korrigieren und Drehen per Ziehen wie im Inventar anbieten. **Aufwand gering** für die Pose, mittel mit Eingabesteuerung.

**Prüfung.** Je Modell ein Bild direkt beim Öffnen und nach einem Frisurwechsel aufnehmen. Gesicht und Haaransatz müssen ohne Eingabe erkennbar bleiben.

**Umsetzung.** Die Ausrichtung stimmte bereits. Die Haarkappe nutzte für die Normalo-Köpfe die KayKit-Maße und verdeckte das Gesicht. Jetzt gibt es Normalo-Kopfmaße, die modellierten Haare werden ausgeblendet, die Front wird je Modell gemessen und Drehen per Ziehen ist möglich ([Windows-Aufnahme](run-review-polish/k3-preview-all-models.jpg)).

**Status.** umgesetzt (006592f)

## 4. Nach dem Sieg Zeit für die Beute lassen

**Beleg.** Die [Truhe](../../sandbox/Assets/Scripts/Endgame/SectorCache.cs) verteilt Gegenstände auf dem Boden. Der [Rücktransport](../../sandbox/Assets/Scripts/Endgame/SectorRun.cs#L203) startet nach sechs Sekunden. Auf [Stufe 5](sector-runs/06_sector_chest_loot.png) konkurrieren mehrere Beschriftungen miteinander. Auf Stufe 30 erzeugt die Truhe allein zwölf Gegenstände.

**Wirkung.** Gerade bei der größten Belohnung bleibt wenig Zeit zum Sichten. Ein dauerhafter Verlust von Gegenständen ist damit nicht belegt.

**Vorschlag.** Im Solospiel nach dem Öffnen eine Aktion „Zurück nach Lantern Hold“ anbieten. Im Koop die Bereitschaft der Gruppe anzeigen und einen gemeinsamen Rückweg ermöglichen. **Aufwand mittel** wegen der Abstimmung im Koop.

**Prüfung.** Auf Stufe 30 mit voller Tasche einen Vergleich öffnen, Platz schaffen und Beute aufnehmen. Solo und zu zweit prüfen, dass niemand währenddessen versetzt wird.

**Umsetzung.** Nach dem Öffnen der Truhe beginnt die Beutezeit ohne Timer. „Zurück nach Lantern Hold“ startet die Rückkehr. Im Koop zeigt der HUD „Bereit: n/m“, die Gruppe reist erst, wenn alle bereit sind ([Stufe 30](run-review-polish/k4-loot-phase-tier30.jpg)).

**Status.** umgesetzt (336466f)

## 5. Frühere Sektorstufen erreichbar halten

**Beleg.** Die [Regeln](../../sandbox/Assets/Scripts/Endgame/SectorRules.cs#L40) erlauben alle freigeschalteten Stufen. Das [Terminal](../../sandbox/Assets/Scripts/Endgame/SectorTerminalUI.cs) zeigt nur die letzten acht. Sobald Stufe 9 verfügbar ist, fehlt die 1. Bei 30 bleiben 23 bis 30.

**Wirkung.** Ein neuer Build lässt sich mit einem fortgeschrittenen Helden schwer unter den Bedingungen des ersten Laufs vergleichen.

**Vorschlag.** Die höchste Stufe vorauswählen und die bestehende Reihe um Blätterpfeile ergänzen. **Aufwand gering**, die Spielregeln unterstützen die Auswahl bereits.

**Prüfung.** Bei freigeschalteter Stufe 9 und 30 über die Oberfläche zu Stufe 1 zurückblättern. Vorschau, Startknopf und tatsächlicher Lauf müssen dieselbe Stufe anzeigen.

**Umsetzung.** Pfeile ‹ › blättern in Achterseiten bis Stufe 1, die höchste Stufe bleibt vorgewählt ([Stufe 1 bei Bestwert 30](run-review-polish/k2-terminal-tier1-best30.jpg)).

**Status.** umgesetzt (f3e3c15)
