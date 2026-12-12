"""Tests for scripts/audio_loudness.py (sloplike-audio-mix criterion 4)."""
import importlib.util
import json
from pathlib import Path

import pytest

ROOT = Path(__file__).resolve().parents[1]
SPEC = importlib.util.spec_from_file_location("audio_loudness", ROOT / "scripts" / "audio_loudness.py")
audio_loudness = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(audio_loudness)

SAMPLE = """
[Parsed_ebur128_0 @ 0x55] Summary:

  Integrated loudness:
    I:         -23.4 LUFS
    Threshold: -33.6 LUFS

  Loudness range:
    LRA:         6.1 LU
    Threshold: -43.7 LUFS
    LRA low:   -27.0 LUFS
    LRA high:  -20.9 LUFS

  True peak:
    Peak:       -3.2 dBFS
"""


def test_parse_reads_integrated_range_and_peak():
    m = audio_loudness.parse_ebur128(SAMPLE)
    assert m == {"integrated": -23.4, "lra": 6.1, "true_peak": -3.2}


def test_parse_rejects_output_without_summary():
    with pytest.raises(ValueError):
        audio_loudness.parse_ebur128("no summary here")


def test_judge_flags_values_outside_the_band():
    target = {"integrated": [-24.0, -18.0], "true_peak_max": -1.0}
    assert audio_loudness.judge({"integrated": -20.0, "lra": 3.0, "true_peak": -2.0}, target) == []
    problems = audio_loudness.judge({"integrated": -30.0, "lra": 3.0, "true_peak": -0.2}, target)
    assert any("integrated" in p for p in problems)
    assert any("true peak" in p for p in problems)


def test_centre_mode_aims_at_the_band_centre():
    cat = {"integrated": [-20.0, -16.0], "true_peak_max": -1.0, "normalize": "centre"}
    gain, limit = audio_loudness.correction({"integrated": -26.0, "true_peak": -12.0, "duration_s": 10.0}, cat)
    assert (round(gain, 2), limit) == (8.0, False)


def test_minimal_mode_leaves_in_band_files_and_only_trims_peaks():
    cat = {"integrated": [-22.0, -12.0], "true_peak_max": -1.0, "normalize": "minimal"}
    assert audio_loudness.correction({"integrated": -16.0, "true_peak": -3.0, "duration_s": 1.0}, cat) == (0.0, False)
    gain, limit = audio_loudness.correction({"integrated": -16.0, "true_peak": 1.0, "duration_s": 1.0}, cat)
    assert (round(gain, 2), limit) == (-2.3, False)


def test_gain_past_the_ceiling_asks_for_the_limiter():
    cat = {"integrated": [-22.0, -17.0], "true_peak_max": -1.0, "normalize": "minimal"}
    gain, limit = audio_loudness.correction({"integrated": -25.0, "true_peak": -1.5, "duration_s": 3.0}, cat)
    assert limit and round(gain, 2) == 3.5


def test_short_clips_skip_the_integrated_check():
    cat = {"integrated": [-22.0, -12.0], "true_peak_max": -1.0, "min_integrated_s": 0.5}
    assert audio_loudness.judge({"integrated": -40.0, "lra": 0.0, "true_peak": -3.0, "duration_s": 0.2}, cat) == []


def test_targets_cover_every_mix_bus():
    targets = json.loads((ROOT / "docs" / "sloplike" / "audio-targets.json").read_text(encoding="utf-8"))
    assert set(targets["categories"]) == {"music", "ambience", "sfx", "voice"}
    for name, cat in targets["categories"].items():
        lo, hi = cat["integrated"]
        assert lo < hi, name
        assert cat["true_peak_max"] <= 0.0, name
        assert cat["glob"], name


def test_category_files_exist_for_every_bus():
    targets = audio_loudness.load_targets(ROOT / "docs" / "sloplike" / "audio-targets.json")
    for name, cat in targets["categories"].items():
        assert audio_loudness.category_files(ROOT, cat), f"no files for {name}"


@pytest.mark.skipif(audio_loudness.find_ffmpeg() is None, reason="ffmpeg not available")
def test_repository_audio_is_within_its_targets(tmp_path):
    report = tmp_path / "loudness.json"
    assert audio_loudness.main(["--check", "--report", str(report)]) == 0
    data = json.loads(report.read_text(encoding="utf-8"))
    assert set(data["categories"]) == {"music", "ambience", "sfx", "voice"}
