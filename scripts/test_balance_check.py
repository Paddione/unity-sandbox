import importlib.util
import json
from pathlib import Path

SPEC = importlib.util.spec_from_file_location("balance_check", Path(__file__).with_name("balance_check.py"))
bc = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(bc)

TARGETS = {
    "schema": 1,
    "difficulties": {
        "Normal": {
            "phases": {
                "zone1": {"duration_s": [30, 300], "hp_lost_per_min": [0.1, 2.0], "deaths": [0, 0]},
                "zone2": {"duration_s": [30, 300], "hp_lost_per_min": [0.1, 2.0]},
            },
            "rules": {
                "no_deaths_before": "boss",
                "level_never_drops": True,
                "rising": {"metric": "hp_lost_per_min", "phases": ["zone1", "zone2"], "tolerance": 0.7},
            },
        }
    },
}


def _run(**zone2):
    z2 = {"phase": "zone2", "duration_s": 120, "hp_lost_per_min": 0.6, "deaths": 0, "hero_level": 5}
    z2.update(zone2)
    return {
        "schema": 2, "difficulty": "Normal", "seed": 0,
        "phase_metrics": [
            {"phase": "town", "duration_s": 20, "hp_lost_per_min": 0, "deaths": 0, "hero_level": 1},
            {"phase": "zone1", "duration_s": 100, "hp_lost_per_min": 0.5, "deaths": 0, "hero_level": 3},
            z2,
            {"phase": "boss", "duration_s": 40, "hp_lost_per_min": 1.5, "deaths": 1, "hero_level": 6},
        ],
    }


def test_pass_inside_bands():
    assert bc.judge(_run(), TARGETS) == []


def test_band_violation_is_reported():
    issues = bc.judge(_run(duration_s=400), TARGETS)
    assert issues == ["zone2: duration_s=400 outside [30, 300]"]


def test_death_before_boss_fails_but_boss_death_does_not():
    issues = bc.judge(_run(deaths=1), TARGETS)
    assert "zone2: 1 death(s) before boss" in issues
    assert not any(i.startswith("boss:") for i in issues)


def test_curve_must_not_drop():
    issues = bc.judge(_run(hp_lost_per_min=0.2), TARGETS)
    assert any("drops below 0.7 x zone1" in i for i in issues)


def test_missing_phase_is_reported():
    r = _run()
    r["phase_metrics"] = [m for m in r["phase_metrics"] if m["phase"] != "zone1"]
    issues = bc.judge(r, TARGETS)
    assert "zone1: not reached" in issues


def test_schema1_is_rejected():
    assert bc.judge({"schema": 1}, TARGETS)[0].startswith("schema 1")


def test_cli_exit_codes(tmp_path):
    res = tmp_path / "r.json"
    tgt = tmp_path / "t.json"
    tgt.write_text(json.dumps(TARGETS))
    res.write_text(json.dumps(_run()))
    assert bc.main([str(res), "--targets", str(tgt)]) == 0
    res.write_text(json.dumps(_run(deaths=2)))
    assert bc.main([str(res), "--targets", str(tgt)]) == 1
    assert bc.main([str(tmp_path / "missing.json"), "--targets", str(tgt)]) == 2
