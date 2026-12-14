"""Generate the six die-cut floor adverts with Pillow and DejaVu Sans."""
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont

ads = [
    ("HOLD", "HOME™  /  RENT DUE", "#ffc165", ["00100","01110","11111","11011","11011"]),
    ("FEN", "SCRAP AS A SERVICE", "#ff9950", ["01110","10001","10101","00100","01110"]),
    ("ARCHIVE", "DELETED FOREVER*", "#bdeaff", ["11111","10001","11111","10001","11111"]),
    ("GIGA", "BREAKS SOLD APART", "#ff7842", ["00111","01110","11111","00110","01100"]),
    ("RAM", "MEMORY FOR RENT", "#5aefda", ["00100","01010","10001","01010","00100"]),
    ("WAFER", "BUY MORE. SAVE MORE.", "#7af09c", ["01010","11111","01010","11111","01010"]),
]
atlas = Image.new("RGBA", (1024, 1024))
ink = "#14202a"
for i, (name, motto, paint, icon) in enumerate(ads):
    tile = Image.new("RGBA", (512, 256))
    d = ImageDraw.Draw(tile)
    d.polygon([(18,36),(430,36),(494,100),(494,218),(62,218),(18,174)], ink+"e0")
    d.line([(22,40),(428,40),(490,102)], paint, 7)
    d.line([(22,121),(22,172),(64,214),(490,214)], paint, 5)
    for y, row in enumerate(icon):
        for x, bit in enumerate(row):
            if bit == "1":
                px, py = 44+18*x, 78+18*y
                d.rectangle((px,py,px+17,py+17), paint)
    for x in range(154,386,28):
        d.polygon([(x,57),(x+18,57),(x+11,68),(x-7,68)], paint)
    for text, pos, size, color in [(name,(148,119),62,paint),(motto,(151,177),24,"#cfdbd9")]:
        font = ImageFont.truetype("DejaVuSans-Bold.ttf", size)
        assert font.getlength(text) < 330
        d.text(pos,text,font=font,anchor="lm",fill=color)
    atlas.paste(tile,(512*(i%2),256*(3-i//2)))
atlas.save(Path(__file__).resolve().parents[2]/"sandbox/Assets/Resources/ZoneStencils.png")
