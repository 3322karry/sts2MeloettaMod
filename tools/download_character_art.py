"""Download official Pokémon human-character artwork from Fandom's page images."""
import os
import urllib.request

from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
RAW = os.path.join(ROOT, "raw_sprites", "characters")

SOURCES = {
    "nemona": "https://static.wikia.nocookie.net/pokemon/images/b/be/Nemona.png/revision/latest?cb=20220603083343",
    "hilda": "https://static.wikia.nocookie.net/pokemon/images/5/58/Hilda.png/revision/latest?cb=20250131231529",
    "rosa": "https://static.wikia.nocookie.net/pokemon/images/8/86/Rosa.png/revision/latest?cb=20241128161931",
    "steven": "https://static.wikia.nocookie.net/pokemon/images/6/6e/Steven_Stone_Omega_Ruby_and_Alpha_Sapphire.png/revision/latest?cb=20211029103649",
    "officer_jenny": "https://static.wikia.nocookie.net/pokemon/images/5/53/Indigo_series_jenny.png/revision/latest?cb=20230519020353",
    "nurse_joy": "https://static.wikia.nocookie.net/pokemon/images/9/9c/Galarian_Nurse_Joy.jpg/revision/latest?cb=20210602073344",
    "roxie": "https://static.wikia.nocookie.net/pokemon/images/3/39/Roxie.png/revision/latest?cb=20240817122230",
    "giovanni": "https://static.wikia.nocookie.net/pokemon/images/a/a8/Giovanni_Let%27s_Go%2C_Pikachu%21_and_Let%27s_Go%2C_Eevee%21.png/revision/latest?cb=20220701202053",
    "iris": "https://static.wikia.nocookie.net/pokemon/images/6/60/Iris_Black_2_and_White_2.png/revision/latest?cb=20120714095239",
    "lisia": "https://static.wikia.nocookie.net/pokemon/images/0/04/Lisia.png/revision/latest?cb=20211029103940",
    "skyla": "https://static.wikia.nocookie.net/pokemon/images/9/9f/Skyla.png/revision/latest?cb=20140504150252",
    "dawn": "https://static.wikia.nocookie.net/pokemon/images/5/50/Dawn_Brilliant_Diamond_and_Shining_Pearl.png/revision/latest?cb=20211008123205",
    "ansha": "https://static.wikia.nocookie.net/pokemon/images/9/9d/Ansha.png/revision/latest?cb=20251109152936",
}


def main() -> None:
    os.makedirs(RAW, exist_ok=True)
    for name, url in SOURCES.items():
        path = os.path.join(RAW, f"{name}.png")
        if not os.path.exists(path):
            req = urllib.request.Request(url, headers={"User-Agent": "Mozilla/5.0"})
            with urllib.request.urlopen(req, timeout=90) as response:
                data = response.read()
            with open(path, "wb") as fh:
                fh.write(data)
        image = Image.open(path).convert("RGBA")
        print(f"{name}: {image.size}")


if __name__ == "__main__":
    main()
