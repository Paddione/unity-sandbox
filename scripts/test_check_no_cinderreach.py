#!/usr/bin/env python3
"""Tests for scripts/check_no_cinderreach.py (sloplike-rebrand S1). Stdlib only."""
import subprocess
import sys
import tempfile
import unittest
from pathlib import Path

REPO = Path(__file__).resolve().parent.parent
SCRIPT = REPO / "scripts" / "check_no_cinderreach.py"


def run(*args, cwd=REPO):
    return subprocess.run(
        [sys.executable, str(SCRIPT), *args],
        capture_output=True, text=True, cwd=cwd,
    )


def make_repo():
    tmp = tempfile.TemporaryDirectory()
    root = Path(tmp.name)
    subprocess.run(["git", "init", "-q"], cwd=root, check=True)
    subprocess.run(["git", "config", "user.email", "t@t"], cwd=root, check=True)
    subprocess.run(["git", "config", "user.name", "t"], cwd=root, check=True)
    return tmp, root


def commit(root, rel, content):
    p = root / rel
    p.parent.mkdir(parents=True, exist_ok=True)
    p.write_text(content)
    subprocess.run(["git", "add", rel], cwd=root, check=True)
    subprocess.run(["git", "commit", "-qm", "x"], cwd=root, check=True)


class TestGate(unittest.TestCase):
    def test_count_is_number(self):
        r = run("--count")
        self.assertEqual(r.returncode, 0)
        self.assertTrue(r.stdout.strip().isdigit(), r.stdout)

    def test_allowlist_entries_are_skipped(self):
        tmp, root = make_repo()
        try:
            commit(root, "docs/test-runs.jsonl", '{"note":"Cinderreach build"}\n')
            commit(root, "docs/act-one-run-log.md", "Cinderreach run\n")
            commit(root, "docs/dev-journal.md", "Cinderreach\n")
            commit(root, "docs/decision-log.md", "Cinderreach\n")
            r = subprocess.run(
                [sys.executable, str(SCRIPT), "--count"],
                capture_output=True, text=True, cwd=root,
            )
            self.assertEqual(r.returncode, 0)
            self.assertEqual(r.stdout.strip(), "0", r.stdout)
        finally:
            tmp.cleanup()

    def test_content_hit_is_counted(self):
        tmp, root = make_repo()
        try:
            commit(root, "sandbox/x.txt", "hello Cinderreach\n")
            r = subprocess.run(
                [sys.executable, str(SCRIPT), "--count"],
                capture_output=True, text=True, cwd=root,
            )
            self.assertEqual(r.stdout.strip(), "1")
            r2 = subprocess.run(
                [sys.executable, str(SCRIPT)],
                capture_output=True, text=True, cwd=root,
            )
            self.assertEqual(r2.returncode, 1)
            self.assertIn("sandbox/x.txt", r2.stdout)
        finally:
            tmp.cleanup()

    def test_filename_hit_is_counted(self):
        tmp, root = make_repo()
        try:
            commit(root, "sandbox/CinderreachHeroArt.cs", "// clean\n")
            r = subprocess.run(
                [sys.executable, str(SCRIPT), "--count"],
                capture_output=True, text=True, cwd=root,
            )
            self.assertEqual(r.stdout.strip(), "1", r.stdout)
        finally:
            tmp.cleanup()


if __name__ == "__main__":
    unittest.main()
