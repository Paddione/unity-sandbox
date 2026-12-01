"""Smoke tests for the Sloplike O1 VFX tooling scripts and documentation."""
import ast
import json
import re
import subprocess
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent


def test_skill_vfx_python_scripts_parse_cleanly():
    vfx_dir = ROOT / "docs" / "skill-vfx"
    scripts = sorted(vfx_dir.glob("*.py"))
    assert len(scripts) >= 3, f"expected >= 3 python generators in {vfx_dir}"
    for script in scripts:
        ast.parse(script.read_text(encoding="utf-8"), filename=str(script))


def test_install_material_maker_shell_syntax():
    installer = ROOT / "scripts" / "install-material-maker.sh"
    assert installer.is_file()
    res = subprocess.run(["bash", "-n", str(installer)], capture_output=True, text=True)
    assert res.returncode == 0, res.stderr


def test_skill_vfx_readme_anchors():
    readme = (ROOT / "docs" / "skill-vfx" / "README.md").read_text(encoding="utf-8")
    for anchor in (
        "build_vfx_meshes.py",
        "build_vfx_textures.py",
        "build_vfx_flipbooks.py",
        "Sloplike/VFX/AbilityMesh",
        "Sloplike/VFX/AbilityFlipbook",
        "Sloplike/VFX/AbilityGroundZone",
        "EmberGen",
    ):
        assert anchor in readme, f"missing anchor {anchor} in docs/skill-vfx/README.md"


FANTASY_ASSET_WORDS = re.compile(r"Keg|Wood|Fire|Mire|Smoke|Flask|Ember|Bog|LanternOrb")
SKILL_SFX_CUES = (
    "Lantern", "Halo", "Veil", "MireHook", "BogCharge", "MireGround", "IronVow",
    "SmokePot", "ShadowRoll", "VenomVial", "PowderKeg", "Fireball", "Arrow",
    "Cleave", "Whoosh", "Twang", "Blast", "Heal",
)
FANTASY_SFX_WORDS = re.compile(
    r"\b(bronze|lantern|wooden|clay|mud|bog|harp|oath|powder|ember|cloth|fletched|bell|iron chain)\b",
    re.IGNORECASE,
)


def test_skill_vfx_assets_have_no_fantasy_motifs():
    art = ROOT / "sandbox" / "Assets" / "Art" / "SkillVfx"
    skill_art = ROOT / "sandbox" / "Assets" / "AddressableAssets" / "SkillArt"
    files = [p for d in ("Meshes", "Textures", "Materials") for p in (art / d).iterdir()]
    files += [p for p in skill_art.iterdir() if p.suffix in (".mat", ".png")]
    offenders = sorted(p.name for p in files if FANTASY_ASSET_WORDS.search(p.name))
    assert not offenders, f"fantasy-named ability assets remain: {offenders}"


def test_skill_vfx_readme_lists_all_motifs():
    readme = (ROOT / "docs" / "skill-vfx" / "README.md").read_text(encoding="utf-8")
    section = readme.split("## Motivkatalog", 1)
    assert len(section) == 2, "README lacks '## Motivkatalog'"
    rows = [ln for ln in section[1].split("\n## ", 1)[0].splitlines()
            if ln.startswith("| ") and not ln.startswith("| Fähigkeit") and not ln.startswith("|---")]
    assert len(rows) == 21, f"expected 21 ability motifs, found {len(rows)}"


def test_skill_sfx_prompts_are_cyberpunk():
    manifest = json.loads((ROOT / "docs" / "audio" / "manifest.json").read_text(encoding="utf-8"))
    prompts = {e["cue"]: e["prompt"] for e in manifest["sfx"]}
    missing = [c for c in SKILL_SFX_CUES if c not in prompts]
    assert not missing, f"skill cues missing from manifest: {missing}"
    fantasy = {c: prompts[c] for c in SKILL_SFX_CUES if FANTASY_SFX_WORDS.search(prompts[c])}
    assert not fantasy, f"skill SFX prompts still fantasy: {fantasy}"
