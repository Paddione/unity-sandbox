#!/usr/bin/env python3
"""balance_check.py — judge an autoplay run against the balance bands (sloplike-balance-progression).

Usage: python3 scripts/balance_check.py <autoplay-result.json> [--targets docs/sloplike/balance-targets.json]
Exit 0 = every measured phase inside its band, 1 = violations (printed), 2 = unreadable input.

Bands live in docs/sloplike/balance-targets.json per difficulty and phase:
  {"schema": 1, "difficulties": {"Normal": {"phases": {"zone1": {"duration_s": [lo, hi],
   "damage_taken": [lo, hi], "hero_level": [lo, hi], "deaths": [0, 0]}, ...},
   "rules": {"no_deaths_before": "boss", "level_never_drops": true,
             "rising": {"metric": "hp_lost_per_min", "phases": ["zone1", "zone2", ...], "tolerance": 0.7}}}}}
"rising" demands a steady curve: each listed phase reaches at least tolerance x the previous one.
A band [lo, hi] is inclusive; a missing metric band is not judged. Phases the run did
not reach are reported as missing.
"""
from __future__ import annotations

import argparse
import json
import sys
from pathlib import Path

DEFAULT_TARGETS = Path(__file__).resolve().parent.parent / "docs" / "sloplike" / "balance-targets.json"
METRICS = ("duration_s", "damage_taken", "damage_dealt", "deaths", "hero_level", "potions", "burst_peak", "hp_lost_per_min")


def judge(result: dict, targets: dict) -> list[str]:
    """Return human-readable violations (empty = pass)."""
    issues: list[str] = []
    if result.get("schema", 1) < 2:
        return [f"schema {result.get('schema')} has no phase metrics (need >= 2)"]
    difficulty = result.get("difficulty", "Normal")
    spec = targets.get("difficulties", {}).get(difficulty)
    if spec is None:
        return [f"no bands for difficulty {difficulty}"]
    metrics = {m["phase"]: m for m in result.get("phase_metrics", [])}
    order = [m["phase"] for m in result.get("phase_metrics", [])]
    for phase, bands in spec.get("phases", {}).items():
        m = metrics.get(phase)
        if m is None:
            issues.append(f"{phase}: not reached")
            continue
        for key, band in bands.items():
            if key not in METRICS:
                continue
            lo, hi = band
            v = m.get(key)
            if v is None or v < lo or v > hi:
                issues.append(f"{phase}: {key}={v} outside [{lo}, {hi}]")
    rules = spec.get("rules", {})
    stop = rules.get("no_deaths_before")
    if stop:
        for phase in order:
            if phase == stop:
                break
            if metrics[phase].get("deaths", 0) > 0:
                issues.append(f"{phase}: {metrics[phase]['deaths']} death(s) before {stop}")
    if rules.get("level_never_drops"):
        prev = 0
        for phase in order:
            lvl = metrics[phase].get("hero_level", 0)
            if lvl < prev:
                issues.append(f"{phase}: hero level dropped {prev} -> {lvl}")
            prev = max(prev, lvl)
    rising = rules.get("rising")
    if rising:
        key, tol = rising["metric"], rising.get("tolerance", 1.0)
        prev_phase, prev = None, None
        for phase in rising["phases"]:
            m = metrics.get(phase)
            if m is None:
                continue
            v = m.get(key, 0)
            if prev is not None and v < prev * tol:
                issues.append(f"{phase}: {key}={v:.2f} drops below {tol} x {prev_phase} ({prev:.2f})")
            prev_phase, prev = phase, v
    return issues


def main(argv=None) -> int:
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("result")
    ap.add_argument("--targets", default=str(DEFAULT_TARGETS))
    args = ap.parse_args(argv)
    try:
        result = json.loads(Path(args.result).read_text(encoding="utf-8"))
        targets = json.loads(Path(args.targets).read_text(encoding="utf-8"))
    except (OSError, ValueError) as e:
        print(f"balance-check: cannot read input: {e}", file=sys.stderr)
        return 2
    issues = judge(result, targets)
    tag = f"{result.get('difficulty', 'Normal')} seed {result.get('seed')}"
    if issues:
        print(f"balance-check: FAIL {tag}")
        for i in issues:
            print(f"  {i}")
        return 1
    print(f"balance-check: PASS {tag} ({len(result.get('phase_metrics', []))} phases)")
    return 0


if __name__ == "__main__":
    sys.exit(main())
