# Progress: sloplike-intro-cutscene

Prozent: 90 %

## Erledigt
- `sandbox/Assets/Scripts/Story/IntroCutscene.cs` (neu): CutsceneDirector-Erweiterung — 5 Erzähl-Beats (4 Overlords sichern sich mit KI-Geld je ein Reich, Massen an Brainrot-Bildschirmen, Klicker als normale sympathische Leute per D2, Protagonist sieht Wahrheit + schwört 5070 Ti zum Release, D4-Freude: nur 700 €), überspringbar (Space/Esc/Klick), save-resume skippt (`resumedFromSave`, SeenFlag `intro.sloplike.seen`).
- `sandbox/Assets/Scripts/Enemies/BrainrotCreatures.cs` (neu): 3 eigene Tier-Objekt-Mischwesen (Tutenfante Brüllo / Kaffeemöwe Krawallina / Turnschuhtiger Schlappo) mit Fantasienamen + Sing-Sang-Zeilen, Primitive-Composite-Spawns, keine Fremdclips (D1).
- `sandbox/Assets/Scripts/Localization/LocCatalog.Intro.cs` (neu, DE/EN): Erzählung GOAL-Objective + D4 wörtlich, alle Strings Sloplike (kein alter Name). Eigener `IntroText`-Lookup; `LocCatalog.Story.cs` unberührt.
- `art-src/intro/brainrot_*.py` (neu, 3 Builder + `brainrot_common.py`): Blender headless (xvfb) → FBX unter `art-src/intro/out/`, Renders unter `docs/sloplike/`.
- `scripts/voice/voice_lines_intro.py` (neu): 8 Narrator-Zeilen (5 Beats + 3 Sing-Sang); `voice_lines.py` unberührt.
- `sandbox/Assets/Tests/PlayMode/IntroCutscenePlayTests.cs` (neu): neue Kampagne zeigt skipbare Cutscene (+Komplettlauf), Save-Resume skippt, SeenFlag skippt, Kreaturen-Spawns.
- `.meta`-Sidecars für alle 4 neuen .cs per `scripts/check-meta.py` erzeugt.
- Blender: 3× FBX + 3× PNG-Render ok (`art-src/intro/out/`, Kopien `docs/sloplike/`).
- Voice-Render ok: 8/8 Clips (narrator) unter `sandbox/Assets/AddressableAssets/Voice/{intro.beat{1..5},brainrot.*}.ogg`, Lock `docs/audio/voice-lines.lock.json` aktualisiert.
- `qa_transcribe.py --only` intro-keys: clips 8, mean CER 0.038, above 0.25: 0 (clean).
- PlayMode `IntroCutscenePlayTests`: erst 3/5 — `Voice/intro.*` fehlte in Addressables (Clips lagen, Einträge nicht). Fix per sanctioned `AddressablesSetup.Ensure` (batchmode, R7-konform): group `game-content` 410 entries, 8 intro-Keys drin. Re-Run: **5/5 passed, 0 failed** (`artifacts/` Testlog).
- `scripts/check-meta.py`: OK.
- 2026-11-29: Eigner-Freigabe Kriterium 1 („freigabe erteilt“): drei Brainrot-Renders `docs/sloplike/brainrot_*.png` abgenommen.

## Nächste Schritte
- Windows-Shots der Schlüsselszenen nach Merge unter `docs/sloplike/` ablegen, dann Kriterium 4 (Eigner-Abnahme Sichtbar im Spiel) schließen.

## Offene Punkte
- Eigner-Abnahme 2026-11-29 („abnahme erteilt“): Beats, Kreaturen und Vertonung sind abgenommen; ausstehend nur der technische Beleg.
- Kriterium 4: Windows-Shots der Schlüsselszenen nach Merge + Eigner-Abnahme (Kriterium 1 per Freigabe 2026-11-29 geschlossen).
