#!/usr/bin/env python3
"""Loudness gate for Sloplike audio (goal sloplike-audio-mix, criterion 4).

Measures every file of each mix bus (music, ambience, sfx, voice) with ffmpeg's EBU R128 filter
(integrated loudness, loudness range, true peak) and compares against
docs/sloplike/audio-targets.json. ffmpeg comes from PATH, else from the static binary that the
`imageio_ffmpeg` package ships.

Usage::

    python3 scripts/audio_loudness.py                 # measure, print, write the report
    python3 scripts/audio_loudness.py --check         # exit 1 when any file misses its band
    python3 scripts/audio_loudness.py --normalize music ambience
        # scale 16-bit PCM WAVs of those categories to the band centre (peak-limited)

Short files (below a category's ``min_integrated_s``) only get the true-peak check: the R128
integrated value needs at least one 400 ms gating block.
"""
from __future__ import annotations

import argparse
import array
import glob
import json
import math
import os
import re
import shutil
import subprocess
import sys
import wave
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
TARGETS = ROOT / "docs" / "sloplike" / "audio-targets.json"
REPORT = ROOT / "docs" / "sloplike" / "audio-mix" / "loudness.json"

_SUMMARY = re.compile(
    r"Integrated loudness:\s*I:\s*(?P<i>-?[\d.]+|-inf) LUFS.*?"
    r"Loudness range:\s*LRA:\s*(?P<lra>-?[\d.]+) LU.*?"
    r"True peak:\s*Peak:\s*(?P<tp>-?[\d.]+|-inf) dBFS",
    re.S,
)


def find_ffmpeg() -> str | None:
    exe = shutil.which("ffmpeg")
    if exe:
        return exe
    try:
        import imageio_ffmpeg  # type: ignore

        exe = imageio_ffmpeg.get_ffmpeg_exe()
        return exe if exe and os.path.exists(exe) else None
    except Exception:
        return None


def _num(text: str) -> float:
    return -math.inf if text == "-inf" else float(text)


def parse_ebur128(output: str) -> dict:
    """Reads the final ``Summary`` block of ``-af ebur128=peak=true`` stderr output."""
    idx = output.rfind("Summary:")
    if idx < 0:
        raise ValueError("ebur128 output has no Summary block")
    m = _SUMMARY.search(output, idx)
    if not m:
        raise ValueError("ebur128 Summary block not parseable")
    return {"integrated": _num(m["i"]), "lra": float(m["lra"]), "true_peak": _num(m["tp"])}


def measure(ffmpeg: str, path: Path) -> dict:
    proc = subprocess.run(
        [ffmpeg, "-hide_banner", "-nostats", "-i", str(path), "-af", "ebur128=peak=true", "-f", "null", "-"],
        capture_output=True,
        text=True,
        check=False,
    )
    if proc.returncode != 0:
        raise RuntimeError(f"ffmpeg failed on {path}: {proc.stderr[-400:]}")
    m = parse_ebur128(proc.stderr)
    dur = re.search(r"Duration: (\d+):(\d+):([\d.]+)", proc.stderr)
    m["duration_s"] = (int(dur[1]) * 3600 + int(dur[2]) * 60 + float(dur[3])) if dur else None
    return m


def judge(m: dict, target: dict) -> list[str]:
    """Problems of one measurement against one category target (empty = within)."""
    problems = []
    lo, hi = target["integrated"]
    short = m.get("duration_s") is not None and m["duration_s"] < target.get("min_integrated_s", 0.0)
    if not short and not (lo <= m["integrated"] <= hi):
        problems.append(f"integrated {m['integrated']:.1f} LUFS outside [{lo}, {hi}]")
    if m["true_peak"] > target["true_peak_max"]:
        problems.append(f"true peak {m['true_peak']:.1f} dBFS above {target['true_peak_max']}")
    return problems


def load_targets(path: Path = TARGETS) -> dict:
    return json.loads(Path(path).read_text(encoding="utf-8"))


def category_files(root: Path, cat: dict) -> list[Path]:
    files: set[Path] = set()
    for pattern in cat["glob"]:
        files.update(Path(p) for p in glob.glob(str(root / pattern)))
    for pattern in cat.get("exclude", []):
        files.difference_update(Path(p) for p in glob.glob(str(root / pattern)))
    return sorted(files)


def correction(m: dict, cat: dict, margin: float = 0.3) -> tuple[float, bool]:
    """(gain dB, limit) that moves one file into its band.

    ``centre`` mode aims at the band centre. ``minimal`` mode moves only files outside the band,
    to 0.5 LU inside the nearer edge, and otherwise only pulls the true peak under the ceiling.
    ``limit`` is True when the loudness gain would push the true peak past the ceiling: the
    rewrite then runs an oversampled limiter. ``margin`` is the dB kept under the ceiling (lossy
    re-encoding overshoots, so OGG files use more).
    """
    lo, hi = cat["integrated"]
    headroom = cat["true_peak_max"] - margin - m["true_peak"]
    short = m.get("duration_s") is not None and m["duration_s"] < cat.get("min_integrated_s", 0.0)
    if short or math.isinf(m["integrated"]):
        gain = 0.0
    elif cat.get("normalize", "minimal") == "centre":
        gain = (lo + hi) / 2 - m["integrated"]
    else:
        gain = min(max(m["integrated"], lo + 0.5), hi - 0.5) - m["integrated"]
    if gain <= headroom:
        return gain, False
    if gain <= 0.0 or short or math.isinf(m["integrated"]):
        return headroom, False  # pure peak trim
    return gain, True


def _sample_rate(ffmpeg: str, path: Path) -> int:
    probe = subprocess.run([ffmpeg, "-hide_banner", "-i", str(path)], capture_output=True, text=True, check=False)
    hz = re.search(r"Audio: .*?(\d+) Hz", probe.stderr)
    return int(hz[1]) if hz else 48000


def _rewrite(ffmpeg: str, path: Path, gain_db: float, limit_dbtp: float | None) -> None:
    """Re-renders one file with gain (and a 4x-oversampled limiter) in its own format."""
    chain = [f"volume={gain_db:.2f}dB"]
    if limit_dbtp is not None:
        lin = 10 ** ((limit_dbtp - 0.5) / 20)
        rate = _sample_rate(ffmpeg, path)
        chain += [f"aresample={rate * 4}", f"alimiter=limit={lin:.4f}:level=false:attack=2:release=40",
                  f"aresample={rate}"]
    codec = ["-c:a", "pcm_s16le"] if path.suffix.lower() == ".wav" else ["-c:a", "libvorbis", "-q:a", "6"]
    tmp = path.with_name(path.stem + ".tmp" + path.suffix)
    subprocess.run([ffmpeg, "-hide_banner", "-loglevel", "error", "-y", "-i", str(path), "-af", ",".join(chain),
                    *codec, "-map_metadata", "-1", str(tmp)], check=True)
    os.replace(tmp, path)


def _update_sfx_lock(root: Path, path: Path) -> None:
    """Keeps docs/audio/sfx.lock.json peak/rms truthful after a WAV was rescaled."""
    lock_path = root / "docs" / "audio" / "sfx.lock.json"
    if not lock_path.exists():
        return
    lock = json.loads(lock_path.read_text(encoding="utf-8"))
    entry = lock.get("clips", {}).get(path.stem)
    if entry is None:
        return
    with wave.open(str(path), "rb") as r:
        data = array.array("h", r.readframes(r.getnframes()))
    if sys.byteorder == "big":
        data.byteswap()
    peak = max((abs(x) for x in data), default=0) / 32768.0
    rms = math.sqrt(sum(x * x for x in data) / max(1, len(data))) / 32768.0
    entry["peak_dbfs"] = round(20 * math.log10(max(peak, 1e-9)), 2)
    entry["rms_dbfs"] = round(20 * math.log10(max(rms, 1e-9)), 2)
    entry["clipped"] = sum(1 for x in data if abs(x) >= 32767)
    lock_path.write_text(json.dumps(lock, indent=1, ensure_ascii=False) + "\n", encoding="utf-8")


def normalize(ffmpeg: str, root: Path, targets: dict, names: list[str]) -> None:
    """Applies :func:`correction` to every file of the given categories; a second pass catches
    the peak shift of limiting and lossy re-encoding."""
    for name in names:
        cat = targets["categories"][name]
        for path in category_files(root, cat):
            for _ in range(3):
                m = measure(ffmpeg, path)
                if not judge(m, cat) and cat.get("normalize") != "centre":
                    break
                gain, limit = correction(m, cat, 0.3 if path.suffix.lower() == ".wav" else 0.8)
                if abs(gain) < 0.1 and not limit:
                    break
                _rewrite(ffmpeg, path, gain, cat["true_peak_max"] if limit else None)
                print(f"normalize {name}: {path.relative_to(root)} {gain:+.1f} dB{' +limit' if limit else ''}")
            if path.suffix.lower() == ".wav":
                _update_sfx_lock(root, path)


def main(argv: list[str] | None = None) -> int:
    ap = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    ap.add_argument("--check", action="store_true", help="exit 1 when a file misses its band")
    ap.add_argument("--report", default=str(REPORT), help="JSON report path")
    ap.add_argument("--targets", default=str(TARGETS))
    ap.add_argument("--normalize", nargs="*", metavar="CATEGORY", help="normalize WAVs of these categories first")
    args = ap.parse_args(argv)

    ffmpeg = find_ffmpeg()
    if ffmpeg is None:
        print("audio_loudness: no ffmpeg (PATH or imageio_ffmpeg)", file=sys.stderr)
        return 2
    targets = load_targets(Path(args.targets))
    if args.normalize:
        normalize(ffmpeg, ROOT, targets, args.normalize)

    report: dict = {"targets": str(Path(args.targets).relative_to(ROOT)) if Path(args.targets).is_relative_to(ROOT) else args.targets,
                    "categories": {}}
    failures = []
    for name, cat in targets["categories"].items():
        files = category_files(ROOT, cat)
        entries = []
        for path in files:
            m = measure(ffmpeg, path)
            problems = judge(m, cat)
            rel = str(path.relative_to(ROOT))
            entries.append({"file": rel, **{k: (None if isinstance(v, float) and math.isinf(v) else v)
                                            for k, v in m.items()}, "problems": problems})
            failures.extend(f"{name}: {rel}: {p}" for p in problems)
        ints = sorted(e["integrated"] for e in entries
                      if e["integrated"] is not None
                      and (e["duration_s"] or 0) >= cat.get("min_integrated_s", 0.0))
        report["categories"][name] = {
            "files": len(entries),
            "median_integrated": ints[len(ints) // 2] if ints else None,
            "max_true_peak": max((e["true_peak"] for e in entries if e["true_peak"] is not None), default=None),
            "failing": sum(1 for e in entries if e["problems"]),
            "entries": entries,
        }
        c = report["categories"][name]
        print(f"{name:9s} files={c['files']:3d} median I={c['median_integrated']} LUFS "
              f"max TP={c['max_true_peak']} dBFS failing={c['failing']}")

    out = Path(args.report)
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(report, indent=1) + "\n", encoding="utf-8")
    for f in failures:
        print("  FAIL " + f, file=sys.stderr)
    if args.check and failures:
        return 1
    return 0


if __name__ == "__main__":
    sys.exit(main())
