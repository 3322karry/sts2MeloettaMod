import os
import sys
from PIL import Image, ImageDraw

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import build_assets as ba

OUT = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), "assets", "icons", "potions")


def make(name, accent):
    im = ba.orb(128, accent)
    draw = ImageDraw.Draw(im)
    if name == "consonance_potion":
        ba.draw_note(draw, 60, 70, 54, (255, 255, 255), 240)
    else:
        # ice cream cone
        draw.polygon([(50, 58), (78, 58), (64, 100)], fill=(228, 180, 120, 255))
        draw.ellipse((42, 34, 86, 70), fill=(255, 245, 230, 255))
        draw.ellipse((48, 40, 62, 54), fill=(255, 180, 190, 255))
        draw.ellipse((66, 38, 82, 54), fill=(180, 230, 255, 255))
    os.makedirs(OUT, exist_ok=True)
    path = os.path.join(OUT, f"{name}.png")
    im.save(path)
    ba.save(ba.silhouette(im, (255, 255, 255), grow=2), f"icons/potions/{name}_outline.png")
    print("wrote", path)


make("consonance_potion", ba.TEAL)
make("flying_cloud_ice_cream", (255, 190, 120))
