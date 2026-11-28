# Progress: cinderreach-hero-boss-redesign

Prozent: 20 %

## Erledigt
- 2026-11-28: Kriterium 1 — Beleg: `~/scripts/blender-mcp-host.sh --headed` (dotfiles `8557bc4`), MCP `get_scene_info`/`execute_blender_code` steuern die Szene, Eigner bestätigt das sichtbare Fenster („ja go on“). Screenshot aus Blender heraus ist unter WSLg schwarz, daher Eigner-Sichtbestätigung als Nachweis.

## Nächste Schritte
- Kriterium 2: Fenwalker v2 und Lanternbearer v1 freigegeben (2026-11-28, „awesome“). Rogue v2 (Kapuzenspitze, Fass an der Hüfte) und weibliche Varianten (Fenwalker F auf Ranger-Basis, Lanternbearer F, Rogue F auf Rogue_Hooded-Basis) gebaut, Renders `docs/hero-boss-redesign/01`–`06`; Freigabe der vier neuen Entwürfe offen.
- Kriterium 3 (geändert, D7/D8): v1-Bosse verworfen. Menschformen v2 mit Karikatur-Gesichtsbaukasten (Kopfform, Augen mit Iris/Glanz, Brauen, Nase, Zähne, Kinngrübchen, Smirk) — `art-src/hero-boss-redesign/ceo_bosses.py`, Renders `10`–`13` (`_v2`), Nahaufnahme `14_ceo_faces_v2_closeup.png`; Eigner-Feedback zur Erkennbarkeit offen. A1-Monsterformen v1 (D12): Auto-Roboter und Keil-E-Auto (`musk_forms.py`, Renders `15_a1_musk_robot_v1.png`, `16_a1_musk_car_v1.png`).
- Kriterium 6 (neu): Voiceline-Entwürfe DE+EN zur Auswahl vorgelegt; Verwandlung im Spawn-Intro folgt nach Modellfreigabe.
- Builder: `art-src/hero-boss-redesign/build_heroes.py` baut alle sechs Varianten (`build(arm, prefix, female)` je Klasse).

## Offene Punkte
- Kriterien 2–6 offen.
