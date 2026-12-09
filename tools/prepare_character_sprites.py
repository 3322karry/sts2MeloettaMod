"""Prepare the two-form Meloetta character sprites from the OFFICIAL artwork.

Inputs : raw_sprites/aria/official.png, raw_sprites/pirouette/official.png
         (PokeAPI/sprites official artwork, transparent 475x475)
Outputs: assets/images/character/
           meloetta_aria.png          220x220 battle sprite (Aria form)
           meloetta_pirouette.png     220x220 battle sprite (Pirouette form)
           meloetta_select.png        256x256 character-select portrait
           meloetta_select_locked.png grayscale locked portrait
           meloetta_icon.png          256x256 top-panel bust icon
           meloetta_icon_outline.png  white silhouette outline

The 220px canvas intentionally bakes in the same visual scale as CalyrexMod
(475px artwork * 0.45 node scale ~= 214px), so the in-game sprite is not oversized.
Run:  python -X utf8 tools/prepare_character_sprites.py
"""
import json
import os
import sys

from PIL import Image, ImageEnhance

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import build_assets as ba  # noqa: E402  (shared gradients / staff lines / note drawing)

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
RAW = os.path.join(ROOT, "raw_sprites")
OUT = os.path.join(ROOT, "assets", "images", "character")

SOURCES = {
    "aria": os.path.join(RAW, "aria", "official.png"),
    "pirouette": os.path.join(RAW, "pirouette", "official.png"),
}

SPRITE_SIZE = 220
SPRITE_HEIGHT = 210
SPRITE_MARGIN_BOTTOM = 2


def trim_alpha(im: Image.Image, threshold: int = 16) -> Image.Image:
    mask = im.getchannel("A").point(lambda v: 255 if v > threshold else 0)
    bbox = mask.getbbox()
    return im.crop(bbox) if bbox else im


def resize_to_height(im: Image.Image, height: int, max_width: int) -> Image.Image:
    scale = height / im.height
    width = max(1, round(im.width * scale))
    if width > max_width:
        width = max_width
        height = max(1, round(im.height * width / im.width))
    return im.resize((width, height), Image.LANCZOS)


def build_battle_sprite(src: Image.Image, name: str) -> None:
    crop = trim_alpha(src)
    sprite = resize_to_height(crop, SPRITE_HEIGHT, SPRITE_SIZE - 10)
    canvas = Image.new("RGBA", (SPRITE_SIZE, SPRITE_SIZE), (0, 0, 0, 0))
    canvas.alpha_composite(sprite, ((SPRITE_SIZE - sprite.width) // 2, SPRITE_SIZE - SPRITE_MARGIN_BOTTOM - sprite.height))
    path = os.path.join(OUT, f"meloetta_{name}.png")
    canvas.save(path)
    print(f"wrote {os.path.relpath(path, ROOT)} {canvas.size} RGBA")


def build_ui_assets(src: Image.Image) -> None:
    full = trim_alpha(src)
    # Bust: head + upper torso, taken from the top of the full-body illustration.
    bust = full.crop((0, 0, full.width, int(full.height * 0.54)))
    bust = trim_alpha(bust)

    size = 256
    bg = ba.vertical_gradient((size, size), (18, 58, 58), (6, 18, 21))
    bg.alpha_composite(ba.radial_glow((size, size), ba.TEAL, alpha=160, radius=0.64, center=(0.5, 0.42)))
    bg = ba.staff_lines(bg, alpha=30, count=5, span=0.72, center_y=0.56)
    bg = ba.scatter_notes(bg, ba.TEAL, alpha=26, seed=7)
    portrait = ba.fit_on_canvas(bust, (size, size), margin=0.02)
    bg.alpha_composite(portrait)
    bg = ba.vignette(bg, 0.45)
    ba.save(bg, "images/character/meloetta_select.png")

    locked = ImageEnhance.Color(bg.convert("RGB")).enhance(0.08).convert("RGBA")
    locked.putalpha(bg.getchannel("A"))
    locked = ImageEnhance.Brightness(locked).enhance(0.6)
    ba.save(locked, "images/character/meloetta_select_locked.png")

    icon = ba.fit_on_canvas(bust, (size, size), margin=0.05)
    ba.save(icon, "images/character/meloetta_icon.png")
    ba.save(ba.silhouette(icon, (255, 255, 255), grow=4), "images/character/meloetta_icon_outline.png")


def write_sources() -> None:
    data = {
        "note": "Battle sprites and UI busts are derived from the official Meloetta artwork.",
        "license": "Pokemon artwork (c) Nintendo, Creatures Inc., GAME FREAK inc. Non-commercial fan mod.",
        "sources": {
            "aria": {
                "file": "raw_sprites/aria/official.png",
                "url": "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/648.png",
            },
            "pirouette": {
                "file": "raw_sprites/pirouette/official.png",
                "url": "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/other/official-artwork/10018.png",
            },
        },
    }
    path = os.path.join(ROOT, "raw_sprites", "character-art-sources.json")
    with open(path, "w", encoding="utf-8") as fh:
        json.dump(data, fh, ensure_ascii=False, indent=2)
    print(f"wrote {os.path.relpath(path, ROOT)}")


def main() -> None:
    os.makedirs(OUT, exist_ok=True)
    aria = Image.open(SOURCES["aria"]).convert("RGBA")
    pirouette = Image.open(SOURCES["pirouette"]).convert("RGBA")

    build_battle_sprite(aria, "aria")
    build_battle_sprite(pirouette, "pirouette")
    build_ui_assets(aria)
    write_sources()

    # Contact sheet for quick visual review (uses the final 220px sprites).
    sheet = Image.new("RGB", (SPRITE_SIZE * 2 + 24, SPRITE_SIZE + 24), (28, 30, 34))
    for index, name in enumerate(("aria", "pirouette")):
        sprite = Image.open(os.path.join(OUT, f"meloetta_{name}.png")).convert("RGBA")
        sheet.paste(sprite, (8 + index * (SPRITE_SIZE + 8), 12), sprite)
    os.makedirs(os.path.join(ROOT, "build"), exist_ok=True)
    preview = os.path.join(ROOT, "build", "character-sprites-preview.png")
    sheet.save(preview)
    print(f"wrote {os.path.relpath(preview, ROOT)}")


if __name__ == "__main__":
    main()
