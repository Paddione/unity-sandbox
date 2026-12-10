# Progress: sloplike-tech-satire-dialogues

Prozent: 90 %

## Erledigt
- Kriterium 1 (Texte & Inventar): Alle 242 Nicht-Boss-Zeilen (DE + EN) in `LocCatalog.Dialog.cs`, alle NPC-/Item-/Questtexte (`LocCatalog.Story.cs`, `Names`, `Session`, `Vendor`, `Smith`, `Class`, `Inv`), `docs/story-bible.md` sowie `docs/quest-inventory.{json,md}` umgestellt. Eigner-Review vor dem Render (GOAL D5, 2026-12-10) eingearbeitet: 25 Dialogzeilen + 2 N12-Questtexte. Verifiziert: `python3 scripts/quest_inventory.py --check` Exit 0, `python3 scripts/check-quest-coverage.py` -> `uncovered entries: 0`.
- Kriterium 2 (Stimmen & Clips): `docs/audio/voices.json` für alle 7 Rollen aktualisiert, Aussprache-Map `pronounce` (GOAL D6) ergänzt. 7 Referenzen neu designt, 242 Nicht-Boss-Clips plus 6 Boss-Clips mit geänderter Sprechform (`5070 Ti`, `AI`, `SI`, `X`, `Qwen 27B`) auf der RTX 3060 Ti gerendert (`CUDA_VISIBLE_DEVICES=GPU-6b9ac882-…`, `render_voices.py --device cuda:0`). Pilot über 27 Risikozeilen vorab: „5070 Ti“ in allen 7 Zeilen als „fünfzig-siebzig Tai/Thai“ transkribiert (alter Render: „50-70 Tee/Tia“), `KI` als „KI“ in allen 15 Zeilen. Drei abgeschnittene Satzanfänge per `--seed-offset` nachgerendert (`dlg.h15.talk.ottilie.2` Offset 4, `dlg.n1.done.3` Offset 1, `dlg.n12.done.1` Offset 2). Belege: `python3 scripts/check-voice-lines.py` -> `voice lines: 258, problems: 0`; `qa_transcribe.py --max-cer 0.25` -> 258 Clips, mittlere CER 0,018, 0 über 0,25 (`docs/sloplike/voice-qa-tech-satire.json`; die höchsten Restwerte sind Ziffernschreibweisen von Whisper wie „99 %“, „150 Gold“). `AddressablesSetup.Ensure` -> `428 entries, 0 pruned`, `Cutscene_BossIntro.playable` neu gebaut (GUID unverändert, `dlg.h2.offer.2` gebunden, 8,72 s), `check-meta.py` OK.
- Kriterium 3 (Gates): `python3 ~/scripts/unity-verify.py <worktree> --tests all` -> `verdict: pass` (Compile ok, EditMode 878/878, PlayMode 521/521); `python3 -m pytest scripts -q` -> 90 passed (inkl. neuem `test_tts_text_respells_gpu_model_and_acronyms`); `check-meta.py` OK. `KayKitAssets.Verify` läuft in `agent-workspace.py land`.

## Nächste Schritte
- Kriterium 4: Eigner-Playtest im Spiel (Klangbild, Witz, Aussprache) im Abschlussbericht vermerken.

## Offene Punkte
- Eigner-Playtest-Abnahme (Kriterium 4) steht aus; insbesondere „Brainrot“ (Sprechform „Brain-Rott“) und die englischen Einsprengsel („Feel the AGI“, „Talk is cheap“) lassen sich per Transkription nicht sicher bewerten.
