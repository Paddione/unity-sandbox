# Progress: sloplike-hero-boss-redesign

Prozent: 50 %

## Erledigt
- 2026-11-28: Kriterium 1 — Beleg: `~/scripts/blender-mcp-host.sh --headed` (dotfiles `8557bc4`), MCP `get_scene_info`/`execute_blender_code` steuern die Szene, Eigner bestätigt das sichtbare Fenster („ja go on“). Screenshot aus Blender heraus ist unter WSLg schwarz, daher Eigner-Sichtbestätigung als Nachweis.
- 2026-11-28: Kriterium 3 für A1 und A2 — Eigner-Freigabe („musk und altman are fine as we planned“). A1: Menschform v3, Auto-Roboter v2, Keil-E-Auto v1 (`10_a1_musk_human_v3.png`, `15_a1_musk_robot_v2.png`, `16_a1_musk_car_v1.png`). A2: Menschform v2, RAM Altman v1 (`11_a2_altman_human_v2.png`, `18_a2_ram_altman_v1.png`).
- 2026-11-28: Kriterium 3 — Beleg: Eigner-Freigaben A1/A2 („musk und altman are fine as we planned“) und A3/A4 („freigabe erteilt“ für Maude v2 und Lederjacken-Leviathan v1); Menschformen A3/A4 v2 ohne Änderungswunsch übernommen. Renders `10_a1_musk_human_v3.png`, `11_a2_altman_human_v2.png`, `12_a3_amodei_human_v2.png`, `13_a4_huang_human_v2.png`, `15_a1_musk_robot_v2.png`, `16_a1_musk_car_v1.png`, `18_a2_ram_altman_v1.png`, `19_a3_maude_v2.png`, `20_a4_leviathan_v1.png`, `21_a4_leviathan_back_v1.png`.
- 2026-11-28: Kriterium 2 (geändert, D16) — Beleg: Klassensystem vom Eigner gestrichen; Referenz-Renders `01`–`06`, Freigaben Fenwalker v2/Lanternbearer v1 dokumentiert.

## Nächste Schritte
- Kriterien 4–6: Unity-Einbau der Boss-Modelle (FBX-Export aus den Buildern), Verwandlung im Spawn-Intro, Shots; per `dev-flow-plan`.
- FBX-Einbau A2–A4 erledigt (Paket sloplike-actfour-integration, 2026-11-29): `RamAltman.fbx` (169 Meshes), `Maude.fbx` (39), `Leviathan.fbx` (94) unter `sandbox/Assets/Art/Characters/`, alle auf Skeleton-Rig (23 Bones, alle Meshes skinned). A2/A3-Controller (`AltmanBossController`: Visits 2a–2c + RAM-Transform + Reveal; `MaudeBossController`: 3d-Intro + 3e-Transform bei 50 % + 3f-Bark + SI-Twist) und Jensen-Integration (ActFourZone/ActProgress/ActBossGate/StoryModel h20-h21/LocCatalog/ActFourBuilder-Menü) stehen; PlayMode `AltmanMaudePlayTests` 5/5 und `ActFourPlayTests` 9/9 grün. Offen: Szenenplatzierung A2/A3 (BarrensBuilder), `intro.jensen`-Cutscene, Autoplay/Shots/Voice-Belege.

## Offene Punkte
- Eigner-Abnahme 2026-11-29 („abnahme erteilt“): A2/A3-Einbau (Controller + FBX + Tests) ist abgenommen; ausstehend nur Platzierung, Cutscene und technische Belege.
- Kriterien 4, 5, 6 offen.
