#!/usr/bin/env python3
"""Render the painted boss title cards (sloplike-boss-intro-spektakel, D2/D6).

One transparent PNG per boss and language under
sandbox/Assets/AddressableAssets/BossTitles/<boss>_<lang>.png. The lettering
uses the OFL display face in scripts/boss_titles/ and gets an ink look:
paint splash behind the name, rough brush edges, grain, a heavy outline and a
hard offset shadow. Fixed seeds make every run byte-stable for the same Pillow.

Usage: python3 scripts/make_boss_titles.py [--out DIR]
"""
from __future__ import annotations

import argparse
import math
import random
from pathlib import Path

from PIL import Image, ImageChops, ImageDraw, ImageFilter, ImageFont

REPO = Path(__file__).resolve().parents[1]
FONT = REPO / "scripts" / "boss_titles" / "Bangers-Regular.ttf"
OUT_DIR = REPO / "sandbox" / "Assets" / "AddressableAssets" / "BossTitles"
SIZE = (1024, 384)
LANGS = ("de", "en")

# Names mirror LocCatalog (name.enemy.* / npc.musk.name). Colours: fill top,
# fill bottom, splash. Keep in sync with BossTitleCard.Accent in Unity.
BOSSES = {
    "abbot": {"de": "Der Geister-Pilot", "en": "The Ghost Pilot",
              "colors": ((160, 255, 240), (40, 190, 210), (20, 70, 90)), "seed": 11},
    "musk": {"de": "Musk", "en": "Musk",
             "colors": ((255, 226, 90), (255, 96, 24), (120, 20, 10)), "seed": 23},
    "glasswright": {"de": "RAM Altman", "en": "RAM Altman",
                    "colors": ((235, 250, 255), (120, 200, 255), (24, 50, 110)), "seed": 37},
    "thewes": {"de": "Maude", "en": "Maude",
               "colors": ((255, 190, 255), (190, 80, 255), (60, 16, 90)), "seed": 41},
    "jensen": {"de": "Lederjacken-Leviathan", "en": "Leather Leviathan",
               "colors": ((210, 255, 120), (100, 200, 20), (25, 60, 10)), "seed": 53},
}


def _lines(text: str) -> str:
    """Long names break into two balanced lines at a space or after a hyphen."""
    if len(text) <= 12:
        return text
    best = None
    for i, ch in enumerate(text):
        if ch in " -":
            a, b = (text[:i + 1], text[i + 1:]) if ch == "-" else (text[:i], text[i + 1:])
            score = max(len(a), len(b))
            if best is None or score < best[0]:
                best = (score, a + "\n" + b)
    return best[1] if best else text


def _fit_font(text: str, max_w: int, max_h: int) -> ImageFont.FreeTypeFont:
    size = 220
    while size > 40:
        font = ImageFont.truetype(str(FONT), size)
        probe = ImageDraw.Draw(Image.new("L", (1, 1)))
        l, t, r, b = probe.multiline_textbbox((0, 0), text, font=font, stroke_width=size // 14,
                                              align="center", spacing=-size // 10)
        if r - l <= max_w and b - t <= max_h:
            return font
        size -= 6
    return ImageFont.truetype(str(FONT), size)


def _splash(rng: random.Random, color, bbox) -> Image.Image:
    """Irregular paint blob around the lettering plus flung droplets."""
    w, h = SIZE
    mask = Image.new("L", SIZE, 0)
    d = ImageDraw.Draw(mask)
    l, t, r, b = bbox
    cx, cy = (l + r) / 2, (t + b) / 2
    span_x, span_y = min((r - l) / 2 + 40, w / 2 - 130), (b - t) / 2 + 18
    for _ in range(46):
        px = cx + rng.uniform(-span_x, span_x)
        py = cy + rng.uniform(-span_y, span_y) * 0.8
        rx, ry = rng.uniform(40, 120), rng.uniform(24, 70)
        d.ellipse((px - rx, py - ry, px + rx, py + ry), fill=255)
    for _ in range(70):  # droplets flung outwards
        ang = rng.uniform(0, math.tau)
        dist = rng.uniform(1.0, 1.45)
        px = cx + math.cos(ang) * span_x * dist
        py = cy + math.sin(ang) * span_y * dist * 1.2
        rad = rng.uniform(2, 11)
        d.ellipse((px - rad, py - rad, px + rad, py + rad), fill=255)
    mask = mask.filter(ImageFilter.GaussianBlur(9)).point(lambda v: 255 if v > 120 else 0)
    mask = _roughen(mask, rng, 0.5)
    layer = Image.new("RGBA", SIZE, color + (0,))
    layer.putalpha(mask.point(lambda v: v * 240 // 255))
    return layer


def _roughen(mask: Image.Image, rng: random.Random, amount: float) -> Image.Image:
    """Brush edges: threshold the mask after adding blurred noise."""
    noise = _noise(rng).filter(ImageFilter.GaussianBlur(1.2))
    soft = mask.filter(ImageFilter.GaussianBlur(2.2))
    mixed = ImageChops.add(soft, noise.point(lambda v: int((v - 128) * amount)), 1.0, 0)
    return mixed.point(lambda v: 255 if v > 118 else 0)


def _noise(rng: random.Random) -> Image.Image:
    """Seeded uniform noise (Image.effect_noise uses the unseeded C RNG)."""
    return Image.frombytes("L", SIZE, rng.randbytes(SIZE[0] * SIZE[1]))


def _gradient(top, bottom, bbox) -> Image.Image:
    w, h = SIZE
    img = Image.new("RGBA", SIZE)
    t, b = bbox[1], max(bbox[3], bbox[1] + 1)
    px = img.load()
    for y in range(h):
        k = min(1.0, max(0.0, (y - t) / (b - t)))
        c = tuple(int(top[i] + (bottom[i] - top[i]) * k) for i in range(3)) + (255,)
        for x in range(w):
            px[x, y] = c
    return img


def render(boss: str, lang: str) -> Image.Image:
    spec = BOSSES[boss]
    text = _lines(spec[lang].upper())
    top, bottom, splash = spec["colors"]
    rng = random.Random(spec["seed"] * 7 + LANGS.index(lang))
    font = _fit_font(text, SIZE[0] - 160, SIZE[1] - 110)
    stroke = max(6, font.size // 14)
    opts = {"font": font, "align": "center", "spacing": -font.size // 10}

    text_mask = Image.new("L", SIZE, 0)
    td = ImageDraw.Draw(text_mask)
    l, t, r, b = td.multiline_textbbox((0, 0), text, **opts)
    ox, oy = (SIZE[0] - (r - l)) // 2 - l, (SIZE[1] - (b - t)) // 2 - t
    td.multiline_text((ox, oy), text, fill=255, **opts)
    outline_mask = Image.new("L", SIZE, 0)
    ImageDraw.Draw(outline_mask).multiline_text((ox, oy), text, fill=255,
                                                stroke_width=stroke, stroke_fill=255, **opts)
    bbox = outline_mask.getbbox() or (0, 0, *SIZE)

    canvas = Image.new("RGBA", SIZE, (0, 0, 0, 0))
    canvas = Image.alpha_composite(canvas, _splash(rng, splash, bbox))

    shadow = Image.new("RGBA", SIZE, (0, 0, 0, 0))
    shadow.putalpha(outline_mask)
    canvas = Image.alpha_composite(canvas, ImageChops.offset(shadow, 10, 12))

    outline = Image.new("RGBA", SIZE, (12, 8, 6, 0))
    outline.putalpha(_roughen(outline_mask, rng, 0.35))
    canvas = Image.alpha_composite(canvas, outline)

    fill = _gradient(top, bottom, bbox)
    grain = _noise(rng).filter(ImageFilter.GaussianBlur(0.8))
    shade = grain.point(lambda v: 255 - max(0, 128 - v))
    fill = Image.merge("RGBA", (*[ImageChops.multiply(c, shade) for c in fill.split()[:3]], text_mask))
    canvas = Image.alpha_composite(canvas, fill)

    # Highlight streak on the upper third of the letters (painted shine).
    shine_mask = ImageChops.multiply(text_mask, _band(bbox))
    shine = Image.new("RGBA", SIZE, (255, 255, 255, 0))
    shine.putalpha(shine_mask.point(lambda v: v * 110 // 255))
    canvas = Image.alpha_composite(canvas, shine)

    return canvas.rotate(-3.5, resample=Image.BICUBIC, center=(SIZE[0] / 2, SIZE[1] / 2))


def _band(bbox) -> Image.Image:
    band = Image.new("L", SIZE, 0)
    t, b = bbox[1], bbox[3]
    ImageDraw.Draw(band).rectangle((0, t + (b - t) * 0.18, SIZE[0], t + (b - t) * 0.34), fill=255)
    return band.filter(ImageFilter.GaussianBlur(3))


def main() -> int:
    ap = argparse.ArgumentParser(description=__doc__)
    ap.add_argument("--out", type=Path, default=OUT_DIR)
    args = ap.parse_args()
    args.out.mkdir(parents=True, exist_ok=True)
    for boss in BOSSES:
        for lang in LANGS:
            path = args.out / f"{boss}_{lang}.png"
            render(boss, lang).save(path, optimize=True)
            print(path.relative_to(REPO) if path.is_relative_to(REPO) else path)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
