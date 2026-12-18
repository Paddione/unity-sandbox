# Progress: sloplike-boss-intro-spektakel

Prozent: 0 %

## Erledigt
- 2026-12-18: Goal angelegt, Plan `.agents/plans/sloplike-boss-intro-spektakel/tasks.md` (bb71b09).
- 2026-12-18: T1 Titelgrafiken (4bf7c0d): `scripts/make_boss_titles.py`, 10 PNGs unter `AddressableAssets/BossTitles/`, `pytest scripts/test_make_boss_titles.py` 9/9.
- 2026-12-18: T2 Sounds (0d888ba): IntroWhoosh, IntroRiser, TitleSlam, TitleStinger via Stable-Audio-SFX; `check-sfx-clips.py` 77 Clips ohne Befund, `audio_loudness.py --check` rc 0, `check-audio-manifest.py` OK, `pytest scripts` 117/117.
- 2026-12-18: T3–T5 Code und Tests (0d455d0), noch nicht kompiliert (siehe Offene Punkte).

## Nächste Schritte
- Nach Lizenz-Reaktivierung: `bash scripts/run-unity-build.sh AddressablesSetup.Ensure "[AddressablesSetup] group" 1400` (BossTitles-Einträge in `game-content.asset`), committen.
- `python3 ~/scripts/unity-verify.py <worktree> --tests all`, Fehler beheben.
- Windows-Build und Shotcheck der 5 Titelkarten, SLOPLIKE.md, `land`.

## Offene Punkte
- Blocker: Unity-Lizenz abgelaufen (`LicenseGroupOfflineValidityPeriodIsExpired`, Erneuerung `401 Token not found in cache` seit 2026-12-12). Seit 2026-12-18 17:01 startet kein Unity-Editor (auch `unity-sandbox-editor.service` in Neustartschleife). Braucht Eigner-Login/Aktivierung.
- Kriterien 1–6 unbelegt, Kriterium 7 Eigner-Abnahme.
