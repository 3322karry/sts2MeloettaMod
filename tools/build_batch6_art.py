"""Procedural art for batch 6 (14 cards + 3 power icons)."""
import os
import sys

from PIL import Image, ImageDraw

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import build_assets as ba  # noqa: E402

WHITE = (255, 250, 240)
SIZE = 192

CARDS = [
    ("star_concert", (150, 120, 255), "star"),
    ("lisya", (120, 200, 230), "note"),
    ("fuuro", (180, 220, 240), "wing"),
    ("hikari", (255, 220, 120), "light"),
    ("nimbasa_city", (140, 190, 255), "city"),
    ("mystery_gift", (255, 150, 200), "gift"),
    ("butterfly_dance", (180, 150, 255), "butterfly"),
    ("fire_dance", (255, 120, 80), "flame"),
    ("justice_heart", (255, 90, 110), "heart"),
    ("super_horn", (220, 200, 140), "horn"),
    ("alicia", (255, 170, 200), "ribbon"),
    ("draining_kiss", (255, 120, 160), "lips"),
    ("quick_counter", (255, 200, 120), "fist"),
    ("meowth", (255, 210, 120), "coin"),
]


def glyph(draw, kind, s, color):
    cx, cy = s / 2, s / 2
    if kind == "star":
        ba.draw_note(draw, cx, cy, s * 0.36, color[:3], 235)
        for i in range(5):
            import math
            a = -math.pi / 2 + i * math.pi * 2 / 5
            draw.ellipse((cx + math.cos(a) * s * 0.34 - 3, cy + math.sin(a) * s * 0.34 - 3,
                          cx + math.cos(a) * s * 0.34 + 3, cy + math.sin(a) * s * 0.34 + 3), fill=color)
    elif kind == "note":
        ba.draw_note(draw, cx, cy, s * 0.44, color[:3], 235)
    elif kind == "wing":
        draw.polygon([(cx - s * 0.30, cy + s * 0.16), (cx - s * 0.18, cy - s * 0.20),
                      (cx + s * 0.02, cy - s * 0.06), (cx - s * 0.02, cy + s * 0.22)], fill=color)
        draw.polygon([(cx + s * 0.30, cy + s * 0.16), (cx + s * 0.18, cy - s * 0.20),
                      (cx - s * 0.02, cy - s * 0.06), (cx + s * 0.02, cy + s * 0.22)], fill=color)
    elif kind == "light":
        draw.ellipse((cx - s * 0.10, cy - s * 0.10, cx + s * 0.10, cy + s * 0.10), fill=color)
        for i in range(8):
            import math
            a = i * math.pi / 4
            draw.line((cx + math.cos(a) * s * 0.14, cy + math.sin(a) * s * 0.14,
                       cx + math.cos(a) * s * 0.34, cy + math.sin(a) * s * 0.34), fill=color, width=4)
    elif kind == "city":
        for i, (w, h) in enumerate(((0.16, 0.38), (0.16, 0.52), (0.16, 0.30))):
            x = cx - s * 0.28 + i * s * 0.20
            draw.rectangle((x, cy + s * 0.28 - s * h, x + s * w, cy + s * 0.28), fill=color)
    elif kind == "gift":
        draw.rectangle((cx - s * 0.24, cy - s * 0.10, cx + s * 0.24, cy + s * 0.26), fill=color)
        draw.rectangle((cx - s * 0.28, cy - s * 0.20, cx + s * 0.28, cy - s * 0.10), fill=color)
        draw.line((cx, cy - s * 0.20, cx, cy + s * 0.26), fill=(30, 30, 30, 220), width=5)
    elif kind == "butterfly":
        draw.ellipse((cx - s * 0.30, cy - s * 0.26, cx - s * 0.02, cy + s * 0.02), fill=color)
        draw.ellipse((cx + s * 0.02, cy - s * 0.26, cx + s * 0.30, cy + s * 0.02), fill=color)
        draw.ellipse((cx - s * 0.24, cy + s * 0.02, cx - s * 0.02, cy + s * 0.24), fill=color)
        draw.ellipse((cx + s * 0.02, cy + s * 0.02, cx + s * 0.24, cy + s * 0.24), fill=color)
        draw.line((cx, cy - s * 0.16, cx, cy + s * 0.18), fill=(30, 30, 30, 220), width=4)
    elif kind == "flame":
        draw.polygon([(cx, cy - s * 0.32), (cx + s * 0.22, cy), (cx + s * 0.10, cy + s * 0.28),
                      (cx - s * 0.12, cy + s * 0.26), (cx - s * 0.22, cy)], fill=color)
    elif kind == "heart":
        draw.ellipse((cx - s * 0.24, cy - s * 0.20, cx - s * 0.02, cy + s * 0.04), fill=color)
        draw.ellipse((cx + s * 0.02, cy - s * 0.20, cx + s * 0.24, cy + s * 0.04), fill=color)
        draw.polygon([(cx - s * 0.24, cy - s * 0.06), (cx + s * 0.24, cy - s * 0.06), (cx, cy + s * 0.30)], fill=color)
    elif kind == "horn":
        draw.arc((cx - s * 0.26, cy - s * 0.28, cx + s * 0.26, cy + s * 0.20), 200, 340, fill=color, width=10)
        draw.line((cx + s * 0.22, cy - s * 0.14, cx + s * 0.34, cy - s * 0.30), fill=color, width=8)
    elif kind == "ribbon":
        draw.ellipse((cx - s * 0.08, cy - s * 0.08, cx + s * 0.08, cy + s * 0.08), fill=color)
        draw.polygon([(cx - s * 0.04, cy), (cx - s * 0.34, cy - s * 0.16), (cx - s * 0.30, cy + s * 0.16)], fill=color)
        draw.polygon([(cx + s * 0.04, cy), (cx + s * 0.34, cy - s * 0.16), (cx + s * 0.30, cy + s * 0.16)], fill=color)
    elif kind == "lips":
        draw.arc((cx - s * 0.28, cy - s * 0.18, cx + s * 0.28, cy + s * 0.20), 200, 340, fill=color, width=8)
        draw.arc((cx - s * 0.28, cy - s * 0.04, cx + s * 0.28, cy + s * 0.30), 20, 160, fill=color, width=8)
    elif kind == "fist":
        draw.rounded_rectangle((cx - s * 0.22, cy - s * 0.10, cx + s * 0.20, cy + s * 0.24), radius=8, fill=color)
        for i in range(4):
            x = cx - s * 0.20 + i * s * 0.10
            draw.rounded_rectangle((x, cy - s * 0.28, x + s * 0.08, cy + s * 0.02), radius=4, fill=color)
    elif kind == "coin":
        draw.ellipse((cx - s * 0.26, cy - s * 0.26, cx + s * 0.26, cy + s * 0.26), fill=color,
                     outline=(120, 90, 20, 255), width=6)
        ba.draw_note(draw, cx - s * 0.02, cy + s * 0.02, s * 0.26, (120, 90, 20), 230)


def main():
    for i, (name, accent, kind) in enumerate(CARDS):
        im = ba._card_bg(accent, seed=600 + i, center=(0.5, 0.54))
        glyph(ImageDraw.Draw(im), kind, SIZE, WHITE + (238,))
        ba.save(ba.vignette(im, 0.42).convert("RGB"), f"images/cards/{name}.png")

    for name, accent, kind in (
        ("star_concert", (150, 120, 255), "star"),
        ("butterfly_dance", (180, 150, 255), "butterfly"),
        ("justice_heart", (255, 90, 110), "heart"),
    ):
        im = ba.orb(128, accent)
        glyph(ImageDraw.Draw(im), kind, 128, WHITE + (240,))
        ba.save(im, f"icons/powers/{name}.png")

    print("batch6 art done")


if __name__ == "__main__":
    main()
