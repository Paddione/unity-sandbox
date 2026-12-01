# Progress: sloplike-cyberpunk-abilities

Prozent: 100 %

## Erledigt
- 2026-12-01: Kriterium 1 — Beleg: Motivkatalog mit 21 Fähigkeiten (Prefab, Motiv, Palette, Quellen, Sound-Key) in `docs/skill-vfx/README.md`; Guard `test_skill_vfx_readme_lists_all_motifs` grün.
- 2026-12-01: Kriterium 2 — Beleg: Blender-Läufe `build_vfx_meshes.py` (`VfxDroneCore` 156, `VfxCellCharge` 72 Vertices; `VfxLanternOrb`, `VfxPowderKeg`, ungenutztes `VfxFlaskProjectile` entfernt) und `build_vfx_flipbooks.py` (`PlasmaBurst`, `JammerStatic`, `CoolantSplash` statt `FireBlast`, `SmokePuff`, `MireSplash`); `ClassAbilityVfxBuilder.Build` (22 Prefabs) und `SkillArtBuilder.Build` (Plasmagranate, Railbolzen, Vibroklinge) mit `AbilityPalette`; `FireAdditive`/`FireSmoke` als `GlowAdditive`/`HazeAlpha` (GUID erhalten, 20 Referenzen nachgezogen); 17 verwaiste Fantasy-Materialien gelöscht; `pytest scripts/test_vfx_pipeline.py` 6/6 inkl. Guard `test_skill_vfx_assets_have_no_fantasy_motifs`; Kontaktbogen `docs/skill-vfx/shots/abilities_contact.webp` plus 21 Einzelaufnahmen. Commits `e607eee`, `2716602`.
- 2026-12-01: Kriterium 3 — Beleg: 18 Skill-Cues mit Cyberpunk-Prompts über Unsloth Studio (Stable-Audio-3-Small-SFX, GPU 0) neu gerendert, Heal als Synth-Rezept mit Revision `nanite-v2` im Lock-Hash; `check-sfx-clips` 73/0 Probleme, `check-audio-manifest` OK (43 Cues), Crest 11,3–16,2 dB (kein Rauschteppich), Guard `test_skill_sfx_prompts_are_cyberpunk` grün. Commit `ec34cb1`.
- 2026-12-01: Kriterium 4 — Beleg: nach Rebase auf `a62ac63` (world-quests) ungefiltert EditMode 845/845 und PlayMode 503/503 auf `169fa30` (`docs/test-runs.jsonl`, R4); dabei `DiabloMeleeReworkTests.StationaryCone_HitsTwoHusksWithoutMoving` stabilisiert (Drift war rein vertikal, xz=0, y=-1,08 mm Schwerkraft-Setzen abhängig vom Frame-Timing; Test prüft jetzt horizontale Verschiebung); nach dem Störsender-Nachbau gefiltert `SkillVfxToolingTests|ClassAbilityVfxTests` 5/5; `pytest scripts` 82 bestanden, `check-meta` OK, `check-unity-assets` (G-UNITYASSETS01) Exit 0, `agent-workspace check` still.
- 2026-12-01: Kriterium 5 — Beleg: Windows-Player aus dem Worktree gebaut (`BuildDiabloZoneWindows` Succeeded), gestaged nach `Games\sloplike-wip`; Shotcheck `-ability-vfx-shots` 1920×1080 `DONE 18 ability-vfx shots` ohne FAIL (Moorgänger 6, Laternenträgerin 6, Schmuggler 6); Standard-Shotcheck zeigt Plasmagranate im Flug und als Explosion (Shots `fireball_flight`, `fireball_blast`). Geschmacksabnahme durch den Eigner bleibt laut GOAL separat.

## Nächste Schritte
Keine.

## Offene Punkte
Keine.
