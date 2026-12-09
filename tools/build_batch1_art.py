"""Procedural art for the first Meloetta card batch (no AI generation).

Outputs 192x192 card portraits, 128x128 power icons, and the 64x64
Supporter keyword icon. Run: python -X utf8 tools/build_batch1_art.py
"""
import math
import os
import sys

from PIL import Image, ImageDraw

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import build_assets as ba  # noqa: E402

WHITE = (255, 250, 240)
CARD_SIZE = 192

CARDS = [
    ("sing", ba.TEAL, "note"),
    ("youngster", (255, 170, 90), "cap"),
    ("nemona", (255, 110, 110), "flame"),
    ("poke_flute", ba.GOLD, "flute"),
    ("professors_research", (110, 150, 255), "book"),
    ("serene_grace", ba.TEAL, "sparkle"),
    ("library", (200, 165, 110), "book"),
    ("kanto_native", ba.CORAL, "star"),
    ("officer_jenny", (90, 160, 220), "badge"),
    ("nurse_joy", (255, 140, 180), "heart"),
    ("fake_out", ba.CORAL, "hand"),
    ("protect", ba.TEAL, "shield"),
    ("quick_attack", ba.GOLD, "bolt"),
    ("waking_snorlax", (150, 180, 200), "zzz"),
    ("read", (180, 180, 200), "book"),
]


def star(draw, cx, cy, outer, inner, points, color):
    pts = []
    for i in range(points * 2):
        r = outer if i % 2 == 0 else inner
        a = -math.pi / 2 + i * math.pi / points
        pts.append((cx + math.cos(a) * r, cy + math.sin(a) * r))
    draw.polygon(pts, fill=color)


def glyph(draw, kind, s, color):
    cx, cy = s / 2, s / 2
    if kind == "note":
        ba.draw_note(draw, cx - s * 0.04, cy + s * 0.04, s * 0.46, color[:3], 235)
    elif kind == "flame":
        draw.polygon([(cx, cy - s * 0.32), (cx + s * 0.20, cy - s * 0.02), (cx + s * 0.10, cy + s * 0.26),
                      (cx - s * 0.12, cy + s * 0.24), (cx - s * 0.20, cy - s * 0.02)], fill=color)
        draw.polygon([(cx, cy - s * 0.14), (cx + s * 0.08, cy + s * 0.04), (cx, cy + s * 0.18),
                      (cx - s * 0.07, cy + s * 0.02)], fill=(255, 255, 255, 210))
    elif kind == "cap":
        draw.pieslice((cx - s * 0.26, cy - s * 0.22, cx + s * 0.26, cy + s * 0.18), 180, 360, fill=color)
        draw.rectangle((cx - s * 0.34, cy + s * 0.05, cx + s * 0.20, cy + s * 0.13), fill=color)
        draw.ellipse((cx - s * 0.04, cy - s * 0.24, cx + s * 0.04, cy - s * 0.16), fill=(255, 255, 255, 220))
    elif kind == "flute":
        draw.rounded_rectangle((cx - s * 0.34, cy - s * 0.07, cx + s * 0.34, cy + s * 0.07), radius=s * 0.06, fill=color)
        for i in range(4):
            x = cx - s * 0.18 + i * s * 0.12
            draw.ellipse((x - s * 0.025, cy - s * 0.025, x + s * 0.025, cy + s * 0.025), fill=(20, 30, 34, 220))
    elif kind == "book":
        draw.polygon([(cx, cy - s * 0.20), (cx + s * 0.30, cy - s * 0.12), (cx + s * 0.30, cy + s * 0.22),
                      (cx, cy + s * 0.14)], fill=color)
        draw.polygon([(cx, cy - s * 0.20), (cx - s * 0.30, cy - s * 0.12), (cx - s * 0.30, cy + s * 0.22),
                      (cx, cy + s * 0.14)], fill=(255, 255, 255, 190))
        draw.line((cx, cy - s * 0.20, cx, cy + s * 0.14), fill=(20, 30, 34, 220), width=max(2, s // 70))
    elif kind == "sparkle":
        star(draw, cx, cy, s * 0.34, s * 0.10, 4, color)
        star(draw, cx + s * 0.22, cy - s * 0.18, s * 0.11, s * 0.04, 4, (255, 255, 255, 220))
    elif kind == "star":
        star(draw, cx, cy, s * 0.30, s * 0.13, 5, color)
    elif kind == "badge":
        draw.polygon([(cx, cy - s * 0.28), (cx + s * 0.25, cy - s * 0.14), (cx + s * 0.20, cy + s * 0.16),
                      (cx, cy + s * 0.30), (cx - s * 0.20, cy + s * 0.16), (cx - s * 0.25, cy - s * 0.14)],
                     fill=color, outline=(255, 255, 255, 220))
        star(draw, cx, cy + s * 0.02, s * 0.10, s * 0.04, 5, (255, 255, 255, 230))
    elif kind == "heart":
        draw.ellipse((cx - s * 0.22, cy - s * 0.18, cx - s * 0.02, cy + s * 0.04), fill=color)
        draw.ellipse((cx + s * 0.02, cy - s * 0.18, cx + s * 0.22, cy + s * 0.04), fill=color)
        draw.polygon([(cx - s * 0.22, cy - s * 0.06), (cx + s * 0.22, cy - s * 0.06), (cx, cy + s * 0.28)], fill=color)
    elif kind == "hand":
        draw.rounded_rectangle((cx - s * 0.20, cy - s * 0.02, cx + s * 0.18, cy + s * 0.24), radius=s * 0.08, fill=color)
        for i in range(4):
            x = cx - s * 0.17 + i * s * 0.10
            draw.rounded_rectangle((x, cy - s * 0.26, x + s * 0.07, cy + s * 0.04), radius=s * 0.03, fill=color)
        draw.rounded_rectangle((cx + s * 0.14, cy + s * 0.02, cx + s * 0.26, cy + s * 0.18), radius=s * 0.04, fill=color)
    elif kind == "shield":
        draw.polygon([(cx, cy - s * 0.30), (cx + s * 0.28, cy - s * 0.18), (cx + s * 0.24, cy + s * 0.12),
                      (cx, cy + s * 0.32), (cx - s * 0.24, cy + s * 0.12), (cx - s * 0.28, cy - s * 0.18)],
                     fill=color, outline=(255, 255, 255, 220))
        ba.draw_note(draw, cx - s * 0.04, cy + s * 0.03, s * 0.26, (255, 255, 255), 210)
    elif kind == "bolt":
        draw.polygon([(cx + s * 0.06, cy - s * 0.30), (cx - s * 0.16, cy + s * 0.02), (cx - s * 0.01, cy + s * 0.02),
                      (cx - s * 0.08, cy + s * 0.30), (cx + s * 0.18, cy - s * 0.06), (cx + s * 0.02, cy - s * 0.06)],
                     fill=color, outline=(255, 255, 255, 200))
    elif kind == "zzz":
        # three Z letters made of lines
        for i, (ox, oy, sz) in enumerate(((0.02, 0.10, 0.16), (0.16, -0.12, 0.20), (0.30, -0.30, 0.24))):
            x, y, z = cx + ox * s, cy + oy * s, sz * s
            w = max(2, s // 60)
            draw.line((x - z / 2, y - z / 2, x + z / 2, y - z / 2), fill=color, width=w)
            draw.line((x + z / 2, y - z / 2, x - z / 2, y + z / 2), fill=color, width=w)
            draw.line((x - z / 2, y + z / 2, x + z / 2, y + z / 2), fill=color, width=w)


def build_cards():
    for index, (name, accent, kind) in enumerate(CARDS):
        im = ba._card_bg(accent, seed=200 + index, center=(0.5, 0.54))
        glyph(ImageDraw.Draw(im), kind, CARD_SIZE, WHITE + (235,))
        ba.save(ba.vignette(im, 0.42).convert("RGB"), f"images/cards/{name}.png")


def build_icons():
    icons = [
        ("karaoke", ba.TEAL, "note"),
        ("serene_grace", ba.TEAL, "sparkle"),
        ("library", (200, 165, 110), "book"),
    ]
    for name, accent, kind in icons:
        im = ba.orb(128, accent)
        glyph(ImageDraw.Draw(im), kind, 128, WHITE + (240,))
        ba.save(im, f"icons/powers/{name}.png")

    # Supporter keyword: a small flag badge.
    size = 64
    im = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    draw = ImageDraw.Draw(im)
    draw.ellipse((3, 3, size - 3, size - 3), fill=(20, 60, 58, 255), outline=(126, 215, 199, 255), width=3)
    draw.line((22, 14, 22, 50), fill=WHITE + (255,), width=4)
    draw.polygon([(24, 16), (48, 22), (24, 32)], fill=(255, 209, 102, 255))
    ba.save(im, "icons/keywords/supporter.png")


if __name__ == "__main__":
    build_cards()
    build_icons()
