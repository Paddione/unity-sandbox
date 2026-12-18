# Sloplike — Ist-Stand und Ausgangspunkt

Stand: 2026-12-15 (Run-Review umgesetzt: rotierende Arenen, blätterbares Terminal, Vorschau mit Gesicht, Beutezeit mit Koop-Abstimmung, Finale-Abstimmung; davor Hover-Tooltips: datengetriebene Tooltip-Karten auf allen zuvor stummen Flächen — HUD, Weltkarte, Vertragsbrett, Settings; davor Bodenvielfalt: variierte Grundtexturen und Patch-Quilts in allen Zonen; davor 2026-12-14: Boss-Signaturkämpfe und Tech-Satire-Dialoge abgeschlossen; davor Bodenzeichen und Oberflächen, davor 2026-12-13: Feel-Feinschliff und Audio-Mix eingearbeitet; davor 2026-12-12: Look-Scorecard eingearbeitet; davor 2026-12-09: Sektor-Runs als Endgame und Menü-Redesign eingearbeitet; davor 2026-12-02: Konzern-Cyberpunk-Umbau abgeschlossen, acht weitere Goals eingearbeitet; davor 2026-12-01: Akt IV spielbar, sieben Rest-Goals abgeschlossen; davor 2026-11-28: zuletzt Story-Kette Akt I–III + Sprache/Voice, HUD, Inventar, Karte, Levelup, Ability-VFX;
alle 20 Rest-Goals konsolidiert, Verzeichnisse + Pläne entfernt). Dieses Dokument ersetzt alle abgeschlossenen Sloplike-Goals,
ihre Stufenpläne und die alte "ROADMAP.md". Neue Arbeit beginnt hier: neues Goal unter
`.agents/goals/<slug>/` anlegen und dieses Dokument als Ausgangslage referenzieren. Nach dem Abschluss
eines Goals seinen Stand hier einarbeiten und das Goal-Verzeichnis samt Plan entfernen.

## Hover-Tooltips (2026-12-15)

Keine relevante UI-Fläche bleibt beim Hovern stumm. `TooltipWiring` (`Scripts/Menu/`) macht eine Grafik raycast-fähig (AttrTile-Präzedenz) und bindet die geteilte `HoverInfoSource`/`InfoTooltip`-Karte (Titel/Meta/Body, DE+EN über `LocCatalog`, `DiabloPalette`-Look): Lebenskugel (LP aktuell/max, Schild mit Restzeit, Hotfix-Umhang-Regen nur wenn getragen — eine passive Regeneration existiert nicht und wird nicht behauptet), Stimm-Flask (Ladungen/Auffüllzeit/Heilwert aus `HealingFlask.HealAmount`), XP-Balken (Stufe, EP bis zur nächsten Stufe, unvergebene Punkte), Ziel-Balken (Name, Tier, LP — Hit-Image fängt nur Rays, solange der Balken sichtbar ist), Boss-Balken (Phase), Party-Frames (Name, Klasse + Stufe, LP aus repliziertem `hpState`, Schild nur im eigenen Frame), Minimap (Zonenname + Live-Zählung), Weltkarte (Sektor-/Zoom-/Modus-Knöpfe, Legenden-Filter, getippte Pins: Schleusen mit Ziel und Schließzustand, Uplink-Knoten, Kontakte mit Namen, Ticket-Markierungen mit Quest-Titel und -Art), Vertragskarten (Typ-Erklärung, Sektor, Status, eingefrorene Prämie) und alle Settings-Regler/-Chips/-Switches (Label + Hint; 14 neue Hint-Schlüssel). Gegner-, Team- und Selbst-Markierungen der Karte bleiben bewusst ohne Tooltip; die Karten-Icons tragen `tipTitle`/`tipBody` aus `MapScene.Gather`, `MapIconLayer.EnableHover` schaltet nur getippte Icons raycast-fähig. Belege unter `docs/sloplike/ui-tooltips/` (README, 14 Windows-Shots `-tooltip-shots` mit je `visible=True`-Diagnosezeile und numerischer Pixelprüfung der Karten-Geometrie); Tests: PlayMode `HudTooltipPlayTests` (5 Hover-Tests gegen echte Werte), EditMode `TooltipLocTests` (48 neue Schlüssel DE+EN); ungefilterte Volläufe in `docs/test-runs.jsonl`. Eigner-Hover-Runde am 2026-12-15 abgenommen.

## Bodenvielfalt (2026-12-15)

Kein Zonenboden ist mehr eine einzelne sich wiederholende Panel-Textur. `surfaces.py` backt in jede der fünf Bodenflächen nahtlose Patina, Flecken, Risse und Sandrippen (periodische Wrapped-Lattice-Noise) und liefert zusätzlich 15 Patch-Decal-Maps — je Zone drei Motive: Ölfleck, Rostblüte und Farbschab auf dem Stahldeck (Hold/Fen), Knochenstreu, Asche und gebrochene Platte in der Krypta, Glutrisse (mit Emission), Ruß und Schlacke im Kiln, Glasscherben, Rippen und Staubaufwehungen in der Glassbrache, Brandsektor, glühendes Kühlmittel und Chipstreu auf dem Crucible-Wafer. `ZoneGroundQuilt` (Scripts) plant einen geseedeten Jitter-Grid-Scatter je Zone, `ZoneGroundBuilder` (Editor) filtert gegen Collider und hält Werbung, Schreine, Stadtzentrum, Dünen und Spires frei und baut je Zone ein kombiniertes Quad-Mesh mit Submesh je Motiv — drei Draw-Calls, keine Collider, alpha-blendend in Deckhöhe 0,024 m. `ZoneGroundTests` pinnt Determinismus, Kollisionsfreiheit, Anker-Abstand und die Rückverfolgbarkeit jeder gespeicherten Quad zum Seed-Plan; `-patch-shots` (DiabloShotCheck) liefert Motiv-Closeups. Belege unter `docs/sloplike/ground-variety/` (README, 17 Zonen-Shots, 15 Patch-Closeups mit numerischem Sichtbarkeitsnachweis); Unity-Verify auf dem Worktree: EditMode 940/940, PlayMode 568/568.

Historie der konsolidierten Goals liegt in Git. Ein Abruf erfolgt per
`git log --oneline -- .agents/goals/<slug>` und `git show <sha>^:.agents/goals/<slug>/PROGRESS.md`.
Laufprotokolle bleiben unter `docs/` (siehe „Belege und Doku“).
## Review des Spielverlaufs (2026-12-14, umgesetzt 2026-12-15)

[Die fünf priorisierten Empfehlungen](../../docs/sloplike/run-review.md) zu Arenen, Kampagnendruck, Figurenvorschau, Beute und Stufenwahl beruhen auf dem Stand eab9f3a. Alle fünf sind umgesetzt (`sloplike-run-review-polish`, Status-Zeilen im Review):

- Arenen: `SectorRules.ArenaIndex(profileSeed, startIndex)` wählt den ersten Schauplatz aus dem Profilseed und schaltet pro Start weiter; der Beuteseed bleibt.
- Terminal: Pfeile ‹ › blättern in Achterseiten bis Stufe 1, die höchste Stufe bleibt vorgewählt.
- Vorschau: Die Normalo-Köpfe haben eigene Kopfmaße (`NM Boy/Girl Face`), die Haarkappe lässt das Gesicht frei, die modellierten Normalo-Haare weichen der gewählten Frisur. Die Front wird je Modell aus den Fuß-Zeh-Knochen gemessen, Ziehen dreht die Figur (`HeroPreviewDrag`).
- Beute: Nach dem Öffnen der Truhe beginnt `SectorRun.Phase.Looting` ohne Timer. „Zurück nach Lantern Hold“ stimmt ab (`SectorReturnVote`), im Koop zeigt der HUD bzw. `SectorReturnPrompt` „Bereit: n/m“, Clients stimmen über `DiabloNetworkPlayer.Sector` ab und reisen auf eigener Maschine; ein getrennter Spieler blockiert nicht.
- Finale: `AutoplayBalanceProbe` führt je Phase `hits_taken`, `attacks`, `dodges`, `fight_s`, `idle_s` (`CombatTally`). Befund: kurze Kämpfe, keine Pausen. Thewes 660 HP und Jensen 850 HP aus `BalanceTable` (zur Laufzeit per `EnemyHealth.EnsureBaseMaxHP`, die Szene trägt noch alte Werte), Maude-Felder 12/12, Jensen-Keynote 9, Ramp-Basis 5. Normal boss4/boss5 0,27–0,29 bzw. 0,32–0,41 HP/min, Balancecheck PASS für Normal 0/1 und Kindled 0 ([Messung](../../docs/sloplike/balance/finale/README.md)).


## Boss-Signaturkämpfe (2026-12-14)

Jeder Boss hat zwei eigene Mechaniken, eine je Form oder Phase; den telegrafierten Ansturm (`RamState`) nutzt nur noch Musk. Geister-Pilot: Bot-Grind (drei Slams, danach AFK-Fenster mit ×1,5 Schaden) und Account-Wechsel (Teleport, zwei Köder, nur der echte nimmt Schaden). Musk: über 60 % HP Tweet-Salven mit 1,3 s Mars-Ping, darunter FSD-Rammfahrt, die kurz vor dem Ziel abschaltet und 35° abdriftet (blau telegrafiert). RAM Altman: GPU-Hortung (Ring sperrt den Trank 4 s), unter 50 % drei Speicherriegel-Säulen mit je +12 % Größe und +1 Nahkampfschaden. Maude: „Bitte langsamer“-Felder (Tempo ×0,5), unter 50 % Warnschild-Wände, die Fertigkeiten sperren. Jensen: Keynote-Hitzekegel aus drei von hinten zerstörbaren Rücken-GPUs und ein „Je mehr ihr kauft“-Puls, der mit erlittenen Treffern wächst. Koop: Die Authority entscheidet die Zonen, `BossSignatureRelay` verteilt sie per ClientRpc, Schaden steht in `Balance/BalanceTable`. Belege unter `docs/sloplike/boss-signatures/` (README, Balance Normal seed 0/1 und Kindled seed 0 PASS, Team-Autoplay bis `boss5` PASS, 10 Windows-Shots, Voice-QA CER 0,026). Unity-Verify auf `24cace9`: EditMode 918/918, PlayMode 541/541; Katalogtest `BossSignatureCatalogTests.NoTwoBosses_ShareAMechanic`. Eigner-Playtest am 2026-12-14 abgenommen.

## Tech-Satire-Dialoge (2026-12-14)

Alle 242 Nicht-Boss-Zeilen (DE + EN) in `LocCatalog.Dialog.cs`, die NPC-, Item- und Questtexte sowie `docs/story-bible.md` und `docs/quest-inventory.{json,md}` sind auf die Tech-Milieu-Besetzung umgestellt: Linus „RTFM“ (`ottilie`), Marc „100x“ (`ilsabe`), Steve „Teardown“ (`jorin`), Ilya „Scale“ (`merle`), der Geister-Pilot (`abbot`), Prüfer Opt-In und Greg. Interne `StoryIds` und Quest-IDs blieben unverändert, kein Save-Bruch. `docs/audio/voices.json` hat neue Stimmprofile für sieben Rollen und eine Aussprache-Map `pronounce`, die Akronyme und Zahlen nur für die TTS ausschreibt. 242 Clips plus 6 Boss-Clips sind lokal per Qwen3-TTS neu gerendert, `qa_transcribe.py` mittlere CER 0,018 (`docs/sloplike/voice-qa-tech-satire.json`). Unity-Verify: EditMode 878/878, PlayMode 521/521. Eigner-Playtest am 2026-12-14 abgenommen.

## Bodenzeichen und Oberflächen (2026-12-14)

Hold und Fen teilen sich das Stahldeck mit Lüftungsschlitzen. Kühlschienen im Kaltarchiv, glühende V-Kanäle in der Gigafabrik, geschliffene Rauten im Speicherpark und Chipkontakte in der Schmelze unterscheiden die übrigen Böden. Beim Laden von DiabloZone platziert ZoneStencils sechs kollisionsfreie Konzernzeichen. Die Quellen liegen in art-src/industrial-zones/surfaces.py und stencils.py.

[Materialvergleich und Motive](../../docs/sloplike/look-scorecard/landmarks.jpg) · [Unity-Szenenansichten](../../docs/sloplike/look-scorecard/districts.jpg). Commit 8d9f300 bestand alle 912 EditMode- und 530 PlayMode-Tests, einschließlich ZoneStencilsTests.

## Kampagnenstart am Lieferwagen (2026-12-10)

Die Werbetafel verspricht eine 5070 Ti für 700 €. Der Lieferwagen darunter ist leer. Die überspringbare Eröffnung führt vom Preis zum Wrack und zur beleuchteten Fahrertür. Linus erklärt über Funk, weshalb er den Fahrtenschreiber braucht. In der Spielwelt steht der Lieferwagen am H1-Fundort. Neue Figuren sehen die Szene einmal, beim Fortsetzen bleibt sie aus. Bild, deutsche Stimmen und englische Untertitel sind in Commit 97b5889 enthalten, die Sprecherzuordnung in 267d666. Nachweis für das abgeschlossene Goal `sloplike-campaign-opening`: 878 EditMode-, 521 PlayMode- und 90 Python-Tests bestanden.

## Boss-Intros (2026-12-10, Titelkarten 2026-12-18)

Seit `sloplike-boss-intro-spektakel` hat jedes 9-s-Intro drei Einstellungen: weit, Action und ab 4,4 s eine Nahaufnahme nach der Verwandlung (`CutsceneDirector.CutTwoAt`/`CutThreeAt`). Jeder Schnitt bringt einen Whoosh, ab 4,1 s steigt der Riser an. Bei 5,4 s (`SlamAt`) friert der Boss ein (Animator-Speed 0). `BossTitleCard` lässt dann über Farbschleier, Weißblitz, Akzentbalken und Bildschirmwackeln die gemalte Namensgrafik links unten einschlagen, darunter steht der Untertitel `cutscene.title.<boss>.sub`. Der Boss bleibt im rechten Drittel sichtbar. Die Grafiken erzeugt `scripts/make_boss_titles.py` (OFL-Schrift Bangers, je Boss und Sprache, Addressables `BossTitles/<boss>_<de|en>`); ohne Sprite greift ein Cinzel-Fallback. Phase-2-Wechsel zeigen 1,4 s einen Mini-Titel oben ohne Eingabesperre. Die Sounds `IntroWhoosh`, `IntroRiser`, `TitleSlam` und `TitleStinger` sind über `render_sfx.py` gerendert, mit Synth-Fallback in `DiabloAudio`. Belege: `docs/sloplike/boss-intro-spektakel/` (Windows-Shotcheck `-boss-intro-shots`), Tests `BossTitleCardTests`, `BossIntroSpectaclePlayTests`.

Abt, Musk, Altman, Amodei und Jensen erscheinen in auf ihre sichtbare Form abgestimmten Einstellungen. Kamera und HUD kehren danach zum Spieler zurück. Der Server hält Angriffe und Schaden bis zur letzten Wiedergabebestätigung der verbundenen Spieler an. Bildvergleich und Schadensproben aus beiden Abschlussreihenfolgen liegen unter `docs/sloplike/boss-intros/`. Unity-Verify: 878/878 EditMode, 521/521 PlayMode.

## Look-Scorecard (2026-12-12)

Sechs Zonen und Menü/HUD stehen auf allen sechs Achsen der Scorecard bei mindestens 4/5 (Board mit Vorher/Nachher-Shots unter `docs/sloplike/look-scorecard/`, Art Bible in `art-bible.md`). Die Zonen-Grades kommen jetzt im Bild an: `LightingBuilder.InstallGradeVolume` legt den globalen `ZoneGradeVolume` an und schaltet Post-Processing an der Kamera ein, `ZoneAtmosphere` blendet Bloom (Viertel-Auflösung, 4 Iterationen), Vignette, Belichtung, Weißabgleich und Split-Toning je Zone (kühle Schatten, Zonen-Key in den Lichtern). Die Schmelze hat Platinen-Oberflächen (`CrucibleWafer`, `CrucibleRack`) und einen eigenen Grade, die Glasbrache ein `BarrensGlass`-Paneel, Industrie-Roboter `RobotShell`/`RobotLamp`. Texte laufen nur über Cinzel/Alegreya, UI-Skripte nehmen Farben nur aus `DiabloPalette`; `LookScorecardScanTests` (Default-Material, weiße Partikel, Standardschrift, Farbliterale) und `LookLightingTests` halten das fest. Lebenskugel schattiert, Reglerknöpfe rund, weicher Halo hinter der Heldenvorschau, Story-Barks warten, bis der Startbildschirm zu ist. Perf: Windows-Autoplay-A/B gegen `main` gepoolt 0,971 (Median-Frametime, 3060 Ti, je drei Läufe); `-look-bench` schaltet den Post-Stack im selben Prozess um (Kosten < 1 %).

## Audio-Mix (2026-12-13)

Alle Laufzeit-Audioquellen hängen an `Resources/Audio/SloplikeMixer.mixer` (Master → Music, Ambience, SFX, Voice, UI; gebaut von `AudioMixerBuilder.Build`). `SloplikeAudioMix.Route` verdrahtet `DiabloAudio` (SFX, eigene UI-Quelle `DiabloAudioUI`), `MusicDirector`, `DiabloAmbience`, `StoryVoice`, `BossIntroTimeline` und `IntroCutsceneView`. Die Einstellungsregler sind dB-Fader auf den exponierten Parametern, Quellen spielen mit Gain 1. Ohne Mixer-Asset greift der alte Gain pro Quelle. Solange `StoryVoice.Speaking` gilt (Sprachzeile oder Boss-Intro mit Stimme, auch stumm geschaltet), ducken Music und Ambience um −8 dB (Attack 0,2 s, Release 0,6 s, `SloplikeAudioMixDriver`). Sechs Stereo-Ambience-Betten (`AmbienceBeds`: Hold, Fen, Ossuary, Kiln, Barrens, Crucible) folgen der Heldenposition mit 2,5-s-Crossfade. Die Schmelze hat einen eigenen Loop `CrucibleLoop` (`Zone5`), Jensen ab der Leviathan-Phase `JensenTrack`. Alle zehn Loops und sechs Betten sind gebacken (`AudioBake.BakeAll` → `AddressableAssets/{Music,Ambience}`), die Synthese bleibt Fallback. Lautheit: `scripts/audio_loudness.py` misst mit ffmpeg `ebur128` (PATH oder `imageio_ffmpeg`) gegen `docs/sloplike/audio-targets.json`; Musik −18, Betten −19, SFX Median −16,4, Voice Median −19,9 LUFS, alles ≤ −1 dBTP (vorher 24 SFX und 4 Voice-Dateien über 0 dBTP, Voice-Spreizung 11 LU). Import-Regeln 1.2: kein Unity-`normalize` mehr. Belege: `docs/sloplike/audio-mix/` (Bericht, `loudness.json`, Windows-Autoplay `-seed 0` ohne Audio-Warnung), Tests `AudioMixerRoutingTests`, `AudioMixerRoutingPlayTests`, `AudioDuckingPlayTests`, `AudioZoneMapTests`, `scripts/test_audio_loudness.py`.

## Feel-Feinschliff (2026-12-13)

Zwölf Spielmomente laufen über `Feel.Fire(FeelEvent, …)` (`Scripts/Feel/`): Pickup, Gold, RareDrop (nur Unique, Rare ist der Normalfall), Hit, EnemyDeath, PlayerHurt (alle 12 Angreifer), LevelUp, QuestComplete, ZoneChange, WaypointTravel, PlayerDeath, Respawn. `FeelCatalog` legt je Ereignis drei bis vier Kanäle aus VFX, Sound, Motion, UI und Kamera fest; `Feel` zählt jeden gespielten Kanal, das Autoplay-Ergebnis trägt die Summen (`feel`) und das Log eine `[Feel]`-Zeile, das Team-Verdict verlangt je Client alle fünf Kanäle. `FeelHud` liefert Vollbild-Tönung (Fade aus Schwarz bei Reisen, roter Schleier beim Tod, Goldschimmer bei Quests) und ein Ortsbanner mit OutBack-Überschwinger. Life-Globe, Ziel- und Boss-Balken gleiten 0,3 s (OutCubic) mit hellem Chip-Trail (0,35 s Halten, 0,45 s Ablaufen, `BarGlide`); der Goldzähler poppt 1 → 1,25 → 1. Koop-Fixes: Auf dem Dedicated Server ging Kill-XP verloren (`AwardKill` nutzt jetzt `HostRelay`), der Share-RPC verwarf XP über 40 (neu `MaxKillXp` = 720), Clients spielen Gegnertod über den Corpse-RPC und Quest-Abschlüsse über den Story-Snapshot. Der Lieferwagen zum Kampagnenstart rendert mit URP-Lit statt Magenta. Belege: `docs/sloplike/feel-polish/` (12 Shots `-feel-shots`, Perf-A/B Ratio 0,929, Team-Autoplay PASS mit Clients auf Stufe 8), Tests `FeelCatalogTests`, `BarGlideTests`, `CoopKillXpTests`, `FeelPlayTests`.

## Aktive Goals

Aktiv sind die Ziele mit weniger als 100 % in den jeweiligen `PROGRESS.md`. Vom Repo-Root zeigt dieser Befehl ihre Pfade und Fortschrittsangaben:

```sh
rg '^Prozent: [0-9]{1,2} ?%' .agents/goals -g PROGRESS.md
```

## Abgeschlossene Ziele vom 15. Dezember

| Goal | Stand |
|---|---|
| `sloplike-run-review-polish` | 100 %: Fünf Review-Empfehlungen umgesetzt (Arenen rotieren, Terminal blättert bis Stufe 1, Vorschau zeigt jedes Modell von vorne mit Gesicht und dreht per Ziehen, Beutezeit mit Solo-Aktion und Koop-Bereitschaft, Finale länger und druckvoller). Belege: EditMode 950/950, PlayMode 582/582 (`d79eb68`), Balancecheck vor/nach unter `docs/sloplike/balance/finale/`, Windows-Shots `-sector-shots` (Stufe 1 bei Bestwert 30, Beutezeit auf Stufe 30) und `-charselect-shots` (6/6 `PREVIEW_FACING PASS`) unter `docs/sloplike/run-review-polish/` |
| `sloplike-hero-gear-display` | 100 %: Jede angelegte Rüstung und jeder Helm jeder Rarität ist sichtbar und sitzt. Sechs prozedurale Basis-Looks (`HeroGearModels.Bases`: ClothTunic, LeatherVest, Breastplate; Hood, Helm, Circlet) mit `BodyVisualKey` (Basis für Magic, `<Basis>:rare` für Rare, Unique-ID behält ihr Modell), Rarität färbt nur den Akzent; `HeroEquipmentAppearance` und `DiabloNetworkPlayer.VisualId` führen denselben Key, Mirrors sehen denselben Look. Windows-Shotcheck `-hero-gear-shots` (255 Shots, 3 Gender × 13 Unique-Sets × 4 Ansichten + Builds + Paperdolls) mit numerischer Sichtbarkeitsprüfung (228 Vergleiche), 3D-Sitzmessung `[GearFit]` und VL-Sichtung: kein Schweben, kein Clipping, keine Unsichtbarkeit; Kontaktbögen und Befundliste unter `docs/sloplike/hero-gear-display/`. Belege: EditMode 945/945, PlayMode 569/569 (`bd498fa`), `unity-verify.py --tests all` pass; loc-allowlist um die neuen Objektnamen erweitert (deckte zudem ungedeckte Patch-Diagnosezeilen ab) |
| `sloplike-boss-unique-models` | 100 %: 25 eigene, in Blender modellierte Meshes für die Boss-Uniques (`art-src/industrial-gear/boss_unique_models.py` + `gear_kit.py`), an Normalo-Junge und -Mädchen angepasst, als `GearMeshes/Unique_*.bytes` über `GearMeshAsset` geladen; Handschuhe, Stiefel und Gürtel je Seite an ihren Knochen. Icons aus denselben Modellen. Belege: `BossUniqueModelTests`, `KayKitAssets.Verify`, Windows-Shots und Kontaktbogen unter `docs/sloplike/boss-unique-models/` |
| `sloplike-boss-uniques` | 100 %: 25 Boss-Uniques, je fünf für Geister-Pilot, Musk, RAM Altman, Maude und Jensen (`BossUniqueCatalog`, Factories mit zwei Affixen, DE/EN-Texte mit Lore und „Beute von …“). Erstkill je Boss und Lauf garantiert je Held ein Stück, danach 35 % × (1+MF/100), höchstens 75 %; Sektor-Caches würfeln auf den Pool ihres Bodens. 25 eigene Mechaniken (`BossUniqueEffects`, Koop über Host-Autorität und `GearEffect`-Relay), Blender-Icons `MenuArt/Unique_*` auch in Tasche und Paperdoll (`DiabloMenuArt.BagIcon`), modellierte Heldenmodelle (`sloplike-boss-unique-models`). Abweichungen D3a/D5a im Goal. Belege: EditMode 932/932, PlayMode 568/568 (`809b813`), Windows-Autoplay `-seed 0` bis `boss5` mit Erstkill-Drop je Boss, Shots unter `docs/sloplike/boss-uniques/`; Eigner-Playtest: Abschnitt in `docs/playtest-protocol.md` |

## Abgeschlossene Ziele vom 9. Dezember

| Goal | Stand |
|---|---|
| `sloplike-sector-runs` | 100 %: Wiederholbares Endgame nach dem Jensen-Kill. Sektor-Terminal zur Laufzeit in Lantern Hold (`Endgame/SectorTerminal`, freie Fläche per `FindFreeSpot`, gesperrt bis `h21` ≥ bereit, danach dauerhaft über `RunProfile.SectorUnlocked`), Fenster mit Stufenwahl 1 bis beste + 1 (`SectorTerminalUI`, Menü-Bausteine). Ein Run (`SectorRun`) teleportiert auf einen Boss-Boden (Kiln/Barrens/Schmelze, aus Stufe und Seed), entfernt Zonengegner im Umkreis 20 m, spawnt drei Wellen 6/8/10 mit Springer/Flickerin/Rufer, je eine Elite mit Affix und am Ende einen Sektorwächter mit zwei Affixen; HP ×(1+0,25·(S−1)), Schaden ×(1+0,15·(S−1)), Zeitlimit 240 s. Erfolg: Truhe `SectorCache` mit 2+⌊S/3⌋ Gegenständen auf Stufe 17+S, mindestens selten, Unique-Chance min(10 %+4 %·S, 50 %), dann Rückkehr nach 6 s. Zeitablauf oder Tod: Rückkehr ohne Belohnung. Save v19 (`sectorUnlocked`, `sectorBest`, Migration v18→v19). Belege: EditMode 865/865 (`da4bb72`), PlayMode 519/519 (`c3c1526`), `SectorRulesTests`, `SectorRunTests`, Windows-Shots `-sector-shots` unter `docs/sloplike/sector-runs/`. Live-Koop-Nachweis offen als Folgearbeit (Spawns laufen über `NetworkSummonHusk`); Eigner-Playtest: Abschnitt in `docs/playtest-protocol.md` |
| `sloplike-ui-story-figur` | 100 %: Fünf Artboards (Story-Dialog, Ticket-Log, Entscheidung H13, Figurenbogen, Tooltips) umgesetzt mit `HudChrome.Story.cs` (Tooltip-Karte mit Seltenheitsring, Inhaltskarten, Marken, Rangpunkte). Dialog über der Fertigkeitsleiste mit Initialen, Fortschritt und Primärknopf; Ticket-Log als Stadt-Panel mit Aufgabenkarten, Verfolgen-Chip und Erledigt-Liste; H13 mit Warnring, zwei Karten und ohne Schließen; Figurenbogen mit Attribut-Kacheln und 44-px-Knöpfen, Sortierung 23, Quest-Tracker blendet sich bei offenem Bogen aus; Item- und Info-Tooltips im Menü-Look (Inventar, Schließfach, Händler, Schmied erben ihn). Spec `docs/ui-redesign/story-figur-spec.md` (Abweichungen: Initialen statt NPC-Porträt, Karte und HUD unverändert), Vorher/Nachher-Shots `-story-shots` unter `docs/ui-redesign/story-figur/`, `StoryFigurPanelTests`. Belege: EditMode 878/878, PlayMode 521/521 (`4e0d0d3`) |
| `sloplike-ui-stadt` | 100 %: Sechs Stadt-Artboards umgesetzt (Händler, Schmied, Schließfach, Auftragsbrett, Uplink-Knoten, Overclock-Terminal) mit `HudChrome.Town.cs` (Kachel-Raster, Filter-Chips, Vergleichskarte, Tasten-Fußzeile); Canvases auf Sortierung 23 über der Minimap. Neu: Filter Alles/Waffen/Rüstung/Verbrauch bei Händler und Schließfach, Händler wählt per Klick und kauft per Knopf, Aufträge lassen sich aufgeben solange offen (`ContractProgress.TryAbandon`, Ziel verschwindet), Zerlegen-Knopf beim Schmied, Overclock-Terminal als uGUI statt OnGUI, Auftragsbrett erstmals mit sichtbarer Oberfläche. Spec `docs/ui-redesign/stadt-spec.md` (Abweichungen: Taschen-Blatt statt mitgeöffnetem Inventar, kein Schmuck-Filter, keine Akt-Spalte), Vorher/Nachher-Shots `-town-shots` unter `docs/ui-redesign/stadt/`, `TownPanelTests`, `TownPanelPlayTests`. Belege: EditMode 873/873 (`5691567`), PlayMode 521/521 (`975b140`) |
| `sloplike-ui-menues` | 100 %: Sieben Menü-Artboards umgesetzt (Start, Figur, Pause, Einstellungen, Konto, Koop, Dialoge) mit `HudChrome.Menu.cs` und `MenuSettingsPanel`; nur Cinzel/Alegreya, Klickflächen ≥ 44 px. Spec `docs/ui-redesign/menues-spec.md`, Vorher/Nachher-Shots `docs/ui-redesign/menues/`, `MenuRedesignTests`. Abweichung: eine Klassenkarte (Einzelheld) |

## Abgeschlossene Ziele vom 8. Dezember

| Goal | Stand |
|---|---|
| `sloplike-balance-progression` | 100 %: Autoplay-Ergebnis Schema 2 mit `phase_metrics` je Phase: Dauer, erlittener und ausgeteilter Schaden, Tode, Heldenlevel, Tränke, 5-s-Burst und HP-Verlust pro Minute (`AutoplayBalanceProbe`). `AUTOPLAY_MORTAL=1` lässt `-autoplay-god` weg. Der Held trinkt dann unter 40 % HP und reist nach einem Tod per Wegpunkt zurück. Zielbänder je Schwierigkeit in `docs/sloplike/balance-targets.json`, Prüfer `scripts/balance_check.py` (pytest). Vorher fiel der Druck ab dem Kiln ein: Barrens 0,12, späte Bosse 0,05–0,2 HP-Verlust/min, Musk in 12 s, Level 6 ab Zone 3. Getunt über Daten: Abt 260 HP, Musk 560 HP, Musk/Altman/Maude-Ram 5, Glasswright/Thewes-Nahkampf 5, Jensen 8, Shardbacks 28 HP/4 Schaden (Elite 50/6), Augur-Splitterfeld 3/Tick, Zonen-XP ×1,25/×2,5/×3 (`Balance/BalanceTable`). Nebenbei behoben: Nav-Warp landete im Trigger des `KilnReturnGate`. Belege: `balance_check` PASS für Normal `-seed 0`/`-seed 1` ohne Tod und Kindled `-seed 0` (`docs/sloplike/balance/after/`, vorher unter `before/`), Team-Autoplay Normal und Kindled PASS, EditMode 856/856, PlayMode 509/509. Bandanpassungen begründet in D5–D10 des Goals (Seed-Streuung bei Bosstreffern, Kindled-Budget) |
| `sloplike-enemy-variety` | 100 %: Drei neue Verhaltensrollen unter `Scripts/Enemies/`: Springer (`Leaper`, Sprung 3–7 m mit 0,8 s Landering, 3 Schaden in 2,2 m, Ausweichen zählt), Flickerin (`Mender`, heilt den am stärksten verwundeten Verbündeten um 35 % nach 0,8 s Heilstrahl, `EnemyHealth.Heal` host-autoritativ), Spawn-Rufer (`Summoner`, ruft bis zu 2 Diener mit 0,9 s Ring, Diener zerfallen mit dem Rufer). Elite-Affixe `EliteAffix` Turbo/Gepanzert/Explosiv (Tempo ×1,5, −40 % gerichteter Schaden, Todesexplosion mit Ring), Name im Zielbalken. Zonen umbesetzt statt vergrößert (`Editor/EnemyRoleBuilder`), jede Kampfzone mit mindestens 4 Rollen (`EnemyRoles`, `EnemyRoleMatrixTests`). Laufzeit-Beschwörungen (Abt-Adds, Rufer-Diener) sind jetzt das registrierte Netz-Prefab `NetworkSummonHusk`; vorher scheiterten Clients mit „NetworkPrefab could not be found“. Belege: EditMode 854/854, PlayMode 509/509 auf `354b0d9`, Koop-Client `summonsSeen=5`, Autoplay `-seed 0` Exit 0 (`leaps=3 summons=2 affixBlasts=3 armorAbsorbed=73`; Flickerin heilt in Autoplay-Läufen nicht, Kernverhalten per PlayMode-Test), Team-Autoplay Normal + Kindled PASS, Windows-Shots je Rolle unter `docs/sloplike/enemy-variety/` |
| `sloplike-combat-feel` | 100 %: Jeder Gegnerangriff ist mindestens 0,4 s telegraphiert (`TelegraphCatalog` + Quellscan-Test; Bodenring mit Füllscheibe `Vfx/AttackTelegraph.Ring` für Husk-/Moorbrut-Wind-ups, Rammbahn `AttackTelegraph.Line` für Altman/Maude). Treffer pausieren den getroffenen Gegner 0,07 s mit Skalierungsimpuls (`EnemyHealth.PlayHitReaction`, auch im Koop-Client-Pfad `OnNetHPChanged`, ohne `Time.timeScale`). Shadow Roll, Bog Charge und Veil Step geben 0,35 s I-Frames (`PlayerHealth.EvadeFor`, Text „Ausgewichen“). Belege: EditMode 850/850, PlayMode 504/504, Koop-Paar Client `hitReactions=284 telegraphRings=117`, Autoplay `-seed 0`/`-seed 1` Exit 0 ohne Tod, Windows-Shots und Perf-A/B (Median 0,99 über drei routengleiche Paare, schlechtestes Fenster unter 96 % GPU-Fremdlast nicht belastbar) unter `docs/sloplike/combat-feel/`. Eigner-Playtest: Abschnitt in `docs/playtest-protocol.md` |
| `sloplike-act-one-single-boss` | 100 %: Musk ist einziger Akt-I-Boss an `KilnLayout.ActBossPos` (Gate-Boss für `h4`, Kill-Ziel `StoryIds.Musk`, Intro `intro.musk`, Phase-2-Showcase beim Auto-Wechsel, Arrival-Plaza-Schutz); Kilnmother-Körper, `KilnmotherController`, `KilnSectorPattern`, `BurningGround` und die Barks `kilnmother.*` entfernt (`63103dc`). Damit entfällt auch das Kindled-Sektorfinale der Kilnmother; `KindledFinaleReward.OnActOneBossKill` bleibt am Musk-Kill. Alt-Saves ohne Migration: `StoryIds.KillTarget` mappt `Kilnmother` auf `Musk`. Belege: EditMode 846/846, PlayMode 499/499 auf `46ed374`, Autoplay `-seed 0` Exit 0 mit `1:Musk:-` (`docs/sloplike/act-one-single-boss/`) |

## Abgeschlossene Ziele vom 28. November bis 2. Dezember (zweite Welle)

Eingearbeitet am 2. Dezember (Branch `chore/sloplike-stale-cleanup`); Goal-Verzeichnisse und Stufenpläne unter `.agents/plans/` entfernt. Letzter ungefilterter Volllauf: EditMode 846/846, PlayMode 506/506 auf `678af6f` (`docs/test-runs.jsonl`).

| Goal | Stand |
|---|---|
| `sloplike-cyberpunk-world-quests` | 100 %: Konzern-Cyberpunk-Glossar in `docs/story-bible.md`; alle 36 Quests und 27 `LocCatalog.*`-Dateien in DE + EN umgestellt, `NameAliases` für Szenen-/Save-Kompatibilität (`e6698e4`); `quest_inventory.py --check` Exit 0, `check-quest-coverage` 0 offen |
| `sloplike-cyberpunk-voicelines` | 100 %: 244 Dialog-, Bark- und Idle-Zeilen umgeschrieben, 230 Clips neu gerendert (`659d6a0`, `449353f`); `check-voice-lines` 260/0, Voice-QA mittlere CER 0,0071, 0 Ausreißer (`docs/sloplike/voice-qa-cyberpunk-2026-12-01.json`) |
| `sloplike-cyberpunk-abilities` | 100 %: siehe Tabelle vom 1. Dezember; zusätzlich 17 verwaiste Fantasy-Materialien gelöscht, Guards `test_skill_vfx_assets_have_no_fantasy_motifs` und `test_skill_sfx_prompts_are_cyberpunk` |
| `sloplike-industrial-art` | 100 %: Inventar `docs/sloplike-asset-inventory.tsv` (962 Pfade), Blender-Quellen `art-src/industrial-zones/`, `art-src/industrial-gear/`, 51 FBX mit SIGNATURE_OK reimportiert, Skalen-Fix `d177021`; Übersicht `docs/sloplike/industrial-art/README.md` |
| `sloplike-robot-art` | 100 %: Pack, Akt-Zuordnung und Konzeptansichten in `docs/sloplike/robot-art/design.md` und `robots.png` |
| `sloplike-spellbook-hud` | 100 %: `SpellbookUI` (Taste B, 20 Skills), `HeroLoadout` mit 12 Slots (Q/E/R/Space/F/G + 1–6), Drag/Drop, Öffnungsmoment `SpellbookGate.JustOpened`, Spec in `docs/hud-redesign/design-spec.md`, Shots `docs/sloplike/spellbook-hud/` |
| `sloplike-melee-leap-slam` | 100 %: LMB als Sprung-Slam zum Cursor mit radialem Rückstoß (`f37b194`), Shotcheck-Posen `melee_leap_air`/`melee_slam_land` (`678af6f`); Spielgefühl bleibt Eigner-Abnahme |
| `sloplike-questkatalog` | 100 %: `docs/quest-inventory.{json,md}` aktuell, Coverage 0 offen (seit World-Quests 36 Einträge) |

Stale-Bereinigung am 2. Dezember: Der Shotcheck-Schritt `NEW_HERO` (`DiabloShotCheck.Gallery.cs`) fordert jetzt `ClassCatalog.HeroId` an und durchläuft den Anpassungsdialog (`StartCustomizedHero`), statt nach `rogue`/`fenwalker` zu fragen.

## Abgeschlossene Ziele vom 1. Dezember

Branch `feature/sloplike-goal-closeout`. Belege: Tests ungefiltert EditMode 844/844, PlayMode 503/503 (`5501310`, `docs/test-runs.jsonl`); Autoplay `-seed 0` Exit 0, 15 Phasen bis `boss5` + `quests`, 36/36 Quests (`docs/sloplike/autoplay-seed0-2026-12-01.{json,log}`); Koop-Paar Host + Client Exit 0 (`docs/sloplike/coop-pair-2026-12-01.log`); Windows-Shotcheck `-sloplike-shots` aus `Games\sloplike` (`docs/sloplike/shots-2026-12-01/`, 16 Shots + Alt-Save-Menü); Build-Metrik `windows-player` `9d2d2b4`.

| Goal | Stand |
|---|---|
| `sloplike-act-four` | 100 %: Jensens Schmelze (Zone 5, +900 m X) steht in `DiabloZone.unity`; Schlund am Moortor in der Glasbrache; H13-Auswahl `H13ChoiceUI` öffnet Akt IV; Jensen Huang-Form → Leviathan mit Spawn-Intro `intro.jensen`; Stimme `jensen`, Clips 4a–4d (CER 0,000); Autoplay-Phase `boss5` |
| `sloplike-hero-boss-redesign` | 100 %: Kriterium 4 per Autoplay Exit 0; A4 im Spiel (Shots 13–16) |
| `sloplike-act-one-musk-fight` | 100 %: `MuskTweetCardView` zeigt Flucht- und Siegkarte (Shots 07/08); Autoplay + Koop-Paar Exit 0 |
| `sloplike-intro-cutscene` | 100 %: `IntroCutsceneView` (Letterbox, Erzählzeile, freigegebene Brainrot-Modelle als Addressables `Brainrot/*`), startet nur bei neuer Kampagne (Shots 04–06) |
| `sloplike-protagonist-evolution` | 100 %: neue Kampagne mit Normalo-Modell (Shot 03) |
| `sloplike-rebrand` | 100 %: Gate `--count` 0; Migration liest Alt-Saves aus dem Nachbarordner des alten Produktnamens (`LegacyDataMigration.LegacyFolderName`, `LegacyDirFor`), echter Alt-Save byte-identisch übernommen (Shot 17); Titel/Menü aus `Games\sloplike` (Shots 01/02) |
| `sloplike-story-rewrite` | 100 %: `AltmanVisitor` zeigt 2a/2b/2c ohne Kampf (Shots 09–11); Altman-/Maude-/Jensen-Barks in `StoryBarks.All` registriert (wurden vorher still verworfen) |
| `sloplike-cyberpunk-abilities` | 100 %: alle 21 Fähigkeiten mit Tech-Motiven (Motivkatalog `docs/skill-vfx/README.md`): Drohnen statt Irrlichter, Plasma statt Feuer, Kühlmittel statt Sumpf, Störsender statt Rauch, Akku-Sprengsatz statt Pulverfass; Palette `AbilityPalette`, neue Meshes `VfxDroneCore`/`VfxCellCharge`, Flipbooks `PlasmaBurst`/`JammerStatic`/`CoolantSplash`; 18 Skill-SFX neu gerendert (Heal als Synth-Rezept `nanite-v2`); Kontaktbogen `docs/skill-vfx/shots/` |

Folgepunkte, erledigt am 1. Dezember (Branch `feature/sloplike-r1-r3`):
- Dialoge: sechs vertonte Zeilen nennen jetzt Musk bzw. Altman statt „Meisterin/Ofenmutter“ und „Glasmacher“ (`dlg.h3.talk.jorin.2`, `dlg.h5.talk.ilsabe.3`, `dlg.h6.offer.4`, `dlg.n13.hint.1`, `dlg.h16.offer.1`, `dlg.h17.offer.1`), neu vertont, Voice-QA mittlere CER 0,006, `check-voice-lines` 260/0. Bewusst unverändert: der Kilnmother-Bossname selbst (`name.enemy.kilnmother`, Barks `kilnmother.*`), weil der Kilnmother-Körper im Spiel noch als Akt-I-Gate-Boss neben Musk steht, und Gegenstände wie „Prisma des Glasmachers“.
- H13 im Koop und auf dem Dedicated Server: jeder Spieler sieht die Auswahl; ein Client leitet seine Wahl per `StoryDirector.StoryEventDecide` an Host/Server, der bucht und per `NotifyDecisionClientRpc` an alle verteilt. Beleg: Team-Lauf mit Dedicated Server und drei Clients, `docs/sloplike/team-normal-2026-12-01.{json,log}` (Verdict PASS, Lead 36/36, `[Net] story event 2:shatter … moved=True`, `[Jensen] slain` auf dem Server). Dabei `team_autoplay_verdict.py` auf den Einzelhelden umgestellt (erwartete noch drei Klassen).
- Szenen-Rebuild: `SandboxBuilder.BuildDiabloZone` ruft am Ende `AddressablesSetup.Ensure`; nach einem Rebuild blieb `game-content` unverändert (429 Einträge inkl. Husk-/Diablo-/Vendor-Controller).

Weiter offen ohne Goal:
- Sicherungen der Windows-Spielstände vor dem Migrationslauf: in `LocalLow/Unity Technologies/` je Ordner eine Kopie mit Suffix `-backup-2026-12-01`.

## Abgeschlossene Ziele vom 27. und 28. November

| Goal | Stand |
|---|---|
| `sloplike-akt1-vertiefung` | 100 %, S1–S4 gelandet (Bibel + Modell `6646cff`, S2 `16833a6`, S4 `e66fc60`; EditMode 674/674, PlayMode 383/383, Autoplay `-seed 0` Exit 0 bis `complete`) |
| `sloplike-akt2-vertiefung` | 100 %, S1–S3 gelandet (keine Save-Migration, v16 bleibt; EditMode 690/690, PlayMode 389/389, Autoplay `-seed 0` Exit 0 bis `boss3`+`complete`) |
| `sloplike-inventory-ui-layout-split` | 100 %, S1–S3 gelandet (unverändert: `sandbox/Assets/Scripts/DiabloInventoryUI.Layout.cs`, 39/39 + Voll-Suiten + Shotcheck grün) |
| `sloplike-skills-modularization` | 100 %, S1–S4 gelandet (unverändert: Suiten, Autoplay, Koop-Paar, Shotcheck grün) |
| `sloplike-akt3-finale` | 100 %, S1–S4 (+S3b/S3c) gelandet (Save ohne Migration, v16 bleibt; EditMode 716/716, PlayMode 410/410, Autoplay `-seed 0` Exit 0, Quests 34/34) |
| `sloplike-sprache-voice` | 100 %, S1–S3 gelandet (Ton-Fortschreibung + Inventur `a5087c8`, 238 Zeilen; EditMode 727/727, PlayMode 410/410, `check-voice-lines` 244/0) |
| `sloplike-act-boss-gating` | 100 %, gelandet `54ae7f2`, CI-Autoplay 3/3 grün (unverändert) |
| `sloplike-hud-redesign` | 100 %, gelandet `7176e5a` (unverändert) |
| `sloplike-inventory-redesign` | 100 %, Belege gelandet `d5e7731` (Branch-Arbeit abgeschlossen, unverändert) |
| `sloplike-map-overlay` | 100 %, gelandet `002f485` (unverändert) |
| `sloplike-graph-adr-hygiene` | 100 %, S1–S5 gelandet (unverändert: `parse_partial: 0`, `missing: 0`, `ambiguous: 229`, ADR + `docs/runbook.md` aktualisiert) |

Priorisierung (erledigt 2026-11-27/28): Die Story-Kette Akt I → II → III → Sprache ist vollständig gelandet,
die übrigen Refactorings (Inventar, Skills, Bosse, HUD, Karte, Hygiene) ebenfalls. Für diese Story-Kette blieb damals kein offenes
Umsetzungsziel; die serielle Schreibsperre auf `sandbox/Assets/Scripts/Story/StoryModel.cs` und
`docs/story-bible.md` ist damit aufgehoben. Alle 20 Rest-Goals (`sloplike-party-roles`,
`sloplike-itemization`, `sloplike-hotpath-caching` u. a.) stehen in ihren `PROGRESS.md`
auf 100 % (keine offenen Punkte) und sind oben bzw. in der Konsolidierungs-Tabelle eingearbeitet;
ihre Goal-Verzeichnisse samt Plänen sind mit dieser Konsolidierung entfernt.
Bewusst offen ohne Goal: Eigner- bzw. 5-Personen-Playtest, Steam-Build.

Abgeschlossen: `sloplike-akt1-vertiefung` (2026-11-27, S4 `e66fc60`): Akt-I-Bibel auf 16 Einträge erweitert
(H14–H17, N8–N11, Rätsel R1–R3 mit Folgezeilen-Mapping N8→H2/N9→H3/N10→H4/N11→H5); `StoryModel.cs` + 8 Quests
und 6 Fundstück-Ids (Anker H2/H4/H5 unangetastet, h10–h13/n6–n7 für Akt III freigehalten); R1/R2 als
Fundstück-Rätsel (7 Pickups Moor/Beinhaus), R3 als Dialog-Entscheidung (H17) mit Ofen-Fundstücken (H16),
Rußseiten (N11), Jorin-Einschmelzen (H16) und Schlackenknechten (N10); Save v15 → v16; Belege
`docs/akt1-vertiefung-run-log.md` (EditMode 674/674, PlayMode 383/383, `VerifyDiabloZone` +
`KayKitAssets.Verify` grün, Autoplay `-seed 0` Exit 0 / 12 Phasen bis `complete` inkl. `actboss`).

Abgeschlossen: `sloplike-akt2-vertiefung` (2026-11-27): Bibel §Akt II auf 12 Einträge (H18/H19 + N12–N15,
Rätsel R4–R6, Wendung 3 geschärft, Anker H6/H8/H9 unangetastet); `StoryModel.cs` + 6 Quests + 4 Items
(h10–h13/n6–n7 für Akt III freigehalten, keine Save-Migration, v16 bleibt); H18/H19/N12–N15-Dialoge (29 Zeilen
+ H9-Folgen) mit Wendung-3-Barks R4/R5, 9 Brache-Pickups; Belege `docs/akt2-vertiefung-run-log.md`
(EditMode 690/690, PlayMode 389/389, Autoplay `-seed 0` Exit 0 bis `boss3`+`complete`, Voice 211/0).

Abgeschlossen: `sloplike-akt3-finale` (2026-11-27): Bibel §Akt III „Was nach Hause will“ (H10 Letzte Nacht
in der Wacht / H11 Glut am Moortor mit Rätsel R7 / H12 Finalboss Thewes der Heimkehrer / H13 Entscheidung;
N6 Jorins Einschmelzen / N7 Ilsabes letztes Angebot); `ActProgressAkt3.cs` + Moortor-Gates + Thewes-Auftritt
ab H11-Kante (Respawn nach frühem Barrens-Sweep); Save ohne Migration (v16 bleibt); Belege
`docs/akt3-finale-run-log.md` (EditMode 716/716, PlayMode 410/410, Autoplay `-seed 0` Exit 0, 34/34 Quests,
Voice 244/0).

Abgeschlossen: `sloplike-sprache-voice` (2026-11-27, S1 `a5087c8`): Ton-Fortschreibung in `docs/story-bible.md`
(8 Glättungsregeln) + Voll-Inventur `docs/sprache-inventur.md` (238 Textzeilen, 115/115 Clips); S2-Glättung
12 Zeilen mit CPU-Re-Render exakt dieser Clips (`SpracheTests.cs`, 11 Fälle); S3-Abnahme mit QA-Stichprobe
(mean CER 0,013); Belege `docs/sprache-voice-run-log.md` (EditMode 727/727, PlayMode 410/410,
`check-voice-lines` 244/0).

Abgeschlossen: `sloplike-inventory-ui-layout-split` (2026-11-27): `DiabloInventoryUI` (1.033 Zeilen, 14 Layout-Methoden)
zum `partial`-Split — alle Layout-Methoden unverändert nach `sandbox/Assets/Scripts/DiabloInventoryUI.Layout.cs` (432 Zeilen)
verschoben, alle 16 öffentlichen APIs und `DiabloMenuItemExt` unangetastet in `DiabloInventoryUI.cs` (611 Zeilen).
Belege: gezielte Suites 39/39 (`ItemCompareTests`/`DiabloMenuTests`/`DiabloHdTests` 22/22,
`InventoryPaperdollPlayTests`/`GearSlotsPlayTests`/`DiabloMenuPlayTests` 17/17), Voll-Suiten EditMode 674/674 +
PlayMode 383/383, Shotcheck-Tabs gegen „docs/sloplike-inventory-shots/“.

Abgeschlossen: `sloplike-skills-modularization` (2026-11-27, S1–S3-Land `71cb9eb`): `DiabloSkills.cs` 1.414 → 1.158
Zeilen (−256, Logik byte-identisch extrahiert) — neu `BowStanceVisuals.cs` (140 Zeilen, Bogenhaltung) und
`SkillBarHud.cs` (194 Zeilen, Skillbar-HUD über schmale Delegates); `Skill`-Enum `0..19` und
`SubmitSkillCastServerRpc`-Vertrag unverändert. Belege: Voll-Suiten EditMode 673/673 + PlayMode 383/383,
Autoplay `-seed 0` Exit 0 mit Combo-Zählern, Koop-Paar Host+Client Exit 0 bis `boss3`/`complete`,
Shotcheck Bogen/Skillbar.

Abgeschlossen: `sloplike-graph-adr-hygiene` (2026-11-27, u. a. `dcb2367`): S1–S5 — `parse_partial: 0`,
`doc_links.unresolved.missing`: 63 → 0, `ambiguous`: 260/309 → 229 (eindeutige repo-relative Pfade);
ADR für `home-patrick-unity-sandbox` aktualisiert, neuer Runbook-Abschnitt „Code-Graph und ADR-Pflege“
in `docs/runbook.md`. Belege: Re-Index (`10543` nodes, `57834` edges), `pytest scripts` 34/34,
`check-meta` + Workspace-Check grün.

Abgeschlossen: `sloplike-inventory-redesign` (2026-11-28, Belege `d5e7731`): Dreispalten-Layout
(Held 456 / Tasche flex / Tooltip 360) mit Kopf-/Fußzeile, Taschen-Grid optisch 8×5 (`Capacity = 20`
unverändert, gesperrte `BagLocked`-Rahmen), Tooltip-Spalte mit Vergleich/Aktionen statt Floater,
Verkauf über `VendorStock.TrySell`. Belege `InventoryTooltipColumnPlayTests` + `BagUpgradeMarkerTests`,
Voll-Suiten EditMode 767/767 + PlayMode 422/422, Shots unter `docs/inventory-redesign/`.

Abgeschlossen: `sloplike-map-overlay` (2026-11-28, gelandet `002f485`): Zonenkarte auf M mit
Overlay/Vollbild (`WorldMapMode`, modal nur im Vollbild), fünf Filter-Toggles (`WorldMapFilter`),
Zoom 75–150 % (`WorldMapZoom`, Mausrad + Knöpfe), `-autoplay-map`-Schalter, Redraw-Takt 0,3 s mit Icon-Pool.
Belege `WorldMapModePlayTests` + `WorldMapFilterTests` 3/3 + `WorldMapZoomTests` 5/5, Voll-Suiten
EditMode 775/775 + PlayMode 426/426, Windows-Shotcheck + Perf-Paar (98,6 %, fps-gate PASS) unter
`docs/map-overlay/`.

Abgeschlossen: `sloplike-class-kits-parity` (2026-11-27, `aaa2571`): Moorgänger und Schmuggler mit je 6 eigenen
Skills, 7 Combos über `EnemyStatus`, Schnellschuss-Fächer als Variante, Matrix-Uniques auf Combos ausgerichtet plus
Combo-Waffen `moorvogt-anchor`/`smugglers-fuse`, Rang-Rückerstattung beim Laden (Details unter „Klassen und Skills“
und bei den Uniques). Belege `docs/class-kits-run-log.md` (Autoplay je Klasse Exit 0 mit Combo-Zählern,
Windows-Shotcheck `47`–`55`, fps-gate 63 fps @1080p, Server-Image-Pin dotfiles `9fbe8bf`).

Abgeschlossen: `sloplike-group-quest-map` (2026-11-26): Koop-Story gemeinsam. Öffnet ein Held einen NPC-Dialog,
sehen alle anderen dieselben Zeilen mit Stimme als Zuhörerfenster („<Held> spricht mit <NPC>“, nicht blockierend,
ausblendbar, eigener Dialog hat Vorrang; `StoryDialogShare`, `sandbox/Assets/Scripts/DiabloNetworkPlayer.Story.cs`, Host prüft Dialog-ID und
Zeilen). Jeder vom Host angenommene Bark geht an alle Clients (`StoryBarks.Relay`, 20-s-Sperre gegen Doppelungen).
Quest-Tracking: alle aktiven/abgabebereiten Aufgaben verfolgt bis zum Abschalten im Fuhrbuch (Flag `untrack:<id>`,
keine Save-Migration), HUD-Tracker mit bis zu 4 Aufgaben, Zielen, Zählern, Abgabe-NPC und Weg (Meter bzw. → Zone),
Fortschritts-Toasts, Fuhrbuch mit Angeboten und Zielzone. Zielorte `QuestDestinations` (NPC, Fundstücke, 3 nächste
Kill-Ziele, Zone; andere Zonen über das Tor zur Nachbarzone). Minimap oben rechts (`MinimapHud`, 28 m, kameragleich
gedreht, Randpfeile) und Zonenkarte auf M (`WorldMapUI`, ◀/▶ über freigeschaltete Zonen, Legende); Zonenbild einmal
pro Zone per Top-down-Render (`ZoneMap`). Heldenklone (Begleiter, Paperdoll) tragen keine Story-/Kartenkomponenten
mehr (vorher liefen dort doppelte Story-HUDs). Belege `GroupQuestMapTests`, `GroupQuestMapPlayTests`,
Windows-Shots `map_*`, `dialog_shared_listener`, `quest_log_tracking`.

Abgeschlossen: `sloplike-inventory-paperdoll` (2026-11-25, `6ab5a17`): Inventar mit Live-3D-Held neben der Tasche,
Umschalt-Vergleich mit ▲/▼, Drag & Drop und Rechtsklick-Tausch, gemeinsamer Tooltip für Truhe, Händler und Schmied
(Belege Ordner `sloplike-inventory-shots` unter `docs`).

Abgeschlossen: `sloplike-character-creation` (2026-11-23): Charaktererstellung im `ClassSelectUI`
(Klasse → Gender/Frisur/Haarfarbe/Build/Name → Start) mit zufälligem deutschen Heldennamen als
Standard (Würfel + Editieren), rein kosmetischen Proportions-/Haar-Aufsätzen, Save v14 und
Koop-Sync (gepackter Look + Heldname im Nameplate vor dem Accountnamen); EditMode 504/504,
PlayMode 290/290. `sloplike-deutsch-story` (2026-11-23, Belege `docs/story-run-log.md`). Das Spiel ist
vollständig deutsch (eigene Stringtabelle `Loc`, Englisch per `-lang en` als Fallback, Eigennamen laut
Glossar in `docs/story-bible.md`; nur der Produktname „Sloplike“ bleibt). Akt I und II haben je eine
Hauptaufgabenkette (H1–H9) mit Nebenaufgaben (N1–N5) über NPC-Dialoge (Ottilie Wachs, Merle Sandkamp,
Ilsabe Krumm, Jorin Hagedorn), Fuhrbuch (Taste J), HUD-Zielzeile und Fundstücke; Queststand im Save v13,
im Koop per Host-Snapshot (Max-Merge) synchron.

Seit `sloplike-story-voice` (2026-11-23): Jede Nebenaufgabe ändert eine Zeile der Hauptkette (Sprecher `x|nK`
bzw. `x|!nK`, `StoryDialog.Visible`), Bosse sprechen in Phase 2 und beim Tod, zwei Erzählzeilen markieren H4-Start
und Wendung 3 (`StoryBarks`, Untertitel über der Aktionsleiste). Alle 115 Dialog- und Zurufzeilen sind deutsch
vertont: acht synthetische Stimmen (`docs/audio/voices.json`, Qwen3-TTS VoiceDesign → Clone, lokal auf CPU),
Clips unter `Resources/Voice/<key>.ogg`, Wiedergabe `StoryVoice` mit Regler „Stimmen“. Gate
`scripts/check-voice-lines.py` (fehlende/veraltete Clips), Neurendern `scripts/voice/render_voices.py`,
Verständlichkeit `scripts/voice/qa_transcribe.py`. Koop: Boss-Zurufe hört sicher nur, wer Phase-2-/Todesereignis
lokal erhält (Host, Abt- und Glasmacher-Phase auch Clients).

Benutzen-Taste `T` (2026-11-24, `UseKey`): Zeigt „[T] …“ für das nächste nutzbare Objekt in Reichweite und
benutzt es wie ein Klick: Story-NPCs, Ilsabe (Gespräch, sonst Handel), Jorin (Gespräch, sonst Schmiede), Truhe,
Wegschrein, Wagnisschrein, Auftragsbrett, Beutekisten. Objekte implementieren `IUsable` und melden sich in
`Usables` an. Q/E/R/Leertaste/F/G bleiben Fertigkeitsplätze.

Geteilte Fortbewegung (2026-11-24, `LocomotionTwist`): Held, Koop-Spiegel und animierte Gegner drehen nach der
Animation die Hüfte (`hips`) in die gemessene Laufrichtung, `spine`/`chest` drehen zurück, sodass der Oberkörper
die Root-Ausrichtung behält (Held: Maus, Gegner: Held). Mehr als 100° gegen die Blickrichtung läuft rückwärts
(Float `MoveSpeed` = −1 als Zustands-Speed auf `Run`/`Walk`, Hysterese 80°). `Moving` gilt auch bei gemessener
Bewegung (Koop-Spiegel, Lanzer, Wirker). NPCs (`StoryNpc` mit Animator) drehen sich bei Klick oder `T` zum Helden.

Abgeschlossen: `sloplike-party-team` (2026-11-19): Ein Join/Leave-Pfad für Host und Tests
(`PartyRoster.ApplyRemoteRoles`, Overfull `-1` ohne Mutation), Spawn mit `Equipment` vor `PlayerHealth` +
Level-Mirror, `SyncCompanionLevels` im `Update`, `PartyCompanion.Gear`/`Equip` mit Klassenbindung,
`DiabloProgression.MirrorHeroProgress` + Companion-Guards. Belege `PartyTeamLifecycleTests` 5/5 +
`PartyGearLevelTests` 4/4, Voll-Suiten EditMode 358/358 + PlayMode 262/262, `KayKitAssets.Verify` Exit 0,
Q12 in `docs/mechanics-questions.md`.

Abgeschlossen: `sloplike-companion-rendering` (2026-11-24): Begleiter rendern als Helden
(`CompanionFactory.cs` neu: Klon des Live-Helden-Rigs + Gameplay-Strip; `PartyRoster` ohne
Kapsel-Primitive; `HeroNameplates` zeigt Begleiter-Namen), Platzhalter ersetzt (`HuskModelLibrary.cs` neu:
Builder-Modell, sonst Szenen-Template, sonst URP-Kapsel, nie bare; RiskShrine-Elite, Boss-Summons,
Kilnmother-Thralls), Gender-Basen mit stabiler Skin-Wurzel (`ClassAppearance.SkinModelPath`/`ClearSkin`/
`MapSkin`), Erstellungs-Vorschau (`HeroPreviewView.cs`: Bühnen-Kamera + RenderTexture + Drehteller),
`DiabloZone.unity` + `NetworkPlayerDiablo.prefab` kanonisch neu gebaut (Blob-Delta 0,2 %). Belege EditMode
539/539 + PlayMode 303/303, `VerifyDiabloZone` OK (67 Husks bewaffnet); offen nur als Follow-up (kein
Kriterium): visueller Windows-GPU-Playtest per `shotcheck-windows.sh --autoplay`.

Abgeschlossen: `sloplike-equipment-art` (2026-11-24): Asset-Inventar mit 469 Pfaden aus 62
Einstiegspunkten (`docs/sloplike-asset-inventory.tsv`); einheitliche Ranger-Kleidung zurückgenommen
(Nutzerwunsch: Klassen unterscheidbar), alle 16 sichtbaren Uniques mit eigener Geometrie an der passenden
Körperstelle; `KayKitAssets.Verify` validiert Modellabdeckung/Slots/Geometrie/Materialien; Linux-Player
grün, Equipment-Shotcheck mit 19 Aufnahmen („docs/sloplike-equipment-shots/“). Belege EditMode 496/496 +
PlayMode 287/287 (Anlegen/Wechseln/Ablegen + serverseitige Item-ID).

Abgeschlossen: `sloplike-gear-slots-flask` (2026-11-25, Vollauf `710be00`): Sechs Ausrüstungsplätze
(neu Gloves/Boots/Belt mit je 3 Basen, Affix-Pools + `FlaskHealing` nur auf Gürteln), Bone-Space-3D-Modelle
für alle Basen und Rollen-Uniques, `HealingFlask` auf Taste 1 (40 % max. HP in 10 Ticks/5 s, 60 s Cooldown,
Refill in Lantern Hold und an Risk-Shrines, Host-gegranted im Koop), Kauftrank entfernt, Save v15 (Pity,
Trank-Erstatung 2 Gold), 18 Uniques (`GearUniqueEffects`), Slotgewichte 25/20/15/15/15/10 mit Pity 40
(effektive Unique-Quote ≈ 3,6 %). Belege EditMode 586/586 + PlayMode 354/354, Autoplay normal + kindled
Exit 0 (Flasche `drank/refilled`), Koop-Paar Exit 0, Windows-Shotcheck beider Auflösungen, Ablage
`~/unity-sandbox/artifacts/gear-slots-flask/`.

Abgeschlossen: `sloplike-inventory-stat-breakdown-tooltips` (2026-11-27): Live-Aufschlüsselung aller
21 Charakterparameter in 4 Kategorien (`CharacterStatBreakdown.cs`, alle 17 `AffixLibrary`-Einträge) und je
Skill (`SkillBreakdown.cs`: Basis + Waffenbonus, Rang + Gear-`SkillRank`, Fokus × Klassenfaktor, CDR,
Wirkfläche), schwebender `InfoTooltip` auf eigenem HD-Overlay-Canvas, Item-Rollspannen `[Min–Max]` +
Cap-Hinweise, 3-Spalten-Inventar mit Parität zu `MenuTab.Stats`, Skill-/Attribut-Tooltips im Charakterblatt
und auf der HUD-Skillbar, DE/EN-Loc-Domäne. Belege EditMode 695/695 + PlayMode 392/392, Windows-Build +
WIP-Stage (`Games/sloplike-wip`) + 4 geprüfte Shots, `check-hotpath-caching.py` OK.

Abgeschlossen: `sloplike-local-art` (2026-11-19, PR #1): Lokale FLUX.2/TRELLIS.2-Pipeline bis in den
Build — S1 Generierung (Truhe/Banner/Hund/Icon, VRAM-Peaks im 16-GB-Budget, re-queuebare Workflows,
Serving danach verifiziert wiederhergestellt), S2 Truhe→3k Tris + Banner-Stoffplane mit Alpha-Maske
(glTFast 6.21.0, Wrapper-Prefabs + URP/Lit-Materialien), S3 Hund→12k-Tris-Retopo + FK-Rig (20 Bones) +
Run/Attack-NLA als Fen-Brute-Kind, S4 Linux-Player-Build (140 MB) + 15 Spielkamera-Shots
(`docs/world-art/local-art-pilot/`). Belege EditMode 344/344 + PlayMode 204/204.

Abgeschlossen: `sloplike-quest-interaktionen` (2026-11-24, `1a3d1a4`): Inventar aus Spielinhalten
(`scripts/check-quest-coverage.py`): 14 Quests + 24 Platzierungen, jede Zeile mit ausführbarem Testfall;
`QuestJourneyTests` 14/14 über echte Auslöser bis zum sichtbaren Abschluss, `WorldInteractionTests` 24/24
je Platzierung, `QuestRuleTests` 26 Fälle (Verläufe, Gates, einmalige Belohnungen, Save/Load), volle Suiten
EditMode 565/565 + PlayMode 341/341, Health-Probe G-QUESTCOVER01 null (Negativkontrollen belegt).

Abgeschlossen: `sloplike-voice-batch` (2026-11-24): Stale-0-Befund (`check-voice-lines.py` 115/115,
Lock `docs/audio/voice-lines.lock.json`), lokales Qwen-TTS bestätigt (kein Cloud-TTS), B2-GPU-Fenster auf
Eigner-Go (Inkling-Pause → `TTS_DEVICE=cuda:0`-Render `[render] 0 of 115 lines`, Exit 0 → Restart +
`/health` ok). Belege `docs/voice-batch-preflight.md`, `docs/voice-batch-render.log`.

Abgeschlossen: `diablo-ability-showcases` (2026-11-27): `CutsceneDirector` mit Showcase-Daten je Boss
(Intro 9 s + Phase-2 4 s, schadlose Demo-Casts, `TryStartPhaseTwoShowcase` ohne Kontrollverlust, nur echte
Story-Szenen), 10 neue Loc-Keys `cutscene.ability.*` (DE/EN), `G-DIABLO07`-Probe in Dotfiles erweitert.
Belege `CutsceneDirectorTests` 13/13, volle Suiten EditMode 619/620 + PlayMode 362/363 (2 Rest-Fehlschläge
als Basis-Befunde belegt: Allowlist-Fix bereits auf `origin/main`, 1 vorbestehender PlayMode-Fehlschlag
laut CI-Artefakt), `check-voice-lines` 115/0, Dotfiles `test_diablo_unity_health` 30 grün.

Abgeschlossen: `sloplike-robot-roster` (2026-11-29, `e75acb5`): Sieben reguläre Robotertypen im Planinventar
(`docs/sloplike/robot-roster/tasks.md`) — vier Bestand (Taktschlepper, Quotengreifer, Prüfläufer, Racksetzer)
plus drei Neue als Einzelbegegnungen außerhalb gegenseitiger Aktivierungsreichweite (Taktmeister/Shift Boxer
Glutofen-Nordwestflanke mit zwei Sektor-Schlägen, Lastenriese/Load Hound Glutofen-Südostflanke mit Stampfkreis,
Pulsdrohne/Pulse Drone Glasbrache-Nordwestflanke mit offenem Expansionsring und Lücke) und Nordost-Rudel via
`RobotGroupGate` (aktiv erst nach allen drei Einzelsiegen, in Szene aktiv gespeichert, zur Laufzeit über
`ActBossGate.MayHide` versteckt). Loc-Namen `name.enemy.boxer/hound/drone`, 7 Vorgänger-Konzeptbilder gelöscht.
Belege EditMode 806/806 + PlayMode 467/467, `IndustrialRobotSceneTests` (7 Jobs + Pack + Abstände),
`IndustrialRobotTests`/`RobotGroupGateTests`, `check-meta` OK.

## Gebietsgrößen und Begegnungen

Seit 2578868 messen die begehbaren Quadrate zwischen den Wandinnenkanten in Ashen Fen 70 m, in Sunken Ossuary und Cinder Kiln je 56 m und in Glass Barrens 76 m pro Seite. Lantern Holds Palisadenring hat 12 m Radius. In bisher freien Kampfabschnitten und auf den neuen Außenflächen stehen 35 zusätzliche Gegnerpaare (8/9/9/9). Ihre Aufstellung hält die Aggro-Reichweiten zu Toren, Ankünften, Wegpunkten und Händlern ein. Die Regressionen stehen in WorldEdgeTests und LayoutSeedTests. Encounter-Sicherheit ist per Regression gesperrt (2026-11-28): WorldEdgeTests 7/7, Voll-Suiten EditMode 791/791 + PlayMode 432/432.

## Spiel in einem Absatz

Sloplike ist ein isometrisches Co-op-ARPG (Unity 6000.0.85f2, URP, `sandbox/`) mit „Sloplike“ als Arbeitstitel und
`productName`. Es spielt in einer Konzern-Cyberpunk-Welt voller Tech-Satire. Die Kampagne beginnt am Lieferwagen in
der Siedlung **Lantern Hold** und läuft über **vier Akte** mit 39 Quests (24 Hauptquests, `docs/quest-inventory.json`).
Die Signaturbosse sind Geister-Pilot, **Musk** (Akt-I-Boss), RAM Altman, Maude und **Jensen** (Akt IV, Jensens
Schmelze). Jeder hat zwei eigene Mechaniken, ein Intro und fünf Boss-Uniques. Nach dem Jensen-Kill öffnet das
Sektor-Terminal das wiederholbare Endgame mit Sektor-Runs bis Stufe 30. Spieler wählen eine von drei Klassen,
sammeln Beute mit Affixen, schmieden, nehmen Aufträge an und spielen die Stufen Normal und Kindled. Solo füllt KI die
Gruppe auf drei Rollen auf. Im Koop spielen bis zu vier Spieler host-autoritativ über NGO, der Server läuft im
devmesh (`sloplike-server-direct`). Interne Bezeichner (`Diablo*`-Klassen, Szenendateien) bleiben bewusst unverändert,
spielersichtbare Namen sind eigen (`IdentityTests` sperrt Altnamen).

## Projektstruktur

- Szenen: `sandbox/Assets/Scenes/DiabloZone.unity` (das Spiel, alle Zonen als Roots in einer Szene, +200 m X Ossuary,
  +400 m X Kiln, +600 m X Glass Barrens), `sandbox/Assets/Scenes/Diablo.unity` (früher Prototyp), `sandbox/Assets/Scenes/Greybox.unity` (Mechanik-Testbed).
- Szenen nur über Builder regenerieren, nie von Hand: `SandboxBuilder.BuildDiabloZone` mit
  `TownBuilder`, `OssuaryBuilder`, `KilnBuilder`, `BarrensBuilder`, `EncounterBuilder`, `RiskShrineBuilder`,
  `LightingBuilder`, `VfxBuilder`, zuletzt `ZoneSurfaceBuilder.Apply` (Oberflächen). Abnahme: `SandboxBuilder.VerifyDiabloZone` (inkl. `VerifyKiln`, `VerifyBarrens`).
  Builder-Läufe re-serialisieren LFS-Controller (`*Locomotion.controller`, `VendorIdle.controller`):
  diese Seiteneffekte vor dem Commit revertieren.
- Code: `sandbox/Assets/Scripts/` mit Unterordnern `Audio`, `Classes`, `Contracts`, `Difficulty`,
  `Enemies`, `Items`, `Loot`, `Menu`, `Net`, `Party`, `Progression`, `Save`, `Town`, `Vfx`, `Zones`.
- Assets: KayKit (Dungeon 211 Modelle, Adventurers 6, Skeletons 4, Rig_Medium-Animationen) plus
  Blender-Pipeline (`docs/world-art`, `docs/menu-art`). Keine Fremd-IP, kein Asset-Store-Kauf ohne Freigabe.
- Tests: `sandbox/Assets/Tests/{EditMode,PlayMode}`, gemeinsame Helfer in `sandbox/Assets/Tests/PlayMode/DiabloTestFixture.cs`.
  Letzter voller Lauf (bigworld-encounters, 2026-11-28): EditMode 791/791, PlayMode 432/432.

## Systeme (Ist-Stand)

### Steuerung und Nahkampf

- Click-to-Move mit isometrischer Kamera (`DiabloClickController`), WASD vorhanden.
- LMB: Sprung-Slam (`sloplike-melee-leap-slam`): Hop bis 2 m Richtung Cursor (min. Cursor-Distanz,
  0,25 s Bogen, 0,6 m Scheitel, `DiabloClickController.Strike/LandLeap`), bei Landung trifft
  `DiabloMelee.SlamAt` alle Gegner im 2,2-m-Kreis um den Landepunkt. Whiffs hüpfen auch. Begleiter nutzen
  weiter den 120°-Kegel (`TryConeAttack`). Landung und Stoß malen ihre Reichweite auf den Boden
  (`Vfx/MeleeConeVfx`, Vollkreis bzw. Kegel, gold = Treffer, blass = Fehlschlag), jeder getroffene Gegner bekommt
  einen Aufprallring (`DiabloJuice.OnEnemyHit`, auch für Skill-Treffer).
- RMB: Stoß 3,2 m im 25°-Kegel, Cooldown 1,2 s (`TryThrust`), reicht weiter als `EnemyAttack.Range` 2,0 m.
- Shift halten: Block (`DiabloBlock`), frontal 120°, 50 % Schadensreduktion, 40 % Lauftempo, LMB/RMB
  gesperrt. Frontal geblockte feindliche Projektile kehren um und schädigen Gegner.
  `PlayerHealth.TakeDamage(amount, fromPos)` ist richtungsabhängig; Bodenfeuer und Zonen-Burns wirken voll.
- Gegner-Telegraphs (`sloplike-combat-feel`): jeder Angriff mit Spielerschaden steht in `Enemies/TelegraphCatalog`
  (Wind-up ≥ 0,4 s, Quellscan-Test). Husk- und Moorbrut-Schläge malen einen Bodenring mit Füllscheibe
  (`Vfx/AttackTelegraph`, additiv, Pool 32, unskalierte Zeit), Altman/Maude eine Rammbahn.
- Ausweichen: Shadow Roll, Bog Charge und Veil Step geben 0,35 s I-Frames (`PlayerHealth.EvadeFor`);
  ein verworfener Treffer zeigt „Ausgewichen“ statt Treffer-Feedback.
- Treffer-Feel: Animation, Impact-Sound, Hit-Flash an KayKit-Kind-Renderern, Knockback 1,5/0,5 m radial vom Landepunkt,
  Trefferpause 0,07 s mit Skalierungsimpuls nur am getroffenen Gegner (`EnemyHealth.PlayHitReaction`, auch auf Koop-Clients),
  Solo-Hit-Stop (stellt `Time.timeScale` immer wieder her, aus bei Netcode), Zielbalken
  `DiabloTargetBar` oben mit 3-s-Fade, keine Schadenszahlen.

### Klassen und Skills

`ClassCatalog` mit drei Klassen. Unbekannte `classId` fällt mit Warnung auf Fenwalker zurück.
`DiabloSkills.Skill`-Werte sind ein Netz-Int-Vertrag: nur anhängen.

| Klasse | Rolle | Rig | Skills (Tasten) |
|---|---|---|---|
| Fenwalker | Tank | Knight | Cleave Q, Mire Hook E, Seismic Slam R, Bog Charge Space, Mire Ground F, Iron Vow G |
| Lanternbearer | Heiler/Support | Mage (Re-Skin auf Knight-Rig, Laterne) | Lantern Bolt Q, Wisps E, Searing Halo R, Veil Step Space, Mending Light F, Renewing Circle G |
| Rogue | DPS | Rogue | Quick Shot Q, Blade Flurry E, Smoke Pot R, Shadow Roll Space, Venom Vial F, Powder Keg G |

- Klassen-Kits (class-kits-parity, 2026-11-26): jede Klasse hat 6 eigene Skills auf Q/E/R/Leertaste/F/G.
  Fireball/Arrow stehen in keinem Kit mehr (per API weiter wirkbar, `ClassDefinition.BaseSkills`);
  Ränge auf Skills außerhalb des Kits werden beim Laden erstattet (`CharacterSheet.RefundForeignRanks`).
  Gegnerstatus `EnemyStatus`: verschlammt (halbes Lauftempo), geblendet (Schläge verfehlen), Gift (Stapel ≤ 5,
  1 Schaden/Stapel/s). Combos (`ClassCombos`, Zähler im Autoplay-Ergebnis `combos`):
  Moorgänger Zerschmettern (Spalten ×1,5 auf Betäubte), Moorfessel (Erdstoß ×2 Betäubung auf Verschlammte),
  Vergeltung (Eisenschwur speichert erlittenen Schaden, ≤ 20, das nächste Spalten gibt ihn pro Ziel ab);
  Schmuggler Giftbrand (Pulverfass +2 je verbranntem Giftstapel), Hinterhalt (Schattenrolle: nächster Treffer
  kritisch), Kehlenschnitt (Klingenwirbel ×1,5 auf Geblendete), Zündschuss (Schnellschuss zündet ein Fass sofort ×1,5).
- Skill-Varianten (`SkillVariantCatalog`): Cleave rundum oder Frontalkegel 90° mit 1,5× Reichweite.
  Searing Halo mitlaufend oder ortsfest mit doppelter Dauer. Quick Shot Einzelschuss oder Fächer
  (3 Bolzen, 15°, je 60 % Schaden). Wahl solo im Lantern Hold, im Save. Koop nutzt die Basisvariante.
- Spezial-Skills skalieren ×1,5 über die Klassen-Faktoren in `ClassDefinition`.
- Klassenwahl `ClassSelectUI` beim Start („Continue saved hero“ bei Save), übersprungen für
  Autoplay, Shotcheck, Koop-Peers und `-class`.
- Charaktererstellung (character-creation): `HeroProfile` in `RunProfile.Hero` (Save v14,
  Migration `V13ToV14` mit Default-Look + Zufallsname aus dem Run-Seed). `ClassAppearance.Apply(cls, profile)`
  setzt Gender-/Build-Proportionen (chest/spine, shoulder/upperarm, Faktoren 0,85–1,25, kein
  Gameplay-Effekt) und Haar-Aufsätze am `head`-Knochen (6 Frisuren, 10 Farben; Helm verdeckt das Haar).
  Koop: `DiabloNetworkPlayer.appearanceCode` (Owner) + serverbereinigter `heroName`; `ShownName`
  zeigt den Heldennamen, der Accountname (`PlayerAccount`) bleibt getrennt.

### Gegner, Begegnungen und Bosse

- Husks mit Mecanim (`HuskLocomotion.controller`, `HuskAnimator`), Steering um Hindernisse,
  Leichen `DiabloCorpse` (versinkt, Deckel 16, auch auf Clients).
- `EnemyAttack`: 2,0 m, 0,4 s Wind-up, 1,5 s, Threat-basierte Zielwahl (`Enemies/ThreatTable`),
  Dornen-Affix wirkt hier. Tank-Slam betäubt und erzeugt hohen Threat.
- Ossuary: 8 Bone Wardens (`RangedCaster`, 6–8 m Abstand, Telegraph, Deckungscheck, Aggro 14 m,
  Leash 10 m), 2 Elites, **The Hollow Abbot** (150 HP, Phase 2 ab 50 %: 3 Husks + Projektilfächer).
- Kiln: 18 Cinder Thralls (Todesexplosion 2 m), 6 Ash Lancer (Sturm 14 m/s mit Telegraph-Linie),
  2 Kiln Elites, 2 Kiln Wardens, **The Kilnmother** (320 HP, Feuerwellen mit 60°-Lücke, Phase 2
  schnellere Wellen + brennender Boden + 4 Thralls). Auf Kindled in Phase 2 stattdessen
  `KilnSectorPattern` (4×90°-Sektoren, max. 2 aktiv, 1,5 s Warnung, 2 s Brand).
- Glass Barrens (`BarrensLayout`, Ankunfts-Plaza wie im Kiln, auch für Caster): 8 **Shardbacks**
  (Nahkampf, `ShardGuard`: frontaler 110°-Bogen schluckt 60 % gerundet, mind. 1 Schaden, Flanke/Rücken
  voll, betäubt ohne Deckung, `EnemyAttack.turnRate` 2,5), 6 **Dune Augurs** (`RangedCaster` + Payload
  `DuneAugur`: `ShardField` unter dem Helden, 1 s Warnring, 3 s Splitter, unblockbar), 2 **Glass Elites**
  (Shardback-Elite, 150°-Bogen, 30 HP). **The Glasswright** (420 HP, Aggro 11 m): Phase 1 Splitterlanzen-
  Fächer (3 × 14 m, 0,9 s Linien-Telegraph, blockbar), Phase 2 ab 50 % drei Glass Pillars mit `GlassWard`
  (gerichtete Treffer halbiert), schnellere Lanzen, `ShardField` unter dem Ziel; Kindled stattdessen
  Shatter Nova (trifft alle außerhalb 4 m). Eigener Musik-Track `BossGlass`, Overlay „GLASS BARRENS CLEARED“.
- Gegnerrollen (`sloplike-enemy-variety`, `Enemies/EnemyRoles`): Melee, Ranged, Charge, Leap, Area,
  Support, Summoner, Shield, Elite; jede Kampfzone hat mindestens 4. Springer (`Leaper`), Flickerin
  (`Mender`) und Spawn-Rufer (`Summoner`) ersetzen feste Slots aus `EnemyRoleBuilder` (Aggro 10 m).
  Elite-Affixe (`EliteAffix`): Turbo, Gepanzert (−40 %, mind. 1), Explosiv (Ring 0,8 s, 3 Schaden in 2,6 m).
  Laufzeit-Beschwörungen spawnen im Koop als registriertes Prefab `NetworkSummonHusk`.
- Trefferrichtung: `EnemyHealth.TakeDamage(amount, crit, from)` läuft durch `IDamageFilter`-Komponenten
  (Nahkampf, Skills, Projektile, Koop-`ApplyValidated`); Ticks, Dornen und Brände bleiben ungerichtet.
- `EncounterLayout`: drei Begegnungen mit Deckung, getrennter Aggro und Prioritätszielen, sichere
  Ankunft und Rückzug in allen Layoutvarianten.

### Progression, Beute und Wirtschaft
- Boss-Uniques (sloplike-boss-uniques, 2026-12-15): je Signaturboss fünf Uniques (Geister-Pilot, Musk, RAM Altman,
  Maude, Jensen; `BossUniqueCatalog`, je Waffe, Rüstung, Helm und zwei Gliedmaßen-Slots). Erstkill je Boss und Lauf
  garantiert je Held ein Stück (Flag `bossunique.<boss>` in `Story.Flags`), danach 35 % × (1+MF/100), höchstens 75 %,
  je Held; Sektor-Caches würfeln zusätzlich auf den Pool ihres Bodens. 25 eigene Mechaniken in `BossUniqueEffects`
  (Hooks: `DiabloJuice.RollCrit`, `EnemyHealth.TakeDamage`, `GearUniqueEffects.OnKill`, `PlayerHealth`, `DiabloSkills`
  Cast, Flask, `Wallet.Gained`), Host→Besitzer per `GearEffect.CooldownCut`/`Heal`. Eigene Blender-Icons `MenuArt/Unique_*`,
  modellierte Heldenmeshes (`GearMeshes/Unique_*.bytes`, `GearMeshAsset`, sloplike-boss-unique-models), Tooltip mit Lore und „Beute von …“. Details: `docs/sloplike/boss-uniques/README.md`.

- Balance-Kurve (`sloplike-balance-progression`): sterbliche Autoplay-Läufe (`AUTOPLAY_MORTAL=1 bash scripts/run-autoplay.sh <out> -seed N [-difficulty Kindled]`)
  schreiben `phase_metrics`; `python3 scripts/balance_check.py <out>/autoplay-result.json` prüft sie gegen
  `docs/sloplike/balance-targets.json` (Bänder je Phase, 0 Tode vor `boss` auf Normal, steigende HP-Verlustrate
  über die vier Kampfzonen). Zonen-XP-Multiplikator und getunte Barrens-/Boss-Werte in `Balance/BalanceTable`.
- Level-Up (sloplike-levelup-empower, 2026-11-28): 5 Attributpunkte automatisch nach Klassen-Template
  (Fenwalker 2 Stärke/2 Vitalität/1 Fokus, Rogue 2/1/2, Laternenträger 1/1/3) + 1 freier Skillpunkt
  (Rang 1–5, +20 %/Rang); Rang 5 = **Empowert** (Multiplikator ×2,5 statt ×2,0, Weiß-Gold-Burst im
  zentralen VFX-Pfad, Marker im Bogen). Manuelle Attributvergabe entfällt; freie Attributpunkte alter
  Saves werden beim Laden automatisch nach Template verteilt. `DiabloCharacterUI` (C).
- Beute: nur Rare und Unique (seit 2026-11-23). `ItemRarity.Magic` bleibt als Enum-Wert (Netz-/Save-Vertrag),
  wird aber nie erzeugt: Magic-Gewicht der Droptabellen ging an Rare (Normal 0/98/2, Elite 0/90/10, Unique-Raten
  unverändert, Magic Find skaliert nur noch Unique), Händler 5 Rare + 1 Unique, Startwaffen Rare, `ItemDatabase.RetireMagic` hebt
  Altbestände (Save v12, Join-Berichte) auf Rare. `AffixLibrary` mit 17 Affixen in Tier 1/2 (u. a.
  Lebensraub ≤ 25 %, Gold Find, Magic Find, Skill-Rang, Cooldown-Reduktion ≤ 40 %, Feuerschaden,
  Dornen, Flaschenheilung nur auf Gürteln), Rare 3–6 Affixe, Vergleichs-Tooltip.
- Sechs Ausrüstungsplätze (gear-slots, 2026-11-25): Rüstung, Waffe, Helm plus Handschuhe, Stiefel,
  Gürtel (`ItemSlot` 4–6, Consumable bleibt 3). Je drei Basen (leicht/mittel/schwer), eigene Affix-Pools
  (Handschuhe offensiv, Stiefel Tempo/Verteidigung, Gürtel Leben/Cooldown/Fläche/Flasche), am Helden als
  Bone-Space-Modelle an `wrist`, `lowerleg`/`foot` und `hips` (`HeroGearModels`, Netz-Keys
  `visualGloves/Boots/Belt`). Save v15 ergänzt die Plätze und den Pity-Zähler und erstattet alte
  Heiltränke mit 2 Gold. Seit sloplike-hero-gear-display (2026-12-15) tragen auch Rüstung und Helm
  getragene Basis-Looks je Basistyp (`ClothTunic`/`LeatherVest`/`Breastplate`, `Hood`/`Helm`/`Circlet`
  in `HeroGearModels.Bases`): Magic und Rare unterscheiden sich nur im Akzent, Uniques behalten ihr
  eigenes Modell, und die Netz-Keys `visualArmor`/`visualHelmet` führen denselben Look zu Mirrors.
- Heilflasche (`HealingFlask`, Taste 1): 40 % der max. HP über 5 s in 10 Ticks, Schaden bricht nicht ab,
  60 s Cooldown pro Ladung, 1 Ladung. Füllt sich in der Lantern Hold (`SkillVariantCatalog.IsInLanternHold`)
  und an Risk-Shrines. Host entscheidet Ladung/Cooldown, der Besitzer tickt sein HP
  (`DiabloNetworkPlayer.Flask`). HUD-Slot mit Cooldown-Sweep neben der Lebenskugel. Der Kauftrank ist entfernt.
- 18 Gear-Slot-Uniques (`GearUniqueEffects`): je Rolle ein Stück für Handschuhe/Stiefel/Gürtel
  (ironbound-grips, menders-touch, cutpurse-wraps, bastion-treads, pilgrim-steps, ghostwalk-boots,
  wardens-girdle, vial-sash, quickdraw-belt) und je drei zonengebundene Stücke für Waffe (klassengebunden,
  ab Ossuary), Rüstung und Helm (Fen/Ossuary/Kiln). Ein Drittel der Uniques alter Plätze kommt aus den
  freigeschalteten Zonenstücken (`DroptableDatabase.ZonePieceShare`).
- Dropbalance: Raritätsgewichte unverändert, Platzgewichte Waffe 25 / Rüstung 20 / Helm 15 /
  Handschuhe 15 / Stiefel 15 / Gürtel 10 (`LootTable.SlotWeights`). Pity: nach 40 Item-Drops ohne Unique
  ist der nächste Drop Unique (`UniquePity`, gespeichert). Effektive Unique-Quote normaler Gegner dadurch
  rund 3,6 % statt 2 %.
- Inventar (I/B, `DiabloInventoryUI`, 2026-11-25): eine Seite zeigt den Live-3D-Helden
  (`HeroPaperdollPreview`: Klon auf eigener Bühne, RenderTexture, spiegelt angelegte Gear über
  `HeroEquipmentAppearance`, per Ziehen drehbar) mit sechs Plätzen in zwei Spalten neben der Tasche. Schwebender
  `ItemTooltip` für Inventar, Truhe, Händler und Schmied; Umschalt zeigt die angelegte Karte daneben und je
  abweichendem Wert grünes ▲ / rotes ▼ mit Delta (`ItemCompare`). Ziehen Tasche ↔ Platz bzw. auf den Helden
  (falscher Platz blinkt rot), Rechtsklick tauscht sofort; alles über den autoritativen Equip-Pfad.
  Cursor-Item (sloplike-inventory-cursor-item, 2026-11-28): Linksklick hebt ein Taschen- oder angelegtes Item an den
  Mauszeiger (`DiabloInventoryUI.Cursor.cs`, Item bleibt bis zur Ablage in seinem Platz). Klick auf leere Zelle schiebt
  ans Ende, auf belegte Zelle tauscht (verdrängtes Item hängt am Cursor), auf Platz oder Helden legt an (altes Item hängt
  am Cursor), falscher Platz blinkt rot. Klick außerhalb, Esc oder Schließen legen zurück (`InventoryOutsideClick`).
- Itemlevel aus der Dropquelle (Fen 1, Ossuary 5, Kiln 10, Barrens 15; Elite +1, Boss +2), Roll-Brackets
  pro Itemlevel (Bracket 4 ab 15 mit ×1,75), Uniques an der Bracket-Obergrenze. Zonen-Uniques
  **Shardback Aegis** (Rüstung) und **Glasswright Prism** (Helm) nur aus Bracket-4-Quellen (50 % der
  Rüstungs-/Helm-Uniques dort) und garantiert beim ersten Glasswright-Kill.
  Krit-Wertung (5 % Basis, Cap 75 %, 2× Schaden) und Flächen-Skalierung `r·sqrt(1+inc/100)` für
  Trefferprüfung und VFX gleichermaßen.
- Klassengebundene Waffen, Drops zu 70 % passend zur Klasse des Finders. Build-Uniques
  `lancer-ward` (Cleave unterbricht Lancer-Sturm, Zerschmettern ×2), `wick-of-the-halo` (Wisps priorisieren
  Halo-Ziele), seit class-kits-parity je Klasse eine Combo-Waffe: `moorvogt-anchor` (Moorhaken zieht
  verschlammte Nachbarn mit, Moorsturm betäubt Verschlammte 1 s) und `smugglers-fuse` (Fass im Rauch zündet
  sofort, +50 % Radius, 2 Giftstapel); Build-Anteil je Klasse 50/50 zwischen Matrix- und Combo-Waffe.
  Matrix-Uniques auf Combos ausgerichtet: Karrenbollwerk lädt Vergeltung, Erdstoßkrone verschlammt,
  Nachtzahn vergiftet, Schattenschrittweste verkürzt die Schattenrolle (0,5 s/Treffer), Scharfer Takt
  verlängert Hinterhalt auf 4 s. Laterne-Uniques geprüft, unverändert (Docht = Combo-Waffe, Gnadentuch/Reif
  der Frühe verstärken die Heilungen). Dazu „Lantern of the Hold“.
- Beute aufheben (sloplike-loot-click-filter, 2026-11-28): Überlaufen hebt keine Items mehr auf (Truhen öffnen
  weiter beim Betreten). Linksklick auf das Bodensymbol oder das Namensschild (`LootClick.DropAt`,
  `DiabloLootLabels.PlateAt`) hebt in Reichweite sofort auf, sonst läuft der Held hin (`DiabloClickController.OrderPickup`).
  Einstellungen (`DiabloSettings`, PlayerPrefs): Schilder immer an (Standard, sonst Alt), Beutefilter „Alles / Nur
  Unique“ (ausgefilterte Items ohne Schild, per Symbol weiter klickbar), „Nur mit Taste looten“ (Standard aus) mit
  frei belegbarer Taste (Standard Alt, `LootKeyBindButton`). Keine Goldhaufen mehr: `GoldDrop.AwardKillGold`
  schreibt Kill-Gold samt Gold Find direkt dem Töter gut (Fallback nächster Held, Koop über `GrantPickupGold`).
- Taschenerweiterung (sloplike-bag-quest-upgrades, 2026-11-28): Nebenquests n1, n9 (Akt I), n4 (Akt II) und n6
  (Akt III) tragen `bagUpgrade` und geben je +20 Plätze (`Inventory.Slots` 20..100, wächst nur,
  `StoryDirector.SyncBagSlots` mit Toast). Save v17 speichert `bagSlots` (v16 → 20), der Koop-Snapshot
  `NetworkItemOwnership.State.bagSlots` trägt sie mit. Inventar-Raster 10×10, nicht verdiente Plätze `BagLocked`.
  Linksklick auf Taschenzellen legt nicht mehr an (Cursor-Item), Anlegen per Rechtsklick, Aktion oder Platzklick.
- Sammelverkauf (sloplike-vendor-sell-all, 2026-11-28): Händlerfenster-Zeile „Alle Rares verkaufen“ mit
  Bestätigung (Anzahl + Goldsumme), verkauft alle Rares (und Alt-Magic) der Tasche zum Einzelpreis
  (`VendorStock.SellAllRares`); Uniques, Verbrauchsgüter, Ausrüstung und Truhe bleiben. Koop über
  `ItemAction.SellRares` (Host prüft Händlerreichweite, kein Doppelverkauf).
- Gold (`Wallet`, `GoldDrop`), Vendor im Lantern Hold (`VendorStock`, Verkauf 25 %),
  Truhe `StashChest` mit 40 Plätzen, Schmiede `SmithStation` (Verwerten 1/3 Material, Umschmieden
  3 Material + 50 Gold, ein Affix-Slot pro Gegenstand dauerhaft, Uniques ausgenommen).

- Hold-Figuren (sloplike-town-npc-identity, 2026-11-28): eigene KayKit-Körper und Tönung je NPC
  (`NpcAppearance`: Ilsabe Rogue_Hooded/Pflaume, Ottilie Mage/Moos, Merle Rogue/Asche, Jorin Barbarian/Ruß,
  `NpcLook` per MaterialPropertyBlock). Jorin steht als Figur `SmithFigure_jorin` hinter dem Amboss (Amboss bleibt
  Klickziel). `NpcFacing`: in 6 m dreht sich jede Figur zum nächsten Helden, sonst zurück in die Ruhepose.

### Zonen, Akt und Wiederspielbarkeit

- Akt-Kette `ActProgress`: Abbot-Kill öffnet den Kiln, Kilnmother-Kill setzt „Akt I abgeschlossen“
  und öffnet die Glass Barrens (`ActProgress.Barrens = 4`, Tor südlich des Kuppelrings), der
  Glasswright-Kill setzt `ZoneBossDefeated`. Keine Aufträge für Zone 4.
- Akt-Bosse erscheinen erst nach allen übrigen Quests ihres Akts (`ActBossGate`, sloplike-act-boss-gating):
  Kilnmother (Akt I, H4) nach h1–h3/h14–h16/n1–n3/n8–n11, Glasswright (Akt II, H8) nach h6/h7/h18/n4/n5/n12–n15,
  Thewes (Akt III, H12) nach h10/h11/n6/n7. Pflichtmenge aus dem Katalog (ohne Boss-Quest und Quests hinter ihr).
  Bis dahin ist das Szenenobjekt inaktiv. Beim Freischalten erscheint der Boss genau einmal pro Lauf und spielt die
  Spawn-Cutscene (Fernschnitt zur Arena im Spielwinkel, jede Phase-1-Fähigkeit als harmloser Cast, keine
  Fähigkeits-Untertitel, nur Namensbanner, zurück zum Helden). Story-Flag `bossspawn.<akt>` verhindert die
  Wiederholung nach dem Laden (kein Save-Feld, v16 bleibt). Besiegte Akte werden nie wieder gesperrt. Koop: der
  Queststand des Hosts entscheidet (`NotifyActBossesClientRpc` mit jeder Story-Übertragung). Der Arena-Trigger
  gilt nur noch für den Hollow Abbot. "StoryDirector.MaybeSpawnThewesAtH11" (akt3-finale S3c) ist entfallen.
- Beim Arena-Eintritt des Abts spielt `Resources/Cutscene_BossIntro` zwei Cinemachine-Shots,
  KayKits Idle-Animation und die deutsche Zeile `dlg.h2.offer.2`. Das Endsignal gibt die
  Steuerung frei. Der Director übernimmt im Batchmode und mit `-director-only` beide Einstellungen.
- Im Play Mode öffnet **Sloplike → Trailers → Preview Ossuary** den dreisekündigen Blender-Trailer.
  **Record three seconds of Game view** zeichnet den aktuellen Game View als WebM unter „Recordings/“ auf.
  Für einen neuen Trailer aus dem Zonen-Blockout im Repo-Root `blender -b -P scripts/render-ossuary-trailer.py`
  ausführen. Der Encoder wird über `FFMPEG` oder den Suchpfad gefunden.
- Weltränder: jede Zone ist ummauert. Der Fen hat die `MoorEdge_*`-Erdwälle, Ossuary, Kiln und Barrens je vier
  `ZoneEdge_<Zone>_<Seite>`-Mauern (1,6 m, `ZoneEdgeBuilder`, Zonen-Texturen). Die begehbaren Rechtecke stehen
  in `Zones/WorldBounds` (SSOT für Builder, Begleiter-Clamp und `WorldEdgeTests`).
- `ZoneGate`/`ZoneTravel`, Wegpunkt-Schreine in allen Zonen inkl. „Glass Barrens“ (`KilnLayout.Shrines`,
  Index 3 bleibt Kiln) (`DiabloWaypointUI`).
- `LayoutSeeder`: je 3 Varianten für Fen-Gruppen, Elites, Props, Kiln- und Barrens-Anker, Seed aus `-seed N`
  oder Run-Seed. Koop-Peers bleiben auf Variante 0.
- Kindled (`DifficultyProfile`): HP/Schaden ×1,8, Affix-Tier 2, Unique ×2, Gold ×1,5, freigeschaltet
  beim Thewes-Kill (Akt III, seit `sloplike-team-autoplay` K1, vorher Abbot). Einmaliger Kindled-Finale-Anspruch auf eine klassenkompatible Rare-Waffe.
- Optionale Systeme: Auftragsbrett (Jagd + Bergung, einmal pro Run abholbar), Risiko-Schrein im Fen
  (Heilung oder Elite +25 % HP mit garantiertem Rare).

### Gruppe und Koop

- Solo-KI (`Party/PartyCompanion`, `PartyRoster`) füllt fehlende Rollen auf drei auf, folgt, kämpft,
  heilt. Begleiter laufen in Formation hinter dem Anführer (Slots links/rechts/hinten, Aufholen ×1,6 ab 4 m),
  brechen Kämpfe ab 8 m Abstand zum Anführer ab, bleiben auf dem Zonenboden (`WorldBounds.Clamp`) und reisen
  bei jedem `ZoneTravel.TeleportHero` des Anführers mit (`PartyRoster.PortWithLeader`). Koop-Spieler ersetzen die KI ihrer Rolle 1:1 (max. drei Rollen).
- Dreiergruppe (coop-trio, 2026-11-23): Host + zwei Clients spielen Akt I und die Glass Barrens
  komplett durch (`COOP_CLIENTS=2 bash scripts/run-coop-pair.sh`, Host wartet per `-coop-peers 3`).
  Clients buchen die Boss-Kills des Hosts in ihren eigenen Akt-Stand und Save (Abbot → Kiln,
  Kilnmother → Akt I + Barrens, Glasswright, Thewes → Kindled). Gruppen-Tore verlangen wie solo 0,6 s Verweilzeit und
  senden nach einem Broadcast 2 s lang nicht erneut. Helden blockieren sich nicht gegenseitig
  (`DiabloNetworkPlayer.IgnoreAllyCollisions`). Mitspieler-HP folgen dem Besitzer
  (`DiabloNetworkPlayer.hpState` → `PlayerHealth.SetMirrored`), Heiler sehen verletzte Mitspieler auf
  jedem Prozess. Beleg `docs/coop-run-log.md`.
- NGO-Host-Modell: `-host [-port N]`, `-join ip[:port]`, `-host-relay`, `-join-code` (UGS Multiplayer
  Services 2.5.0, Relay), `JoinPanel` (F7). Host-autoritative Treffer (`Net/HitValidator`),
  Gegner-HP/Phasen/Summons repliziert, Gruppenreise über Tore (`ZoneTravelRelay`), Gold/Vendor/Loot
  per validiertem ServerRpc (`Net/TradeValidator`), Gegenstandsbesitz host-autoritativ mit
  vollständigem Item-Snapshot. Jeder Client speichert seinen eigenen Charakter, Join meldet Level und
  Gear (`SanitizeJoinReport`).
- Broadcasts laufen über das Player-Objekt: dynamisch gespawnte Relay-Objekte replizieren nicht.
- Dedizierter Server (sloplike-dedicated-server, 2026-11-23): `-server` startet NGO ohne eigenen Helden
  (`Net/DedicatedServer`, `DedicatedServerHost`): Solo-Held abgestellt, Leader = lebender Spieler mit kleinster
  ClientId (Gruppenreise), Broadcasts über ein beliebiges Spielerobjekt, kein Speichern, keine KI-Begleiter,
  60-fps-Deckel, Exit 0 nach 20 s Leere (Neustart = frischer Run). `-server-relay` veröffentlicht über Relay +
  Lobby (`Net/ServerDirectory`, Lobby „Sloplike Server“ mit Join-Code, Heartbeat 15 s), Clients treten per
  „Join Server“ (Startbildschirm, F7-Panel) oder `-join-server` ohne Code bei, Fehlschlag spielt solo weiter.
  `-server-name` trennt Testläufe. Betrieb: Pod `workspace/sloplike-server` im devmesh (dotfiles
  `apps/sloplike-server/k8s`, Flux `ks-sloplike-server` in Bachelorprojekt), Image per
  `scripts/publish-server-image.sh`, Ablauf in `docs/runbook.md`. Paketlimit 1200 Byte (`CompactPacketDriver`):
  die WireGuard-MTU 1420 des Clusters verwarf volle UTP-Pakete. Server-Build = Server-Subtarget ohne Shader,
  Laufzeit-Material-Code muss `Shader.Find` = null tolerieren. Belege: `docs/coop-run-log.md` (s1-1 bis s4-prod-1).
- Dedizierter Server (sloplike-dedicated-server, 2026-11-23): `-server` startet NGO ohne eigenen Helden
  (`Net/DedicatedServer`, `DedicatedServerHost`): Solo-Held abgestellt, Leader = lebender Spieler mit kleinster
  ClientId (Gruppenreise), Broadcasts über ein beliebiges Spielerobjekt, kein Speichern, keine KI-Begleiter,
  60-fps-Deckel, Exit 0 nach 20 s Leere (Neustart = frischer Run). `-server-relay` veröffentlicht über Relay +
  Lobby (`Net/ServerDirectory`, Lobby „Sloplike Server“ mit Join-Code, Heartbeat 15 s), Clients treten per
  „Join Server“ (Startbildschirm, F7-Panel) oder `-join-server` ohne Code bei, Fehlschlag spielt solo weiter.
  `-server-name` trennt Testläufe. Betrieb: Pod `workspace/sloplike-server` im devmesh (dotfiles
  `apps/sloplike-server/k8s`, Flux `ks-sloplike-server` in Bachelorprojekt), Image per
  `scripts/publish-server-image.sh`, Ablauf in `docs/runbook.md`. Paketlimit 1200 Byte (`CompactPacketDriver`):
  die WireGuard-MTU 1420 des Clusters verwarf volle UTP-Pakete. Server-Build = Server-Subtarget ohne Shader,
  Laufzeit-Material-Code muss `Shader.Find` = null tolerieren. Belege: `docs/coop-run-log.md` (s1-1 bis s4-prod-1).
- Teamkampagne auf dem dedizierten Server (sloplike-team-autoplay, 2026-11-27): Der Server ist Story-Autorität
  (`StoryDirector.ServerTick`: Refresh, Moortor, Akt-Boss-Gate, Broadcast bei Änderung), Clients leiten Funde und
  Zonenbetreten weiter (`SubmitStoryEventServerRpc`) und wenden keinen Story-Catch-up selbst an
  (`StoryDirector.CatchUpHere`). Clients verstecken Akt-Bosse erst nach deren Netz-Spawn (`ActBossGate.MayHide`,
  NGO findet inaktive In-Scene-Objekte nicht). Weist der Server einen Treffer wegen Reichweite ab, setzt er die
  Gegnerkopie des Absenders auf die Server-Position (`SnapEnemyClientRpc`). Der erste Join bestimmt die
  Schwierigkeit des Servers, lebende Gegner werden umgerechnet (`DedicatedServer.AdoptPartyDifficulty`). Kindled
  schaltet beim Thewes-Kill frei, für jeden Client in der Party (`BroadcastFinalBossKill`). Ein neuer Lauf auf
  anderer Schwierigkeit startet die Kampagne neu und behält den Helden (`RunProfile.StartCampaign`).

### Konten, Namen und Cloud-Held (sloplike-accounts, 2026-11-23)

- Identität `Net/PlayerAccount`: UGS-Anmeldung mit Auth-Profil statt Cache-Löschen (normal `main` oder `-profile`,
  Automation/Server Wegwerf-Profil `auto<pid>`). Gäste behalten ihre anonyme Identität. `RelayJoin.EnsureUgsAsync`
  delegiert hierher.
- Namen: UGS Player Names, `PlayerNames.Sanitize` (3–16 Zeichen, Leerzeichen → `_`, `#1234` intern),
  `-player-name` für Läufe. `DiabloNetworkPlayer.playerName` (Server bereinigt, Fallback `Wanderer_<id>`),
  `Net/HeroNameplates` über allen Netz-Helden (eigener gold, tote gedimmt), Beitritts-/Abgangszeilen. Startbildschirm
  „Playing as <Name>“ öffnet `Menu/AccountPanel`.
- Konto: Benutzername + Passwort (Provider im UGS-Projekt aktiv), `SignUpAsync` hängt an einen Gast an (Spieler-ID
  bleibt), `SignInAsync`, `SignOutAsync` (weiter als neuer Gast), Regeln und Fehlertexte in `AccountRules`.
- Cloud-Held `Save/CloudHeroSync`: nur angemeldete Konten (nie Gäste, Automation, Server), Cloud-Save-Schlüssel `hero`
  mit Hülle `{v, savedTicks, owner, save}`, Side-Car `<save>.meta.json`, Upload 2 s nach jedem lokalen Schreiben,
  Abgleich bei jedem Kontowechsel über `CloudHeroResolver` (Upload/Download/Ask/StartFresh), Dialog „WHICH HERO?“,
  ersetzte Helden als `.bak`. Quit-Autosave lädt erst beim nächsten Anmelden hoch.
- Live-Probe `scripts/account-smoke.sh` (Wegwerf-Konto, wird gelöscht), Betrieb im Runbook „Konten, Namen und
  Cloud-Held“. Nicht-Ziele: Server-Validierung des Cloud-Helden, Passwort-Reset, Freunde, Steam, Konto-Löschung im Spiel.

### Präsentation

- Welt-Oberflächen (2026-11-23): 16 kachelbare Textursätze aus `docs/world-art/build_zone_textures.py`
  (numpy, Seeds fest) unter `Art/Zones/Textures` (Albedo mit Smoothness im Alpha, Höhe → Normal-Map beim
  Import, Kiln-Basalt mit Emissions-Adern). `ZoneSurfaceBuilder.Apply` gibt Fen-Boden, Ossuary-Boden/-Pfeiler/
  -Sarkophage/-Deckung, Kiln-Boden/-Kuppeln/-Schlacke, Barrens-Sand/-Dünen/-Spitzen, Schmiede, Auftragsbrett und
  Wegpunkt-Schreine per Namensregel ein Material und Welt-UVs (Box-Projektion, Meter pro Kachel). Die
  Blender-Props bekommen Box-UVs beim Import (`WorldPropUvPostprocessor`) und für Stein, Rinde, Holz, Moos,
  Knochen, Eisen, Tuch die Zonen-Materialien. Spielmechanisch lesbare Flächen (Tore, Glasnarbe, Glaspfeiler,
  Risiko-Schrein, Emissions-Marker) bleiben einfarbig. Kiln-Adern bewusst gedimmt, damit Telegraphen dominieren.
- Zonen-Licht per URP-Volumes (`Settings/Volumes/*`, globaler `ZoneGradeVolume` in der Szene, `ZoneAtmosphere` mit Split-Toning je Zone; seit 2026-12-12 tatsächlich gerendert, siehe Look-Scorecard), Musik pro Zone + Boss
  (`MusicDirector`, Crossfade; 10 eigene 16-s-Kreispuffer-Melodiethemen inkl. `KilnLoop`, `CrucibleLoop`, Menü-Thema
  ab Startbildschirm, Boss-Thema ab Phase 2 bzw. Glasswright und Jensen, gebacken unter `AddressableAssets/Music`),
  Mix über `SloplikeMixer` mit Voice-Ducking und Zonen-Ambience-Betten (siehe Audio-Mix), 35 warme Audio-Cues (`DiabloAudio`,
  3-Varianten-Pools ohne Direktwiederholung für `Swing`/`Hit`/`Footstep`, materialabhängiges
  `PlayHitFor` über 5 Oberflächen, zonenbodenabhängige Schritte, Synth als Fallback,
  `docs/audio/manifest.json`; Vertrag `scripts/check-audio-manifest.py` = Probe `G-DIABLO07`),
  gepoolte VFX (`PresentationVfx`).
- Menüs (Ordner `sandbox/Assets/Scripts/Menu`): genau ein Startbildschirm `ClassSelectUI` (Startbild, drei Klassenkarten aus
  Rolle/Starter/Skillzahl, Continue mit Spielstand-Info über `SaveService.TryPeek`, Co-op, Settings,
  Quit, 0,45-s-Ausblenden). Das Legacy-`MainMenu` weicht im Spiel (`ClassSelectOwnsStart`).
  Neuer Held fragt nach („BEGIN ANEW?“), wenn ein gespeicherter oder aktueller Held ersetzt würde;
  mitten in der Sitzung (solo) per Szenen-Reload mit frischem `RunProfile`. „New run“ in den Settings
  setzt den Helden nach dem Reload fort (`SaveService.ContinueAfterReload`).
  Beide Reloads laufen über `SceneReload` (persistenten `NetworkManager` erst abbauen, danach
  Pausemenü/Layout/Party/JoinPanel neu booten). Klassenkarten und Erstellung zeigen den Helden als
  Ganzkörper-Figur (`HeroPreviewView`, Hochformat, Framing aus Bounds); Haar sitzt außerhalb des Kopfs,
  der eingebaute Ritterhelm ist aus. Sichtprüfung: Shotcheck `-charselect-shots`.
  `PauseMenuUI` (Esc) friert solo die Zeit ein (Hit-Stop-sicher, Koop nie). Offen-Status über
  `ClassSelectUI.AnyOpen`/`PauseMenuUI.AnyOpen`, kein Szenen-Scan.
- UI-Bausteine `DiabloUIFactory` (9-Slice-Chrome aus `DiabloMenuArt`): `SetLayout` setzt auch die
  Rect-Größe, weil die Panels mit `childControlHeight = false` stapeln; Item-Karten per `FitToBox`.
  Sprites aus Blender (`docs/menu-art/build_menu_pack.py`, `build_icons*.py`): Portraits aller drei
  Klassen, Icons für alle 20 Skills, Startbild 1920×1080. Spielernamen über `LootDrop.PrettyName`.
- HUD (`sloplike-hud-redesign`, 2026-11-28, Vorlage Canvas-Artboard „HUD im Spiel“): unterer Block aus
  Lebenskugel 176 px (Zahl in Cinzel, Schild-Chip darüber), Skillplatte 604 px (6 Slots à 72 px mit Taste,
  Name, radialem Cooldown-Sweep, Heilflasche als 7. Zelle, EP-Leiste mit „Stufe N“ und „x / y EP“) und
  Gold-/Menüspalte (Goldkarte, Tasten I/C/M/Esc als echte Buttons); Geometrie in `HudLayout`, Bausteine in
  `HudChrome`. Oben: Zielbalken mit Tier-Plakette und Prozent, runde Minimap mit Zonenname, Fuhrbuch-Panel
  darunter (Text bleibt `StoryCanvas/StoryTracker`), Gruppenrahmen oben links (`PartyFramesHud`, 10 Hz;
  Netzhelden über `hpState` und neue `heroLevel`-NetworkVariable, Solo-Begleiter direkt). Fonts unter
  `Resources/Fonts`: Cinzel Bold (`DiabloUIFactory.DisplayFont`) und „Sloplike Sans“ (Alegreya Sans mit
  verbreitertem Leerzeichen, `BodyFont`, `MODIFIED-AlegreyaSans.txt`). Belege `HudThemeTests`,
  `HudLayoutPlayTests`, `PartyFramesPlayTests`, Windows-Shots `hud_*` und `docs/hud-redesign/`.
  Todesschleier („YOU HAVE FALLEN“, rein präsentativ) unverändert. Charakterblatt mit Varianten-Umschalter (solo im Lantern Hold),
  Waypoint-Fenster mit gesperrten Schreinen („not attuned“/„sealed“), „Press On“ nach dem Abbot.
  Zielbalken mit Anzeigenamen (`DiabloTargetBar.DisplayName`, Tier-Farbe), Bossbalken mit Phase
  (Boss/ActBoss im Umkreis 24 m), Alt zeigt Loot-Namen am Boden (`DiabloLootLabels`, `LootDrop.Live`).
- Einstellungen `DiabloSettings` (PlayerPrefs). Boot fasst Anzeige nur ohne Automation/`-screen-*`
  an und die Auflösung nur, wenn der Spieler eine gespeichert hat (sonst Gate-Regression ~2,7×).
  Laufzeit-UIs nutzen den HD-Scaler (1920×1080, match 0,5, `DiabloHdTests`).
- Leere Ausrüstungsslots: serialisierte Leerstellen sind leere `ItemInstance`s, `Equipment.IsBlank`/
  `NormalizeEmptySlots` macht sie zu `null`.

### Spielstand

`SaveService` schreibt "sloplike-save.json" (für Konten zusätzlich Cloud Save, siehe oben) (tmp+rename, Autosave bei Level-Up, Zonenwechsel,
Vendor-Schluss, Quit). `SaveGame.CurrentVersion = 12` (v11: `actTwoBossDefeated`, Migration öffnet die
Barrens für Kilnmother-Bezwinger; v12: Magic-Items werden Rare), Migrationskette v1 → … → v12 in
`SaveMigrations` mit Backup `*.vN.bak`. Neuere Versionen werden nicht geladen und bleiben unberührt.
Neue Felder additiv anhängen, eine Migration schreiben und `SaveMigrationTests` auf `CurrentVersion`
prüfen lassen.
Laden: Solo und Host laden nur über „Continue“ auf dem Startbildschirm; beim Netzwerk-Spawn lädt nur
ein beitretender Client seinen Helden (`DiabloNetworkPlayer.ShouldLoadSaveOnSpawn`). `SaveService.TryPeek`
liest für Menüs ohne Nebenwirkung.

## Qualitätsnetz

- Health Goals in dotfiles "scripts/health_probes/diablo_unity.py" (Goal `diablo-unity-health-goals`):
  `G-DIABLO01` `.meta`-Vollständigkeit, `G-DIABLO02` Szenen-/Asset-/Skript-Vertrag, `G-DIABLO03`
  neueste Testergebnisse, `G-DIABLO04` Runner- und Editor-Dienst, `G-DIABLO05` Windows-Stage-Parität,
  `G-DIABLO06` neuester Autoplay. Neue Prefabs, Skripte oder Pflichtphasen ziehen den Vertrag in
  dotfiles im selben Durchlauf nach.
  SSOT-Inventar aller Unity-Health-Verträge (Observer vs. Gates, `R1–R7`-Abgrenzung,
  Collector→`/unity`-Pfad): `dotfiles:apps/agent-board/docs/unity-health-inventory.md`.
  Diese Datei bleibt die Spiel-Ist-Stand-Quelle; die Vertragstabelle lebt nur dort.
- Autoplay: `SessionAutoplay` (`-autoplay`, `-autoplay-god`, `-seed`, `-difficulty`, `-class`) schreibt
  "autoplay-result.json" mit den Phasen `town, zone1, gate, zone2, boss, zone3, actboss, zone4, boss3,
  complete, boss4` (Koop-Client siehe Koop-Paarlauf). Solo und Koop-Host spielen alle Story-Quests
  (Quest-Modus immer an, `-autoplay-no-quests` entfällt seit sloplike-act-boss-gating): vor jedem Akt-Boss
  spielt `QuestsUntilBoss` Questrunden, bis die Pflichtmenge des Akts erledigt ist, wartet Spawn und Cutscene ab;
  `boss4` ist der Thewes-Kill. Das Ergebnisfeld `actBossKills` (`akt:boss:offen`, `-` = nichts offen) muss für alle
  drei Akte `-` zeigen, sonst Exit 1 (`ActBossesFellLast`). `QuestRound` spricht NPCs an (Angebote,
  Gesprächsziele, Abgaben über `StoryDirector.BookTalk`), läuft gewollte Funde ab, jagt gewollte Kill-Ziele
  und reist per Wegschrein zwischen Siedlung und Zonen. Pflichtphase `quests` nur im Quest-Modus: alle
  Katalog-Quests `Done`, keine per Catch-up (`AutoplayQuestLedger`; Felder `questsDone`, `questsOpen`,
  `questsCaughtUp`). Bewegung über `AutoplayMover` (Grid-A* `GridAStar` mit Kapsel-Probe gegen statische
  Collider, Stall-Replan, letzter Ausweg Warp auf eine geprüfte freie Zelle; Zähler `navPlans`, `navWarps`).
  Code unter `sandbox/Assets/Scripts/Autoplay/`.
  `scripts/run-autoplay.sh` (Build → Lauf → `fps-gate.py --min-fps 30` nur als Hinweis, `AUTOPLAY_FPS_STRICT=1` macht es wieder blockierend). Auf Abruf
  per Job `autoplay` in `.github/workflows/unity-tests.yml` (`gh workflow run unity-tests.yml -f autoplay=true`,
  Runner `unity-licensed`, Xvfb ohne Desktopfenster, kein Zeitplan seit 2026-11-25) als Teamlauf
  `scripts/run-team-autoplay.sh`: dedizierter Server + fenwalker-Lead (god, volle Route) + lanternbearer/rogue
  (sterblich), Sitzung Normal bis Thewes, dann Kindled aus denselben Saves (`team-verdict.json`, `docs/ci-runner.md`).
  Solo-Lauf nur noch lokal. 4×-Welt-Beleg 2026-11-28: `-seed 0` Exit 0 bis `complete` + `boss4`, 34/34 Quests ohne Catch-up, `actBossKills` je Akt `-` (126 navPlans/4 navWarps). Koop-Paarlauf `scripts/run-coop-pair.sh` (`COOP_RELAY=1` für Relay, `COOP_CLIENTS=2` für die
  Dreiergruppe, `COOP_CLIENT_GOD=0` für sterbliche Clients). Koop-Client-Phasen: `town, zone1, zone2,
  boss, zone3, actboss, zone4, boss3` (je Zone Treffer oder Angriffs-Casts, je Boss die gebuchte Kill-Meldung).
- Installer: `scripts/build-installer.sh` (Inno Setup 6 per winget, `scripts/installer/sloplike.iss`) packt
  den Windows-Build in `Sloplike-Setup-<version>-<commit>.exe` (Installation pro Benutzer nach
  `%LOCALAPPDATA%\Programs\Sloplike`, Startmenü, optional Desktop, Deinstaller; Spielstände bleiben).
  `INSTALLER_DEST` kopiert das Setup in einen Windows-Ordner.
- Windows: `scripts/stage-windows.sh` nach `Games\sloplike`, Sichtprüfung `scripts/shotcheck-windows.sh`
  (`--autoplay`). Shotcheck/Autoplay schreiben "automation-save.json", nie den Spieler-Save. Für
  WIP-Builds `STAGE_DEST=…/Games/sloplike-wip`, `SHOTCHECK_GAME` gleich. 60 FPS @1080p belegt (schlechtestes Fenster 131,5 fps über die volle Route bis zum Glasswright, 2026-11-22). Performance gilt nur auf Windows mit GPU (`shotcheck-windows.sh --autoplay`, 60 FPS @1080p); das Linux-FPS-Gate (WSLg/Mesa d3d12) ist seit 2026-11-22 nur ein Hinweis.
- CI: `.github/workflows/unity-tests.yml` (inkl. Autoplay auf Abruf), `.github/workflows/unity-scene-captures.yml` (GPU-Runner).
- Bekannte Grenze: Solo-Autoplay ohne `-seed` mit einem Save-Seed außerhalb 0–2 kann in einer
  seltenen Fen-Variante hängen. Der Nightly deckt nur Seeds 0–2 ab.

## Arbeitsweise für neue Goals

1. Lage prüfen: `git -C ~/unity-sandbox fetch && git -C ~/unity-sandbox status --short`. Fremde
   Worktrees mit `git -C ~/unity-sandbox worktree list` und `python3 ~/scripts/agent-workspace.py lock list`
   prüfen. Kollisionen über disjunkte `target_files` je Stufe vermeiden.
2. Goal anlegen (`GOAL.md` mit Objective, Erfolgskriterien, Nicht-Zielen und `health_goals`,
   `PROGRESS.md` mit genau einer `Prozent:`-Zeile), Plan unter `.agents/plans/<slug>/tasks.md` mit Stufen.
3. Pro Stufe ein Worktree: `python3 ~/scripts/agent-workspace.py create --repo unity-sandbox feature/<slug>-sN`,
   im Worktree-Root `lock claim task <slug>-sN`.
4. Verify je Stufe vor dem Commit, im Worktree-Root:
   - `bash scripts/run-unity-tests.sh` (Exit 3 = anderer Lauf hält den Unity-Lock, warten).
     Beim Iterieren `PLATFORMS=EditMode TEST_FILTER=<Klasse> bash scripts/run-unity-tests.sh`.
   - `SandboxBuilder.VerifyDiabloZone` und `KayKitAssets.Verify` (`repo.yaml:verify`).
   - `python3 scripts/check-meta.py`.
   - Bei Gameplay-Änderungen `bash scripts/run-autoplay.sh <out> -seed 0` (Exit 0, alle Phasen); Performance-Nachweis über den Windows-Shotcheck.
   - Bei dotfiles-Anteilen eigener dotfiles-Worktree, `python3 scripts/agent-workspace.py check`,
     `python3 -m pytest scripts/test_diablo_unity_health.py -q`, danach landen.
5. Doku im selben Commit: `PROGRESS.md` mit Belegen, `docs/dev-journal.md`, bei Mechanik-Entscheiden
   `docs/mechanics-questions.md` und `docs/decision-log.md`.
6. Commit (Conventional Commits), dann `python3 ~/scripts/agent-workspace.py land`.
7. Bei 100 %: Stand hier einarbeiten, Goal und Plan entfernen.

Bekannte Fallen: `Camera.main` und `GameObject.Find` pro Frame kosten messbar FPS (cachen, Klick-Gate
zuerst). `Diablo.IsSolo` zählt den Server nicht mit. Library nie bei laufendem
`unity-sandbox-editor.service` kopieren. Synth-Audio und Ambience sind in Testläufen stumm geschaltet.

## Modellgestaltung

Die 53 verwendeten importierten Modelle haben überarbeitete Geometrien oder Oberflächen. Die Ausrüstung verwendet profilierte Platten und Beschläge sowie materialspezifischen Glanz. Die 15 Story-Fundarten erhalten beim Spielstart eigene Meshes auf ihren bestehenden Triggerobjekten. [Modellvergleich und Bildtafeln](../../docs/world-art/model-realism/README.md).

NormaloBoy und NormaloGirl tragen einen nach unten verjüngten Hoodie und eine Einkaufstasche mit Henkeln und schräg sitzendem Grafikkarton. NormaloGirl hat einen seitlich auslaufenden Zopf. Emberbrand Blade besitzt eine breitere Spitze mit Hitzeschild, Lantern of the Hold einen offenen Bügel und ausgestellte Käfigstreben. Die [Vergleichstafel](../../docs/sloplike/heldensilhouetten/vergleich.webp) zeigt Ausschnitte aus der DiabloZone mit identischer Spielkamera und Ausrichtung je Bildpaar.

## Belege und Doku

- Design: `docs/one-page-gdd.md`, `docs/mechanics-questions.md` (Q1–Q10), `docs/decision-log.md`,
  `docs/dev-journal.md`, `docs/playtest-protocol.md`, `docs/fair-fights-playtest.md`.
- Laufprotokolle: `docs/session-loop-run-log.md`, `docs/replayability-run-log.md`, `docs/second-class-run-log.md`,
  `docs/act-one-run-log.md`, `docs/act-two-run-log.md`, `docs/coop-run-log.md`, `docs/presentation-run-log.md`,
  `docs/story-run-log.md` (alle unter `docs/`). Story-SSOT: `docs/story-bible.md`.
- Betrieb: `docs/runbook.md`, `docs/ci-runner.md`, `docs/mcp.md`, `docs/kaykit-assets.md`.

## Konsolidierte Goals

Alle auf 100 % abgeschlossen, Stand oben eingearbeitet.

| Goal | Kern | Abschluss |
|---|---|---|
| `sloplike-model-realism` | 53 importierte Modelle, 45 Ausrüstungsvarianten, 15 Storyfunde mit Bildvergleich | `c2a73e4`, `445a8aa` |
| `unity-diablo-prototype` (dotfiles) | Click-to-Move, Melee, 3 Gegner, Orb-Loot | `4f00920` |
| `unity-diablo-d2-combat-feel` | Treffer-Feel, Gegenangriff, Zielbalken | `ec7d503` |
| `unity-diablo-feel-polish` | Husk-Animation, Leichen, Steering, Hit-Stop | 2026-11-17 |
| `arpg-session-loop` | Identität, Gold/Save, Vendor, Punkte, Ossuary + Abbot, Autoplay | 2026-11-18 |
| `sloplike-loop-guard` | Nightly-Autoplay, `G-DIABLO06`, FPS-Gate | `4149cee` |
| `sloplike-replayability` | Kindled, Layout-Seeds, 14 Affixe, Truhe | `604b879` |
| `sloplike-second-class` | Lanternbearer, Klassenwahl, Klassen-Items | `3fc2fbc` |
| `sloplike-act-one` | Cinder Kiln, Kilnmother, Akt-Kette, Wegpunkte | 2026-11-18 |
| `sloplike-zone-contracts` | Jagd- und Bergungsaufträge | `9ad3b4c` |
| `sloplike-smithing` | Verwerten und Umschmieden | `d143229` |
| `sloplike-skill-variants` | Cleave- und Halo-Varianten | `218a3c1` |
| `sloplike-encounter-roles` | Deckung, getrennte Aggro, Prioritätsziele | `d91035a` |
| `sloplike-risk-shrines` | Heilung oder Elite-Kampf am Schrein | `f311561` |
| `sloplike-kindled-finale` | Sektor-Phase und Kindled-Belohnung | `0bdfa7e` |
| `sloplike-build-uniques` | `lancer-ward`, `wick-of-the-halo` | `59e9ad2` |
| `sloplike-melee-rework` (dotfiles) | Kegelschlag, Stoß, Block mit Reflexion | `ffbcc0a` |
| `sloplike-coop-session` | Koop-Parität, Direkt- und Relay-Join | `8f47c17` |
| `sloplike-presentation` | Licht, Audio, VFX, Menü, 60 FPS | `6325e7d` |
| `sloplike-menu-flow-polish` | Ein Startbildschirm, Layout-Fix, Rogue-Art, Pause/Tod/Flow, Boot-Perf-Fix | `722c8cf` |
| `sloplike-act-two-opening` | Akt II: Glass Barrens, Shardback/Augur/Elite, The Glasswright, Bracket 4 + 2 Zonen-Uniques, Save v11, Autoplay bis `boss3` | `c89dc40` |
| `sloplike-dedicated-server` | Server ohne Helden, Relay + Lobby, „Join Server“, devmesh-Pod, Paketlimit 1200 | `ae2222d` |
| `sloplike-accounts` | Auth-Profile, Spielernamen + Namensschilder, Konto mit Benutzer/Passwort, Cloud-Held | `02ece6d` |
| `sloplike-sound-audit-fix` | 35 warme SFX mit Varianten-/Material-Routing, 8 melodische 16-s-Zonenthemen, `G-DIABLO07`, Hörabnahme | `ea59d7b` |
| `sloplike-team-autoplay` | Kindled durch Thewes, CI-Autoplay als Team (Server + fenwalker/lanternbearer/rogue) Normal → Kindled aus Saves, `G-DIABLO06` auf Team-Verdicts | `369186f` |
| `sloplike-vfx-tooling` | O1+Flipbook-VFX-Pipeline (Blender 4.2.9 Meshes + 4×4-Flipbooks, Material Maker 1.8 `.ptex`, 3 URP-Basisshader unter `Assets/Art/SkillVfx/`, `docs/skill-vfx/README.md`) | `547c798` |
| `sloplike-class-ability-vfx` | 22 VFX-Prefabs („sandbox/Assets/AddressableAssets/SkillVfx/“, `ClassAbilityVfxBuilder.cs`, `ClassAbilityVfx.cs`, `AbilityVfxAnim.cs`), alle 18 Klassen-Skills + Varianten + Co-op-Cosmetic-Parität, Bildtafeln „docs/ability-vfx-shots/“ | 2026-11-28 |
| `sloplike-party-team` | Ein Join/Leave-Pfad, Spawn mit Equipment + Level-Mirror, Gear mit Klassenbindung, `MirrorHeroProgress` | 2026-11-19 |
| `sloplike-companion-rendering` | Begleiter als Helden-Klone, `HuskModelLibrary` (nie bare), Gender-Basen, `HeroPreviewView` | 2026-11-24 |
| `sloplike-equipment-art` | 469-Pfad-Inventar, klasseneigene Modelle, 16 Uniques mit Geometrie, 19 Equipment-Shots | 2026-11-24 |
| `sloplike-quest-interaktionen` | 14 Quests + 24 Platzierungen mit Testfall-Inventar, G-QUESTCOVER01 null | 2026-11-24 |
| `sloplike-voice-batch` | Stale-0-Befund, lokales Qwen-TTS-GPU-Fenster, alle 115 Clips vorhanden | 2026-11-24 |
| `sloplike-gear-slots-flask` | 6 Slots, 3D-Modelle, `HealingFlask`, Save v15, 18 Uniques, Pity 40 | 2026-11-25 |
| `sloplike-inventory-stat-breakdown-tooltips` | 21-Parameter- + Skill-Aufschlüsselung, Item-Rollspannen, 3-Spalten-Inventar, 4 Shots | 2026-11-27 |
| `diablo-ability-showcases` | Boss-Showcases (Intro + Phase-2, schadlos), 10 Loc-Keys, `G-DIABLO07`-Probe erweitert | 2026-11-27 |

## Architekturgraph, 28. November 2026

Der Live-ADR im Projekt home-patrick-unity-sandbox dokumentiert Save v17, die
Inventar- und Koop-Verträge sowie die neuen Assembly-, Build- und Inhaltsgrenzen.
Der Vollindex des geprüften Arbeitsstands deckt alle 451 versionierten C#-Dateien
unter sandbox/Assets ab. 27 Verweise auf geplante, historische, externe oder
generierte Ziele sowie Assembly- und Addressables-Namen wurden geprüft.
Fehlende Verweise und partielle Parsergebnisse liegen bei null. Der Indexer
erkennt das Ereignis CloudHeroSync.Conflict im XML-Kommentar nicht als Ziel.
Die Aktualisierung folgt dem Graph-Abschnitt in `docs/runbook.md`.

Die Python-Testarchitektur mit Zuständigkeiten für Generatoren, Dateiprüfung, Unity-Import und Laufzeit steht in [Python-Testgrenzen](../../docs/python-test-boundaries.md).

Die sechs Werkhallenmodelle für Terminals, Wärmetauscher und Sperren wurden mit Blender überarbeitet und in DiabloZone verglichen. Die [Vorher-Nachher-Aufnahmen](../../docs/sloplike/industrial-art/werkhalle-vergleich.webp) zeigen die drei Familien aus der Spielkamera.
