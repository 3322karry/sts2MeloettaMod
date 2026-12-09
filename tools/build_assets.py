"""Compose Meloetta mod art from the downloaded PokeAPI sprite sources.

Inputs : raw_sprites/<form>/*.png (see tools/fetch_sprites.py)
Outputs: assets/images/**/*.png, assets/icons/**/*.png, assets/materials/*.tres

Run:  python tools/build_assets.py
      python tools/build_assets.py --preview   # also writes build/asset-preview.png
"""
import argparse
import math
import os
import random

from PIL import Image, ImageChops, ImageDraw, ImageEnhance, ImageFilter

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
RAW = os.path.join(ROOT, "raw_sprites")
ASSETS = os.path.join(ROOT, "assets")

TEAL = (126, 215, 199)
TEAL_DARK = (46, 125, 116)
INK = (12, 32, 35)
GOLD = (255, 209, 102)
CORAL = (224, 90, 90)
VIOLET = (155, 140, 255)
ORANGE = (255, 159, 104)


# ---------------------------------------------------------------- helpers
def load(form: str, name: str) -> Image.Image:
    path = os.path.join(RAW, form, name)
    if not os.path.exists(path):
        raise FileNotFoundError(path)
    return Image.open(path).convert("RGBA")


def trim(im: Image.Image, padding: int = 2) -> Image.Image:
    bbox = im.getchannel("A").getbbox()
    if not bbox:
        return im
    left, top, right, bottom = bbox
    left = max(0, left - padding)
    top = max(0, top - padding)
    right = min(im.width, right + padding)
    bottom = min(im.height, bottom + padding)
    return im.crop((left, top, right, bottom))


def fit_on_canvas(im: Image.Image, size: tuple[int, int], margin: float = 0.06) -> Image.Image:
    cw, ch = size
    inner_w = max(1, int(cw * (1 - 2 * margin)))
    inner_h = max(1, int(ch * (1 - 2 * margin)))
    ratio = min(inner_w / im.width, inner_h / im.height)
    resized = im.resize((max(1, int(im.width * ratio)), max(1, int(im.height * ratio))), Image.LANCZOS)
    canvas = Image.new("RGBA", (cw, ch), (0, 0, 0, 0))
    canvas.alpha_composite(resized, ((cw - resized.width) // 2, (ch - resized.height) // 2))
    return canvas


def vertical_gradient(size: tuple[int, int], top: tuple[int, int, int], bottom: tuple[int, int, int]) -> Image.Image:
    w, h = size
    base = Image.new("RGB", (1, h))
    for y in range(h):
        t = y / max(1, h - 1)
        base.putpixel((0, y), (
            int(top[0] + (bottom[0] - top[0]) * t),
            int(top[1] + (bottom[1] - top[1]) * t),
            int(top[2] + (bottom[2] - top[2]) * t),
        ))
    return base.resize((w, h), Image.BILINEAR).convert("RGBA")


def radial_glow(size: tuple[int, int], color: tuple[int, int, int], alpha: int = 190,
                radius: float = 0.55, center: tuple[float, float] = (0.5, 0.5)) -> Image.Image:
    w, h = size
    mask = Image.new("L", (w, h), 0)
    draw = ImageDraw.Draw(mask)
    cx, cy = center[0] * w, center[1] * h
    max_r = radius * max(w, h)
    steps = 48
    for i in range(steps, 0, -1):
        t = i / steps
        r = max_r * t
        value = int(alpha * (1 - t) ** 2)
        draw.ellipse((cx - r, cy - r, cx + r, cy + r), fill=value)
    glow = Image.new("RGBA", (w, h), color + (0,))
    glow.putalpha(mask)
    return glow


def vignette(im: Image.Image, strength: float = 0.55) -> Image.Image:
    w, h = im.size
    glow = radial_glow((w, h), (0, 0, 0), alpha=255, radius=0.78)
    mask = ImageChops.invert(glow.getchannel("A")).point(lambda v: int(v * strength))
    overlay = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    overlay.putalpha(mask)
    out = im.copy()
    out.alpha_composite(overlay)
    return out


def staff_lines(im: Image.Image, color: tuple[int, int, int] = (255, 255, 255), alpha: int = 26,
                count: int = 5, span: float = 0.62, center_y: float = 0.5) -> Image.Image:
    w, h = im.size
    overlay = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    draw = ImageDraw.Draw(overlay)
    gap = h * span / max(1, count - 1)
    start = h * center_y - gap * (count - 1) / 2
    for i in range(count):
        y = start + gap * i
        draw.line((w * 0.06, y, w * 0.94, y), fill=color + (alpha,), width=max(1, h // 180))
    out = im.copy()
    out.alpha_composite(overlay)
    return out


def rotated_ellipse(draw: ImageDraw.ImageDraw, cx: float, cy: float, rx: float, ry: float,
                    angle_deg: float, fill, steps: int = 32) -> None:
    angle = math.radians(angle_deg)
    cos_a, sin_a = math.cos(angle), math.sin(angle)
    points = []
    for i in range(steps):
        t = 2 * math.pi * i / steps
        x, y = rx * math.cos(t), ry * math.sin(t)
        points.append((cx + x * cos_a - y * sin_a, cy + x * sin_a + y * cos_a))
    draw.polygon(points, fill=fill)


def bezier(p0, p1, p2, steps: int = 12):
    out = []
    for i in range(steps + 1):
        t = i / steps
        u = 1 - t
        out.append((u * u * p0[0] + 2 * u * t * p1[0] + t * t * p2[0],
                    u * u * p0[1] + 2 * u * t * p1[1] + t * t * p2[1]))
    return out


def draw_note(draw: ImageDraw.ImageDraw, cx: float, cy: float, scale: float,
              color: tuple[int, int, int], alpha: int = 255) -> None:
    """Eighth note with a slanted head and a tapered flag."""
    fill = color + (alpha,)
    head_rx, head_ry = scale * 0.15, scale * 0.11
    rotated_ellipse(draw, cx, cy, head_rx, head_ry, -22, fill)

    stem_x = cx + head_rx * 0.72
    stem_w = max(1.5, scale * 0.035)
    stem_top = cy - scale * 0.62
    draw.rectangle((stem_x, stem_top, stem_x + stem_w, cy), fill=fill)

    outer = bezier((stem_x + stem_w, stem_top),
                   (stem_x + scale * 0.22, stem_top + scale * 0.02),
                   (stem_x + scale * 0.16, stem_top + scale * 0.20))
    inner = bezier((stem_x + scale * 0.16, stem_top + scale * 0.20),
                   (stem_x + scale * 0.10, stem_top + scale * 0.11),
                   (stem_x + stem_w, stem_top + scale * 0.12))
    draw.polygon(outer + inner, fill=fill)


def scatter_notes(im: Image.Image, color: tuple[int, int, int], alpha: int = 22, seed: int = 0) -> Image.Image:
    w, h = im.size
    overlay = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    draw = ImageDraw.Draw(overlay)
    rng = random.Random(seed)
    for _ in range(6):
        cx = rng.uniform(0.06, 0.94) * w
        cy = rng.uniform(0.10, 0.90) * h
        draw_note(draw, cx, cy, rng.uniform(0.18, 0.34) * h, color, alpha)
    out = im.copy()
    out.alpha_composite(overlay)
    return out


def silhouette(im: Image.Image, color: tuple[int, int, int] = (255, 255, 255), grow: int = 3) -> Image.Image:
    alpha = im.getchannel("A")
    if grow > 0:
        alpha = alpha.filter(ImageFilter.MaxFilter(grow * 2 + 1))
    out = Image.new("RGBA", im.size, color + (0,))
    out.putalpha(alpha)
    return out


def tint(im: Image.Image, color: tuple[int, int, int], strength: float = 0.45) -> Image.Image:
    tinted = Image.new("RGBA", im.size, color + (255,))
    out = Image.blend(im, Image.composite(tinted, im, im.getchannel("A")), strength)
    out.putalpha(im.getchannel("A"))
    return out


def save(im: Image.Image, rel: str) -> None:
    path = os.path.join(ASSETS, rel.replace("/", os.sep))
    os.makedirs(os.path.dirname(path), exist_ok=True)
    im.save(path)
    print(f"wrote assets/{rel} {im.size} {im.mode}")


# ---------------------------------------------------------------- character
def build_map_marker() -> None:
    """Run-map marker only. Character combat sprites / portraits are produced by
    tools/prepare_character_sprites.py from the AI-generated two-form art."""
    marker = Image.new("RGBA", (64, 64), (0, 0, 0, 0))
    glow = radial_glow((64, 64), TEAL, alpha=90, radius=0.46)
    marker.alpha_composite(glow)
    outline = Image.new("RGBA", (64, 64), (0, 0, 0, 0))
    draw_note(ImageDraw.Draw(outline), 30, 38, 44, (255, 255, 255), 255)
    outline = silhouette(outline, (10, 26, 28), grow=2)
    marker.alpha_composite(outline)
    core = Image.new("RGBA", (64, 64), (0, 0, 0, 0))
    draw_note(ImageDraw.Draw(core), 30, 38, 44, (255, 255, 255), 255)
    marker.alpha_composite(core)
    save(marker, "images/character/meloetta_map_marker.png")


# ---------------------------------------------------------------- cards
CARD_SPECS = [
    ("meloetta_strike", "pirouette", CORAL),
    ("meloetta_defend", "aria", TEAL),
    ("relic_song", "both", GOLD),
    ("echoed_voice", "aria", VIOLET),
    ("teeter_dance", "pirouette", ORANGE),
]


def build_card_art(name: str, form: str, accent: tuple[int, int, int]) -> None:
    size = 192
    dark = tuple(max(4, int(c * 0.22)) for c in accent)
    im = vertical_gradient((size, size), dark, (7, 17, 19))
    im.alpha_composite(radial_glow((size, size), accent, alpha=170, radius=0.62, center=(0.5, 0.62)))

    # diagonal accent band
    band = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    band_draw = ImageDraw.Draw(band)
    band_draw.polygon([(0, size * 0.72), (size, size * 0.36), (size, size * 0.52), (0, size * 0.88)],
                      fill=accent + (38,))
    im.alpha_composite(band)

    im = staff_lines(im, (255, 255, 255), alpha=22, count=5, span=0.78, center_y=0.52)
    im = scatter_notes(im, accent, alpha=34, seed=sum(ord(c) for c in name))

    # ground shadow
    shadow = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    ImageDraw.Draw(shadow).ellipse((size * 0.22, size * 0.78, size * 0.78, size * 0.90), fill=(0, 0, 0, 120))
    shadow = shadow.filter(ImageFilter.GaussianBlur(6))
    im.alpha_composite(shadow)

    if form == "both":
        aria = fit_on_canvas(trim(load("aria", "home.png")), (int(size * 0.56), int(size * 0.94)), margin=0.02)
        pirouette = fit_on_canvas(trim(load("pirouette", "home.png")), (int(size * 0.56), int(size * 0.94)),
                                  margin=0.02)
        im.alpha_composite(aria, (int(size * 0.00), int(size * 0.05)))
        im.alpha_composite(pirouette, (int(size * 0.44), int(size * 0.05)))
    else:
        sprite = fit_on_canvas(trim(load(form, "home.png")), (size, size), margin=0.06)
        im.alpha_composite(sprite)

    im = vignette(im, 0.42)
    rgb = im.convert("RGB")
    save(rgb, f"images/cards/{name}.png")


# ---------------------------------------------------------------- icons
def orb(size: int, accent: tuple[int, int, int]) -> Image.Image:
    im = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    draw = ImageDraw.Draw(im)
    pad = size * 0.06
    draw.ellipse((pad, pad, size - pad, size - pad), fill=(6, 16, 18, 255),
                 outline=(0, 0, 0, 255), width=max(1, size // 40))
    im.alpha_composite(radial_glow((size, size), accent, alpha=220, radius=0.42, center=(0.5, 0.42)))
    draw = ImageDraw.Draw(im)
    inner = size * 0.16
    draw.ellipse((inner, inner, size - inner, size - inner), outline=accent + (255,), width=max(1, size // 42))
    draw_note(draw, size * 0.46, size * 0.58, size * 0.52, (255, 255, 255), 245)
    return im


def build_icons() -> None:

    # aria power: teal note with sound waves
    aria = orb(128, TEAL)
    draw = ImageDraw.Draw(aria)
    for i, a in enumerate((150, 100, 60)):
        r = 128 * (0.34 + i * 0.08)
        draw.arc((64 - r, 64 - r, 64 + r, 64 + r), start=-55, end=55, fill=TEAL + (a,), width=4)
    save(aria, "icons/powers/aria_form.png")

    # pirouette power: coral note with a dance swirl
    pir = orb(128, ORANGE)
    draw = ImageDraw.Draw(pir)
    for i in range(3):
        r = 128 * (0.30 + i * 0.09)
        draw.arc((64 - r, 64 - r, 64 + r, 64 + r), start=120 + i * 8, end=330 + i * 8,
                 fill=ORANGE + (150 - i * 40,), width=4)
    save(pir, "icons/powers/pirouette_form.png")


# ---------------------------------------------------------------- extended icons
def draw_arrow(draw: ImageDraw.ImageDraw, cx: float, cy: float, length: float, width: float,
               color: tuple[int, int, int], up: bool = True, alpha: int = 255) -> None:
    half = length / 2
    tip_y = cy - half if up else cy + half
    tail_y = cy + half if up else cy - half
    shaft = width * 0.16
    head = width * 0.5
    base_y = tip_y + length * 0.40 if up else tip_y - length * 0.40
    points = [(cx, tip_y), (cx - head, base_y), (cx - shaft, base_y),
              (cx - shaft, tail_y), (cx + shaft, tail_y), (cx + shaft, base_y), (cx + head, base_y)]
    draw.polygon(points, fill=color + (alpha,))


def gem(size: int, rim: tuple[int, int, int], inner: tuple[int, int, int]) -> Image.Image:
    im = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    draw = ImageDraw.Draw(im)
    cx, cy = size / 2, size / 2
    r = size * 0.40
    points = [(cx, cy - r), (cx + r * 0.92, cy - r * 0.28), (cx + r * 0.62, cy + r * 0.86),
              (cx - r * 0.62, cy + r * 0.86), (cx - r * 0.92, cy - r * 0.28)]
    draw.polygon(points, fill=inner + (255,), outline=rim + (255,))
    draw.line([(cx, cy - r), (cx, cy + r * 0.86)], fill=rim + (170,), width=max(2, size // 56))
    draw.line([(cx - r * 0.92, cy - r * 0.28), (cx + r * 0.92, cy - r * 0.28)],
              fill=rim + (120,), width=max(1, size // 72))
    im.alpha_composite(radial_glow((size, size), rim, alpha=90, radius=0.46))
    return im


def crescent(size: int, color: tuple[int, int, int], alpha: int = 255) -> Image.Image:
    im = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    mask = Image.new("L", (size, size), 0)
    draw = ImageDraw.Draw(mask)
    pad = size * 0.14
    draw.ellipse((pad, pad, size - pad, size - pad), fill=255)
    draw.ellipse((pad + size * 0.30, pad - size * 0.06, size - pad + size * 0.16, size - pad - size * 0.02), fill=0)
    layer = Image.new("RGBA", (size, size), color + (alpha,))
    layer.putalpha(mask)
    im.alpha_composite(layer)
    return im


def build_extended_icons() -> None:
    # relic: score gems
    for name, rim, inner in (("score_gem", GOLD, (20, 58, 56)), ("full_score_gem", (255, 236, 170), (52, 36, 12))):
        im = gem(128, rim, inner)
        draw = ImageDraw.Draw(im)
        for i in range(3):
            y = 54 + i * 10
            draw.line((28, y, 100, y), fill=(255, 255, 255, 34), width=2)
        draw_note(draw, 58, 74, 46, rim if name == "score_gem" else (255, 246, 214), 250)
        if name == "full_score_gem":
            for x, y, s in ((96, 34, 10), (30, 92, 8), (100, 96, 7)):
                draw.polygon([(x, y - s), (x + s * 0.35, y - s * 0.35), (x + s, y),
                              (x + s * 0.35, y + s * 0.35), (x, y + s),
                              (x - s * 0.35, y + s * 0.35), (x - s, y),
                              (x - s * 0.35, y - s * 0.35)], fill=(255, 244, 200, 220))
        save(im, f"icons/relics/{name}.png")
        save(silhouette(im, (255, 255, 255), grow=2), f"icons/relics/{name}_outline.png")

    # power: consonance (tuning fork)
    cons = orb(128, TEAL)
    draw = ImageDraw.Draw(cons)
    for i, a in enumerate((170, 110, 60)):
        r = 128 * (0.36 + i * 0.07)
        draw.arc((64 - r, 64 - r, 64 + r, 64 + r), start=-42, end=42, fill=TEAL + (a,), width=4)
    draw.rounded_rectangle((52, 30, 60, 70), radius=4, fill=(240, 255, 252, 245))
    draw.rounded_rectangle((68, 30, 76, 70), radius=4, fill=(240, 255, 252, 245))
    draw.arc((52, 52, 76, 82), start=0, end=180, fill=(240, 255, 252, 245), width=6)
    draw.rectangle((61, 72, 67, 98), fill=(240, 255, 252, 245))
    save(cons, "icons/powers/consonance.png")

    # power: tone directions
    for name, accent, up in (("tone_up", TEAL, True), ("tone_down", ORANGE, False)):
        im = orb(128, accent)
        draw = ImageDraw.Draw(im)
        draw_arrow(draw, 52, 66, 66, 46, (255, 255, 255), up=up, alpha=235)
        draw_note(draw, 86, 82, 34, (255, 255, 255), 220)
        save(im, f"icons/powers/{name}.png")

    # power: sleep + max sleep turns
    sleep = orb(128, (150, 150, 230))
    draw = ImageDraw.Draw(sleep)
    sleep.alpha_composite(crescent(96, (240, 240, 255), 235), (16, 14))
    for x, y, s in ((78, 48, 20), (92, 70, 14), (80, 88, 10)):
        draw.polygon([(x, y), (x + s, y), (x, y + s), (x + s, y + s)], outline=(240, 240, 255, 230), width=3)
    save(sleep, "icons/powers/sleep.png")

    max_sleep = orb(128, (120, 140, 255))
    draw = ImageDraw.Draw(max_sleep)
    draw.polygon([(44, 32), (84, 32), (64, 64)], outline=(240, 244, 255, 240), width=4)
    draw.polygon([(44, 96), (84, 96), (64, 64)], outline=(240, 244, 255, 240), width=4)
    draw.line((44, 30, 44, 24, 84, 24, 84, 30), fill=(240, 244, 255, 220), width=3)
    draw.line((44, 98, 44, 104, 84, 104, 84, 98), fill=(240, 244, 255, 220), width=3)
    draw.line((52, 40, 76, 40), fill=(240, 244, 255, 160), width=2)
    draw.line((52, 88, 76, 88), fill=(240, 244, 255, 160), width=2)
    save(max_sleep, "icons/powers/max_sleep_turns.png")

    # keyword: extra chance badge
    kw = Image.new("RGBA", (64, 64), (0, 0, 0, 0))
    draw = ImageDraw.Draw(kw)
    draw.ellipse((4, 4, 60, 60), fill=(28, 22, 10, 255), outline=GOLD + (240,), width=3)
    kw.alpha_composite(radial_glow((64, 64), GOLD, alpha=130, radius=0.42))
    draw = ImageDraw.Draw(kw)
    draw.ellipse((20, 20, 27, 27), fill=(255, 246, 214, 245))
    draw.ellipse((37, 37, 44, 44), fill=(255, 246, 214, 245))
    draw.line((44, 18, 20, 46), fill=(255, 246, 214, 245), width=4)
    save(kw, "icons/keywords/extra.png")


def build_tone_cards() -> None:
    specs = [
        ("ascend_tone", TEAL, True, "每回合 +5"),
        ("descend_tone", ORANGE, False, "每回合 -5"),
        ("raise_tone", TEAL, True, "+5"),
        ("lower_tone", ORANGE, False, "-5"),
    ]
    for name, accent, up, _label in specs:
        size = 192
        dark = tuple(max(4, int(c * 0.20)) for c in accent)
        im = vertical_gradient((size, size), dark, (7, 17, 19))
        im.alpha_composite(radial_glow((size, size), accent, alpha=180, radius=0.6, center=(0.5, 0.5)))
        im = staff_lines(im, (255, 255, 255), alpha=26, count=5, span=0.8, center_y=0.5)
        draw = ImageDraw.Draw(im)
        draw_arrow(draw, size * 0.40, size * 0.52, size * 0.62, size * 0.46, (255, 255, 255), up=up, alpha=230)
        draw_note(draw, size * 0.68, size * 0.64, size * 0.42, (255, 255, 255), 210)
        im = vignette(im, 0.4)
        save(im.convert("RGB"), f"images/cards/{name}.png")


def build_eternal_song() -> None:
    size = 192
    im = vertical_gradient((size, size), (72, 54, 12), (10, 18, 20))
    im.alpha_composite(radial_glow((size, size), (255, 226, 140), alpha=210, radius=0.62, center=(0.5, 0.56)))
    im = staff_lines(im, (255, 246, 214), alpha=34, count=5, span=0.82, center_y=0.5)
    im = scatter_notes(im, (255, 236, 170), alpha=42, seed=99)
    aria = fit_on_canvas(trim(load("aria", "home.png")), (int(size * 0.56), int(size * 0.94)), margin=0.02)
    pirouette = fit_on_canvas(trim(load("pirouette", "home.png")), (int(size * 0.56), int(size * 0.94)), margin=0.02)
    im.alpha_composite(aria, (0, int(size * 0.05)))
    im.alpha_composite(pirouette, (int(size * 0.44), int(size * 0.05)))
    for x, y, s in ((18, 22, 9), (170, 30, 8), (160, 150, 7), (26, 156, 6)):
        draw = ImageDraw.Draw(im)
        draw.polygon([(x, y - s), (x + s * 0.35, y - s * 0.35), (x + s, y),
                      (x + s * 0.35, y + s * 0.35), (x, y + s),
                      (x - s * 0.35, y + s * 0.35), (x - s, y),
                      (x - s * 0.35, y - s * 0.35)], fill=(255, 250, 220, 230))
    im = vignette(im, 0.38)
    save(im.convert("RGB"), "images/cards/eternal_song.png")


# ---------------------------------------------------------------- extra reward cards
def _card_bg(accent, seed=0, center=(0.5, 0.55)):
    size = 192
    dark = tuple(max(4, int(c * 0.20)) for c in accent)
    im = vertical_gradient((size, size), dark, (7, 17, 19))
    im.alpha_composite(radial_glow((size, size), accent, alpha=185, radius=0.60, center=center))
    im = staff_lines(im, (255, 255, 255), alpha=24, count=5, span=0.82, center_y=0.52)
    im = scatter_notes(im, accent, alpha=30, seed=seed)
    return im


def build_extra_cards() -> None:
    size = 192

    # 音爆：冲击环
    im = _card_bg(CORAL, 11)
    draw = ImageDraw.Draw(im)
    for i, a in enumerate((170, 120, 70, 40)):
        r = size * (0.16 + i * 0.075)
        draw.ellipse((size / 2 - r, size / 2 - r, size / 2 + r, size / 2 + r),
                     outline=(255, 220, 190, a), width=max(2, 5 - i))
    draw_note(draw, size * 0.46, size * 0.58, size * 0.42, (255, 246, 235), 240)
    save(vignette(im, 0.40).convert("RGB"), "images/cards/sonic_boom.png")

    # 旋律守护：盾形
    im = _card_bg(TEAL, 12)
    draw = ImageDraw.Draw(im)
    shield = [(size * 0.5, size * 0.18), (size * 0.78, size * 0.30), (size * 0.72, size * 0.68),
              (size * 0.5, size * 0.84), (size * 0.28, size * 0.68), (size * 0.22, size * 0.30)]
    draw.polygon(shield, fill=(8, 40, 40, 190), outline=(210, 255, 245, 230))
    draw.line(shield + [shield[0]], fill=(210, 255, 245, 230), width=4)
    draw_note(draw, size * 0.46, size * 0.56, size * 0.34, (230, 255, 250), 240)
    save(vignette(im, 0.40).convert("RGB"), "images/cards/melodic_guard.png")

    # 调律波：波形
    im = _card_bg(VIOLET, 13, center=(0.5, 0.5))
    draw = ImageDraw.Draw(im)
    for k, amp, alpha in ((0, 26, 220), (1, 18, 150), (2, 10, 100)):
        pts = []
        for x in range(18, 174, 3):
            y = size * 0.52 + math.sin((x + k * 14) / 13.0) * amp
            pts.append((x, y))
        draw.line(pts, fill=(235, 230, 255, alpha), width=4 - k)
    draw_note(draw, size * 0.72, size * 0.70, size * 0.34, (255, 255, 255), 220)
    save(vignette(im, 0.40).convert("RGB"), "images/cards/tuning_wave.png")

    # 谐波脉冲：同心圆
    im = _card_bg(VIOLET, 14)
    draw = ImageDraw.Draw(im)
    for i in range(4):
        r = size * (0.14 + i * 0.08)
        draw.arc((size / 2 - r, size / 2 - r, size / 2 + r, size / 2 + r),
                 start=-60 + i * 12, end=120 + i * 12, fill=(240, 235, 255, 210 - i * 40), width=4)
    draw_note(draw, size * 0.48, size * 0.56, size * 0.40, (255, 255, 255), 240)
    save(vignette(im, 0.40).convert("RGB"), "images/cards/harmonic_pulse.png")

    # 渐强：上升柱 + 箭头
    im = _card_bg(CORAL, 15)
    draw = ImageDraw.Draw(im)
    for i, h in enumerate((36, 58, 82, 108)):
        x = size * 0.20 + i * size * 0.16
        draw.rectangle((x, size * 0.78 - h, x + size * 0.10, size * 0.82), fill=(255, 205, 180, 190))
    draw_arrow(draw, size * 0.66, size * 0.34, size * 0.42, size * 0.34, (255, 245, 235), up=True, alpha=230)
    save(vignette(im, 0.40).convert("RGB"), "images/cards/crescendo.png")

    # 终曲：星芒
    im = _card_bg(GOLD, 16)
    draw = ImageDraw.Draw(im)
    for k in range(12):
        ang = math.radians(k * 30)
        x1, y1 = size / 2 + math.cos(ang) * size * 0.10, size / 2 + math.sin(ang) * size * 0.10
        x2, y2 = size / 2 + math.cos(ang) * size * 0.40, size / 2 + math.sin(ang) * size * 0.40
        draw.line((x1, y1, x2, y2), fill=(255, 240, 190, 150), width=3)
    draw_note(draw, size * 0.44, size * 0.58, size * 0.44, (255, 250, 225), 245)
    draw_note(draw, size * 0.66, size * 0.44, size * 0.28, (255, 240, 190), 190)
    save(vignette(im, 0.38).convert("RGB"), "images/cards/grand_finale.png")


# ---------------------------------------------------------------- material
FRAME_MATERIAL = '''[gd_resource type="ShaderMaterial" load_steps=2 format=3]

[ext_resource type="Shader" path="res://shaders/hsv.gdshader" id="1_meloetta"]

[resource]
resource_local_to_scene = true
shader = ExtResource("1_meloetta")
shader_parameter/h = 0.44
shader_parameter/s = 0.72
shader_parameter/v = 1.0
'''


def build_material() -> None:
    path = os.path.join(ASSETS, "materials", "card_frame_meloetta_mat.tres")
    os.makedirs(os.path.dirname(path), exist_ok=True)
    with open(path, "w", encoding="utf-8", newline="\n") as fh:
        fh.write(FRAME_MATERIAL)
    print("wrote assets/materials/card_frame_meloetta_mat.tres")


# ---------------------------------------------------------------- preview
def build_preview() -> None:
    tiles = [
        ("aria sprite", "images/character/meloetta_aria.png"),
        ("pirouette sprite", "images/character/meloetta_pirouette.png"),
        ("select", "images/character/meloetta_select.png"),
        ("icon", "images/character/meloetta_icon.png"),
        ("marker", "images/character/meloetta_map_marker.png"),
        ("strike", "images/cards/meloetta_strike.png"),
        ("defend", "images/cards/meloetta_defend.png"),
        ("relic song", "images/cards/relic_song.png"),
        ("echoed voice", "images/cards/echoed_voice.png"),
        ("teeter dance", "images/cards/teeter_dance.png"),
        ("eternal song", "images/cards/eternal_song.png"),
        ("ascend tone", "images/cards/ascend_tone.png"),
        ("descend tone", "images/cards/descend_tone.png"),
        ("energy", "icons/energy_meloetta.png"),
        ("score gem", "icons/relics/score_gem.png"),
        ("full score gem", "icons/relics/full_score_gem.png"),
        ("consonance", "icons/powers/consonance.png"),
        ("tone up", "icons/powers/tone_up.png"),
        ("tone down", "icons/powers/tone_down.png"),
        ("sleep", "icons/powers/sleep.png"),
        ("max sleep", "icons/powers/max_sleep_turns.png"),
        ("extra keyword", "icons/keywords/extra.png"),
        ("aria power", "icons/powers/aria_form.png"),
        ("pirouette power", "icons/powers/pirouette_form.png"),
    ]
    cell = 200
    cols = 5
    rows = math.ceil(len(tiles) / cols)
    sheet = Image.new("RGB", (cols * cell, rows * cell), (24, 26, 28))
    checker = Image.new("RGB", (cell, cell), (44, 48, 51))
    for y in range(0, cell, 16):
        for x in range(0, cell, 16):
            if (x // 16 + y // 16) % 2 == 0:
                checker.paste((58, 62, 66), (x, y, x + 16, y + 16))
    for index, (label, rel) in enumerate(tiles):
        path = os.path.join(ASSETS, rel.replace("/", os.sep))
        if not os.path.exists(path):
            continue
        im = Image.open(path).convert("RGBA")
        tile = checker.copy()
        fitted = fit_on_canvas(im, (cell, cell), margin=0.06)
        tile.paste(fitted, (0, 0), fitted)
        draw = ImageDraw.Draw(tile)
        draw.text((6, 4), label, fill=(235, 235, 235))
        row, col = divmod(index, cols)
        sheet.paste(tile, (col * cell, row * cell))
    os.makedirs(os.path.join(ROOT, "build"), exist_ok=True)
    out = os.path.join(ROOT, "build", "asset-preview.png")
    sheet.save(out)
    print(f"wrote {out}")


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--preview", action="store_true")
    args = parser.parse_args()

    build_map_marker()
    for name, form, accent in CARD_SPECS:
        build_card_art(name, form, accent)
    build_icons()
    build_extended_icons()
    build_tone_cards()
    build_eternal_song()
    build_extra_cards()
    build_material()

    if args.preview:
        build_preview()


if __name__ == "__main__":
    main()


