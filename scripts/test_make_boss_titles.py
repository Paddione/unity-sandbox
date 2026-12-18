"""Tests for scripts/make_boss_titles.py (sloplike-boss-intro-spektakel T1)."""
from __future__ import annotations

import importlib.util
from pathlib import Path

import pytest

PIL = pytest.importorskip("PIL")
from PIL import Image  # noqa: E402

HERE = Path(__file__).resolve().parent
spec = importlib.util.spec_from_file_location("make_boss_titles", HERE / "make_boss_titles.py")
mbt = importlib.util.module_from_spec(spec)
spec.loader.exec_module(mbt)

LOC_FILES = sorted((HERE.parent / "sandbox/Assets/Scripts/Localization").glob("LocCatalog*.cs"))
NAME_KEYS = {"abbot": "name.enemy.abbot", "musk": "npc.musk.name", "glasswright": "name.enemy.glasswright",
             "thewes": "name.enemy.thewes", "jensen": "name.enemy.jensen"}


def test_names_match_loc_catalog():
    text = "".join(p.read_text(encoding="utf-8") for p in LOC_FILES)
    for boss, key in NAME_KEYS.items():
        de, en = mbt.BOSSES[boss]["de"], mbt.BOSSES[boss]["en"]
        assert f'E("{key}", "{de}", "{en}")' in text, boss


def test_long_names_break_into_balanced_lines():
    assert mbt._lines("MUSK") == "MUSK"
    assert mbt._lines("LEDERJACKEN-LEVIATHAN") == "LEDERJACKEN-\nLEVIATHAN"
    assert mbt._lines("THE GHOST PILOT") == "THE GHOST\nPILOT"


@pytest.mark.parametrize("boss", sorted(mbt.BOSSES))
def test_render_is_transparent_card_with_ink(boss):
    img = mbt.render(boss, "de")
    assert img.size == mbt.SIZE and img.mode == "RGBA"
    alpha = img.getchannel("A")
    opaque = sum(1 for v in alpha.getdata() if v > 200) / (img.size[0] * img.size[1])
    assert 0.12 < opaque < 0.85, opaque
    assert alpha.getpixel((0, 0)) == 0 and alpha.getpixel((img.size[0] - 1, img.size[1] - 1)) == 0


def test_render_is_deterministic():
    assert mbt.render("musk", "en").tobytes() == mbt.render("musk", "en").tobytes()


def test_committed_pngs_cover_every_boss_and_language():
    for boss in mbt.BOSSES:
        for lang in mbt.LANGS:
            path = mbt.OUT_DIR / f"{boss}_{lang}.png"
            assert path.is_file() and Path(str(path) + ".meta").is_file(), path
            with Image.open(path) as im:
                assert im.size == mbt.SIZE
