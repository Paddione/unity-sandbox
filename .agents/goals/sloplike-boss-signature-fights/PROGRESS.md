# Progress: sloplike-boss-signature-fights

Prozent: 90 %

## Erledigt
- Signaturen (D2–D5), je Boss zwei, Phasen nach der Boss-Profiltabelle (`docs/sloplike/story-throughline/beatsheet.md`):
  Geister-Pilot Bot-Grind / Account-Wechsel, Musk Tweet-Salven über 60 % / FSD-Abdrift ab 60 % (Feinschliff 2587cec),
  Altman GPU-Hortung (Trank-Sperre) / Speicherriegel-Säulen, Maude Verlangsamungsfelder / Warnschild-Wände
  (Fertigkeitssperre), Jensen Keynote-Kegel aus zerstörbaren Rücken-GPUs / „Je mehr ihr kauft“-Puls. `RamState` nur
  noch bei Musk. Authority entscheidet, `BossSignatureRelay` verteilt per ClientRpc, Schaden in `Balance/BalanceTable`
  (6751330 bis 24cace9). Überblick: `docs/sloplike/boss-signatures/README.md`.
- Kriterium 1: `python3 ~/scripts/unity-verify.py <worktree> --tests all` → `pass`, EditMode 918/918, PlayMode 541/541
  auf 24cace9 (`docs/test-runs.jsonl`). Katalogtest `BossSignatureCatalogTests.NoTwoBosses_ShareAMechanic`, je Signatur
  ein PlayMode-Test in `BossSignaturePlayTests`.
- Kriterium 2: `balance_check` PASS für Normal `-seed 0` (13 Phasen), Normal `-seed 1` (13 Phasen), Kindled `-seed 0`
  (13 Phasen) auf d7be68a, JSON und Prüfausgabe unter `docs/sloplike/boss-signatures/balance/`. Vorlauf auf 2587cec:
  Normal seed 0 boss5 0,08 HP/min unter dem Band, daher Jensen-Tuning d7be68a.
- Kriterium 3: `AUTOPLAY_SKIP_BUILD=1 bash scripts/run-team-autoplay.sh ~/unity-sandbox-autoplay/2026-12-14-boss-signatures`
  → Normal PASS, Kindled PASS, Lead bis `boss5`, Quests 39/39; Server und jeder Client lösen 11 Signaturzonen auf.
  Health-Probe G-DIABLO06: 0 Befunde. Verdicts unter `docs/sloplike/boss-signatures/team/`.
- Kriterium 4: G-DIABLO07 (`_probe_cutscene_contract`) 0 Befunde. Windows-Shotcheck (RTX 3060 Ti, 1920×1080,
  `-boss-signature-shots`, Build f030e9c in `Games\sloplike-wip`): 10 Shots, je Signatur einer, `DONE 10 boss-signature shots`,
  unter `docs/sloplike/boss-signatures/shots/`.
- Kriterium 5: zehn Kampfzeilen gerendert (`render_voices.py`, a791954), ins Voice-Lautheitsband gezogen (a813bb0);
  `python3 scripts/check-voice-lines.py` → 291 Zeilen, 0 Probleme; `qa_transcribe.py --max-cer 0.25` → Exit 0,
  mittlere CER 0,026 (`docs/sloplike/boss-signatures/voice-qa.json`).
- Kriterium 6: `python3 -m pytest scripts -q` → 108 passed; `python3 scripts/check-meta.py` → OK;
  `python3 scripts/audio_loudness.py --check` → 0 failing.

## Nächste Schritte
- Eigner-Playtest der fünf Bosskämpfe, Ergebnis hier und im Abschlussbericht vermerken, danach 100 % und Archivierung
  in `SLOPLIKE.md`.

## Offene Punkte
- Kriterium 7: Eigner-Abnahme per Playtest („Bosse fühlen sich wie ihre Rolle an“) steht aus. Nur der Eigner kann sie
  erteilen; Build zum Testen liegt in `C:\Users\PatrickKorczewski\Games\sloplike-wip` (Stand f030e9c).
