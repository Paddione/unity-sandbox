"""Tutenfante Bruello: elephant body + trumpet trunk (sloplike-intro-cutscene)."""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import brainrot_common as B

B.clean()
grey = B.mat("TutenGrey", (0.45, 0.52, 0.65))
gold = B.mat("TutenGold", (0.85, 0.65, 0.2))
B.prim("sphere", "Tuten_Body", (0, 0, 1.0), (1.2, 1.0, 1.5), grey)
B.prim("sphere", "Tuten_Head", (0, 0, 2.6), (0.7, 0.7, 0.7), grey)
B.prim("cylinder", "Tuten_Trunk", (0, 0, 3.4), (0.18, 0.18, 0.9), grey).rotation_euler = (1.2, 0, 0)
B.prim("cone", "Tuten_Trumpet", (0, 0.5, 4.1), (0.45, 0.45, 0.9), gold).rotation_euler = (1.2, 0, 0)
B.finish("brainrot_tutenfante")
