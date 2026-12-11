"""Build one game-version target of MeloettaMod into dist/<game-version>/.

Usage:
  python -X utf8 tools/build_version.py --version 0.107.1
  python -X utf8 tools/build_version.py --version 0.111.0
  python -X utf8 tools/build_version.py --version 0.113.0
  python -X utf8 tools/build_version.py --all

Each target needs:
  libs/game/<version>/{sts2,0Harmony,GodotSharp,SmartFormat}.dll
  libs/ritsu-<version>/RitsuLib.References.props  (RitsuLib release for that game API)
Only 0.107.1 is present locally by default; see VERSIONS.md.
"""
import argparse
import json
import os
import shutil
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
VERSIONS = json.loads((ROOT / "versions.json").read_text(encoding="utf-8"))
DLLS = ("sts2.dll", "0Harmony.dll", "GodotSharp.dll", "SmartFormat.dll")
MOD_ID = "MeloettaMod"


def check_target(version: str, spec: dict) -> str | None:
    libs = ROOT / spec["libs"]
    missing = [name for name in DLLS if not (libs / name).exists()]
    if missing:
        return f"missing game DLLs in {libs}: {', '.join(missing)}"
    ritsu = ROOT / spec["ritsu"]
    if not (ritsu / "RitsuLib.References.props").exists():
        return f"missing RitsuLib bundle at {ritsu}"
    return None


def write_manifest(version: str, spec: dict, dist: Path) -> None:
    manifest = {
        "id": MOD_ID,
        "name": spec.get("name", "Meloetta Mod (Beta)"),
        "author": "LampyStar_灯星兰",
        "description": spec.get(
            "description",
            "[Beta] A Slay the Spire 2 mod featuring Meloetta, the Melody Pokemon. "
            "Shift between Aria and Pirouette forms along the Consonance scale.",
        ),
        "version": spec.get("semver", "0.9.0"),
        "display_version": spec["display"],
        "has_pck": True,
        "has_dll": True,
        "affects_gameplay": True,
        "dependencies": [{"id": "STS2-RitsuLib", "min_version": "0.6.2"}],
        "min_game_version": version,
    }
    (dist / f"{MOD_ID}.json").write_text(json.dumps(manifest, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")


def build(version: str, spec: dict) -> bool:
    error = check_target(version, spec)
    if error:
        print(f"[{version}] SKIP: {error}")
        return False

    out = ROOT / "build" / "versions" / version
    shutil.rmtree(out, ignore_errors=True)
    out.mkdir(parents=True, exist_ok=True)

    # "api" is the game API line the source compiles against (e.g. 0.111.1
    # ships against the 0.111.0 assemblies / RitsuLib compat target), while
    # "version" stays the exact game build recorded in min_game_version.
    api = spec.get("api", version)
    cmd = [
        "dotnet", "build", str(ROOT / f"{MOD_ID}.csproj"), "-c", "Release",
        f"-p:GameVersion={api}",
        f"-p:ModVersion={spec['display']}",
        f"-p:GameLibDir={ROOT / spec['libs']}",
        f"-p:RitsuLibDir={ROOT / spec['ritsu']}",
        f"-p:RitsuLibReferenceTarget={spec.get('ritsuCompat', api)}",
        f"-p:OutputPath={out / 'bin'}",
        f"-p:BaseIntermediateOutputPath={out / 'obj'}/",
        f"-p:IntermediateOutputPath={out / 'obj' / 'Release' / 'net9.0'}/",
        f"-p:MSBuildProjectExtensionsPath={out / 'obj'}/",
        "-p:AppendTargetFrameworkToOutputPath=false",
        # The SDK default None glob makes every file under the project (including
        # libs/game/* and libs/ritsu-*/compat/*) a candidate assembly; without
        # this, RAR may pick another version's sts2/RitsuLib instead of HintPath.
        "-p:AssemblySearchPath_UseCandidateAssemblyFiles=false",
    ]
    print(">>", " ".join(cmd))
    if subprocess.run(cmd, cwd=ROOT).returncode != 0:
        print(f"[{version}] build failed")
        return False

    # Pack the version-independent resources.
    pack = [
        sys.executable, "tools/deploy.py", "--stage-only", "--skip-build-check",
        "--dll", str(out / "bin" / f"{MOD_ID}.dll"),
    ]
    if subprocess.run(pack, cwd=ROOT).returncode != 0:
        print(f"[{version}] pack failed")
        return False

    dist = ROOT / "dist" / version
    shutil.rmtree(dist, ignore_errors=True)
    dist.mkdir(parents=True, exist_ok=True)
    shutil.copy(out / "bin" / f"{MOD_ID}.dll", dist / f"{MOD_ID}.dll")
    shutil.copy(ROOT / "build" / f"{MOD_ID}.pck", dist / f"{MOD_ID}.pck")
    write_manifest(version, spec, dist)

    print(f"[{version}] {spec['display']} -> {dist}")
    for name in (f"{MOD_ID}.dll", f"{MOD_ID}.pck", f"{MOD_ID}.json"):
        print(f"  {name}: {(dist / name).stat().st_size} B")
    return True


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--version")
    parser.add_argument("--all", action="store_true")
    args = parser.parse_args()

    targets = list(VERSIONS) if args.all else [args.version]
    if not targets or targets == [None]:
        parser.error("pass --version <game-version> or --all")

    ok = True
    for version in targets:
        spec = VERSIONS.get(version)
        if not spec:
            print(f"unknown version: {version}")
            ok = False
            continue
        ok = build(version, spec) and ok

    sys.exit(0 if ok else 1)


if __name__ == "__main__":
    main()
