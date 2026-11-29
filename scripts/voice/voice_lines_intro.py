"""Sloplike intro narration lines (sloplike-intro-cutscene).

Standalone companion to voice_lines.py (story packet owns that file — do NOT
edit it). Reads the intro beats + brainrot sing-sang lines from
LocCatalog.Intro.cs (German) and yields narrator entries::

    {"key": "intro.beat1.line", "speaker": "narrator", "text": "..."}

German voice files land next to the story clips; with ``-lang en`` the
subtitles stay and the clips stay silent (same rule as StoryVoice).
"""
from __future__ import annotations

import json
import re
from pathlib import Path

REPO = Path(__file__).resolve().parents[2]
INTRO_CS = REPO / "sandbox" / "Assets" / "Scripts" / "Localization" / "LocCatalog.Intro.cs"
VOICES_JSON = REPO / "docs" / "audio" / "voices.json"

_ENTRY = re.compile(r'E\("((?:intro\.|brainrot\.)[^"]+)",\s*"((?:[^"\\]|\\.)*)"')

INTRO_KEYS = [
    "intro.beat1.line",
    "intro.beat2.line",
    "intro.beat3.line",
    "intro.beat4.line",
    "intro.beat5.line",
    "brainrot.tutenfante.line",
    "brainrot.krawallina.line",
    "brainrot.schlappo.line",
]


def _unescape_cs(raw: str) -> str:
    return raw.replace('\\"', '"').replace("\\\\", "\\").replace("\\n", "\n")


def catalog_texts() -> dict[str, str]:
    texts: dict[str, str] = {}
    for key, de in _ENTRY.findall(INTRO_CS.read_text(encoding="utf-8")):
        texts[key] = _unescape_cs(de)
    return texts


def lines() -> list[dict[str, str]]:
    texts = catalog_texts()
    return [{"key": k, "speaker": "narrator", "text": texts.get(k, "")} for k in INTRO_KEYS]


def main() -> None:
    entries = lines()
    missing = [e["key"] for e in entries if not e["text"]]
    if missing:
        raise SystemExit(f"missing intro texts: {missing}")
    print(json.dumps(entries, ensure_ascii=False, indent=2))


if __name__ == "__main__":
    main()
