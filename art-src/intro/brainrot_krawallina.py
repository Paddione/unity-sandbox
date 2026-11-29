"""Kaffeemoewe Krawallina: gull body + coffee cup under wing (sloplike-intro-cutscene)."""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import brainrot_common as B

B.clean()
white = B.mat("KrawWhite", (0.92, 0.90, 0.82))
brown = B.mat("KrawCoffee", (0.35, 0.2, 0.1))
B.prim("sphere", "Kraw_Body", (0, 0, 1.0), (0.8, 0.7, 1.1), white)
B.prim("sphere", "Kraw_Head", (0, 0, 2.0), (0.45, 0.45, 0.45), white)
B.prim("cone", "Kraw_Beak", (0, 0, 2.6), (0.15, 0.15, 0.4), brown).rotation_euler = (1.57, 0, 0)
B.prim("cube", "Kraw_WingL", (-0.9, 0, 1.1), (0.9, 0.12, 0.5), white)
B.prim("cube", "Kraw_WingR", (0.9, 0, 1.1), (0.9, 0.12, 0.5), white)
B.prim("cylinder", "Kraw_Cup", (1.3, 0, 0.6), (0.3, 0.3, 0.5), brown)
B.finish("brainrot_krawallina")
