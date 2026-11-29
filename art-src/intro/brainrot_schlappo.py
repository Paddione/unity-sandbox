"""Turnschuhtiger Schlappo: tiger torso + sneaker paws (sloplike-intro-cutscene)."""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import brainrot_common as B

B.clean()
orange = B.mat("SchlappOrange", (0.85, 0.5, 0.12))
red = B.mat("SchlappSneaker", (0.75, 0.12, 0.12))
B.prim("sphere", "Schlapp_Body", (0, 0, 1.0), (0.9, 0.8, 1.3), orange)
B.prim("sphere", "Schlapp_Head", (0, 0, 2.3), (0.55, 0.55, 0.55), orange)
B.prim("cone", "Schlapp_EarL", (-0.3, 0, 2.9), (0.15, 0.15, 0.3), orange)
B.prim("cone", "Schlapp_EarR", (0.3, 0, 2.9), (0.15, 0.15, 0.3), orange)
for i, x in enumerate((-0.5, 0.5)):
    for z in (0.4, 1.6):
        B.prim("cube", f"Schlapp_Shoe{i}_{z}", (x, 0, z), (0.45, 0.35, 0.8), red)
B.finish("brainrot_schlappo")
