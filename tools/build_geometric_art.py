"""Build geometric card art + energy icons for MeloettaMod (no AI, deterministic).

Every non-official card gets a 192x192 pattern derived from a hash of its stem:
dark radial background, a type-tinted geometric composition (rings/polygons/arcs),
and a small note emblem in the centre. Energy icons are rebuilt in the same language.

Run: python -X utf8 tools/build_geometric_art.py --preview
"""
import argparse
import hashlib
import json
import math
import os
import random
import re

from PIL import Image, ImageDraw, ImageFilter

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
CARDS_SRC = os.path.join(ROOT, "mod_src", "Cards")
CARDS_OUT = os.path.join(ROOT, "assets", "images", "cards")
ICONS_OUT = os.path.join(ROOT, "assets", "icons")
SIZE = 192

PALETTES = {
    "Attack": ((255, 138, 128), (255, 196, 120), (110, 24, 40)),
    "Skill": ((126, 215, 199), (128, 176, 255), (10, 40, 44)),
    "Power": ((196, 140, 255), (126, 215, 199), (36, 16, 52)),
}

OFFICIAL = {
    "Nemona", "Touko", "N", "DaigoCollection", "OfficerJenny", "NurseJoy", "Homika",
    "Giovanni", "Alicia", "Lisya", "Fuuro", "Hikari", "Anxin",
}

SLUG = re.compile(r"([A-Za-z0-9])([A-Z])")
TYPE_RE = re.compile(r"base\(\d+\s*,\s*CardType\.(\w+)")


def lower_stem(name: str) -> str:
    return re.sub(r"(?<!^)(?=[A-Z])", "_", name).lower()


def cards():
    out = []
    for filename in sorted(os.listdir(CARDS_SRC)):
        if not filename.endswith(".cs"):
            continue
        text = open(os.path.join(CARDS_SRC, filename), encoding="utf-8").read()
        cls = re.search(r"class\s+(\w+)\s*:", text)
        if not cls or cls.group(1) in OFFICIAL:
            continue
        kind = TYPE_RE.search(text)
        out.append((lower_stem(cls.group(1)), kind.group(1) if kind else "Skill"))
    return out


def gradient(size, inner, outer):
    img = Image.new("RGB", (size, size), outer)
    draw = ImageDraw.Draw(img)
    cx = cy = size / 2
    for radius in range(size, 0, -2):
        t = radius / size
        color = tuple(int(outer[i] + (inner[i] - outer[i]) * (1 - t) ** 2) for i in range(3))
        draw.ellipse((cx - radius, cy - radius, cx + radius, cy + radius), fill=color)
    return img


def draw_pattern(draw, rng, size, accent, accent2):
    c = size / 2
    for layer in range(rng.randint(4, 7)):
        kind = rng.choice(["ring", "poly", "arc", "chevron", "dots", "grid"])
        alpha = rng.randint(30, 90)
        color = accent if rng.random() < 0.6 else accent2
        width = rng.choice([2, 3, 4])
        radius = rng.randint(int(size * 0.16), int(size * 0.46))

        if kind == "ring":
            draw.ellipse((c - radius, c - radius, c + radius, c + radius),
                         outline=color + (alpha,), width=width)
        elif kind == "poly":
            sides = rng.choice([3, 4, 6])
            rotation = rng.random() * math.pi
            points = [(c + radius * math.cos(rotation + 2 * math.pi * i / sides),
                       c + radius * math.sin(rotation + 2 * math.pi * i / sides)) for i in range(sides)]
            draw.polygon(points, outline=color + (alpha + 30,))
        elif kind == "arc":
            start = rng.random() * 360
            draw.arc((c - radius, c - radius, c + radius, c + radius), start, start + rng.randint(70, 200),
                     fill=color + (alpha + 30,), width=width + 1)
        elif kind == "chevron":
            step = radius / 3
            for i in range(3):
                y = c + i * step * 0.5
                draw.line((c - radius + i * step, y, c, y - step), fill=color + (alpha,), width=width)
                draw.line((c, y - step, c + radius - i * step, y), fill=color + (alpha,), width=width)
        elif kind == "dots":
            for _ in range(rng.randint(8, 16)):
                angle = rng.random() * math.tau
                r = rng.uniform(radius * 0.5, radius)
                x, y = c + r * math.cos(angle), c + r * math.sin(angle)
                d = rng.choice([2, 3, 4])
                draw.ellipse((x - d, y - d, x + d, y + d), fill=color + (alpha + 60,))
        else:
            step = rng.randint(12, 24)
            for offset in range(-size, size, step):
                draw.line((offset, 0, offset + size, size), fill=color + (alpha // 2,), width=1)


def draw_emblem(draw, size, accent):
    c = size / 2
    r = size * 0.115
    draw.ellipse((c - r, c - r, c + r, c + r), fill=(255, 255, 255, 235))
    draw.ellipse((c - r * 0.42, c - r * 0.42, c + r * 0.42, c + r * 0.42), fill=accent + (255,))
    stem_x = c + r * 0.62
    draw.rectangle((stem_x, c - r * 2.1, stem_x + 3, c), fill=(255, 255, 255, 235))
    draw.polygon([(stem_x + 3, c - r * 2.1), (stem_x + r * 1.5, c - r * 1.55),
                  (stem_x + 3, c - r * 1.15)], fill=(255, 255, 255, 235))


def build_card(stem, kind, path):
    seed = int.from_bytes(hashlib.sha256(stem.encode()).digest()[:8], "big")
    rng = random.Random(seed)
    accent, accent2, outer = PALETTES.get(kind, PALETTES["Skill"])
    base = gradient(SIZE, (26, 30, 38), outer).convert("RGBA")
    layer = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
    draw_pattern(ImageDraw.Draw(layer), rng, SIZE, accent, accent2)
    base.alpha_composite(layer)
    emblem = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 0))
    draw_emblem(ImageDraw.Draw(emblem), SIZE, accent)
    base.alpha_composite(emblem)
    # vignette
    mask = Image.new("L", (SIZE, SIZE), 0)
    mdraw = ImageDraw.Draw(mask)
    mdraw.ellipse((-SIZE * 0.25, -SIZE * 0.25, SIZE * 1.25, SIZE * 1.25), fill=255)
    mask = mask.filter(ImageFilter.GaussianBlur(SIZE // 12))
    dark = Image.new("RGBA", (SIZE, SIZE), (0, 0, 0, 150))
    base = Image.composite(base, Image.alpha_composite(base, dark), mask)
    base.convert("RGB").save(path)


def energy_orb(size, up):
    img = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    m = size * 0.06
    d.ellipse((m, m, size - m, size - m), fill=(14, 22, 30, 255), outline=(126, 215, 199, 255),
              width=max(2, size // 40))
    c = size / 2
    r = size * 0.26
    if up:
        points = [(c, c - r), (c - r, c + r * 0.85), (c + r, c + r * 0.85)]
        color = (126, 215, 199, 255)
    else:
        points = [(c, c + r), (c - r, c - r * 0.85), (c + r, c - r * 0.85)]
        color = (255, 154, 77, 255)
    d.polygon(points, fill=color)
    d.ellipse((c - size * 0.035, c - size * 0.035, c + size * 0.035, c + size * 0.035), fill=(255, 255, 255, 220))
    return img


def build_icons():
    os.makedirs(ICONS_OUT, exist_ok=True)
    big = energy_orb(256, up=True)
    big.save(os.path.join(ICONS_OUT, "energy_meloetta.png"))
    small = big.resize((24, 24), Image.LANCZOS).filter(ImageFilter.UnsharpMask(1.0, 90, 2))
    small.save(os.path.join(ICONS_OUT, "energy_icon_24.png"))
    energy_orb(256, up=True).save(os.path.join(ICONS_OUT, "energy_aria.png"))
    energy_orb(256, up=False).save(os.path.join(ICONS_OUT, "energy_pirouette.png"))


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--preview", action="store_true")
    args = parser.parse_args()

    os.makedirs(CARDS_OUT, exist_ok=True)
    all_cards = cards()
    for stem, kind in all_cards:
        build_card(stem, kind, os.path.join(CARDS_OUT, stem + ".png"))
    build_icons()
    print(f"built {len(all_cards)} card patterns + 3 energy icons")

    if args.preview:
        cols, rows, cell = 6, 4, 170
        sheet = Image.new("RGB", (cols * cell, rows * cell), (24, 26, 30))
        sample = all_cards[: cols * rows]
        for i, (stem, _kind) in enumerate(sample):
            art = Image.open(os.path.join(CARDS_OUT, stem + ".png")).resize((160, 160))
            sheet.paste(art, ((i % cols) * cell + 5, (i // cols) * cell + 5))
        os.makedirs(os.path.join(ROOT, "build"), exist_ok=True)
        sheet.save(os.path.join(ROOT, "build", "geometric-preview.png"))
        print("wrote build/geometric-preview.png")


if __name__ == "__main__":
    main()
