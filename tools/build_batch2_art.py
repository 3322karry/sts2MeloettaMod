"""Procedural art for the second Meloetta card batch (no AI generation).

Run: python -X utf8 tools/build_batch2_art.py
"""
import math
import os
import sys

from PIL import Image, ImageDraw

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import build_assets as ba  # noqa: E402

WHITE = (255, 250, 240)
SIZE = 192

CARDS = [
    ("boomburst", ba.CORAL, "wave"),
    ("white_whistle", (220, 225, 235), "whistle"),
    ("black_whistle", (70, 60, 90), "whistle"),
    ("alluring_voice", (255, 120, 160), "note_heart"),
    ("spin_one", ba.GOLD, "spin1"),
    ("spin_two", (230, 170, 90), "spin2"),
    ("spin_three", (230, 120, 80), "spin3"),
    ("performance_form", ba.TEAL, "mask"),
    ("feather_dance", (120, 210, 180), "feather"),
    ("victory_dance", ba.GOLD, "star"),
    ("nostalgic_sunset", (240, 140, 70), "sun"),
    ("hypnosis", (150, 120, 220), "spiral"),
    ("spin_around", ba.TEAL, "spin1"),
    ("gather", (200, 90, 110), "scatter"),
    ("charm", (255, 110, 150), "heart"),
    ("kings_rock", ba.GOLD, "crown"),
    ("intimidate", (190, 70, 80), "eye"),
]


def glyph(draw: ImageDraw.ImageDraw, kind: str, s: int, color):
    cx, cy = s / 2, s / 2

    if kind == "wave":
        for i, r in enumerate((0.18, 0.26, 0.34)):
            draw.arc((cx - s * r, cy - s * r * 0.6, cx + s * r, cy + s * r * 0.6),
                     200, 340, fill=color, width=max(3, s // 48))
        draw.ellipse((cx - s * 0.12, cy - s * 0.12, cx + s * 0.12, cy + s * 0.12), fill=color)
    elif kind == "whistle":
        draw.rounded_rectangle((cx - s * 0.30, cy - s * 0.10, cx + s * 0.22, cy + s * 0.16),
                               radius=s * 0.10, fill=color)
        draw.ellipse((cx - s * 0.14, cy - s * 0.16, cx + s * 0.06, cy + s * 0.04), fill=color)
        draw.rectangle((cx + s * 0.18, cy - s * 0.04, cx + s * 0.32, cy + s * 0.04), fill=color)
        draw.ellipse((cx + s * 0.00, cy + s * 0.02, cx + s * 0.04, cy + s * 0.06), fill=(30, 30, 30, 220))
    elif kind == "note_heart":
        ba.draw_note(draw, cx - s * 0.10, cy, s * 0.36, color[:3], 235)
        hx, hy = cx + s * 0.20, cy + s * 0.14
        draw.ellipse((hx - s * 0.08, hy - s * 0.06, hx, hy + s * 0.04), fill=color)
        draw.ellipse((hx, hy - s * 0.06, hx + s * 0.08, hy + s * 0.04), fill=color)
        draw.polygon([(hx - s * 0.08, hy + s * 0.01), (hx + s * 0.08, hy + s * 0.01), (hx, hy + s * 0.12)],
                     fill=color)
    elif kind.startswith("spin"):
        count = int(kind[-1])
        r = s * 0.26
        draw.arc((cx - r, cy - r, cx + r, cy + r), 30, 320, fill=color, width=max(4, s // 40))
        # arrow head
        ax, ay = cx + r * math.cos(math.radians(30)), cy + r * math.sin(math.radians(30))
        draw.polygon([(ax + s * 0.07, ay - s * 0.02), (ax - s * 0.02, ay - s * 0.10),
                      (ax - s * 0.04, ay + s * 0.02)], fill=color)
        for i in range(count):
            draw.ellipse((cx - s * 0.06 + i * s * 0.07, cy - s * 0.05,
                          cx - s * 0.02 + i * s * 0.07, cy - s * 0.01), fill=color)
    elif kind == "mask":
        draw.rounded_rectangle((cx - s * 0.26, cy - s * 0.28, cx + s * 0.26, cy + s * 0.26),
                               radius=s * 0.12, fill=color)
        draw.ellipse((cx - s * 0.18, cy - s * 0.10, cx - s * 0.04, cy + s * 0.04), fill=(26, 40, 42, 235))
        draw.ellipse((cx + s * 0.04, cy - s * 0.10, cx + s * 0.18, cy + s * 0.04), fill=(26, 40, 42, 235))
        draw.arc((cx - s * 0.10, cy + s * 0.02, cx + s * 0.10, cy + s * 0.18), 20, 160, fill=(26, 40, 42, 235),
                 width=max(2, s // 70))
    elif kind == "feather":
        draw.polygon([(cx - s * 0.02, cy - s * 0.30), (cx + s * 0.18, cy - s * 0.04),
                      (cx + s * 0.06, cy + s * 0.28), (cx - s * 0.10, cy + s * 0.06)], fill=color)
        draw.line((cx - s * 0.02, cy - s * 0.26, cx + s * 0.02, cy + s * 0.24), fill=(26, 40, 42, 220),
                  width=max(2, s // 70))
    elif kind == "star":
        ba.glyph_star(draw, cx, cy, s * 0.30, s * 0.13, 5, color) if hasattr(ba, 'glyph_star') else None
        pts = []
        for i in range(10):
            r = s * (0.30 if i % 2 == 0 else 0.13)
            a = -math.pi / 2 + i * math.pi / 5
            pts.append((cx + math.cos(a) * r, cy + math.sin(a) * r))
        draw.polygon(pts, fill=color)
    elif kind == "sun":
        draw.ellipse((cx - s * 0.20, cy - s * 0.20, cx + s * 0.20, cy + s * 0.20), fill=color)
        for i in range(8):
            a = i * math.pi / 4
            x1, y1 = cx + math.cos(a) * s * 0.26, cy + math.sin(a) * s * 0.26
            x2, y2 = cx + math.cos(a) * s * 0.34, cy + math.sin(a) * s * 0.34
            draw.line((x1, y1, x2, y2), fill=color, width=max(3, s // 44))
    elif kind == "spiral":
        for i in range(4):
            r = s * (0.10 + i * 0.06)
            draw.arc((cx - r, cy - r, cx + r, cy + r), 0, 300, fill=color, width=max(3, s // 48))
    elif kind == "scatter":
        ba.draw_note(draw, cx - s * 0.18, cy - s * 0.10, s * 0.20, color[:3], 230)
        draw.polygon([(cx + s * 0.10, cy - s * 0.20), (cx + s * 0.24, cy - s * 0.10),
                      (cx + s * 0.10, cy)], fill=color)
        draw.ellipse((cx + s * 0.02, cy + s * 0.10, cx + s * 0.16, cy + s * 0.24), fill=color)
    elif kind == "heart":
        draw.ellipse((cx - s * 0.24, cy - s * 0.18, cx - s * 0.02, cy + s * 0.04), fill=color)
        draw.ellipse((cx + s * 0.02, cy - s * 0.18, cx + s * 0.24, cy + s * 0.04), fill=color)
        draw.polygon([(cx - s * 0.24, cy - s * 0.06), (cx + s * 0.24, cy - s * 0.06), (cx, cy + s * 0.30)],
                     fill=color)
    elif kind == "crown":
        draw.polygon([(cx - s * 0.28, cy + s * 0.16), (cx - s * 0.32, cy - s * 0.16),
                      (cx - s * 0.12, cy - s * 0.02), (cx, cy - s * 0.24),
                      (cx + s * 0.12, cy - s * 0.02), (cx + s * 0.32, cy - s * 0.16),
                      (cx + s * 0.28, cy + s * 0.16)], fill=color)
        draw.rectangle((cx - s * 0.28, cy + s * 0.14, cx + s * 0.28, cy + s * 0.22), fill=color)
    elif kind == "eye":
        draw.ellipse((cx - s * 0.30, cy - s * 0.16, cx + s * 0.30, cy + s * 0.16),
                     fill=(255, 250, 240, 235), outline=color, width=max(3, s // 50))
        draw.ellipse((cx - s * 0.10, cy - s * 0.10, cx + s * 0.10, cy + s * 0.10), fill=color)


def build_cards():
    for index, (name, accent, kind) in enumerate(CARDS):
        im = ba._card_bg(accent, seed=400 + index, center=(0.5, 0.54))
        glyph(ImageDraw.Draw(im), kind, SIZE, WHITE + (235,))
        ba.save(ba.vignette(im, 0.42).convert("RGB"), f"images/cards/{name}.png")


def build_icons():
    icons = [
        ("performance_form", ba.TEAL, "mask"),
        ("nostalgic_sunset", (240, 140, 70), "sun"),
        ("kings_rock", ba.GOLD, "crown"),
        ("feather_dance", (120, 210, 180), "feather"),
    ]
    for name, accent, kind in icons:
        im = ba.orb(128, accent)
        glyph(ImageDraw.Draw(im), kind, 128, WHITE + (240,))
        ba.save(im, f"icons/powers/{name}.png")


if __name__ == "__main__":
    build_cards()
    build_icons()
