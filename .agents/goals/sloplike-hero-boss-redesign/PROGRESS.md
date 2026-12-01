# Progress: sloplike-hero-boss-redesign

Prozent: 100 % (2026-12-01)

## Erledigt
- 2026-12-01: Kriterium 4 — Autoplay `-seed 0` (Xvfb-GPU, `docs/sloplike/autoplay-seed0-2026-12-01.{json,log}`, Commit `9d2d2b4`): Exit 0, 15 Phasen inkl. `complete`, `boss4`, `boss5`, `quests`; Quests 36/36; Akt-Bosse fallen zuletzt; 0 Exceptions (Blocker `h20`/`h21` über `sloplike-act-four` gelöst). ungefiltert EditMode 844/844, PlayMode 503/503 auf `5501310` (`docs/test-runs.jsonl`); `VerifyDiabloZone: OK`, `check-meta` OK, `pytest scripts` 79 passed. A4 im Spiel (D18): `docs/sloplike/shots-2026-12-01/13_a4_jensen_intro_human.png`–`16_a4_jensen_monster.png`.
- 2026-11-28: Kriterium 1 — Beleg: `~/scripts/blender-mcp-host.sh --headed` (dotfiles `8557bc4`), MCP `get_scene_info`/`execute_blender_code` steuern die Szene, Eigner bestätigt das sichtbare Fenster („ja go on“). Screenshot aus Blender heraus ist unter WSLg schwarz, daher Eigner-Sichtbestätigung als Nachweis.
- 2026-11-28: Kriterium 3 für A1 und A2 — Eigner-Freigabe („musk und altman are fine as we planned“). A1: Menschform v3, Auto-Roboter v2, Keil-E-Auto v1 (`10_a1_musk_human_v3.png`, `15_a1_musk_robot_v2.png`, `16_a1_musk_car_v1.png`). A2: Menschform v2, RAM Altman v1 (`11_a2_altman_human_v2.png`, `18_a2_ram_altman_v1.png`).
- 2026-11-28: Kriterium 3 — Beleg: Eigner-Freigaben A1/A2 („musk und altman are fine as we planned“) und A3/A4 („freigabe erteilt“ für Maude v2 und Lederjacken-Leviathan v1); Menschformen A3/A4 v2 ohne Änderungswunsch übernommen. Renders `10_a1_musk_human_v3.png`, `11_a2_altman_human_v2.png`, `12_a3_amodei_human_v2.png`, `13_a4_huang_human_v2.png`, `15_a1_musk_robot_v2.png`, `16_a1_musk_car_v1.png`, `18_a2_ram_altman_v1.png`, `19_a3_maude_v2.png`, `20_a4_leviathan_v1.png`, `21_a4_leviathan_back_v1.png`.
- 2026-11-28: Kriterium 2 (geändert, D16) — Beleg: Klassensystem vom Eigner gestrichen; Referenz-Renders `01`–`06`, Freigaben Fenwalker v2/Lanternbearer v1 dokumentiert.
- 2026-11-29: Kriterium 6 — Beleg: Spawn-Intro zeigt Menschform mit Zeile und verwandelt in die Monsterform (`CutsceneDirector` + `BossForms`, Commit `feat(bosses): Boss-Formen A1-A4 …`); PlayMode `BossFormsPlayTests` 2/2 (Jensen-Prefab im Spawn-Slot: Mensch → Leviathan, skinned Höhe 2,01 m auf dem Warrior-Rig; Musk Mensch → Roboter → Auto), EditMode `BossFormsTests` 11/11. Windows-Shots vor/nach der Verwandlung `33_ingame_a2_altman_intro_human.png`/`34_…_intro_monster.png`, `37_ingame_a3_amodei_intro_human.png`/`38_…_intro_monster.png`; Musk `30`–`32`. Voice-QA `qa_transcribe.py --only musk.line.1d musk.line.1e musk.line.1f boss.altman.spawn boss.amodei.spawn`: 5 Clips, mittlere CER 0,017, 0 über 0,25. A4: `Assets/Art/Characters/Bosses/JensenBoss.prefab` (Huang-Menschform, Leviathan, `intro.jensen.4a`).
- 2026-11-29: Kriterium 5 — Beleg: Windows-Shotcheck `-boss-form-shots` (RTX-Player 1920×1080, Log „DONE 11 boss-form shots“): `30_ingame_a1_musk_human.png`, `31_…_robot.png`, `32_…_car.png`, `35_ingame_a2_altman_human.png`, `36_…_monster.png` (RAM Altman), `39_ingame_a3_amodei_human.png`, `40_…_monster.png` (Maude) unter `docs/hero-boss-redesign/`. A4 nach D18 über Prefab-Test und Renders `13`/`20`/`21`.
- 2026-11-29: Kriterium 4 (Teil) — Beleg: ungefiltert EditMode 834/834, PlayMode 495/495 auf `951dd6b` (rebaster Stand) (`docs/test-runs.jsonl`); `G-DIABLO02` = 0 und `G-DIABLO07` = 0 (Probe auf dem Worktree); `check-meta` OK; `pytest scripts` 75 passed. Autoplay `-seed 0` (Xvfb, `artifacts/autoplay/2026-11-29/`): 0 Exceptions, Phasen bis `complete` und `boss4`, Akt-Bosse fallen zuletzt (`1:Kilnmother:- 2:Glasswright:- 3:Thewes:-`), 144 Husk-Kills; Player-Exit 1, weil die Akt-IV-Quests `h20`/`h21` offen bleiben (Phase `quests` fehlt).
- 2026-11-29: Export-Fix — Boss- und Normalo-FBX mit `apply_scale_options="FBX_SCALE_ALL"` (Knochen-Skalierung 1 statt 100); vorher schrumpften umgebundene Teile auf ~2 cm (Messung: Leviathan 1,11 m mit Fußversatz statt 2,01 m).

- 2026-11-29: Nachbesserung (Paket `sloplike-boss-fixes`): Glasmacher kämpft als RAM Altman (`AltmanBossController`, Rammangriffe; `GlasswrightController.altmanFight` bucht nur Kill, Unique und Abschluss), Thewes als Maude (`MaudeBossController`); `BossForms` startet die Kampfphase über `IBossFormListener`. Anzeige „RAM Altman“/„Maude“ (`LocCatalog.NameAliases`), Intro-Untertitel mit Sprecher. Belege: ungefiltert EditMode 837/837, PlayMode 496/496 auf `101543e`; `VerifyDiabloZone: OK`; Autoplay `-seed 0`: `[Altman] transformed to RAM`, `reveal booked`, `[Maude] … SI twist booked`, `lances=0`, Akt-Bosse fallen zuletzt, 0 Exceptions (Exit 1 weiterhin nur wegen `h20`/`h21`).

## Nächste Schritte

Keine.

## Offene Punkte

Keine.
