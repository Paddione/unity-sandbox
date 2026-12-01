#!/usr/bin/env python3
"""Gate: count remaining Cinderreach references (sloplike-rebrand S1).

Counts case-insensitive `cinderreach` hits in tracked content
(`git grep -il cinderreach`) plus tracked file names containing
`cinderreach` (`git ls-files`), minus the D5 allowlist. Stdlib only.

Usage:
  python3 scripts/check_no_cinderreach.py          # list leftovers, exit 1 when > 0
  python3 scripts/check_no_cinderreach.py --count  # print the number only (exit 0 always)
"""
import fnmatch
import subprocess
import sys

ALLOWLIST = [
    "docs/*.jsonl",
    "docs/*-run-log.md",
    "docs/dev-journal.md",
    "docs/decision-log.md",
    "docs/cinderreach-equipment-shots/*",
    "docs/cinderreach-inventory-shots/*",
    "docs/menu-art/refs/cinderreach-startup-concept.jpg",
    # Read-only / immutable: story source owned by sloplike-story-rewrite,
    # Windows run evidence, binary with an embedded temp path (never hand-edit).
    "docs/story-bible.md",
    "docs/sloplike/*.log",
    "sandbox/Assets/Art/LocalArtPilot/Quadruped.fbx",
    # Compatibility layer (D4): the migration and its tests must name the legacy files/keys.
    "sandbox/Assets/Scripts/Save/LegacyDataMigration.cs",
    "sandbox/Assets/Tests/EditMode/LegacyDataMigrationTests.cs",
    "sandbox/Assets/Tests/EditMode/SloplikeBrandingTests.cs",
    # D4 cleanup: stage-windows.sh must name the legacy Games\cinderreach folder to remove it.
    "scripts/stage-windows.sh",
    # ... and its test stages a fake legacy folder of that name.
    "scripts/test_stage_windows.py",
    "scripts/check_no_cinderreach.py",
    "scripts/test_check_no_cinderreach.py",
    ".agents/plans/sloplike-rebrand/*",
    ".agents/goals/sloplike-rebrand/*",
]


def allowed(path):
    return any(fnmatch.fnmatch(path, pat) for pat in ALLOWLIST)


def git_lines(*args):
    out = subprocess.run(
        ["git"] + list(args), capture_output=True, text=True, check=False
    )
    if out.returncode not in (0, 1):
        raise RuntimeError(f"git {' '.join(args)} failed: {out.stderr.strip()}")
    return [l for l in out.stdout.splitlines() if l.strip()]


def leftovers():
    hits = set()
    for line in git_lines("grep", "-il", "cinderreach"):
        # git grep prints path[:line]; with -l it prints just the path.
        hits.add(line.split(":")[0])
    for line in git_lines("ls-files"):
        if "cinderreach" in line.lower():
            hits.add(line)
    return sorted(p for p in hits if not allowed(p))


def main(argv):
    left = leftovers()
    if len(argv) > 1 and argv[1] == "--count":
        print(len(left))
        return 0
    for path in left:
        print(path)
    if left:
        print(f"check_no_cinderreach: {len(left)} leftover(s)", file=sys.stderr)
        return 1
    print("check_no_cinderreach: OK (0 leftovers)")
    return 0


if __name__ == "__main__":
    raise SystemExit(main(sys.argv))
