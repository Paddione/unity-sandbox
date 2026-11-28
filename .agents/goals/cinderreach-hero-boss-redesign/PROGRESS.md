# Progress: cinderreach-hero-boss-redesign

Prozent: 20 %

## Erledigt
- 2026-11-28: Kriterium 1 — Beleg: `~/scripts/blender-mcp-host.sh --headed` (dotfiles `8557bc4`), MCP `get_scene_info`/`execute_blender_code` steuern die Szene, Eigner bestätigt das sichtbare Fenster („ja go on“). Screenshot aus Blender heraus ist unter WSLg schwarz, daher Eigner-Sichtbestätigung als Nachweis.
- 2026-11-28: Kriterium 3 für A1 und A2 — Eigner-Freigabe („musk und altman are fine as we planned“). A1: Menschform v3, Auto-Roboter v2, Keil-E-Auto v1 (`10_a1_musk_human_v3.png`, `15_a1_musk_robot_v2.png`, `16_a1_musk_car_v1.png`). A2: Menschform v2, RAM Altman v1 (`11_a2_altman_human_v2.png`, `18_a2_ram_altman_v1.png`).

## Nächste Schritte
- Kriterium 2: Fenwalker v2 und Lanternbearer v1 freigegeben (2026-11-28, „awesome“). Rogue v2 (Kapuzenspitze, Fass an der Hüfte) und weibliche Varianten (Fenwalker F auf Ranger-Basis, Lanternbearer F, Rogue F auf Rogue_Hooded-Basis) gebaut, Renders `docs/hero-boss-redesign/01`–`06`; Freigabe der vier neuen Entwürfe offen.
- Kriterium 3 (geändert, D7/D8): v1-Bosse verworfen. Menschformen v2 mit Karikatur-Gesichtsbaukasten (Kopfform, Augen mit Iris/Glanz, Brauen, Nase, Zähne, Kinngrübchen, Smirk) — `art-src/hero-boss-redesign/ceo_bosses.py`, Renders `10`–`13` (`_v2`), Nahaufnahme `14_ceo_faces_v2_closeup.png`; Eigner-Feedback zur Erkennbarkeit offen. A1 Musk final-Kandidat: Menschform v3 (hoher Haaransatz, Smirk; `10_a1_musk_human_v3.png`, Nahaufnahme `17_a1_musk_face_v3.png`), Auto-Roboter v2 mit Motorhauben-Brust, Scheinwerferpaar, Rücklichtern und Spoiler (`15_a1_musk_robot_v2.png`), Keil-E-Auto v1 (`16_a1_musk_car_v1.png`); Eigner-Freigabe offen. A3 Maude v2 (D14): weiche, hängende Blütenblätter statt Stacheln (`dario_forms.py`, Render `19_a3_maude_v2.png`); Zeilen 3d–3f im Story-Goal; Eigner-Freigabe offen. A4 Lederjacken-Leviathan v1 (D15): `jensen_forms.py`, Renders `20_a4_leviathan_v1.png`, `21_a4_leviathan_back_v1.png`; Lüfterblätter als Einzelobjekte für Dreh- und Glüh-Animation; Eigner-Freigabe offen.
- Kriterium 6 (neu): Voiceline-Entwürfe DE+EN zur Auswahl vorgelegt; Verwandlung im Spawn-Intro folgt nach Modellfreigabe.
- Builder: `art-src/hero-boss-redesign/build_heroes.py` baut alle sechs Varianten (`build(arm, prefix, female)` je Klasse).

## Offene Punkte
- Kriterien 2–6 offen.
