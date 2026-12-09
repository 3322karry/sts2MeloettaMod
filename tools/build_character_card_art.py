"""Download official Pokémon human-character artwork and crop it (no scaling) to 192x192 card art.

Run: python -X utf8 tools/build_character_card_art.py
"""
import os
import urllib.request

from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
RAW = os.path.join(ROOT, "raw_sprites", "characters")
OUT = os.path.join(ROOT, "assets", "images", "cards")

SOURCES = {
    "nemona": ("Scarlet Violet Nemona", "https://archives.bulbagarden.net/media/upload/7/7f/Scarlet_Violet_Nemona.png"),
    "hilda": ("Black White Hilda", "https://archives.bulbagarden.net/media/upload/6/6f/Black_White_Hilda.png"),
    "rosa": ("Masters Rosa Snivy", "https://archives.bulbagarden.net/media/upload/3/31/Masters_Rosa_Snivy.png"),
    "steven": ("Omega Ruby Alpha Sapphire Steven", "https://archives.bulbagarden.net/media/upload/3/3f/Omega_Ruby_Alpha_Sapphire_Steven.png"),
    "officer_jenny": ("Officer Jenny XY", "https://archives.bulbagarden.net/media/upload/8/83/Officer_Jenny_XY.png"),
    "nurse_joy": ("Nurse Joy Lets Go", "https://archives.bulbagarden.net/media/upload/4/42/Nurse_Joy_Lets_Go.png"),
    "roxie": ("Roxie OD", "https://archives.bulbagarden.net/media/upload/b/be/Roxie_OD.png"),
    "giovanni": ("RG Giovanni", "https://archives.bulbagarden.net/media/upload/d/d4/RG_Giovanni.png"),
    "iris": ("Masters Iris Haxorus", "https://archives.bulbagarden.net/media/upload/d/d2/Masters_Iris_Haxorus.png"),
    "lisia": ("Lisia ORAS", "https://archives.bulbagarden.net/media/upload/2/22/Lisia_ORAS.png"),
    "skyla": ("Masters Skyla Swanna", "https://archives.bulbagarden.net/media/upload/5/5f/Masters_Skyla_Swanna.png"),
    "dawn": ("Dawn OD", "https://archives.bulbagarden.net/media/upload/b/b0/Dawn_OD.png"),
    "ansha": ("ZA Ansha", "https://archives.bulbagarden.net/media/upload/2/24/ZA_Ansha.png"),
}


def download(name: str, url: str) -> str:
    path = os.path.join(RAW, f"{name}.png")
    if os.path.exists(path):
        return path
    req = urllib.request.Request(url, headers={"User-Agent": "Mozilla/5.0"})
    with urllib.request.urlopen(req, timeout=60) as response:
        data = response.read()
    with open(path, "wb") as fh:
        fh.write(data)
    return path


def main() -> None:
    os.makedirs(RAW, exist_ok=True)
    for name, (label, url) in SOURCES.items():
        path = download(name, url)
        image = Image.open(path).convert("RGBA")
        alpha = image.getchannel("A")
        bbox = alpha.getbbox() if alpha.getextrema()[0] < 255 else None
        print(f"{name}: {image.size} bbox={bbox} <- {label}")


if __name__ == "__main__":
    main()
