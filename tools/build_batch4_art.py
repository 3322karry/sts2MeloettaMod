"""Procedural art for batch 4 cards (no AI)."""
import os
import sys

from PIL import Image, ImageDraw

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import build_assets as ba  # noqa: E402
import build_batch2_art as b2  # noqa: E402

WHITE = (255, 250, 240)
SIZE = 192

CARDS = [
    ("cheer", (255, 190, 90), "wave"),
    ("supporter_association", (140, 120, 255), "crown"),
    ("call_for_help", (255, 140, 120), "scatter"),
    ("lime", (140, 220, 110), "note_heart"),
    ("tail_slap", (220, 160, 110), "spin1"),
    ("dr_karina", (120, 200, 220), "star"),
    ("punk_rock", (240, 90, 140), "spiral"),
    ("round", (200, 180, 120), "spin2"),
    ("giovanni", (120, 110, 160), "crown"),
    ("doom_song", (170, 90, 200), "eye"),
    ("cricketune", (150, 220, 130), "wave"),
    ("u_turn", (120, 180, 240), "spin3"),
    ("wish", (250, 210, 120), "star"),
    ("moist_voice", (120, 210, 220), "note_heart"),
    ("yoga_force", (255, 170, 120), "sun"),
    ("gain_consonance_20_token", (140, 220, 200), "sun"),
    ("lose_consonance_20_token", (180, 140, 220), "eye"),
]

ICONS = [
    ("supporter_limit", (140, 120, 255), "crown"),
    ("next_turn_energy", (120, 200, 220), "sun"),
    ("punk_rock", (240, 90, 140), "spiral"),
    ("moist_voice", (120, 210, 220), "note_heart"),
    ("yoga_power", (255, 170, 120), "sun"),
    ("wish", (250, 210, 120), "star"),
]


def main():
    for i, (name, accent, kind) in enumerate(CARDS):
        im = ba._card_bg(accent, seed=400 + i, center=(0.5, 0.54))
        b2.glyph(ImageDraw.Draw(im), kind, SIZE, WHITE + (235,))
        ba.save(ba.vignette(im, 0.42).convert("RGB"), f"images/cards/{name}.png")

    for name, accent, kind in ICONS:
        im = ba.orb(128, accent)
        b2.glyph(ImageDraw.Draw(im), kind, 128, WHITE + (240,))
        ba.save(im, f"icons/powers/{name}.png")

    print("batch4 art done")


if __name__ == "__main__":
    main()
