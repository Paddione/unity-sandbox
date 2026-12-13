"""Pooled median frametime A/B from Windows autoplay logs ([Perf] windows, first skipped).
Usage: python3 perf_ab.py <dir with b1.. (main) and x1.. (branch) logs>."""
import re
import statistics
import sys
from pathlib import Path

RX = re.compile(r"\[Perf\] FPS avg [\d,]+ \((\d+),(\d+) ms/frame\)")


def windows(path):
    vals = [float(f"{a}.{b}") for a, b in RX.findall(Path(path).read_text(errors="replace"))]
    return vals[1:]


def main(d):
    d = Path(d)
    pooled = {"b": [], "x": []}
    for log in sorted(d.glob("[bx][0-9].*")):
        w = windows(log)
        pooled[log.name[0]].extend(w)
        print(f"{log.stem}: {len(w)} windows, median {statistics.median(w):.1f} ms")
    if pooled["b"] and pooled["x"]:
        mb, mx = statistics.median(pooled["b"]), statistics.median(pooled["x"])
        print(f"pooled main {mb:.2f} ms ({len(pooled['b'])}), branch {mx:.2f} ms ({len(pooled['x'])}), ratio {mx / mb:.3f}")


if __name__ == "__main__":
    main(sys.argv[1])
