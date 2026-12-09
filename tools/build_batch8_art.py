import os
import sys
from PIL import ImageDraw

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import build_assets as ba

CARDS = [
    ("soft_shrimp", ba.CORAL, "shield"),
    ("bel_canto", ba.TEAL, "note"),
    ("comfort", (255, 150, 180), "heart"),
    ("disbelief", (150, 160, 220), "cards"),
    ("pump_up", (200, 120, 255), "arrow"),
]


def glyph(draw, kind, s, color):
    cx = cy = s / 2
    if kind == "shield":
        draw.polygon([(cx, cy - s * 0.25), (cx + s * 0.22, cy - s * 0.12), (cx + s * 0.18, cy + s * 0.16),
                      (cx, cy + s * 0.28), (cx - s * 0.18, cy + s * 0.16), (cx - s * 0.22, cy - s * 0.12)],
                     fill=color, outline=(255, 255, 255, 220))
    elif kind == "note":
        ba.draw_note(draw, cx - s * 0.02, cy + s * 0.02, s * 0.42, color[:3], 235)
    elif kind == "heart":
        draw.ellipse((cx - s * 0.20, cy - s * 0.16, cx - s * 0.02, cy + s * 0.04), fill=color)
        draw.ellipse((cx + s * 0.02, cy - s * 0.16, cx + s * 0.20, cy + s * 0.04), fill=color)
        draw.polygon([(cx - s * 0.20, cy - s * 0.05), (cx + s * 0.20, cy - s * 0.05), (cx, cy + s * 0.26)], fill=color)
    elif kind == "cards":
        for dx, dy in ((-0.10, 0.02), (0.0, -0.04), (0.10, 0.02)):
            draw.rounded_rectangle((cx + s * (dx - 0.10), cy + s * (dy - 0.18),
                                    cx + s * (dx + 0.08), cy + s * (dy + 0.16)),
                                   radius=s * 0.03, fill=color, outline=(255, 255, 255, 210))
    elif kind == "arrow":
        draw.polygon([(cx, cy - s * 0.28), (cx + s * 0.16, cy - s * 0.04), (cx + s * 0.06, cy - s * 0.04),
                      (cx + s * 0.06, cy + s * 0.26), (cx - s * 0.06, cy + s * 0.26), (cx - s * 0.06, cy - s * 0.04),
                      (cx - s * 0.16, cy - s * 0.04)], fill=color)


def main():
    for i, (name, accent, kind) in enumerate(CARDS):
        im = ba._card_bg(accent, seed=500 + i, center=(0.5, 0.54))
        glyph(ImageDraw.Draw(im), kind, 192, (255, 250, 240, 240))
        ba.save(ba.vignette(im, 0.42).convert("RGB"), f"images/cards/{name}.png")

    for name, accent, kind in [("bel_canto", ba.TEAL, "note"), ("form_sync", (200, 120, 255), "arrow"),
                               ("soft_shell_strength", ba.CORAL, "shield"), ("merciful", ba.GOLD, "heart")]:
        im = ba.orb(128, accent)
        glyph(ImageDraw.Draw(im), kind, 128, (255, 255, 255, 240))
        ba.save(im, f"icons/powers/{name}.png")
    print("batch8 art done")


if __name__ == "__main__":
    main()
