"""Offline consistency checks for the Meloetta mod package.

Checks:
  1. manifest id / assembly name / ModInfo.ModId agree
  2. every `res://MeloettaMod/...` path referenced in C# exists in the packed PCK
  3. every RitsuLib-registered model has `.title` (+ `.description` where expected)
     in both zhs and eng localization, using the `<MOD>_<CATEGORY>_<TYPE>` entry rule

Run:  python -X utf8 tools/verify_package.py
"""
import json
import os
import re
import struct
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
MOD_ID = "MeloettaMod"
PCK = os.path.join(ROOT, "build", f"{MOD_ID}.pck")
SLUG = re.compile(r"([A-Za-z0-9])([A-Z])")


def slugify(value: str) -> str:
    """StringHelper.Slugify for PascalCase names without acronym runs.

    .NET's rule additionally uses \\G to split consecutive capitals; all
    Meloetta type names are plain PascalCase, so the simple split is equivalent.
    """
    value = value.strip()
    value = SLUG.sub(r"\1_\2", value)
    value = value.upper()
    value = re.sub(r"\s+", "_", value)
    value = re.sub(r"[^A-Z0-9_]", "", value)
    return value


def read_pck_paths(path: str) -> set[str]:
    with open(path, "rb") as fh:
        blob = fh.read()
    if blob[:4] != b"GDPC":
        raise SystemExit(f"not a Godot PCK: {path}")
    _format, _major, _minor, _patch, _flags = struct.unpack_from("<IIIII", blob, 4)
    _data_off, pack_size = struct.unpack_from("<QQ", blob, 24)
    count = struct.unpack_from("<I", blob, pack_size)[0]
    offset = pack_size + 4
    paths = set()
    for _ in range(count):
        length = struct.unpack_from("<I", blob, offset)[0]
        offset += 4
        name = blob[offset:offset + length].rstrip(b"\x00").decode("utf-8")
        offset += length
        offset += 16  # offset + size
        offset += 16  # md5
        offset += 4  # trailing pad
        paths.add(name)
    return paths


def registered_types() -> dict[str, list[str]]:
    entry = open(os.path.join(ROOT, "mod_src", "ModEntry.cs"), encoding="utf-8").read()
    result = {"CARD": [], "RELIC": [], "POWER": [], "CHARACTER": []}
    for kind in result:
        pattern = rf"\.{kind.capitalize()}<[^,>]+,\s*(\w+)>\(\)" if kind in ("CARD", "RELIC") \
            else rf"\.{kind.capitalize()}<(\w+)>\(\)"
        if kind == "CHARACTER":
            pattern = r"\.Character<(\w+)>\("
        result[kind] = re.findall(pattern, entry)
    return result


def localizations() -> dict[str, dict[str, str]]:
    out = {}
    for lang in ("zhs", "eng"):
        merged = {}
        folder = os.path.join(ROOT, "assets", "localization", lang)
        for name in os.listdir(folder):
            if name.endswith(".json"):
                with open(os.path.join(folder, name), encoding="utf-8") as fh:
                    merged.update(json.load(fh))
        out[lang] = merged
    return out


def main() -> None:
    problems = []

    manifest = json.load(open(os.path.join(ROOT, f"{MOD_ID}.json"), encoding="utf-8"))
    if manifest.get("id") != MOD_ID:
        problems.append(f"manifest id {manifest.get('id')} != {MOD_ID}")
    csproj = open(os.path.join(ROOT, f"{MOD_ID}.csproj"), encoding="utf-8").read()
    if f"<AssemblyName>{MOD_ID}</AssemblyName>" not in csproj:
        problems.append("csproj AssemblyName mismatch")
    modinfo = open(os.path.join(ROOT, "mod_src", "ModInfo.cs"), encoding="utf-8").read()
    if f'ModId = "{MOD_ID}"' not in modinfo:
        problems.append("ModInfo.ModId mismatch")

    if not os.path.exists(PCK):
        problems.append(f"missing pck: {PCK} (run tools/deploy.py --stage-only)")
        pck_paths = set()
    else:
        pck_paths = read_pck_paths(PCK)

    # 2. resource references
    refs = set()
    for dirpath, _dirnames, filenames in os.walk(os.path.join(ROOT, "mod_src")):
        for name in filenames:
            if not name.endswith(".cs"):
                continue
            text = open(os.path.join(dirpath, name), encoding="utf-8").read()
            refs.update(re.findall(r'"(res://' + MOD_ID + r'/[^"]+)"', text))
    for ref in sorted(refs):
        if ref.endswith("/") or "{" in ref:
            continue  # path prefix / interpolated constant, not a literal resource
        if ref not in pck_paths:
            problems.append(f"resource referenced but not packed: {ref}")
    print(f"resource refs checked: {len(refs)}")

    # 3. localization entries
    loc = localizations()
    for category, types in registered_types().items():
        for type_name in types:
            key = f"{slugify(MOD_ID)}_{category}_{slugify(type_name)}"
            for lang, table in loc.items():
                if f"{key}.title" not in table:
                    problems.append(f"{lang} missing {key}.title")
                if category in ("CARD", "RELIC", "POWER") and f"{key}.description" not in table:
                    problems.append(f"{lang} missing {key}.description")
            print(f"entry {key}")
    if not any(registered_types().values()):
        problems.append("no registered content found in ModEntry.cs")

    # 4. unregistered helper content (tokens + keyword live outside the content pack)
    extra_keys = [
        "MELOETTA_MOD_KEYWORD_EXTRA",
        "MELOETTA_MOD_KEYWORD_SUPPORTER",
        "WAKING_SNORLAX",
        "READ",
        "SPIN_TWO",
        "SPIN_THREE",
        "MELOETTA_INTIMIDATE",
        "GAIN_CONSONANCE_20_TOKEN",
        "LOSE_CONSONANCE_20_TOKEN",
        "ASCEND_TONE_TOKEN",
        "DESCEND_TONE_TOKEN",
        "RAISE_TONE_TOKEN",
        "LOWER_TONE_TOKEN",
    ]
    for key in extra_keys:
        for lang, table in loc.items():
            table_name = "card_keywords" if "KEYWORD" in key else "cards"
            expected = f"{key}.title"
            if expected not in table:
                problems.append(f"{lang} missing {expected} ({table_name})")
            elif f"{key}.description" not in table:
                problems.append(f"{lang} missing {key}.description ({table_name})")

    if problems:
        print("\nFAILED checks:")
        for item in problems:
            print("  -", item)
        sys.exit(1)

    print(f"\nOK: {MOD_ID} package is consistent ({len(pck_paths)} packed files)")


if __name__ == "__main__":
    main()





