"""Copy game DLLs and a RitsuLib bundle into the multi-version libs layout.

Usage:
  python -X utf8 tools/prepare_game_libs.py --version 0.111.0 \
      --game-dir "D:/SteamLibrary/steamapps/common/Slay the Spire 2" \
      --ritsu-dir "D:/downloads/STS2-RitsuLib-0.6.10"
"""
import argparse
import shutil
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
DLLS = ("sts2.dll", "0Harmony.dll", "GodotSharp.dll", "SmartFormat.dll")


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--version", required=True)
    parser.add_argument("--game-dir", required=True)
    parser.add_argument("--ritsu-dir", required=True)
    args = parser.parse_args()

    game = Path(args.game_dir)
    data_dir = game / "data_sts2_windows_x86_64"
    search_dirs = [data_dir, game]

    dst = ROOT / "libs" / "game" / args.version
    dst.mkdir(parents=True, exist_ok=True)

    missing = []
    for name in DLLS:
        source = next((d / name for d in search_dirs if (d / name).exists()), None)
        if source is None:
            missing.append(name)
        else:
            shutil.copy(source, dst / name)
            print(f"copied {source} -> {dst / name}")

    ritsu_src = Path(args.ritsu_dir)
    if not (ritsu_src / "RitsuLib.References.props").exists():
        raise SystemExit(f"RitsuLib bundle not found (missing RitsuLib.References.props): {ritsu_src}")

    ritsu_dst = ROOT / "libs" / f"ritsu-{args.version}"
    shutil.rmtree(ritsu_dst, ignore_errors=True)
    shutil.copytree(ritsu_src, ritsu_dst)
    print(f"copied RitsuLib bundle -> {ritsu_dst}")

    if missing:
        raise SystemExit(f"missing game DLLs: {', '.join(missing)}")
    print(f"ready: libs/game/{args.version} + libs/ritsu-{args.version}")


if __name__ == "__main__":
    main()
