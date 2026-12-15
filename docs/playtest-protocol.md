# Playtest protocol — unity-sandbox

Human 5-person playtests are follow-up, not a completion criterion.
The agent-completable proof is the headless Q1 run (build runs, input
path smoke-tested via scripted review where headless input is absent).

## Headless Q1 run (done, see `docs/q1-run-log.md`)

1. `SandboxBuilder.VerifyGreybox` opens `sandbox/Assets/Scenes/Greybox.unity` and asserts the
   inventory: player + `ThirdPersonController`, 6 blocks, 4 walls,
   1 trigger zone, 3 orbs, 1 goal pad.
2. Linux player build `greybox` launches headless, loads the scene,
   runs with zero errors (audio-only noise is expected headless).
3. Input path: bindings are code-defined (`Keyboard`/`Mouse` via the
   Input System package, no `.inputactions` asset); headless has no
   keyboard/mouse, so scripted key injection is not possible — the smoke
   test asserts the Input System initializes and the build logs no input
   errors. Live movement feel stays a human-playtest item below.

## Human follow-up (not a blocker)

- 5 players, 10 minutes each: walk / sprint / jump the block line,
  walk through the trigger zone, collect 3 orbs, reach the goal pad.
- Observe: do jumps read fair? Is the goal state (red → green) obvious?
- Record per player: fun (1–5), confusion points, one kill/pivot/continue
  vote for the loop. Results append to `docs/decision-log.md`.

## Sloplike Kampfgefühl (sloplike-combat-feel, Eigner-Abnahme)

Nicht blockierend für das Goal; Ergebnis bitte unter „Verdikt“ eintragen.
Build: `Games\sloplike` nach `scripts/stage-windows.sh`, Held Stufe 5–8, Normal.

1. Ashen Fen: an einen Husk herantreten, stehen bleiben.
   - Erwartet: roter Bodenring mit Füllscheibe, die in 0,4 s bis zum Rand wächst; der Schlag trifft, wenn der Ring voll ist.
2. Einen Husk mehrfach treffen.
   - Erwartet: Gegner blitzt rot, stockt kurz und pulsiert; Effekt ist im Koop auch beim Mitspieler sichtbar.
3. Shadow Roll, Bog Charge oder Veil Step in einen laufenden Ring hinein auslösen.
   - Erwartet: kein Schaden, Schriftzug „Ausgewichen“ über dem Helden.
4. Akt II/III: Altman bzw. Maude im Rammzustand.
   - Erwartet: Rammbahn auf dem Boden füllt sich bis zum Ansturm.
5. LMB-Sprung-Slam (offen aus `sloplike-melee-leap-slam`): Gewicht und Rückstoß bewerten.

### Verdikt (bitte ausfüllen)

- Wind-up rechtzeitig erkennbar (ja/nein)?
- Trefferreaktion fühlt sich gewichtig an, ohne zu bremsen (ja/nein)?
- Ausweichen lesbar und fair (ja/nein)?
- Auffälligkeiten:

## Sloplike Sektor-Runs (sloplike-sector-runs, Eigner-Abnahme)

Voraussetzung: ein Held nach dem Jensen-Kill (Quest `h21` mindestens „bereit“). Das Sektor-Terminal steht in Lantern Hold auf freier Fläche neben dem Ankunftspunkt (leuchtender Bildschirm mit goldener Bake), Taste `T` am Terminal.

1. Terminal vor dem Jensen-Kill: gesperrt mit Hinweis.
2. Stufe 1 starten: Teleport auf einen Boss-Boden (Kiln, Barrens oder Schmelze), drei Wellen (6/8/10, am Ende ein Sektorwächter), Zeitlimit 4:00 oben in der Mitte.
3. Nach der dritten Welle: Truhe öffnen, 2+ Gegenstände mindestens selten, nach 6 s Rückkehr nach Lantern Hold; Stufe 2 ist wählbar.
4. Zeit ablaufen lassen oder sterben: Rückkehr ohne Truhe, beste Stufe unverändert.
5. Höhere Stufe (z. B. 5): Gegner spürbar zäher, Truhe größer.

### Verdikt (bitte ausfüllen)

- Lohnt sich ein weiterer Run nach dem ersten (ja/nein)?
- Stufe 1 direkt nach Jensen fair, Stufe 5 fordernd (ja/nein)?
- Zeitlimit 240 s passend (zu knapp / passt / zu lang)?
- Auffälligkeiten:

## Sloplike Boss-Uniques (sloplike-boss-uniques, Eigner-Abnahme)

Fünf Uniques je Signaturboss (Geister-Pilot, Musk, RAM Altman, Maude, Jensen). Liste und Werte: `docs/sloplike/boss-uniques/README.md`.

1. Ersten Boss eines Laufs töten (z. B. Geister-Pilot im Ossuary): ein Unique aus seinem Pool liegt garantiert neben der Leiche, Icon und Lichtsäule wie andere Uniques.
2. Tooltip lesen: eigenes Icon, Wirkung (gold), Lore (kursiv), Zeile „Beute von <Boss>“.
3. Je Boss ein Stück anlegen und die Wirkung im Kampf ausprobieren, z. B. AFK-Farmbogen (jeder 3. Treffer kritisch), Mars-Ping (Echo nach 1,3 s), AGI-bald-Helm (10. Fertigkeit sofort bereit), Ablehnungs-Reif („Abgelehnt.“ alle 12 s), Lederjacke (Schild beim nächsten Skill).
4. Denselben Boss erneut töten (neue Ebene oder Sektor-Run auf seinem Boden): kein garantierter Drop mehr, rund jeder dritte Kill droppt.
5. Im Koop: jeder Held erhält beim Erstkill sein eigenes Stück.

### Verdikt (bitte ausfüllen)

- Passen Name, Lore und Wirkung zum jeweiligen Boss (ja/nein, Ausreißer)?
- Fühlt sich eine Wirkung zu stark oder unsichtbar an (welche)?
- Dropgefühl 35 % nach dem Erstkill (zu selten / passt / zu oft)?
- Auffälligkeiten:
