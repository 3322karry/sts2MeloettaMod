"""Build-stage-pack-deploy helper for MeloettaMod.

Steps:
  1. regenerate .tres resources from .png (tools/gen_tres.py)
  2. stage resources into build/pck_root/MeloettaMod/ (res:// layout)
  3. pack build/MeloettaMod.pck (tools/make_pck.py)
  4. copy dll + pck + manifest into the game mods folder

Usage:
  python tools/deploy.py                # full deploy (game must be closed)
  python tools/deploy.py --stage-only   # only regenerate assets + pck
  python tools/deploy.py --game-dir "D:/path/to/Slay the Spire 2"
"""
import argparse
import hashlib
import os
import shutil
import subprocess
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
DEFAULT_GAME_DIR = r"D:\SteamLibrary\steamapps\common\Slay the Spire 2"
MOD_ID = "MeloettaMod"


def run(cmd: str) -> None:
    print(f">> {cmd}")
    result = subprocess.run(cmd, shell=True, cwd=ROOT)
    if result.returncode != 0:
        sys.exit(f"command failed: {cmd}")


def sha256(path: str) -> str:
    digest = hashlib.sha256()
    with open(path, "rb") as fh:
        for chunk in iter(lambda: fh.read(1 << 20), b""):
            digest.update(chunk)
    return digest.hexdigest().upper()


def stage() -> None:
    pck_root = os.path.join(ROOT, "build", "pck_root")
    shutil.rmtree(pck_root, ignore_errors=True)
    mod_root = os.path.join(pck_root, MOD_ID)

    # localization json
    for lang in ("eng", "zhs"):
        src_dir = os.path.join(ROOT, "assets", "localization", lang)
        dst_dir = os.path.join(mod_root, "localization", lang)
        if not os.path.isdir(src_dir):
            continue
        os.makedirs(dst_dir, exist_ok=True)
        for name in sorted(os.listdir(src_dir)):
            if name.endswith(".json"):
                shutil.copy(os.path.join(src_dir, name), os.path.join(dst_dir, name))

    # images + icons: only packed Godot resources (.tres); source png stay out of the pck
    for sub in ("images", "icons"):
        src_root = os.path.join(ROOT, "assets", sub)
        if not os.path.isdir(src_root):
            continue
        for dirpath, _dirnames, filenames in os.walk(src_root):
            for name in filenames:
                if not name.endswith(".tres"):
                    continue
                src = os.path.join(dirpath, name)
                rel = os.path.relpath(src, os.path.join(ROOT, "assets"))
                dst = os.path.join(mod_root, rel)
                os.makedirs(os.path.dirname(dst), exist_ok=True)
                shutil.copy(src, dst)

    # battle-factory setup script (extracted by the mod on first run)
    setup = os.path.join(ROOT, "assets", "battle-factory", "setup.ps1")
    if os.path.isfile(setup):
        os.makedirs(os.path.join(mod_root, "battle-factory"), exist_ok=True)
        shutil.copy(setup, os.path.join(mod_root, "battle-factory", "setup.ps1"))

    # card frame material: the card pool resolves res://materials/cards/frames/<name>_mat.tres
    mat_dir = os.path.join(pck_root, "materials", "cards", "frames")
    materials_root = os.path.join(ROOT, "assets", "materials")
    if os.path.isdir(materials_root):
        for name in os.listdir(materials_root):
            if name.startswith("card_frame_meloetta") and name.endswith("_mat.tres"):
                os.makedirs(mat_dir, exist_ok=True)
                shutil.copy(os.path.join(materials_root, name), mat_dir)

    # scenes (character-select background etc.) keep their res:// paths
    scenes_root = os.path.join(ROOT, "assets", "scenes")
    if os.path.isdir(scenes_root):
        scenes_dir = os.path.join(mod_root, "scenes")
        os.makedirs(scenes_dir, exist_ok=True)
        for name in os.listdir(scenes_root):
            if name.endswith(".tscn"):
                shutil.copy(os.path.join(scenes_root, name), os.path.join(scenes_dir, name))

    staged = sum(len(files) for _d, _s, files in os.walk(mod_root))
    print(f"staged {staged} files under {mod_root}")


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--stage-only", action="store_true")
    parser.add_argument("--game-dir", default=DEFAULT_GAME_DIR)
    parser.add_argument("--dll", default=None, help="override built DLL path (multi-version builds)")
    parser.add_argument("--manifest", default=None, help="override mod manifest path")
    parser.add_argument("--skip-build-check", action="store_true", help="pack even if the default DLL is missing")
    args = parser.parse_args()

    run("python tools/gen_tres.py")
    stage()
    run("python tools/make_pck.py")

    dll = args.dll or os.path.join(ROOT, "bin", "Release", "net9.0", f"{MOD_ID}.dll")
    if not os.path.exists(dll):
        if args.skip_build_check:
            dll = None
        else:
            sys.exit(f"missing build output: {dll} (run: dotnet build -c Release)")
    pck = os.path.join(ROOT, "build", f"{MOD_ID}.pck")
    manifest = args.manifest or os.path.join(ROOT, f"{MOD_ID}.json")

    if dll is not None:
        print(f"dll  {MOD_ID}.dll  {os.path.getsize(dll)} B  {sha256(dll)}")
    print(f"pck  {MOD_ID}.pck  {os.path.getsize(pck)} B  {sha256(pck)}")

    if args.stage_only:
        print("stage-only: build/ is ready, game folder untouched")
        return

    if dll is None:
        sys.exit("cannot deploy without a DLL")

    mods_dir = os.path.join(args.game_dir, "mods", MOD_ID)
    os.makedirs(mods_dir, exist_ok=True)
    shutil.copy(dll, mods_dir)
    shutil.copy(manifest, mods_dir)
    shutil.copy(pck, mods_dir)
    print(f"DEPLOYED to {mods_dir}")


if __name__ == "__main__":
    main()
