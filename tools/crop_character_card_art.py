"""Crop official character artwork so the whole head is visible; no resizing."""
import os

from PIL import Image, ImageDraw

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
RAW = os.path.join(ROOT, "raw_sprites", "characters")
OUT = os.path.join(ROOT, "assets", "images", "cards")

# target asset -> (source, crop x, crop y, crop size); size 0 = native full image
CROPS = {
    "nemona": ("nemona", 934, 261, 900),
    "touko": ("hilda", 417, 9, 900),
    "n": ("rosa", 159, 0, 900),
    "daigo_collection": ("steven", 363, 377, 900),
    "officer_jenny": ("officer_jenny", 0, 0, 1000),
    "nurse_joy": ("nurse_joy", 700, 40, 900),
    "homika": ("roxie", 1139, 1100, 1200),
    "giovanni": ("giovanni", 0, 0, 1013),
    "alicia": ("iris", 0, 0, 433),
    "lisya": ("lisia", 332, 311, 900),
    "fuuro": ("skyla", 0, 0, 216),
    "hikari": ("dawn", 1098, 184, 1000),
    "anxin": ("ansha", 715, 0, 1000),
}


def background(size: int, accent):
    canvas = Image.new("RGBA", (size, size), (18, 20, 24, 255))
    draw = ImageDraw.Draw(canvas)
    for y in range(size):
        t = y / max(1, size - 1)
        draw.line((0, y, size, y), fill=(int(22 - 14 * t), int(28 - 16 * t), int(34 - 16 * t), 255))
    glow = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    gdraw = ImageDraw.Draw(glow)
    for i in range(12):
        radius = int(size * (0.62 - i * 0.045))
        gdraw.ellipse((size // 2 - radius, size // 2 - radius, size // 2 + radius, size // 2 + radius),
                      fill=accent + (16 + i * 2,))
    return Image.alpha_composite(canvas, glow)


def main() -> None:
    os.makedirs(OUT, exist_ok=True)
    for target, (source, x, y, size) in CROPS.items():
        image = Image.open(os.path.join(RAW, f"{source}.png")).convert("RGBA")
        side = min(size, image.width - x, image.height - y)
        crop = image.crop((x, y, x + side, y + side))
        if side < 512:
            result = crop
        else:
            canvas = background(side, (126, 215, 199))
            canvas.alpha_composite(crop, (0, 0))
            result = canvas
        result.save(os.path.join(OUT, f"{target}.png"))
        print(f"{target}: {result.width}x{result.height} from {source} (no scaling)")


if __name__ == "__main__":
    main()
