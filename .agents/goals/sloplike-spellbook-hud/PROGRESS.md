# Progress: sloplike-spellbook-hud

Prozent: 85 %

## Erledigt
- 2026-11-29: Kriterium 3 — Beleg: `SpellbookSaveTests` (Loadout-Roundtrip durch `SaveService` inkl. `spellbookOpen`; v18-JSON mit eigener Belegung über `SaveMigrations`).
- 2026-11-29: Kriterium 1 — `SpellbookUI` (Taste B, alle 20 Skills mit Rang-Pips + Sperrgrund + Tooltip, `HudChrome.Panel` gold-top, Cinzel-Titel); Beleg: `SpellbookHudPlayTests.Book_ListsAllSkills_WithRankAndLock`.
- 2026-11-29: Kriterium 2 — `HeroLoadout` (12 Slots, Set/Swap/Clear, `Keys` Q/E/R/Space/F/G + 1–6), zweite Leiste `SkillSlotsRowTop` über der Skillplatte (`HudChrome.TopBarY = 198`), EP-Leiste bleibt unten; Tastenzweig `DiabloSkills.PressedSlot` (0–11) + `Cannot-cast`-Gate; Drag `SpellbookTileDrag`, Drop/Rechtsklick `SpellbookBarDrop`; Beleg: `DragDrop_AssignsSwapsAndAndClears_AllTwelveSlots`, `Keys_CastBoundSkills_BottomAndTopBar` (Tastenvertrag + Slot→Skill→CanUse-Gate + HUD-Zeile). Koop: nur gewirkte Skills (`SubmitSkillCastServerRpc`: Skill-Id + Ursprung + Richtung), keine Belegung.
- 2026-11-29: Öffnungsmoment (protagonist-evolution K2-Schnittstelle): `SpellbookGate.JustOpened` öffnet das Buch einmal automatisch; Beleg: `Bars_HaveTwoRowsWithHudOptics_AndOpeningMomentOpensTheBook`.
- 2026-11-29: Spec D2 — Abschnitt „Zauberbuch“ in `docs/hud-redesign/design-spec.md`.

## Belege
- 2026-11-29: `PLATFORMS=EditMode TEST_FILTER=SpellbookSaveTests` — 2/2 passed (Unity 6000.0.85f2); dabei `LoadoutRoundTripsThroughSaveGame`-Annahme korrigiert (`Reset` stellt die Default-Leiste wieder her, Q=Cleave).
- 2026-11-29: `PLATFORMS=PlayMode TEST_FILTER=SpellbookHudPlayTests` — 4/4 passed (inkl. neuem `Keys_CastBoundSkills_BottomAndTopBar`).

## Nächste Schritte
- Windows-Shots Solo/Gruppe unter `docs/sloplike/` neben `docs/hud-redesign/hud_solo.jpg` (Eigner-Abnahme Kriterium 4) — braucht Windows-Editor, hier offen.

## Offene Punkte
- Kriterium 4 (Optik): keine Shots von diesem Linux-Rechner möglich; Eigner-Abnahme ausstehend.
