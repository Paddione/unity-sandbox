# Progress: sloplike-spellbook-hud

Prozent: 100 %

## Erledigt
- 2026-11-29: Kriterium 3 — Beleg: `SpellbookSaveTests` (Loadout-Roundtrip durch `SaveService` inkl. `spellbookOpen`; v18-JSON mit eigener Belegung über `SaveMigrations`).
- 2026-11-29: Kriterium 1 — `SpellbookUI` (Taste B, alle 20 Skills mit Rang-Pips + Sperrgrund + Tooltip, `HudChrome.Panel` gold-top, Cinzel-Titel); Beleg: `SpellbookHudPlayTests.Book_ListsAllSkills_WithRankAndLock`; Windows-Shot `docs/sloplike/spellbook-hud/spellbook_open.png`.
- 2026-11-29: Kriterium 2 — `HeroLoadout` (12 Slots, Set/Swap/Clear, `Keys` Q/E/R/Space/F/G + 1–6), zweite Leiste `SkillSlotsRowTop` über der Skillplatte (`HudLayout.TopBarY`), EP-Leiste bleibt unten; Tastenzweig `DiabloSkills.PressedSlot` (0–11) + `Cannot-cast`-Gate; Drag `SpellbookTileDrag`, Drop/Rechtsklick `SpellbookBarDrop`; Beleg: `DragDrop_AssignsSwapsAndClears_AllTwelveSlots`, `Keys_CastBoundSkills_BottomAndTopBar` (Tastenvertrag + Slot→Skill→CanUse-Gate + HUD-Zeile). Koop: nur gewirkte Skills (`SubmitSkillCastServerRpc`: Skill-Id + Ursprung + Richtung), keine Belegung.
- 2026-11-29: Öffnungsmoment (protagonist-evolution K2-Schnittstelle): `SpellbookGate.JustOpened` öffnet das Buch einmal automatisch; Beleg: `Bars_HaveTwoRowsWithHudOptics_AndOpeningMomentOpensTheBook`.
- 2026-11-29: Spec D2 — Abschnitt „Zauberbuch“ in `docs/hud-redesign/design-spec.md`; Shotcheck-Szenen `DiabloShotCheck.SpellbookShots` (`spellbook_open`, `spellbook_bars`).
- 2026-11-29: Kriterium 4 — Beleg: Windows-Shots `docs/sloplike/spellbook-hud/spellbook_open.png` (Buch mit 20 Kacheln im HUD-Stil), `spellbook_bars.png` (beide Leisten 1–6 + Q/E/R/Space/F/G + Flasche), `hud_solo.png`/`hud_party.png` neben `docs/hud-redesign/hud_solo.jpg`; Voll-Gate EditMode 823/823, PlayMode 480/480 (`docs/test-runs.jsonl`).
- 2026-11-29: Scope-fremder Fix (Rebase auf Main mit Eigner-Go `3f05401` Normalo-Modelle): `CompanionLookTests` erwartet jetzt `NormaloBoy/GirlModelPath` für den Helden, `HeroEquipmentAppearanceTests` bekommt Normalo-Stand-ins — reines Test-Alignment, kein Gameplay; Hauptnutzen bei `sloplike-protagonist-evolution` K1 vermerkt.
- 2026-11-29: Scope-fremde Fixes (Main-Rot nach Rebase): `ServerShaderGuardTests` (Nullcheck `Shader.Find` in `BrainrotCreatures.AddPart` wie überall sonst), `SpracheTests.H11` (Erwartung per Story-Bibel `Maudes Warnschild`); Hauptnutzen bei Rebrand/Intro — hier nur Gate-Grün übernommen.

## Nächste Schritte
- Keine.

## Offene Punkte
- Keine.
