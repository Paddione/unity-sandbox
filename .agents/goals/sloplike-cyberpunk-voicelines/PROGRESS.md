# Progress: sloplike-cyberpunk-voicelines

Prozent: 100 %

## Erledigt
- 2026-12-02: Kriterium 1 (alle 244 Dialog-, Bark- und Idle-Zeilen in `LocCatalog.Dialog.cs` in DE + EN konsistent zum neuen Konzern-Cyberpunk-Glossar umgeschrieben; `docs/audio/voices.json` Rollen aktualisiert) — Beleg: Commit `659d6a0`, `python3 scripts/check-voice-lines.py` (`voice lines: 260, problems: 0`), `SpracheTests` grün.
- 2026-12-02: Kriterium 2 (alle 230 geänderten Voice-Clips über `scripts/voice/render_voices.py` auf `cuda:0`/`cuda:1` lokal neu gerendert und in `docs/audio/voice-lines.lock.json` sowie `sandbox/Assets/AddressableAssets/Voice/` aktualisiert) — Beleg: Commit `659d6a0`, `python3 scripts/check-voice-lines.py` (`260/0`), `python3 scripts/check-audio-manifest.py` (`OK (43 cues, 8 tracks)`).
- 2026-12-02: Kriterium 3 (Voice-QA über alle 260 Clips mit mittlerer CER ≤ 0,05 und 0 Ausreißern > 0,25) — Beleg: `docs/sloplike/voice-qa-cyberpunk-2026-12-01.json` (`clips=260, mean_cer=0.0071, above_0.25=0`).
- 2026-12-02: Kriterium 4 (alle Repo- und Unity-Prüfungen grün inkl. R4-Beleg in `docs/test-runs.jsonl`) — Beleg: `python3 -m pytest scripts -q` (79 passed), `python3 scripts/check-meta.py` (OK), EditMode 845/845 (`659d6a0`, inkl. `StoryVoiceTests`), PlayMode 503/503 (`7404a06`).

## Nächste Schritte
- Keine.

## Offene Punkte
- Keine.
