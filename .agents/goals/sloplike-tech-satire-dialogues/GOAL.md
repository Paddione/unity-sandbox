# Goal: sloplike-tech-satire-dialogues

health_goals: [G-DIABLO03, G-DIABLO07, G-QUESTCOVER01]

## Objective

Alle 242 Nicht-Boss-Dialog-, Bark- und Idle-Zeilen, die zugehörigen Stadt-NPCs, der Akt-I-Midboss, die 34 Akt-I–III-Questtexte/Items sowie die Story-Bibel von Sloplike werden von alten Cinderreach-Reskins auf echte Tech-Milieu-Karikaturen umgestellt, die in Ton und Pointe nahtlos auf die vier CEO-Bosse (Musk, RAM Altman, Maude/Amodei, Jensen) hinführen. Gleichzeitig werden die synthetischen Stimmprofile (`docs/audio/voices.json`) angepasst und alle geänderten deutschen Voice-Clips lokal per Qwen3-TTS neu gerendert und per Transkriptions-QA geprüft.

## Ist-Befunde

- B1 Die 16 CEO-Boss-Zeilen (`LocCatalog.Musk.cs`, `LocCatalog.ActFour.cs`, `LocCatalog.Story.cs` Z. 212–222) liefern scharfe Tech-/KI-Satire; alle 242 übrigen Zeilen in `sandbox/Assets/Scripts/Localization/LocCatalog.Dialog.cs` tragen noch den ernsten Cinderreach-Ton inkl. verwaister Taktmutter-Referenz (`dlg.h3.talk.jorin.5`).
- B2 `docs/audio/voices.json` enthält für `ottilie`, `ilsabe`, `jorin`, `merle`, `narrator`, `abbot` und `glasswright` noch traurige Mittelalter-Stimmprofile (u. a. 70-jähriger Großvater für RAM Altmans Kampfbarks `bark.glasswright.*`).
- B3 Die 34 Akt-I–III-Quests und NPC-/Item-Anzeigenamen in `LocCatalog.Story.cs` (`Otti`, `Ilsa`, `Jorin`, `Merle`, `Der Hohle Admin`, `Dreher`, `Tamm`) sowie `docs/story-bible.md` spiegeln noch den alten Ton.
- B4 Beide lokale GPUs (RTX 3060 Ti 8 GB, RTX 5070 Ti 16 GB) und die Qwen3-TTS-/faster-whisper-Venvs (`~/unsloth-boxes/voice-tts/.venv`, `~/models/voice/stt-server/.venv`) stehen bereit.

## Entscheidungen

- D1 Neue Besetzung (Eigner-Greenlight `act1-redesign.md` + `act2-3-redesign.md`): `ottilie` → **Linus „RTFM“**, `ilsabe` → **Marc „100x“**, `jorin` → **Steve „Teardown“**, `merle` → **Ilya „Scale“**, `abbot` → **Der Geister-Pilot** (`xX_HardcoreCarry_Xx`), schriftliche Compliance → **Prüfer Opt-In**, Akt-II-Nebenfigur `Tamm` → **Greg**. Interne `StoryIds.*` und `StoryCatalog`-IDs/Objectives bleiben unverändert (`Q-M0`, kein Save-Bruch).
- D2 Alle 242 Nicht-Boss-Zeilen aus den freigegebenen Tabellen `act1-redesign.md` (139 Zeilen) und `act2-3-redesign.md` (103 Zeilen) werden 1:1 in `LocCatalog.Dialog.cs` (DE + sinngetreue EN-Fassung) übernommen; die 16 CEO-Boss-Zeilen bleiben unverändert.
- D3 `docs/audio/voices.json` erhält passende trockene Satire-Stimmprofile für `ottilie` (Linus), `ilsabe` (Marc), `jorin` (Steve), `merle` (Ilya), `narrator`, `abbot` (Geister-Pilot) und `glasswright` (RAM-Altman-Kampfstimme); alle 7 Referenzen und alle 242 Clips werden lokal per Qwen3-TTS neu gerendert und per `qa_transcribe.py` geprüft.
- D4 Quest-Titel/-Zusammenfassungen/-Ziele/-Items in `LocCatalog.Story.cs`, zugehörige UI-Strings (`LocCatalog.Names.cs`, `LocCatalog.Session.cs`, `LocCatalog.Vendor.cs`, `LocCatalog.Smith.cs`, `LocCatalog.Class.cs`, `LocCatalog.Inv.cs`), `docs/story-bible.md` und `docs/quest-inventory.{json,md}` werden im selben Durchlauf angeglichen.

- D5 Eigner-Review 2026-12-10 vor dem Render (Textpass): Wendung 3 wird vor H9 nicht mehr ausgesprochen (`bark.sehglas.find`, `bark.h7.done`, `dlg.h18.talk.merle.3`), `h9.talk.merle.5` (`!n4`) verweist wieder auf Greg, Doppelpointen entfernt (Regal, Greg-Intro, Wafer vor Monitor), N12 einheitlich „Rollkoffer“, Maudes Papier bleibt vierzig Seiten und nur der Anhang wächst (200 → 400), weniger 5070-Ti-/Abo-Wiederholungen, Signaturzeilen (Linus „Talk is cheap“/Userspace, „Danke, Steve.“, Marc „Zeit zu bauen“), Crew in Bangalore bekommt in `h9.talk.ottilie.3` das letzte Wort. Die 700 Euro bleiben (Intro-Kanon).
- D6 Aussprache: `docs/audio/voices.json:pronounce` buchstabiert Akronyme und Zahlen nur für die TTS (`5070 Ti` → „fünfzig-siebzig Tai“, `KI` → „Ka-I“, `AI`/`AGI`/`SI` englisch, `FSD`, `LED`, `RAM`/`VRAM`, `GPU`, `IP`, `PR`, `UV`, `PDF`, `VC`, `X`, `Series-B/C`, `Qwen 27B`). Referenzdesign nutzt dieselbe Sprechform, `qa_transcribe.py` wertet die nähere von Katalog- und Sprechform. Dadurch werden zusätzlich 6 Boss-Clips mit unverändertem Text neu gerendert (`bark.altman.2a`, `bark.altman.reveal`, `boss.altman.spawn`, `musk.line.1d`, `musk.line.1f`, `pointe.jensen.4d`); Render auf der RTX 3060 Ti per UUID-Pin (`CUDA_VISIBLE_DEVICES=GPU-6b9ac882-…`).

## Erfolgskriterien

1. Alle 242 Nicht-Boss-Zeilen in `LocCatalog.Dialog.cs` (DE + EN) sowie NPC-/Item-/Quest-Texte (`LocCatalog.Story.cs`, `Names`, `Session`, `Vendor`, `Smith`, `Class`, `Inv`), `docs/story-bible.md` und `docs/quest-inventory.{json,md}` sind auf die freigegebenen Tech-Milieu-Karikaturen umgestellt; `python3 scripts/quest_inventory.py --check` Exit 0 und `python3 scripts/check-quest-coverage.py` 0 offen.
2. Stimmprofile in `docs/audio/voices.json` für alle 7 umgestellten Rollen aktualisiert, 7 neue Referenzen (`docs/audio/voices/<id>/ref.{ogg,txt}`) und alle 242 fehlenden Clips (`sandbox/Assets/AddressableAssets/Voice/<key>.ogg`) lokal per `scripts/voice/render_voices.py --device cuda:0` neu gerendert, per Unity `AddressablesSetup.Ensure` (inkl. `.meta`) registriert; `python3 scripts/check-voice-lines.py` meldet `0` Probleme (`voice lines: 258, problems: 0`) und `scripts/voice/qa_transcribe.py --max-cer 0.25` Exit 0 mit dokumentiertem JSON-Bericht unter `docs/sloplike/voice-qa-tech-satire.json`.
3. Angepasste Sprach-/Katalogtests (`SpracheTests`, `LocalizationTests`, `DiabloMenuPolishTests`, `DiabloMenuPlayTests`, `Akt1OfenTests`) und alle Repo-Gates grün: `python3 ~/scripts/unity-verify.py <worktree> --tests all` Exit 0 (EditMode + PlayMode 0 Fehlschläge), `python3 -m pytest scripts -q` Exit 0, `python3 scripts/check-meta.py` Exit 0, `KayKitAssets.Verify` Exit 0.
4. Eigner-Abnahme im Spiel (Klangbild/Witz der neuen Stimmen & Dialoge): als Eigner-Playtest im Abschlussbericht vermerkt.

## Zu generierende Audio-Assets (TTS-Queue)

Alle stalen Alt-Dateien (7 Referenzen, 242 Clips + `.meta`, 242 Einträge in `docs/audio/voice-lines.lock.json`) sind entfernt (`check-voice-lines.py`: `249` fehlend; die 16 CEO-Boss-Clips sowie 8 Intro-/Brainrot-Clips bleiben unangetastet). Neu zu generieren via `scripts/voice/render_voices.py --device cuda:0`:

| Speaker-ID | Rolle (`voices.json`) | Referenz (`docs/audio/voices/<id>/`) | Clips (`AddressableAssets/Voice/`) |
|---|---|---|---|
| `ottilie` | Linus „RTFM“, Kernel-Grantler (Seed 41) | `ref.ogg` + `ref.txt` | 102 |
| `ilsabe` | Marc „100x“, VC-Broker (Seed 42) | `ref.ogg` + `ref.txt` | 46 |
| `merle` | Ilya „Scale“, Ex-Chef-Forscher (Seed 44) | `ref.ogg` + `ref.txt` | 41 |
| `jorin` | Steve „Teardown“, Hardware-Prüfer (Seed 43) | `ref.ogg` + `ref.txt` | 34 |
| `narrator` | Erzähler (Seed 45) | `ref.ogg` + `ref.txt` | 15 |
| `abbot` | Der Geister-Pilot, Account-Booster (Seed 46) | `ref.ogg` + `ref.txt` | 2 (`bark.abbot.phase2`, `bark.abbot.death`) |
| `glasswright` | RAM Altman Kampfstimme (Seed 21) | `ref.ogg` + `ref.txt` | 2 (`bark.glasswright.phase2`, `bark.glasswright.death`) |
| **Gesamt** | **7 Rollen** | **7 Referenzen (14 Dateien)** | **242 Clips (+ `.ogg.meta` + Lock + Addressables)** |

Befehlsfolge für den späteren Render-Lauf (GPU 0, `RTX 3060 Ti`):
1. `~/unsloth-boxes/voice-tts/.venv/bin/python scripts/voice/render_voices.py --device cuda:0`
2. `python3 scripts/check-voice-lines.py` (erwartet: `voice lines: 258, problems: 0`)
3. `~/models/voice/stt-server/.venv/bin/python scripts/voice/qa_transcribe.py --max-cer 0.25 --json docs/sloplike/voice-qa-tech-satire.json` (Ausreißer via `--only <key> --force --seed-offset N` nachrendern)
4. Unity-Import: erst `-executeMethod AddressablesSetup.Ensure` (registriert die neuen Clips; ohne das liefert `StoryVoice.Clip` im Batchmode `null` und `BossIntroTimelineBuilder.Build` wirft in Z. 32 eine NullReferenceException), dann `Cutscene_BossIntro.playable` neu binden (`rm sandbox/Assets/AddressableAssets/Cutscene_BossIntro.playable`, `.meta` behalten für stabile GUID, + `-executeMethod BossIntroTimelineBuilder.Build`, damit `dlg.h2.offer.2.ogg` verknüpft und auf die neue Clip-Länge getimt ist), danach erneut `AddressablesSetup.Ensure` + `python3 scripts/check-meta.py`
5. Finales Verify-Gate: `python3 ~/scripts/unity-verify.py <worktree> --tests all`, `python3 -m pytest scripts -q`, `KayKitAssets.Verify`, `check-meta.py`, danach `agent-workspace.py land`

## Nicht-Ziele

- Keine Änderungen an den 16 bestehenden CEO-Boss-Zeilen (`LocCatalog.Musk.cs`, `LocCatalog.ActFour.cs`, `bark.altman.*`, `bark.maude.*`, `boss.altman.spawn`, `boss.amodei.spawn`) oder der Intro-Cutscene (`LocCatalog.Intro.cs`).
- Keine Save-Migration, keine Änderungen an `StoryIds.*`-Konstanten oder Quest-Ablauflogik (`StoryModel.cs` bleibt unverändert).
- Keine neuen 3D-NPC-Modelle oder Szenen-Rebuilds.

## Abhängigkeiten

- Lokale Qwen3-TTS-Umgebung (`~/unsloth-boxes/voice-tts/.venv`) und Whisper-QA-Umgebung (`~/models/voice/stt-server/.venv`) auf GPU/CPU.
