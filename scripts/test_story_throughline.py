"""Beatsheet gate (goal sloplike-story-throughline, criterion 1).

docs/sloplike/story-throughline/beatsheet.md must cover every quest of
docs/quest-inventory.json exactly once, name the narrative predecessor and
successor of each quest, foreshadow every act boss at its act border, and
only cite dialog/quest keys that exist in the localization catalog.
"""
from __future__ import annotations

import json
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
BEATSHEET = ROOT / "docs/sloplike/story-throughline/beatsheet.md"
INVENTORY = ROOT / "docs/quest-inventory.json"
LOC_DIR = ROOT / "sandbox/Assets/Scripts/Localization"

KEY_RE = re.compile(r"`((?:dlg|bark|quest|intro|pointe|boss)\.[A-Za-z0-9_.]+)`")
LOC_KEY_RE = re.compile(r'E\("([^"]+)"')
ACT_BOSSES = ("Musk", "Altman", "Maude", "Jensen")
PROFILE_BOSSES = ("Geister-Pilot", "Musk", "Altman", "Maude", "Jensen")


def _section(text: str, heading: str) -> str:
    start = text.index(f"## {heading}")
    nxt = text.find("\n## ", start + 1)
    return text[start: nxt if nxt >= 0 else len(text)]


def _rows(section: str) -> list[list[str]]:
    rows = []
    for line in section.splitlines():
        line = line.strip()
        if not line.startswith("|") or set(line) <= {"|", "-", " "}:
            continue
        cells = [c.strip() for c in line.strip("|").split("|")]
        rows.append(cells)
    return rows[1:]  # drop the header row


def _quests() -> dict:
    return json.loads(INVENTORY.read_text(encoding="utf-8"))["quests"]


def _beats() -> dict[str, list[str]]:
    rows = _rows(_section(BEATSHEET.read_text(encoding="utf-8"), "Quest-Übergaben"))
    out: dict[str, list[str]] = {}
    for cells in rows:
        assert cells[0] not in out, f"quest {cells[0]} listed twice"
        out[cells[0]] = cells
    return out


def _loc_keys() -> set[str]:
    keys: set[str] = set()
    for f in LOC_DIR.glob("LocCatalog*.cs"):
        keys.update(LOC_KEY_RE.findall(f.read_text(encoding="utf-8")))
    return keys


def test_every_inventory_quest_has_exactly_one_beat():
    assert set(_beats()) == set(_quests())


def test_main_quests_name_predecessor_and_successor():
    quests = set(_quests())
    for qid, cells in _beats().items():
        typ, prev, nxt = cells[2], cells[3], cells[4]
        assert typ in ("Haupt", "Neben"), f"{qid}: unknown type {typ}"
        assert prev == "Start" or prev in quests, f"{qid}: predecessor {prev!r}"
        assert nxt == "Ende" or nxt in quests, f"{qid}: successor {nxt!r}"
        assert cells[5], f"{qid}: no hand-over text"


def test_main_chain_runs_from_start_to_end_without_gaps():
    beats = _beats()
    mains = {q: c for q, c in beats.items() if c[2] == "Haupt"}
    starts = [q for q, c in mains.items() if c[3] == "Start"]
    ends = [q for q, c in mains.items() if c[4] == "Ende"]
    assert starts == ["h1"] and ends == ["h24"]
    for qid, cells in mains.items():
        nxt = cells[4]
        if nxt != "Ende":
            assert beats[nxt][2] == "Haupt", f"{qid} hands over to side quest {nxt}"


def test_every_act_boss_is_foreshadowed_at_an_act_border():
    rows = _rows(_section(BEATSHEET.read_text(encoding="utf-8"), "Aktgrenzen und Boss-Vorahnung"))
    bosses = [cells[1] for cells in rows]
    for boss in ACT_BOSSES:
        assert boss in bosses, f"no act-border foreshadowing for {boss}"
    for cells in rows:
        if cells[1] in ACT_BOSSES:
            assert KEY_RE.search(cells[2]), f"{cells[1]}: foreshadowing cites no line"


def test_boss_profiles_cover_all_five_bosses_with_two_signatures():
    rows = _rows(_section(BEATSHEET.read_text(encoding="utf-8"), "Boss-Profile"))
    names = [cells[0].split(" (")[0] for cells in rows]
    assert names == list(PROFILE_BOSSES)
    for cells in rows:
        assert cells[4] and cells[5] and cells[4] != cells[5], f"{cells[0]}: two distinct signatures"


def test_cited_keys_exist_in_the_catalog():
    keys = _loc_keys()
    cited = set(KEY_RE.findall(BEATSHEET.read_text(encoding="utf-8")))
    # Wildcards like `dlg.h13.talk.ottilie.*` resolve to a prefix.
    missing = sorted(k for k in cited if not (k in keys or (k.endswith(".*") and any(x.startswith(k[:-1]) for x in keys))))
    assert missing == []
