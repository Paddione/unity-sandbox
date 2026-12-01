"""Read the pre-migration mesh (including Git LFS content) for authored pivots."""
from pathlib import Path
import subprocess
from tempfile import TemporaryDirectory
from contextlib import contextmanager


BASE = "737bacc813d95a916ccb8063fc90f7a7465935bf"
ROOT = Path(__file__).resolve().parents[2]


@contextmanager
def source_model(path):
    with TemporaryDirectory() as directory:
        source = Path(directory) / path.name
        with source.open("wb") as stream:
            subprocess.run(
                ["git", "-C", str(ROOT), "cat-file", "--filters", f"{BASE}:{path.relative_to(ROOT)}"],
                stdout=stream, check=True,
            )
        yield str(source)



def baseline_files(directory, extension):
    listing = subprocess.check_output(
        ["git", "-C", str(ROOT), "ls-tree", "-r", "--name-only", BASE, "--", str(directory.relative_to(ROOT))],
        text=True,
    )
    return [ROOT / path for path in listing.splitlines() if path.endswith(extension)]
