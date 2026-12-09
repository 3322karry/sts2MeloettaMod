"""Prepare the AI-drawn Meloetta energy orb.

Source : raw_sprites/ui/energy_meloetta_source.png (AI, transparent)
Outputs: assets/icons/energy_meloetta.png  (256x256; gen_tres packs it as a 64x64 AtlasTexture)
         assets/icons/energy_icon_24.png   (24x24 rich-text energy icon)
Run: python -X utf8 tools/prepare_energy_icon.py
"""
import os
from PIL import Image, ImageFilter

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SRC = os.path.join(ROOT, "raw_sprites", "ui", "energy_meloetta_source.png")
OUT = os.path.join(ROOT, "assets", "icons")


def trim_alpha(im: Image.Image, threshold: int = 8) -> Image.Image:
    mask = im.getchannel("A").point(lambda v: 255 if v > threshold else 0)
    bbox = mask.getbbox()
    return im.crop(bbox) if bbox else im


def main() -> None:
    src = Image.open(SRC).convert("RGBA")
    src = trim_alpha(src)

    size = 256
    margin = 4
    inner = size - margin * 2
    scale = min(inner / src.width, inner / src.height)
    orb = src.resize((max(1, round(src.width * scale)), max(1, round(src.height * scale))), Image.LANCZOS)
    canvas = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    canvas.alpha_composite(orb, ((size - orb.width) // 2, (size - orb.height) // 2))
    canvas.save(os.path.join(OUT, "energy_meloetta.png"))

    small = canvas.resize((24, 24), Image.LANCZOS)
    small = small.filter(ImageFilter.UnsharpMask(radius=1.0, percent=90, threshold=2))
    small.save(os.path.join(OUT, "energy_icon_24.png"))

    # preview: 256, 64, and 24 scaled up for inspection
    preview = Image.new("RGB", (size + 64 + 192 + 40, size), (30, 32, 36))
    preview.paste(canvas, (0, 0), canvas)
    preview.paste(canvas.resize((64, 64), Image.LANCZOS), (size + 16, 0), canvas.resize((64, 64), Image.LANCZOS))
    preview.paste(small.resize((192, 192), Image.NEAREST), (size + 96, 0))
    os.makedirs(os.path.join(ROOT, "build"), exist_ok=True)
    preview.save(os.path.join(ROOT, "build", "energy-icon-preview.png"))
    print("wrote energy_meloetta.png (256), energy_icon_24.png (24), build/energy-icon-preview.png")


if __name__ == "__main__":
    main()
