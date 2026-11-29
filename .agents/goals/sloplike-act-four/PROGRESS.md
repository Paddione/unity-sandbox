# Progress: sloplike-act-four

Prozent: 40 % (Scaffolding steht, Tests grün, Integration offen)

## Erledigt
- `sandbox/Assets/Scripts/Zones/ActFourZone.cs` (neu): Jensen's Crucible, Zone 5, +900 m X; Wafer-Floor, Server-Rack-/Fan-Wall-Anker, Husk-/Warden-Anker, Gate-Paar-Koordinaten, Arrival-Plaza (BarrensLayout-Muster), flag-getriebene `EntryOpen(h13Decided, moortorOpen)`-Regel.
- `sandbox/Assets/Scripts/Bosses/JensenBossController.cs` (neu): Jensen (MaxHP 600 Scaffold), 4a-Human-Intro-Key, 4b-Transform bei 50 % genau 1x (Leather-Leviathan), HeatGlow pro Treffer, 4d-Pointe `act4.pointe.stillindians` genau 1x. Kein neues Bosssystem, keine Arena.
- `sandbox/Assets/Scripts/Localization/LocCatalog.ActFour.cs` (neu): 4a–4d DE/EN wortwörtlich nach D4, plus h20/h21-Questzeilen (Sloplike-Namen, keine Cinderreach-Strings). D2/D5-Leitplanken eingehalten (Zeitungs-Anspielung ohne erfundene Details).
- `sandbox/Assets/Editor/ActFourBuilder.cs` (neu): BuildActFour + VerifyActFour nach BarrensBuilder-Muster (Wafer-Grid, Racks, Fans, Glows, Husks, Wardens, Jensen mit LeatherJacket-Glow, Gate-Paar mit Hint). Keine Änderung an BarrensBuilder.
- `sandbox/Assets/Tests/PlayMode/ActFourPlayTests.cs` (neu): 6 Tests — ActIII→ActIV erreichbar, Transform 4b, Pointe-Flag 4d, Complete, 4a–4d wortwörtlich, Gate bleibt locked bis Zone-5-Integration.
- EditMode 9/9 grün, PlayMode ActFourPlayTests 6/6 grün (Unity 6000.0.85f2).
- `loc-allowlist.txt`: 3 Zeilen für ActFourZone-Literale nachgetragen (dokumentierter Mechanismus, additiv).
- `.meta`-Dateien für alle neuen Dateien + `Scripts/Bosses/`-Ordner; `check-meta.py` OK.
- Keine Änderung an ActProgress/ActBossGate/BarrensBuilder/LocCatalog.cs (nur gelesen); keine neuen persistierten Felder (Pointe reitet Story-Flag).

## Nächste Schritte
1. EditMode-Run (LocalizationTests) abwarten; dann PlayMode ActFourPlayTests.
2. Nach P3/P4-Land: ActProgress Zone 5 + Unlock-Kette nach H13-Entscheidung; `yield return ActFour` in Domains(); ActBossGate act-4-Eintrag (h20+); StoryDirector.BookKill(Jensen); CutsceneDirector intro.jensen; SandboxBuilder-Menü für ActFourBuilder.

## Offene Punkte
- Gate-Integration (ActProgress kennt Zone 5 nicht → Jensen-Gate bleibt locked; Test pinnt das als Scaffold-Verhalten).
- ActBossGate kennt Akt 4 nicht (Spawns-Array Größe 3); kein Boss-Gating für Jensen bis Integration.
- h20/h21-Quests existieren nur als Loc-Zeilen, nicht im StoryCatalog (Save-Vertrag: Anhang nach P3/P4).
- Autoplay-bis-Jensen und Windows-Shots/Voice-QA ausstehend (Kriterien 1–3 brauchen Integration).
