"""Procedural art for batch 5 plus the two form energy icons.

Run: python -X utf8 tools/build_batch5_art.py
"""
import math
import os
import sys

from PIL import Image, ImageDraw

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import build_assets as ba  # noqa: E402

WHITE = (255, 250, 240)
TEAL = ba.TEAL
ORANGE = (255, 150, 70)
CARDS = [
    ("daigo_collection", (110, 150, 255), "star"),
    ("energy_tag", (120, 220, 190), "tag"),
    ("n", (150, 200, 255), "mask"),
    ("psychic_terrain", (190, 120, 255), "rings"),
    ("touko", (255, 150, 120), "bolt"),
    ("psychic", (200, 120, 255), "eye"),
    ("triple_kick", (255, 180, 90), "kicks"),
    ("stomp", (220, 120, 90), "stomp"),
    ("rocket_scheme", (230, 90, 110), "rocket"),
    ("quick_switch", TEAL, "swap"),
    ("homika", (190, 90, 210), "poison"),
    ("flying_cloud_city", (120, 190, 230), "city"),
    ("double_dragon_city", (120, 140, 255), "dragon"),
    ("basic_colorless_energy", (210, 210, 220), "energy"),
    ("basic_super_energy", (255, 150, 90), "energy"),
    ("basic_fighting_energy", (255, 110, 90), "energy"),
    ("landorus", (220, 160, 80), "triangle_up"),
    ("thundurus", (120, 160, 255), "bolt"),
    ("tornadus", (140, 210, 180), "tornado"),
    ("poison_boomburst", (170, 90, 210), "poison"),
    ("draco_meteor", (120, 120, 220), "meteor"),
    ("astral_barrage", (150, 120, 230), "star"),
    ("soul_blast", (230, 90, 140), "note"),
]


def poly(draw, points, color):
    draw.polygon(points, fill=color)


def glyph(draw, kind, s, color):
    c = s / 2
    if kind == "triangle_up":
        poly(draw, [(c, c - s * 0.28), (c + s * 0.28, c + s * 0.22), (c - s * 0.28, c + s * 0.22)], color)
    elif kind == "triangle_down":
        poly(draw, [(c, c + s * 0.28), (c + s * 0.28, c - s * 0.22), (c - s * 0.28, c - s * 0.22)], color)
    elif kind == "star":
        pts = []
        for i in range(10):
            r = s * 0.30 if i % 2 == 0 else s * 0.13
            a = -math.pi / 2 + i * math.pi / 5
            pts.append((c + math.cos(a) * r, c + math.sin(a) * r))
        poly(draw, pts, color)
    elif kind == "tag":
        draw.rounded_rectangle((c - s * 0.26, c - s * 0.18, c + s * 0.26, c + s * 0.20), radius=s * 0.06, fill=color)
        draw.ellipse((c - s * 0.06, c - s * 0.05, c + s * 0.06, c + s * 0.07), fill=(30, 40, 44, 230))
    elif kind == "mask":
        draw.rounded_rectangle((c - s * 0.26, c - s * 0.22, c + s * 0.26, c + s * 0.24), radius=s * 0.10, fill=color)
        draw.ellipse((c - s * 0.14, c - s * 0.08, c - s * 0.03, c + s * 0.03), fill=(30, 40, 44, 230))
        draw.ellipse((c + s * 0.03, c - s * 0.08, c + s * 0.14, c + s * 0.03), fill=(30, 40, 44, 230))
    elif kind == "rings":
        for i in range(3):
            r = s * (0.10 + i * 0.09)
            draw.ellipse((c - r, c - r, c + r, c + r), outline=color, width=max(2, s // 50))
    elif kind == "eye":
        draw.ellipse((c - s * 0.28, c - s * 0.16, c + s * 0.28, c + s * 0.16), outline=color, width=max(2, s // 45))
        draw.ellipse((c - s * 0.08, c - s * 0.08, c + s * 0.08, c + s * 0.08), fill=color)
    elif kind == "bolt":
        poly(draw, [(c + s * 0.06, c - s * 0.30), (c - s * 0.16, c + s * 0.02), (c - s * 0.01, c + s * 0.02),
                    (c - s * 0.08, c + s * 0.30), (c + s * 0.18, c - s * 0.06), (c + s * 0.02, c - s * 0.06)], color)
    elif kind == "kicks":
        for i in range(3):
            draw.line((c - s * 0.28, c + s * (0.18 - i * 0.12), c + s * 0.18, c - s * (0.10 + i * 0.10)), fill=color, width=max(3, s // 28))
    elif kind == "stomp":
        draw.ellipse((c - s * 0.24, c - s * 0.24, c + s * 0.24, c + s * 0.24), outline=color, width=max(3, s // 30))
        draw.rectangle((c - s * 0.06, c - s * 0.30, c + s * 0.06, c + s * 0.30), fill=color)
    elif kind == "rocket":
        poly(draw, [(c, c - s * 0.32), (c + s * 0.12, c + s * 0.10), (c, c + s * 0.02), (c - s * 0.12, c + s * 0.10)], color)
        for dx in (-0.14, 0.14):
            draw.line((c + s * dx, c + s * 0.10, c + s * (dx * 1.6), c + s * 0.30), fill=color, width=max(2, s // 55))
    elif kind == "swap":
        draw.arc((c - s * 0.28, c - s * 0.22, c + s * 0.28, c + s * 0.22), 200, 340, fill=color, width=max(3, s // 30))
        draw.polygon([(c + s * 0.28, c + s * 0.04), (c + s * 0.16, c - s * 0.06), (c + s * 0.30, c - s * 0.14)], fill=color)
    elif kind == "poison":
        draw.ellipse((c - s * 0.14, c - s * 0.06, c + s * 0.14, c + s * 0.24), fill=color)
        draw.polygon([(c - s * 0.14, c - s * 0.02), (c, c - s * 0.30), (c + s * 0.14, c - s * 0.02)], fill=color)
    elif kind == "tornado":
        for i in range(3):
            r = s * (0.12 + i * 0.08)
            draw.arc((c - r, c - r, c + r, c + r), 0 + i * 40, 250 + i * 40, fill=color, width=max(2, s // 55))
    elif kind == "meteor":
        draw.ellipse((c - s * 0.18, c - s * 0.18, c + s * 0.18, c + s * 0.18), fill=color)
        for i in range(4):
            draw.line((c + s * (0.18 + i * 0.03), c - s * (0.18 + i * 0.03), c + s * (0.34 + i * 0.03), c - s * (0.34 + i * 0.03)), fill=color, width=max(2, s // 55))
    elif kind == "city":
        for i, h in enumerate((0.18, 0.30, 0.24, 0.36)):
            x = c - s * 0.30 + i * s * 0.16
            draw.rectangle((x, c + s * 0.24 - s * h, x + s * 0.12, c + s * 0.24), fill=color)
    elif kind == "dragon":
        draw.arc((c - s * 0.28, c - s * 0.20, c + s * 0.10, c + s * 0.22), 120, 320, fill=color, width=max(3, s // 30))
        draw.arc((c - s * 0.10, c - s * 0.20, c + s * 0.28, c + s * 0.22), 220, 420, fill=color, width=max(3, s // 30))
    elif kind == "energy":
        ba.draw_note(draw, c - s * 0.04, c + s * 0.04, s * 0.42, color[:3], 235)
    else:
        ba.draw_note(draw, c - s * 0.04, c + s * 0.04, s * 0.42, color[:3], 235)


def main():
    for i, (name, accent, kind) in enumerate(CARDS):
        im = ba._card_bg(accent, seed=400 + i, center=(0.5, 0.54))
        glyph(ImageDraw.Draw(im), kind, 192, WHITE + (230,))
        ba.save(ba.vignette(im, 0.42).convert("RGB"), f"images/cards/{name}.png")

    im = ba.orb(128, (190, 120, 255))
    glyph(ImageDraw.Draw(im), "rings", 128, WHITE + (240,))
    ba.save(im, "icons/powers/psychic_terrain.png")

    # Form energy icons: teal up triangle / orange down triangle.
    for name, accent, kind in (("energy_aria", TEAL, "triangle_up"), ("energy_pirouette", ORANGE, "triangle_down")):
        big = ba.orb(64, accent)
        glyph(ImageDraw.Draw(big), kind, 64, (255, 255, 255, 245))
        ba.save(big, f"icons/{name}.png")
        small = big.resize((24, 24), Image.LANCZOS)
        ba.save(small, f"icons/{name}_24.png")
    print("batch5 art done")


if __name__ == "__main__":
    main()
