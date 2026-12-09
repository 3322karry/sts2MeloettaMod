"""Download Meloetta sprite sources from the PokeAPI/sprites dataset.

Files land in `raw_sprites/<form>/<name>.<ext>` and a provenance manifest is
written to `raw_sprites/sources.json` (url / size / sha256).

Run:  python tools/fetch_sprites.py [--force]
"""
import argparse
import hashlib
import json
import os
import sys
import urllib.request

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
OUT = os.path.join(ROOT, "raw_sprites")
BASE = "https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon"

SPECIES = {
    "aria": 648,
    "pirouette": 10018,
}

# folder / file name -> relative url template ({id})
SOURCES = [
    ("front", "{base}/{id}.png"),
    ("back", "{base}/back/{id}.png"),
    ("shiny", "{base}/shiny/{id}.png"),
    ("official", "{base}/other/official-artwork/{id}.png"),
    ("official_shiny", "{base}/other/official-artwork/shiny/{id}.png"),
    ("home", "{base}/other/home/{id}.png"),
    ("home_shiny", "{base}/other/home/shiny/{id}.png"),
    ("showdown", "{base}/other/showdown/{id}.gif"),
    ("gen5_anim", "{base}/versions/generation-v/black-white/animated/{id}.gif"),
    ("gen5_anim_shiny", "{base}/versions/generation-v/black-white/animated/shiny/{id}.gif"),
]

LICENSE_NOTE = (
    "Pokemon sprites / artwork (c) Nintendo, Creatures Inc., GAME FREAK inc. "
    "Downloaded from the PokeAPI/sprites dataset for a non-commercial fan mod. "
    "Pokemon and Meloetta are trademarks of their respective owners."
)


def sha256(path: str) -> str:
    digest = hashlib.sha256()
    with open(path, "rb") as fh:
        for chunk in iter(lambda: fh.read(1 << 20), b""):
            digest.update(chunk)
    return digest.hexdigest()


def download(url: str, dest: str, force: bool) -> bool:
    if os.path.exists(dest) and not force:
        return False
    req = urllib.request.Request(url, headers={"User-Agent": "sts2MeloettaMod-asset-fetch/1.0"})
    with urllib.request.urlopen(req, timeout=60) as resp:
        payload = resp.read()
    if not payload:
        raise RuntimeError(f"empty response: {url}")
    os.makedirs(os.path.dirname(dest), exist_ok=True)
    with open(dest, "wb") as fh:
        fh.write(payload)
    return True


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--force", action="store_true", help="re-download existing files")
    args = parser.parse_args()

    os.makedirs(OUT, exist_ok=True)
    records = []
    failures = []

    for form, species_id in SPECIES.items():
        for name, template in SOURCES:
            url = template.format(base=BASE, id=species_id)
            ext = os.path.splitext(url)[1]
            dest = os.path.join(OUT, form, name + ext)
            try:
                fetched = download(url, dest, args.force)
                records.append({
                    "form": form,
                    "name": name,
                    "file": os.path.relpath(dest, ROOT).replace("\\", "/"),
                    "url": url,
                    "bytes": os.path.getsize(dest),
                    "sha256": sha256(dest),
                    "downloaded_now": fetched,
                })
                print(f"{'fetched' if fetched else 'cached '} {form}/{name}{ext} ({os.path.getsize(dest)} B)")
            except Exception as exc:  # noqa: BLE001 - report all download problems together
                failures.append({"form": form, "name": name, "url": url, "error": str(exc)})
                print(f"FAILED  {form}/{name}: {exc}")

    manifest = {
        "dataset": "https://github.com/PokeAPI/sprites",
        "species": SPECIES,
        "license": LICENSE_NOTE,
        "files": records,
        "failures": failures,
    }
    with open(os.path.join(OUT, "sources.json"), "w", encoding="utf-8") as fh:
        json.dump(manifest, fh, ensure_ascii=False, indent=2)

    print(f"\n{len(records)} files recorded, {len(failures)} failures -> raw_sprites/sources.json")
    if failures:
        sys.exit(1)


if __name__ == "__main__":
    main()
