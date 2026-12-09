"""Generate .tres (embedded RGBA ImageTexture) from .png/.jpg for all mod assets.

Godot cannot load bare PNGs from a mod PCK (there is no .import metadata), so
every image used by the mod must be embedded as a Godot resource. This script
walks `assets/` and regenerates `<name>.tres` next to each source image when the
source is newer.

`energy_meloetta` is special-cased: the card-cost energy orb must be an
AtlasTexture (official `energy_*.tres` shape), otherwise some GPUs show the
missing-texture placeholder.

Run:  python tools/gen_tres.py
"""
import os

from PIL import Image

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "assets")

TRES_TEMPLATE = '''[gd_resource type="ImageTexture" load_steps=2 format=3]

[sub_resource type="Image" id="Image_1"]
data = {{
"data": PackedByteArray({ba}),
"format": "RGBA8",
"width": {w},
"height": {h},
"mipmaps": false
}}

[resource]
image = SubResource("Image_1")
'''

ATLAS_TEMPLATE = '''[gd_resource type="AtlasTexture" load_steps=3 format=3]

[sub_resource type="Image" id="Image_1"]
data = {{
"data": PackedByteArray({ba}),
"format": "RGBA8",
"width": {w},
"height": {h},
"mipmaps": false
}}
[sub_resource type="ImageTexture" id="ImageTexture_1"]
image = SubResource("Image_1")

[resource]
atlas = SubResource("ImageTexture_1")
region = Rect2(0, 0, {w}, {h})
'''

# 需要按官方 AtlasTexture 形态生成的资源（卡面能量图标）
ATLAS_ASSETS = {"energy_meloetta", "energy_aria", "energy_pirouette"}
ATLAS_SIZE = 64


def write_tres(img: Image.Image, path: str) -> None:
    w, h = img.size
    ba = ", ".join(str(b) for b in img.tobytes())
    with open(path, "w", encoding="utf-8") as out:
        out.write(TRES_TEMPLATE.format(ba=ba, w=w, h=h))


def write_atlas_tres(img: Image.Image, path: str) -> None:
    img = img.resize((ATLAS_SIZE, ATLAS_SIZE), Image.LANCZOS)
    w, h = img.size
    ba = ", ".join(str(b) for b in img.tobytes())
    with open(path, "w", encoding="utf-8") as out:
        out.write(ATLAS_TEMPLATE.format(ba=ba, w=w, h=h))


def main() -> None:
    generated = 0
    for dirpath, _dirnames, filenames in os.walk(ROOT):
        for name in filenames:
            ext = os.path.splitext(name)[1].lower()
            if ext not in (".png", ".jpg", ".jpeg"):
                continue
            base = os.path.splitext(name)[0]
            tres_path = os.path.join(dirpath, base + ".tres")
            src_path = os.path.join(dirpath, name)
            if os.path.exists(tres_path) and os.path.getmtime(tres_path) >= os.path.getmtime(src_path):
                continue
            img = Image.open(src_path).convert("RGBA")
            if base in ATLAS_ASSETS:
                write_atlas_tres(img, tres_path)
                print(f"generated {os.path.relpath(tres_path, ROOT)} (AtlasTexture {ATLAS_SIZE}x{ATLAS_SIZE})")
            else:
                write_tres(img, tres_path)
                print(f"generated {os.path.relpath(tres_path, ROOT)} ({img.size[0]}x{img.size[1]})")
            generated += 1
    print(f"done: {generated} .tres generated")


if __name__ == "__main__":
    main()

