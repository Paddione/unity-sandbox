# sloplike-boss-signature-fights: Belege

## Signaturen

Katalog: `sandbox/Assets/Scripts/Bosses/BossSignatures.cs` (`BossSignatureCatalog.All`, zehn Einträge,
`family` = Hauptmechanik). Phasen nach der Boss-Profiltabelle in
`docs/sloplike/story-throughline/beatsheet.md`. Schaden über `Balance/BalanceTable`, Zonen entscheidet die
Authority, `BossSignatureRelay` verteilt sie per ClientRpc, jeder Peer löst sie gegen den eigenen Helden auf.

| Boss | Phase 1 | Phase 2 | Telegraph / Optik | Bark |
|---|---|---|---|---|
| Geister-Pilot (Abt) | Bot-Grind: drei Slams, dann AFK-Fenster mit ×1,5 Schaden | Account-Wechsel: Teleport auf einen von drei Punkten, zwei Köder, nur der echte nimmt Schaden | Slam-Telegraph, AFK-Schild, Köder-Meshes | `bark.abbot.grind`, `bark.abbot.swap` |
| Musk | über 60 %: Tweet-Salven, drei Ringe landen nach 1,3 s Mars-Ping, Ramme fährt gerade | ab 60 %: FSD-Rammfahrt schaltet nach 60 % der Spur ab und driftet 35° ab | Ringe, Ramm-Spur orange bzw. blau (FSD) | `bark.musk.tweets`, `bark.musk.fsd` |
| RAM Altman | GPU-Hortung: Ring sperrt den Trank 4 s | unter 50 %: drei Speicherriegel-Säulen, je Säule +12 % Größe und +1 Nahkampf | grüner Ring, Säulen | `bark.altman.hoard`, `bark.altman.pillars` |
| Maude | über 50 %: „Bitte langsamer“-Felder, Tempo ×0,5 | unter 50 %: Warnschild-Wand zwischen Held und Boss sperrt Fertigkeiten | blaue Ringe, helle Wand | `bark.maude.slow`, `bark.maude.wall` |
| Jensen | Keynote-Hitzekegel aus drei Rücken-GPUs, Treffer von hinten schalten sie ab | Leviathan: „Je mehr ihr kauft“-Puls wächst mit erlittenen Treffern (Deckel 12) | Kegel, Ring, GPU-Ausfall | `bark.jensen.keynote`, `bark.jensen.ramp` |

Die Ramme (`RamState`) steht nur noch in `MuskBossController` (`BossSignatureCatalogTests.OnlyMusk_StillRams`).

## Tests

- EditMode `BossSignatureCatalogTests`: zwei Signaturen je Boss, keine geteilte Hauptmechanik, nur Musk rammt,
  jede Signatur vertont und lokalisiert, Zonen-Footprints, Debuff-Ablauf.
- PlayMode `BossSignaturePlayTests`: je Signatur ein Test über die Headless-Seams gegen einen echten Helden
  (Musk: Tweet-Salve nur in Phase 1, gerade Ramme in Phase 1, FSD-Abdrift in Phase 2).

## Balance (`balance/`)

Sterbliche Autoplay-Läufe auf d7be68a (`AUTOPLAY_MORTAL=1 bash scripts/run-autoplay.sh <out> -seed N [-difficulty Kindled]`),
geprüft mit `python3 scripts/balance_check.py`:

| Lauf | Ergebnis | boss | actboss | boss3 | boss4 | boss5 |
|---|---|---|---|---|---|---|
| Normal seed 0 | PASS (13 Phasen) | 1,15 | 1,13 | 0,15 | 0,16 | 0,34 |
| Normal seed 1 | PASS (13 Phasen) | 1,34 | 0,97 | 0,12 | 0,16 | 0,15 |
| Kindled seed 0 | PASS (13 Phasen) | 3,00 | 2,40 | 0,85 | 0,51 | 1,22 (1 Tod, Band 0–1) |

Werte: HP-Verlust pro Minute. Vorher (Jensen-Keynote 4, Intervall 5 s) lag Normal seed 0 bei boss5 mit 0,08
unter dem Band [0,1; 4]; daher Keynote 7 alle 4 s, Puls 3–12 alle 5 s. `*.log` enthält die Boss- und
Signaturzeilen der Läufe.

## Shots (`shots/`)

Windows-Player (RTX 3060 Ti, 1920×1080), Build aus f030e9c, Stage `Games\sloplike-wip`,
`SHOTCHECK_EXTRA_ARGS=-boss-signature-shots bash scripts/shotcheck-windows.sh`. Ein Shot je Signatur,
`01_sig_abbot_grind.jpg` bis `10_sig_jensen_ramp.jpg`; `shotcheck.log` mit den Zählern
(`abbot afk=True`, `swaps=1 decoys=2`, `musk salvos=2`, `fsd=True disengages=1`, `altman pillars=3`,
`maude slow=0,50`, `skillsLocked=True`, `jensen gpus=2 pulses=2`, `DONE 10 boss-signature shots`).
Danach wechselte nur die Schrift des AFK-Markers von der Engine- auf die Display-Schrift (0f720dd);
Shot 01 zeigt noch die alte Schrift.

## Vertonung

Zehn Kampfzeilen gerendert mit `scripts/voice/render_voices.py` (Qwen3-TTS, Lock `docs/audio/voice-lines.lock.json`),
danach mit `python3 scripts/audio_loudness.py --normalize voice --check` ins Voice-Band gezogen.
`qa_transcribe.py --max-cer 0.25` über die zehn Clips: mittlere CER 0,026, keiner über 0,25 (`voice-qa.json`).
`python3 scripts/check-voice-lines.py`: 291 Zeilen, 0 Probleme.

## Koop (`team/`, G-DIABLO06)

`AUTOPLAY_SKIP_BUILD=1 bash scripts/run-team-autoplay.sh ~/unity-sandbox-autoplay/2026-12-14-boss-signatures`
(Player aus d7be68a, dedizierter Server + drei Clients): Normal PASS, Kindled PASS, Lead-Phasen bis `boss5`,
Quests 39/39, `fellLast=True`, 0 Exceptions. Die Signaturzonen entscheidet der Server und verteilt sie per
ClientRpc: Server 11, jeder Client 11 aufgelöste `[Signature]`-Zonen in der Normal-Sitzung
(`normal-*-signatures.log`). Health-Probe `G-DIABLO06`: 0 Befunde
(„2026-12-14-boss-signatures: Normal + Kindled grün, Quests 39/39“). `G-DIABLO07` (Cutscene-Vertrag): 0 Befunde.
