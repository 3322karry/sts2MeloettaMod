"""Generate MeloettaMod card art through image-mcp (OpenRouter, 1024² originals).

Keeps the 1024x1024 original under raw_sprites/card-ai/1024/ and derives the
192x192 in-game card portrait from it.

Usage:
  python -X utf8 tools/generate_ai_card_art.py --limit 2
  python -X utf8 tools/generate_ai_card_art.py --all
"""
import argparse
import json
import os
import re
import shutil
import subprocess
import tempfile
import time

from PIL import Image

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ASSETS = os.path.join(ROOT, "assets")
CARDS_DIR = os.path.join(ROOT, "mod_src", "Cards")
LOC = os.path.join(ASSETS, "localization", "zhs", "cards.json")
OUT_DIR = os.path.join(ASSETS, "images", "cards")
CACHE = os.path.join(ROOT, "raw_sprites", "card-ai")
RAW_DIR = os.path.join(CACHE, "1024")
MANIFEST = os.path.join(CACHE, "sources.json")

IMAGE_MCP = os.path.join(os.path.dirname(ROOT), "image-mcp")
CLI = os.path.join(IMAGE_MCP, "cli.mjs")

DEFAULT_PROVIDER = "comfly"
DEFAULT_MODELS = {"comfly": "gpt-image-2.5", "openrouter": "nano-banana-2.1"}

# 已有官方/人工美术的卡，不做 AI 覆盖
OFFICIAL = {
    "Nemona", "Touko", "N", "DaigoCollection", "OfficerJenny", "NurseJoy", "Homika",
    "Giovanni", "Alicia", "Lisya", "Fuuro", "Hikari", "Anxin",
}

STYLE = (
    "Slay the Spire 2 style hand-painted card illustration, single centered subject, "
    "dramatic teal and magenta rim light, dark textured background, painterly brushwork, "
    "no text, no frame, no watermark, square 1:1, high detail, 1024x1024"
)

SLUG = re.compile(r"([A-Za-z0-9])([A-Z])")


def slug(name: str) -> str:
    return re.sub(r"[^A-Z0-9_]", "", SLUG.sub(r"\1_\2", name).upper())


def lower_stem(name: str) -> str:
    return re.sub(r"(?<!^)(?=[A-Z])", "_", name).lower()


def load_cards():
    loc = json.load(open(LOC, encoding="utf-8"))
    cards = []
    for filename in sorted(os.listdir(CARDS_DIR)):
        if not filename.endswith(".cs"):
            continue
        text = open(os.path.join(CARDS_DIR, filename), encoding="utf-8").read()
        match = re.search(r"class\s+(\w+)\s*:", text)
        if not match:
            continue
        cls = match.group(1)
        key = f"MELOETTA_MOD_CARD_{slug(cls)}"
        title = loc.get(key + ".title") or loc.get(slug(cls) + ".title")
        desc = loc.get(key + ".description") or loc.get(slug(cls) + ".description")
        if title:
            cards.append({"class": cls, "stem": lower_stem(cls), "title": title, "desc": desc or ""})
    return cards


def run_cli(prompt: str, out_dir: str, provider: str, model: str) -> str:
    command = [
        "node", CLI, prompt,
        "--provider", provider,
        "--model", model,
        "--width", "1024", "--height", "1024",
        "--format", "png",
        "--out", out_dir,
        "--json", "--no-image",
    ]
    # OpenRouter 的图片模型经过本机代理出口会被 geo 拦截（403），直连可用；
    # 因此子进程清空代理变量，避免继承宿主机的 HTTP(S)_PROXY。
    env = dict(os.environ)
    for name in ("HTTP_PROXY", "HTTPS_PROXY", "ALL_PROXY", "http_proxy", "https_proxy", "all_proxy"):
        env.pop(name, None)
    env["NO_PROXY"] = "*"
    env.pop("NODE_USE_ENV_PROXY", None)
    # 沙箱内子进程管道不可靠：把 CLI 输出重定向到文件，而不是捕获 PIPE。
    log_path = os.path.join(out_dir, "_cli.log")
    with open(log_path, "w", encoding="utf-8") as log:
        result = subprocess.run(command, stdout=log, stderr=subprocess.STDOUT,
                                timeout=900, cwd=IMAGE_MCP, env=env)
    output = open(log_path, encoding="utf-8").read()
    if result.returncode != 0:
        tail = output.strip().splitlines()
        raise RuntimeError(" | ".join(tail[-2:]) if tail else f"cli exit {result.returncode}")

    payload = None
    for line in output.splitlines():
        line = line.strip()
        if not line.startswith("{"):
            continue
        try:
            candidate = json.loads(line)
        except json.JSONDecodeError:
            continue
        if candidate.get("file"):
            payload = candidate
    if payload:
        return payload["file"]

    # 兜底：日志可能被截断，直接从文本里取最后一个 file 字段
    import re as _re
    match = _re.findall(r'"file"\s*:\s*"([^"]+)"', output)
    if match:
        return match[-1].replace("\\", "\\")
    raise RuntimeError(f"unexpected cli output: {output[-200:]}")


def derive_192(source: str, target: str) -> None:
    image = Image.open(source).convert("RGB")
    side = min(image.width, image.height)
    left = (image.width - side) // 2
    top = (image.height - side) // 2
    image.crop((left, top, left + side, top + side)).resize((192, 192), Image.LANCZOS).save(target)


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--all", action="store_true")
    parser.add_argument("--limit", type=int, default=0)
    parser.add_argument("--force", action="store_true")
    parser.add_argument("--provider", default=DEFAULT_PROVIDER)
    parser.add_argument("--model", default=None)
    args = parser.parse_args()

    os.makedirs(RAW_DIR, exist_ok=True)
    manifest = json.load(open(MANIFEST, encoding="utf-8")) if os.path.exists(MANIFEST) else {}
    cards = [c for c in load_cards() if c["class"] not in OFFICIAL]
    provider = args.provider
    model = args.model or DEFAULT_MODELS.get(provider, "gpt-image-2.5")

    done = 0
    with tempfile.TemporaryDirectory() as staging:
        for card in cards:
            raw_target = os.path.join(RAW_DIR, card["stem"] + ".png")
            art_target = os.path.join(OUT_DIR, card["stem"] + ".png")
            if not args.force and card["stem"] in manifest and os.path.exists(raw_target):
                continue
            prompt = (
                f"Card illustration for a card named \"{card['title']}\". "
                f"Card effect: {card['desc']} " + STYLE
            )
            started = time.time()
            try:
                produced = run_cli(prompt, staging, provider, model)
                shutil.copy(produced, raw_target)
                derive_192(raw_target, art_target)
            except Exception as error:
                print(f"FAIL {card['stem']}: {error}", flush=True)
                continue
            manifest[card["stem"]] = {
                "class": card["class"], "title": card["title"], "desc": card["desc"],
                "provider": provider, "model": model, "prompt": prompt,
                "raw": f"raw_sprites/card-ai/1024/{card['stem']}.png",
                "file": f"assets/images/cards/{card['stem']}.png",
                "elapsed_s": round(time.time() - started, 1),
            }
            with open(MANIFEST, "w", encoding="utf-8") as handle:
                json.dump(manifest, handle, ensure_ascii=False, indent=2)
            done += 1
            print(f"OK {card['stem']} ({card['title']}) {time.time() - started:.0f}s", flush=True)
            if not args.all and args.limit and done >= args.limit:
                break

    print(f"generated {done}, cached {len(manifest)}")


if __name__ == "__main__":
    main()
