# Goal: sloplike-cyberpunk-voicelines

health_goals: [G-UNITYASSETS01]
plan_refs: [.agents/plans/sloplike-cyberpunk-voicelines/tasks.md]

## Objective
Alle ~260 Story-Dialoge, Barks, Intro-, Musk- und Akt-IV-Zeilen in Sloplike sind in Deutsch und Englisch konsistent zum neuen industriellen Konzern-Cyberpunk- und Meme-Satire-Setting umgeschrieben und vollständig lokal neu vertont. Gesprochenes Audio und angezeigter Text stimmen in allen vier Akten überein.

## Ist-Befunde
- B1 `sandbox/Assets/Scripts/Localization/LocCatalog.Dialog.cs` (290 Zeilen), `LocCatalog.Intro.cs`, `LocCatalog.Musk.cs`, `LocCatalog.ActFour.cs` sowie `StoryBarks.cs` enthalten ~260 vertonte Zeilen (`python3 scripts/check-voice-lines.py`: `voice lines: 260, problems: 0`, 268 `.ogg`-Clips unter `sandbox/Assets`).
- B2 Fast alle Dialoge (H1–H19, N1–N15) stammen inhaltlich noch aus dem mittelalterlichen Alt-Fantasy-Setting (Laternen, Beinhaus, Witwe Rösch, Ofenmutter, Glasmacher); nur sechs Zeilen wurden am 2026-12-01 punktuell auf Musk/Altman gepatcht.
- B3 Lokale Voice-Pipeline steht in `scripts/voice/render_voices.py` (`~/unsloth-boxes/voice-tts/.venv/bin/python`, `qwen_tts`, `docs/audio/voices.json`, `docs/audio/voice-lines.lock.json`) und `scripts/voice/qa_transcribe.py` (CER-Prüfung).

## Entscheidungen
- D1 DE + EN komplett umschreiben und alle geänderten Voicelines lokal über `render_voices.py` neu rendern sowie per `qa_transcribe.py` prüfen (Eigner-Antwort A3, 2026-12-01).
- D2 Voller industrieller Konzern-Cyberpunk + trockene Tech-/Meme-Satire gemäß der in `sloplike-cyberpunk-world-quests` aktualisierten `docs/story-bible.md`; Satire-Leitplanke bleibt verbindlich (Eigner-Antwort A2, 2026-12-01).
- D3 Bestehende Dialog-/Bark-Keys und Sprecher-Slots bleiben stabil, damit Koop-Dialog-Sharing, Cutscenes und Save-Fortschritt unangetastet bleiben.
- D4 Health-Kopplung über bestehendes `G-UNITYASSETS01` (`~/scripts/check-unity-assets.py`).

## Erfolgskriterien
1. Alle Dialoge und Barks (`LocCatalog.Dialog.cs`, `LocCatalog.Intro.cs`, `LocCatalog.Musk.cs`, `LocCatalog.ActFour.cs`, `docs/audio/voices.json`) sind in DE + EN konsistent auf das neue Cyberpunk-/Meme-Glossar umgeschrieben — Nachweis: `python3 scripts/loc_lint.py`, `python3 scripts/check_no_cinderreach.py`, `python3 scripts/check-voice-lines.py` (0 Probleme).
2. Alle geänderten Voice-Clips sind über `scripts/voice/render_voices.py` neu gerendert und in `docs/audio/voice-lines.lock.json` sowie `sandbox/Assets/AddressableAssets/Voice/` aktuell — Nachweis: `python3 scripts/check-voice-lines.py` (`problems: 0`) und `python3 scripts/check-audio-manifest.py`.
3. Voice-QA belegt verständliche Vertonung ohne Ausreißer — Nachweis: `scripts/voice/qa_transcribe.py` Laufprotokoll mit mittlerer CER ≤ 0,05.
4. Alle Repo- und Unity-Prüfungen sind nach der Vertonung grün (inkl. R4-Beleg in `docs/test-runs.jsonl`) — Nachweis: `python3 -m pytest scripts -q`, `python3 scripts/check-meta.py`, `bash scripts/run-unity-tests.sh` (EditMode + PlayMode `failed == 0`, inkl. `StoryVoiceTests`).

## Nicht-Ziele
- Änderungen an Quest-Regeln, Zonen-Geometrie, 3D-Assets oder Save-Format.
- Englische Vertonung (Spiel vertont primär Deutsch wie im Bestand).

## Abhängigkeiten
- Goal `sloplike-cyberpunk-world-quests` (definiert das verbindliche Glossar für Figuren, Zonen, Gegner und Items).
- Lokales TTS-Venv `~/unsloth-boxes/voice-tts/.venv/bin/python` (`qwen_tts`) und GPU/CPU für Clip-Rendering.
