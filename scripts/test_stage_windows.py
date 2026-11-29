"""stage-windows.sh only replaces the legacy install when staging the real game folder."""
import os
import subprocess
from pathlib import Path

SCRIPT = Path(__file__).resolve().parent / "stage-windows.sh"


def _stage(tmp_path: Path, dest_name: str) -> tuple[subprocess.CompletedProcess, Path]:
    src = tmp_path / "builds" / "sloplike-windows"
    (src / "sloplike_Data").mkdir(parents=True)
    (src / "sloplike.exe").write_text("exe")
    (src / "sloplike_Data" / "level0").write_text("lvl")
    games = tmp_path / "Games"
    legacy = games / "cinderreach"
    legacy.mkdir(parents=True)
    (legacy / "keep.txt").write_text("installed")
    env = dict(os.environ, STAGE_SRC=str(src), STAGE_DEST=str(games / dest_name),
               PATH="/usr/bin:/bin")  # no tasklist.exe: the lock check is skipped
    return subprocess.run(["bash", str(SCRIPT)], env=env, capture_output=True, text=True), legacy


def test_wip_stage_keeps_the_legacy_install(tmp_path):
    run, legacy = _stage(tmp_path, "sloplike-wip")
    assert run.returncode == 0, run.stderr
    assert (legacy / "keep.txt").exists()


def test_real_install_stage_replaces_the_legacy_folder(tmp_path):
    run, legacy = _stage(tmp_path, "sloplike")
    assert run.returncode == 0, run.stderr
    assert not legacy.exists()
