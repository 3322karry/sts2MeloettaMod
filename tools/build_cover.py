"""Build the mod cover + mod list thumbnail from the official Meloetta artwork."""
import os

from PIL import Image, ImageDraw, ImageFilter, ImageFont

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
RAW = os.path.join(ROOT, "raw_sprites")
OUT = os.path.join(ROOT, "assets", "images", "cover")
TEAL = (126, 215, 199)
PINK = (255, 140, 170)
CJK_FONTS = [r"C:\Windows\Fonts\msyh.ttc", r"C:\Windows\Fonts\msyhbd.ttc", r"C:\Windows\Fonts\simhei.ttf"]


def font(size: int):
    for path in CJK_FONTS:
        if os.path.isfile(path):
            return ImageFont.truetype(path, size)
    return ImageFont.load_default()


def gradient(size, top, bottom):
    img = Image.new("RGB", size, bottom)
    draw = ImageDraw.Draw(img)
    for y in range(size[1]):
        t = y / max(1, size[1] - 1)
        color = tuple(int(top[i] + (bottom[i] - top[i]) * t) for i in range(3))
        draw.line((0, y, size[0], y), fill=color)
    return img


def glow(img, center, radius, color, alpha=90):
    layer = Image.new("RGBA", img.size, (0, 0, 0, 0))
    draw = ImageDraw.Draw(layer)
    draw.ellipse((center[0] - radius, center[1] - radius,
                  center[0] + radius, center[1] + radius), fill=color + (alpha,))
    layer = layer.filter(ImageFilter.GaussianBlur(radius * 0.35))
    img.alpha_composite(layer)


def main() -> None:
    os.makedirs(OUT, exist_ok=True)
    aria = Image.open(os.path.join(RAW, "aria", "official.png")).convert("RGBA")
    pirouette = Image.open(os.path.join(RAW, "pirouette", "official.png")).convert("RGBA")

    # ---- wide cover 1024x576 ----
    cover = gradient((1024, 576), (16, 36, 40), (6, 10, 14)).convert("RGBA")
    glow(cover, (300, 300), 240, TEAL, 70)
    glow(cover, (760, 300), 220, (255, 150, 120), 60)
    a = aria.copy()
    a.thumbnail((430, 520), Image.LANCZOS)
    cover.alpha_composite(a, (95, 56))
    p = pirouette.copy()
    p.thumbnail((430, 520), Image.LANCZOS)
    cover.alpha_composite(p, (560, 56))

    draw = ImageDraw.Draw(cover)
    draw.line((40, 462, 984, 462), fill=TEAL + (140,), width=2)
    draw.text((48, 470), "美洛耶塔 · Meloetta", font=font(42), fill=(240, 250, 248))
    draw.text((50, 522),
              "Aria / Pirouette 双形态  ·  音谐刻度  ·  Beta",
              font=font(21), fill=(150, 200, 195))
    cover.convert("RGB").save(os.path.join(OUT, "meloetta_cover.png"))
    cover.convert("RGB").save(os.path.join(ROOT, "assets", "images", "cover", "mod_image.png"))

    # ---- square thumbnail 512x512 ----
    thumb = gradient((512, 512), (18, 40, 44), (6, 12, 16)).convert("RGBA")
    glow(thumb, (256, 250), 200, TEAL, 80)
    a2 = aria.copy()
    a2.thumbnail((420, 470), Image.LANCZOS)
    thumb.alpha_composite(a2, ((512 - a2.width) // 2, 26))
    d2 = ImageDraw.Draw(thumb)
    d2.text((28, 456), "美洛耶塔", font=font(46), fill=(240, 250, 248))
    d2.text((30, 508), "Beta 1.0", font=font(20), fill=(150, 200, 195))
    thumb.convert("RGB").save(os.path.join(ROOT, "mod_image.png"))
    print("wrote assets/images/cover/meloetta_cover.png, mod_image.png")


if __name__ == "__main__":
    main()
