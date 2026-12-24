"""Regenerate Brisa's original icon. Requires Pillow; not needed to build the app."""
from pathlib import Path
from PIL import Image, ImageChops, ImageDraw

ROOT = Path(__file__).resolve().parents[1]
OUT = ROOT / 'src/Brisa/Assets'
OUT.mkdir(parents=True, exist_ok=True)

PURPLE = '#6C4BD8'
WHITE = '#FFFFFF'
CANVAS = 1024
UNIT = CANVAS / 100  # The drawing is described on a 100 x 100 grid.


def point(x, y):
    return (x * UNIT, y * UNIT)


def box(x0, y0, x1, y1):
    return (*point(x0, y0), *point(x1, y1))


def bezier(p0, p1, p2, p3, steps=48):
    for i in range(steps + 1):
        t = i / steps
        u = 1 - t
        yield tuple(u**3 * a + 3 * u * u * t * b + 3 * u * t * t * c + t**3 * d
                    for a, b, c, d in zip(p0, p1, p2, p3))


# White cat peeking over the bottom edge.
head = [(20, 100), (20, 68)]
head += bezier((20, 68), (20, 58), (21, 40), (23, 30))
head.append((40, 46))
head += bezier((40, 46), (46, 44), (54, 44), (60, 46))
head.append((77, 30))
head += bezier((77, 30), (79, 40), (80, 58), (80, 68))
head.append((80, 100))

image = Image.new('RGBA', (CANVAS, CANVAS), PURPLE)
draw = ImageDraw.Draw(image)
draw.polygon([point(*p) for p in head], fill=WHITE)
for x in (38, 62):
    draw.ellipse(box(x - 5, 61, x + 5, 71), fill=PURPLE)
draw.polygon([point(47, 75), point(53, 75), point(50, 78.5)], fill=PURPLE)
# Paws: a purple outline separates them from the body.
for x in (24, 58):
    draw.rounded_rectangle(box(x - 1.25, 84.75, x + 19.25, 107.25), radius=10.25 * UNIT, fill=PURPLE)
    draw.rounded_rectangle(box(x + 1.25, 87.25, x + 16.75, 104.75), radius=7.75 * UNIT, fill=WHITE)

mask = Image.new('L', (CANVAS, CANVAS), 0)
ImageDraw.Draw(mask).rounded_rectangle((0, 0, CANVAS - 1, CANVAS - 1), radius=23 * UNIT, fill=255)
image.putalpha(ImageChops.multiply(image.getchannel('A'), mask))

image = image.resize((256, 256), Image.Resampling.LANCZOS)
image.save(OUT / 'Brisa.png')
image.save(OUT / 'Brisa.ico', sizes=[(16, 16), (24, 24), (32, 32), (48, 48), (64, 64), (128, 128), (256, 256)])
print(OUT / 'Brisa.ico')
