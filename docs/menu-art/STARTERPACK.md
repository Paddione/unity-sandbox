# Sloplike · Menü- und Inventargrafik

Die Blender-Quellen liegen unter `art-src/industrial-gear`. Sie rendern direkt in `sandbox/Assets/AddressableAssets/MenuArt`. Dort lädt Unity die Bilder unter ihren bestehenden Sprite-Adressen. Die [Bildtafel](../sloplike/industrial-art/inventory.webp) zeigt die Symbole und Porträts zusammen.

## Aus dem Repository-Root rendern

```bash
blender -b --factory-startup --python-exit-code 1 -P art-src/industrial-gear/trauma_cartridge.py
blender -b --factory-startup --python-exit-code 1 -P art-src/industrial-gear/equipment.py
python3 scripts/check-meta.py
```

Die Druckkartusche liefert das Heilsymbol. Der zweite Aufruf erzeugt Ausrüstung, Porträts, die zwanzig Fähigkeitssymbole und den Hintergrund des Startmenüs. Die älteren Blender-Skripte in diesem Dokumentationsordner gehören zum früheren Cinderreach-Entwurf.
