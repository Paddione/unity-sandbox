# Goal: sloplike-boss-signature-fights

health_goals: [G-DIABLO03, G-DIABLO06, G-DIABLO07]
plan_refs: [.agents/plans/sloplike-boss-signature-fights/tasks.md]

## Objective
Geister-Pilot, Musk, RAM Altman, Maude und Jensen kämpfen so, wie ihre Parodie-Rolle es erzählt: je Boss zwei Signaturmechaniken (eine pro Form bzw. Phase), lesbar über Telegraph, Barks und Optik. Keine zwei Bosse teilen dieselbe Hauptmechanik.

## Ist-Befunde
- B1 `MuskBossController`, `AltmanBossController` und `MaudeBossController` nutzen denselben telegrafierten `RamState`-Ansturm (`Enemies/TelegraphCatalog.cs` Z. 44–45).
- B2 `JensenBossController` hat keine eigene Angriffsmechanik: nur Verwandlung bei 50 % und `HeatGlow` pro Treffer, sonst generische Gegner-KI.
- B3 RAM Altman sitzt auf dem Glasswright-Objekt mit Splitterlanzen, Glass Pillars und Shatter Nova (`Editor/BarrensBuilder.cs:222`); Maude sitzt auf Thewes (`BarrensBuilder.cs:149`).
- B4 Der Geister-Pilot (Hollow Abbot) läuft über den generischen `BossController`.
- B5 Balance-Bänder `docs/sloplike/balance-targets.json`, Prüfer `scripts/balance_check.py`; Koop: Brain auf der Authority, Angriffe per ClientRpc (Glasswright-Muster).

## Entscheidungen
- D1 Eigner (2026-12-12): zwei Signaturen je Boss, der Geister-Pilot ist einbezogen.
- D2 Mechanik-Entwurf, Feinschliff über die Boss-Profiltabelle aus `sloplike-story-throughline`:
  - Geister-Pilot: Bot-Grind (starre, ausnutzbare Angriffsrotation) / Account-Wechsel (Klone, nur der echte nimmt Schaden).
  - Musk: FSD-Rammfahrt, die kurz vor dem Ziel abschaltet und abdriftet / Tweet-Salven (`MuskTweetCard`) mit Mars-Ping-Verzögerung.
  - RAM Altman: GPU-Hortung (sperrt kurz Tränke oder Fertigkeitsslots) / Speicherriegel-Säulen, an denen er wächst.
  - Maude: Verlangsamungsfelder („bitte langsamer“) / Warnschild-Wände aus Safety-PDF-Seiten, die Fertigkeiten verweigern.
  - Jensen: Keynote-Hitzekegel aus den Rücken-GPUs (als Ziele zerstörbar) / „Je mehr ihr kauft“-Rampe.
- D3 Die Ramm-Basis bleibt nur bei Musk.
- D4 Satire-Leitplanke D2 der Story-Bibel gilt.
- D5 Koop: Brain auf der Authority, Fan-out per ClientRpc; Tuning über `Balance/BalanceTable`.
- D6 Kampfzeilen je Signatur werden vertont (`render_voices.py` + `qa_transcribe.py`).

## Erfolgskriterien
1. Jeder Boss hat zwei Signaturen mit eigenen EditMode-/PlayMode-Tests; ein Katalogtest belegt, dass keine zwei Bosse dieselbe Hauptmechanik haben — Nachweis: `python3 ~/scripts/unity-verify.py <worktree> --tests all` pass.
2. Balance hält — Nachweis: `balance_check` PASS für Normal `-seed 0`/`-seed 1` und Kindled `-seed 0`, JSON unter `docs/sloplike/boss-signatures/`.
3. Koop läuft — Nachweis: Team-Autoplay (G-DIABLO06) PASS bis `boss5`.
4. Showcases und Cutscenes passen — Nachweis: G-DIABLO07 grün, Windows-Shotcheck je Signatur unter `docs/sloplike/boss-signatures/`.
5. Vertonung vollständig — Nachweis: `python3 scripts/check-voice-lines.py` 0 problems, `qa_transcribe.py --max-cer 0.25` Exit 0.
6. Repo-Gates grün — Nachweis: `python3 -m pytest scripts -q` grün, `python3 scripts/check-meta.py` OK.
7. Eigner-Abnahme (Playtest „Bosse fühlen sich wie ihre Rolle an“) im Abschlussbericht vermerkt.

## Nicht-Ziele
- Neue Boss-Modelle und Arenen, Sektorwächter.
- Story-Texte außerhalb der Kampfzeilen.

## Abhängigkeiten
- `sloplike-story-throughline` (Boss-Profiltabelle, D2).
- Windows-Player für den Shotcheck.
