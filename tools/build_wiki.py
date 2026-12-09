"""Generate the GitHub wiki pages (Calyrex-style) for MeloettaMod."""
import json
import os
import re

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
WIKI = os.path.join(ROOT, "wiki")
CARDS_DIR = os.path.join(ROOT, "mod_src", "Cards")
LOC = os.path.join(ROOT, "assets", "localization", "zhs")

CTOR = re.compile(r"base\((\d+)\s*,\s*CardType\.(\w+)\s*,\s*CardRarity\.(\w+)\s*,\s*TargetType\.(\w+)")
CLASS = re.compile(r"class\s+(\w+)\s*:")
SLUG = re.compile(r"([A-Za-z0-9])([A-Z])")
RARITY = {"Basic": "初始", "Common": "普通", "Uncommon": "罕见", "Rare": "稀有", "Ancient": "先古", "Token": "衍生"}
TYPE = {"Attack": "攻击", "Skill": "技能", "Power": "能力"}


def slug(name):
    return re.sub(r"[^A-Z0-9_]", "", SLUG.sub(r"\1_\2", name).upper())


def load(name):
    path = os.path.join(LOC, name)
    return json.load(open(path, encoding="utf-8")) if os.path.exists(path) else {}


def cards():
    out = []
    loc = load("cards.json")
    for filename in sorted(os.listdir(CARDS_DIR)):
        if not filename.endswith(".cs"):
            continue
        text = open(os.path.join(CARDS_DIR, filename), encoding="utf-8").read()
        cls = CLASS.search(text)
        ctor = CTOR.search(text)
        if not cls or not ctor:
            continue
        cost, ctype, rarity, _target = ctor.groups()
        key = f"MELOETTA_MOD_CARD_{slug(cls.group(1))}"
        title = loc.get(key + ".title") or loc.get(slug(cls.group(1)) + ".title")
        desc = loc.get(key + ".description") or loc.get(slug(cls.group(1)) + ".description")
        if not title:
            continue
        out.append({"title": title, "desc": desc or "", "cost": cost,
                    "type": TYPE.get(ctype, ctype), "rarity": RARITY.get(rarity, rarity)})
    return out


def table(rows, headers):
    lines = ["| " + " | ".join(headers) + " |", "| " + " | ".join("---" for _ in headers) + " |"]
    for row in rows:
        lines.append("| " + " | ".join(str(cell).replace("|", "/").replace("\n", " ") for cell in row) + " |")
    return "\n".join(lines)


def write(name, text):
    os.makedirs(WIKI, exist_ok=True)
    with open(os.path.join(WIKI, name), "w", encoding="utf-8") as handle:
        handle.write(text.strip() + "\n")


def main():
    all_cards = cards()
    relics = load("relics.json")
    potions = load("potions.json")
    powers = load("powers.json")

    write("Home.md", f"""
# 美洛耶塔模组 Wiki

《杀戮尖塔 2》的美洛耶塔（Meloetta）角色模组，基于 **RitsuLib** 开发。

- 当前版本：**v1.0.00.114.0（Beta）**
- 对应游戏版本：**0.114.0**
- 依赖：[RitsuLib](https://github.com/BAKAOLC/STS2-RitsuLib) 0.6.2+
- 卡池：**{len(all_cards)}** 张（含衍生牌）

## 目录

- [[角色-美洛耶塔]]
- [[卡牌-全部]]
- [[遗物-全部]]
- [[药水-全部]]
- [[能力词条]]
- [[机制详解]]
- [[版本历史]]
- [[法律信息]]
""")

    write("角色-美洛耶塔.md", """
# 美洛耶塔

旋律宝可梦。以「音谐」刻度在歌声与舞步之间转换。

| 项 | 值 |
| --- | --- |
| 初始生命 | 66 |
| 初始金币 | 149 |
| 初始牌组 | 5 打击 + 5 防御 + 1 古代之歌 |
| 初始遗物 | 乐谱宝石 |

## 双形态

| 音谐 | 形态 |
| --- | --- |
| 0~15 / 31~45 / 61~75 … | 歌声形态（Aria） |
| 16~30 / 46~60 / 76~90 … | 舞步形态（Pirouette） |

- 歌声：进入 +1 能量，退出 +1 力量
- 舞步：退出 +5 格挡
- 音谐最低为 0，每 30 点循环一次
""")

    groups = {}
    for card in all_cards:
        groups.setdefault(card["rarity"], []).append(card)
    body = ["# 卡牌一览", ""]
    for rarity in ["初始", "普通", "罕见", "稀有", "先古", "衍生"]:
        if rarity not in groups:
            continue
        body.append(f"## {rarity}（{len(groups[rarity])}）")
        body.append("")
        body.append(table([[c["title"], c["type"], c["cost"], c["desc"]] for c in groups[rarity]],
                          ["卡牌", "类型", "费用", "效果"]))
        body.append("")
    write("卡牌-全部.md", "\n".join(body))

    relic_rows = [[key.split(".")[0].replace("MELOETTA_MOD_RELIC_", ""), value]
                  for key, value in relics.items() if key.endswith(".title")]
    relic_rows = [[name, relics.get(f"MELOETTA_MOD_RELIC_{name}.description", "")] for name, _ in relic_rows]
    write("遗物-全部.md", "# 遗物一览\n\n" + table(relic_rows, ["遗物", "效果"]))

    potion_rows = [[key.split(".")[0].replace("MELOETTA_MOD_POTION_", ""), value]
                   for key, value in potions.items() if key.endswith(".title")]
    potion_rows = [[name, potions.get(f"MELOETTA_MOD_POTION_{name}.description", "")] for name, _ in potion_rows]
    write("药水-全部.md", "# 药水一览\n\n" + table(potion_rows, ["药水", "效果"]))

    power_rows = [[key.split(".")[0].replace("MELOETTA_MOD_POWER_", ""), value]
                  for key, value in powers.items() if key.endswith(".title")]
    power_rows = [[name, powers.get(f"MELOETTA_MOD_POWER_{name}.description", "")] for name, _ in power_rows]
    write("能力词条.md", "# 能力与关键词\n\n" + table(power_rows, ["能力", "效果"]))

    write("机制详解.md", """
# 机制详解

## 音谐

音谐是美洛耶塔的核心刻度，最低 0，每 30 点循环一次：

- 0~15、31~45、61~75… → 歌声形态
- 16~30、46~60、76~90… → 舞步形态

## 形态切换结算

- 进入歌声：+1 能量
- 退出歌声：+1 力量
- 退出舞步：+5 格挡

形态效果在 helper 中统一结算，战斗开始/选择方向时的静默放置不触发。

## 乐谱宝石

战斗开始时二选一：升调（起始 0，每回合 +5）或降调（起始 30，每回合 -5）。
欧洛巴斯升级为全谱宝石后，每回合自动 ±5 之后还能再选一次 +5/-5。

## 追加

「追加」是概率型额外效果：先判定概率，命中后追加结算。概率可被「天恩」等效果修改。

## 睡眠

睡眠中的敌人意图变为「睡觉」并跳过行动；每个敌人回合结束以 `1/2^层数` 概率醒来，
另有「最大睡眠回合」计数，归零必定醒来。
""")

    write("版本历史.md", f"""
# 版本历史

## v1.0.00.114.0（Beta）

- 角色选择背景替换为官方绘制的双形态插画
- 全部卡面改为组合几何图案（按卡名生成，攻击/技能/能力三套配色）
- 能量图标几何化：青绿正三角（歌声）/ 橙色倒三角（舞步）
- 卡池 {len(all_cards)} 张，含七批内容
- 东尼算法兼容包（MeloettaAutoAnthony 0.1.3）：110 条 recipe、12 个自定义 opcode

## 之前版本

- 0.9dev 系列：音谐双形态、乐谱宝石、古代之歌、睡眠、欧洛巴斯升级等
""")

    write("法律信息.md", """
# 法律信息

- 宝可梦、美洛耶塔及相关名称为任天堂 / Creatures Inc. / GAME FREAK inc. 的商标。
- 本模组为非商业同人作品，不提供任何官方素材的再分发授权。
- 使用的官方立绘来自公开图鉴资料，仅用于同人模组展示。
- 代码以模组形式免费提供，作者：LampyStar_灯星兰。
""")

    write("_Sidebar.md", """
**美洛耶塔模组**

- [[Home]]
- [[角色-美洛耶塔]]
- [[卡牌-全部]]
- [[遗物-全部]]
- [[药水-全部]]
- [[能力词条]]
- [[机制详解]]
- [[版本历史]]
- [[法律信息]]
""")

    print("wiki pages:", len(os.listdir(WIKI)))
    print(", ".join(sorted(os.listdir(WIKI))))


if __name__ == "__main__":
    main()
