# Progress: sloplike-ui-menues

Prozent: 100 %

## Erledigt
- Artboards: sieben Menü-Artboards auf der Seite „Menüs“ im Canvas `JHgZfCWrHt6N8P1cdHwR4G`, vom Eigner freigegeben (2026-12-09).
- Spec: `docs/ui-redesign/menues-spec.md` (Bausteine, Maße, Farben je Panel, Abweichungen: eine Klassenkarte wegen Einzelheld, Anzeige-Tab mit vorhandenen Einstellungen statt FPS-Limit).
- Umsetzung: `HudChrome.Menu.cs`, `MenuSettingsPanel.cs`, ClassSelectUI, PauseMenuUI, AccountPanel, JoinPanel, MainMenu, PauseMenu auf Cinzel/Alegreya und Menü-Bausteine; LegacyRuntime entfernt.
- Shots: Windows-Shotcheck `-menu-shots`, 1920×1080, vorher 9 Bilder (`docs/ui-redesign/menues/before/`), nachher 12 Bilder (`docs/ui-redesign/menues/after/`).
- Regression: `unity-verify.py --tests all` EditMode 856/856, PlayMode 513/513 (inkl. 4 neue `MenuRedesignTests`); `KayKitAssets.Verify` Exit 0; `pytest scripts` 89 passed; `check-meta` OK.

## Nächste Schritte
- Keine.

## Offene Punkte
- Keine.
