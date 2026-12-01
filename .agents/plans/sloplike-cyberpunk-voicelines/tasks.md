---
goal: sloplike-cyberpunk-voicelines
health_goals: [G-UNITYASSETS01]
branch: feature/sloplike-cyberpunk-voicelines
---

# Plan: sloplike-cyberpunk-voicelines

## Ziel
Alle ~244 Dialog-, Idle- und Bark-Zeilen in `LocCatalog.Dialog.cs` in DE und EN konsistent zum neuen Konzern-Cyberpunk- & Meme-Satire-Glossar (`docs/story-bible.md` aus `sloplike-cyberpunk-world-quests`) umschreiben, über `scripts/voice/render_voices.py` (`qwen_tts`) lokal neu vertonen und per `check-voice-lines.py`, `check-audio-manifest.py`, `qa_transcribe.py` (CER-QA) und Unity-Tests abnehmen.

## Tasks
1. `sandbox/Assets/Scripts/Localization/LocCatalog.Dialog.cs`: Alle 244 Zeilen (H1–H19, N1–N15, Barks, Idle) in DE + EN umschreiben; Zahlen in DE ausgeschrieben, Anrede „ihr/euch“, keine Alt-Fantasy-Reste, alle Keys unverändert.
2. `docs/audio/voices.json`: `role`-Beschreibungen und `pronounce` (falls nötig) auf das neue Glossar aktualisieren (ohne bestehende `ref_text`/`instruct`/`seed` zu kippen, damit nur die geänderten Clips neu gerendert werden und die bereits fertigen Musk/Altman/Maude/Jensen-Clips stabil bleiben).
3. `sandbox/Assets/Tests/EditMode/SpracheTests.cs`: Die Beispiel-Assertions an das neue Glossar anpassen; alle Struktur-, Anrede- und Zahlenregeln bleiben unverändert aktiv.
4. `~/unsloth-boxes/voice-tts/.venv/bin/python scripts/voice/render_voices.py --device cuda:0`: Alle geänderten Voice-Clips neu rendern und `docs/audio/voice-lines.lock.json` aktualisieren.
5. `~/models/voice/stt-server/.venv/bin/python scripts/voice/qa_transcribe.py --json docs/sloplike/voice-qa-cyberpunk-2026-12-01.json`: CER-QA über alle Clips laufen lassen (Ziel: mittlere CER ≤ 0,05, keine Ausreißer > 0,25; falls einzelne Clips ausreißen, gezielt nachbessern und neu rendern).
6. Verifikation: `python3 scripts/check-voice-lines.py`, `python3 scripts/check-audio-manifest.py`, `python3 scripts/check-meta.py`, `python3 -m pytest scripts -q`, `bash scripts/run-unity-tests.sh` (ungefiltert EditMode + PlayMode → `docs/test-runs.jsonl`).
7. `.agents/goals/sloplike-cyberpunk-voicelines/PROGRESS.md` auf `100 %` setzen, `goal-lint.mjs` prüfen, committen und per `agent-workspace.py land` auf `main` landen.
