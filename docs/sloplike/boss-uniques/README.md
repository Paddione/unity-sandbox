# Boss-Uniques (sloplike-boss-uniques)

Fünf Unique-Gegenstände je Signaturboss, 25 insgesamt. Code: `Items/BossUniqueCatalog.cs` (Pools, Ids, Mechanik-Tags), `Items/ItemDatabase.BossUniques.cs` (Factories, zwei Affixe je Stück), `Items/BossUniqueEffects.cs` (Wirkung), `Loot/BossUniqueDrops.cs` (Dropregel), Werte in `Balance/BalanceTable.cs` (Abschnitt `sloplike-boss-uniques`), Texte in `Localization/LocCatalog.BossUnique.cs`.

## Dropregel

- Der erste Kill eines Bosses im Lauf droppt garantiert je lebendem Held ein Stück aus dem Pool. Das Flag `bossunique.<boss>` steht in `RunProfile.Story.Flags` und setzt sich mit einer neuen Kampagne zurück.
- Danach würfelt jeder Held pro Kill 35 % × (1 + Magic Find/100), höchstens 75 %. Itemlevel wie Bossbeute (`ItemLevelRules.ForDrop(at, LootTier.Boss)`), Werte über `RollUnique` am Bracket-Maximum.
- Sektor-Cache: ein zusätzlicher Wurf mit 35 % (MF-skaliert) auf den Pool des Bodens: Kiln Musk oder Geister-Pilot, Barrens Altman oder Maude, Schmelze Jensen.
- Drops spawnen im Ring um den Boss (`LootDrop.SpawnItem`, im Koop vernetzt). Sie werden als `SessionComplete.BestDrop` gemeldet und im Autoplay-Ergebnis als `bossUniqueDrops` (`boss:id:first`) protokolliert.

## Gegenstände

| Boss | Id | Name (DE / EN) | Slot (Basis) | Wirkung |
|---|---|---|---|---|
| Geister-Pilot | `afk-farmer` | AFK-Farmbogen / AFK Farmer | Weapon (ShortBow) | Bot-Takt: Jeder 3. Treffer ist kritisch. |
| Geister-Pilot | `boosted-account` | Geboosteter Account / Boosted Account | Armor (LeatherVest) | Zweitaccount: Ein tödlicher Treffer lässt dich stattdessen mit 1 Leben stehen (höchstens alle 90 s). |
| Geister-Pilot | `pilot-visor` | Pilotenmaske / Pilot's Visor | Helmet (Hood) | AFK-Fenster: Nach 3 s ohne Treffer verursacht dein nächster Treffer 50 % mehr Schaden. |
| Geister-Pilot | `macro-gloves` | Makro-Handschuhe / Macro Gloves | Gloves (SilkWraps) | Grind-Makro: Jeder Kill verkürzt alle Abklingzeiten um 0,5 s. |
| Geister-Pilot | `alt-tab-treads` | Alt-Tab-Treter / Alt-Tab Treads | Boots (WrappedSandals) | Köder: Ein gezielter Treffer landet mit 15 % Chance auf deinem Zweitaccount und richtet keinen Schaden an. |
| Musk | `mars-ping` | Mars-Ping / Mars Ping | Weapon (HeavyAxe) | Verzögerung: 1,3 s nach einem Treffer erleidet das Ziel ein Echo von 50 % dieses Treffers. |
| Musk | `cybertruck-plating` | Cybertruck-Panzerung / Cybertruck Plating | Armor (Breastplate) | "Kugelsicher": Solange du dich bewegst, verursachen Treffer aus mehr als 3 m Entfernung 50 % weniger Schaden. |
| Musk | `timeline-crown` | Timeline-Krone / Timeline Crown | Helmet (Circlet) | Tweet-Salve: Alle 8 s trifft ein Tweet den nächsten Gegner in 10 m für 4 Schaden. |
| Musk | `fsd-beta-boots` | FSD-Beta-Stiefel / FSD Beta Boots | Boots (LeatherBoots) | Autopilot: +35 % Lauftempo, solange kein Gegner in 6 m ist. Schaltet sich in Gegnernähe ab. |
| Musk | `hyperloop-belt` | Hyperloop-Gurt / Hyperloop Belt | Belt (LeatherBelt) | Ein Schluck aus der Stim-Flask macht Proxy-Blink, Schicht-Ramme und Ghost-Roll sofort bereit. |
| RAM Altman | `compute-censer` | Compute-Weihrauchfass / Compute Censer | Weapon (EmberCenser) | GPU-Hortung: Jeder Kill hortet eine GPU (höchstens 5, je +4 % Schaden). Ohne Kill verfallen alle nach 10 s. |
| RAM Altman | `memory-leak-vest` | Speicherleck-Weste / Memory Leak Vest | Armor (LeatherVest) | Leck: Ein Gegner, den du ausschaltest, hinterlässt eine RAM-Lache, die alle Gegner in 3 m 2 s lang um die Hälfte verlangsamt. |
| RAM Altman | `agi-soon-helm` | AGI-bald-Helm / AGI-Soon Helm | Helmet (Helm) | Hype: Jeder Skill-Einsatz gibt 1 Hype. Bei 10 Hype ist dieser Skill sofort wieder bereit, und der Hype beginnt von vorn. |
| RAM Altman | `scarcity-sash` | Knappheits-Schärpe / Scarcity Sash | Belt (StuddedGirdle) | Knappheit: Solange die Stim-Flask auflädt, erleidest du 15 % weniger Schaden. |
| RAM Altman | `orb-scanner-grips` | Iris-Scanner-Handschuhe / Orb Scanner Grips | Gloves (LeatherGloves) | Scan: Eliten und Bosse, die du triffst, erleiden 5 s lang 10 % mehr Schaden von allen Helden. |
| Maude | `constitution-lantern` | Verfassungs-Laterne / Constitutional Lantern | Weapon (Lantern) | Warnhinweis: Ein Gegner, der dich trifft, wird markiert. Seine Treffer gegen dich verursachen danach 4 s lang 30 % weniger Schaden. |
| Maude | `rlhf-robe` | RLHF-Robe / RLHF Robe | Armor (ClothTunic) | Feedback: Jeder erlittene Treffer gibt 8 s lang 2 % Schadensreduktion (bis zu 10 Stapel). |
| Maude | `refusal-circlet` | Ablehnungs-Reif / Refusal Circlet | Helmet (Circlet) | Ablehnung: Alle 12 s wird der nächste Treffer gegen dich vollständig abgelehnt. |
| Maude | `scaling-gauntlets` | Verantwortungs-Handschuhe / Responsible Scaling Gauntlets | Gloves (ChainGauntlets) | Obergrenze: Deine Treffer verursachen höchstens 8 Schaden. Der gekappte Überschuss heilt dich. |
| Maude | `slow-down-sabatons` | Bitte-langsamer-Sabatons / Slow-Down Sabatons | Boots (IronSabatons) | Tempolimit: Gegner in 3 m um dich bewegen sich halb so schnell. |
| Jensen | `keynote-blade` | Keynote-Klinge / Keynote Blade | Weapon (ShortSword) | Keynote: Jeder 4. Treffer schickt einen Hitzekegel (5 m, 60°) für 4 Schaden nach vorn. |
| Jensen | `leather-jacket` | Die Lederjacke / The Leather Jacket | Armor (LeatherVest) | Je mehr ihr kauft: Jeder erlittene Treffer lädt die Jacke um 2 (höchstens 30). Dein nächster Skill wandelt die Ladung in einen Schild (4 s). |
| Jensen | `cuda-moat-crown` | CUDA-Graben-Krone / CUDA Moat Crown | Helmet (Helm) | Burggraben: Gegner in 2,5 m um dich erleiden 1 Schaden pro Sekunde. |
| Jensen | `buy-more-belt` | Mehr-kaufen-Gürtel / Buy-More Belt | Belt (RopeSash) | Desto mehr spart ihr: Je 50 eingenommenes Gold heilt dich um 6 Leben. |
| Jensen | `tensor-core-gauntlets` | Tensor-Kern-Handschuhe / Tensor Core Gauntlets | Gloves (ChainGauntlets) | Rücken-GPUs: Treffer von hinten verursachen 40 % mehr Schaden. |

## Art

- Modelle (sloplike-boss-unique-models): Jedes Stück ist ein eigenes, in Blender modelliertes Mesh aus `art-src/industrial-gear/boss_unique_models.py` mit dem Kit `gear_kit.py`. Rüstungen, Helme, Handschuhe, Stiefel und Gürtel entstehen aus Ringen, die an Körper von Normalo-Junge und -Mädchen angepasst sind (`hero-body-probe.txt`, Dump des Spielhelden mit allen Befestigungspunkten). Waffen sitzen am Hand-Mount. Export: `blender -b -P art-src/industrial-gear/boss_unique_models.py -- export` schreibt `AddressableAssets/GearMeshes/Unique_*.bytes` (je Teil im Mount-Raum, ein Untermesh je Oberfläche). `GearMeshAsset` liest sie, `HeroGearModels` baut sie am Helden: `main` für Waffe, Rüstung und Helm, `glove.l/.r`, `shaft.l/.r` + `shoe.l/.r` und `belt` an den Knochen. Vorschau auf beiden Körpern: `-- preview <ordner>`. Details und Bilder: `docs/sloplike/boss-unique-models/`.
- Icons: 25 × 256 px, aus denselben Modellen gerendert (`-- icons`, Workbench, Boss-Emblem unten rechts), importiert als Sprites und registriert per `AddressablesSetup.Ensure`. `DiabloMenuArt.BossUniqueIcon` bevorzugt sie vor dem Basis-Icon. Kontaktbogen: `docs/sloplike/boss-unique-models/icons-sheet.png`.
- Tooltip und Detailansicht zeigen Wirkung, Lore (kursiv) und die Zeile „Beute von <Boss>“.

## Koop

- Treffer- und Kill-Effekte laufen dort, wo Gegnerschaden gilt (Host oder Solo). Ergebnisse für den Besitzer (Heilung, Cooldown-Kürzung) gehen über `GearUniqueEffects.ApplyToOwner` und `GearEffectClientRpc`. Der Besitzer prüft sie in `TryApplyRelayed`.
- Eingehender Schaden (Zweitaccount, Ablehnung, Ausweichen, RLHF, Verfassung, Cybertruck, Knappheit) läuft beim Besitzer, wie der Heldenschaden selbst.
- Bekannte Grenzen: Bremszone der Sabatons und Speicherleck-Pfütze verlangsamen auf jedem Peer lokal (Gegner-KI läuft überall). Die Verfassungsmarkierung erkennt Angreifer an der Trefferposition (Radius 2,25 m). Dornen im selben Frame zählen als Treffer des Helden.

## Nachweise

- EditMode `BossUniqueCatalogTests`, `BossUniqueDropTests`, `BossUniqueModelTests` (Mesh-Teile je Slot, Mount-Rahmen, beide Seiten an ihren Knochen), PlayMode `BossUniqueEffectPlayTests` (25 Wirkungen mit und ohne Stück, Host-Relay, Bodendrop).
- Windows-Shotcheck `-boss-unique-shots`: Tasche, Tooltip je Stück, getragenes Set vorn und hinten je Boss, Bodendrop nach Kill. Auswahl unter `shots/`.
