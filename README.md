# Meloetta Mod（美洛耶塔模组）

《杀戮尖塔 2》(Slay the Spire 2) 的宝可梦主题 Mod，基于 **RitsuLib** 开发。

## 核心机制：音谐（Consonance）

美洛耶塔的形态由「音谐」刻度决定，每 30 点循环：

| 音谐 | 形态 |
| --- | --- |
| 0 ~ 15 | 歌声形态（Aria） |
| 16 ~ 30 | 舞步形态（Pirouette） |
| 31 ~ 45 | 歌声形态 |
| 46 ~ 60 | 舞步形态 |
| …… | 依此循环 |

- 音谐最低为 0。
- 音谐跨过 15/16、30/31、45/46… 边界时自动切换形态。
- **歌声形态**：进入时 +1 能量；退出时 +1 力量。
- **舞步形态**：退出时 +5 格挡。

### 初始遗物：乐谱宝石

- 战斗开始时选择**升调**（音谐从 0 开始，每回合 +5）或**降调**（音谐从 30 开始，每回合 -5）。
- 欧洛巴斯（Touch of Orobas）可升级为**全谱宝石**：每回合自动 ±5 后，还可以再选择一次 +5 或 -5。

### 古代之歌

- 费 2，造成 2 次 5 点伤害，获得 15 点音谐。
- **追加**：10% 概率使目标睡眠 2 回合；升级后睡眠 3 回合。追加概率可以被其他效果改变。
- 欧洛巴斯（Archaic Tooth）可转化为**永恒之歌**：概率提升到 20%，睡眠 3 回合（升级后 4）。

### 睡眠

- 目标回合意图变为「睡觉」，不会行动。
- 每个敌人回合结束时有 `1/2^X` 概率醒来（X = 睡眠层数）。
- 另有一个「最大睡眠回合」标记，每回合减 1，归零时必定醒来。

## 角色

- 初始生命 66，初始金币 149。
- 初始牌组：5 张打击、5 张防御、1 张古代之歌。
- 初始遗物：乐谱宝石。

## 开发

环境：.NET SDK（编译 net9.0）、Python 3 + Pillow、游戏 v0.107.1（Steam appid 2868840）。

```powershell
# 1. 下载 / 更新精灵图来源（PokeAPI/sprites）
python -X utf8 tools/fetch_sprites.py

# 2a. 两形态角色精灵：官方绘画 -> 220px 战斗精灵 + UI 头像
python -X utf8 tools/prepare_character_sprites.py
python -X utf8 tools/prepare_energy_icon.py

# 2b. 卡图 / 图标 / 卡框材质，--preview 输出预览拼图
python -X utf8 tools/build_assets.py --preview

# 3. png -> .tres（Mod PCK 无法加载裸 png）
python -X utf8 tools/gen_tres.py

# 4. 编译
dotnet build MeloettaMod.csproj -c Release

# 5. 只打包（不动游戏目录）
python -X utf8 tools/deploy.py --stage-only

# 6. 离线一致性检查（资源路径 / Entry / 本地化）
python -X utf8 tools/verify_package.py

# 7. 打包并部署到游戏 mods/MeloettaMod（需要游戏已关闭）
python -X utf8 tools/deploy.py
```

产物：`bin/Release/net9.0/MeloettaMod.dll`、`build/MeloettaMod.pck`、`MeloettaMod.json`。

## 游戏版本

并行维护多个游戏 API 目标，产物在 `dist/<游戏版本>/`：

| 游戏版本 | 显示版本 | 状态 |
|---|---|---|
| 0.107.1 | `v0.9.00.107.1dev` | 本机可构建 |
| 0.111.0 | `v0.9.00.111.0dev` | 需准备游戏 DLL + RitsuLib |
| 0.111.1（公开正式版） | `v1.0.00.111.1` | 已构建（`dist/0.111.1`） |
| 0.113.0 | `v0.9.00.113.0devbeta` | 需准备游戏 DLL + RitsuLib |

详见 [VERSIONS.md](VERSIONS.md)。加内容/发版后对已备齐的版本各跑一次
`python tools/build_version.py --version <ver>`，保证各版本 pck 内容一致。

## 当前状态（0.9dev，开发中）

| 项 | 状态 |
| --- | --- |
| 项目骨架 / RitsuLib 内容注册 | 完成 |
| 角色 + 卡池 + 遗物池 + 药水池 | 完成 |
| 音谐刻度 / 双形态 / 形态进出效果 | 完成 |
| 乐谱宝石 / 全谱宝石 / 欧洛巴斯升级 | 完成 |
| 古代之歌 / 永恒之歌 / 睡眠 / 追加关键词 | 完成 |
| zhs / eng 本地化 | 完成 |
| 精灵图下载 + 双形态官方绘画精灵（220px）/ 卡图 / 图标 | 完成 |
| 第一批 13 张卡 / 支援者 / 追加概率翻倍 / 图书馆 | 已完成，机制已抽测 |
| 能量图标重绘 + 卡框随形态换色 | 完成（AI 能量球；卡框材质日志验证） |
| 第二批 14 张卡 / 3 Token / 4 能力 | 已完成，核心机制已实机抽测 |
| 第四批 15 张卡 / 2 Token / 9 能力 | 已完成，核心机制已实机抽测 |
| 第五批 13 张卡 / 10 Token / 1 能力 | 已完成，启动/加载验证通过 |
| 第六批 14 张卡 / 3 能力 | 已完成，启动/加载验证通过 |
| `dotnet build` / PCK 打包 / 离线检查 | 通过（0 warning / 0 error，135 个文件） |
| 游戏内启动 + 内容注册 | 通过（实机日志：91 个注册步骤 0 失败，无资源报错） |
| API 级玩法验证（音谐/形态/睡眠/奖励） | 通过（2026-10-24，REST 驱动实机测试） |
| 战斗精灵尺寸 / 形态换图 | 通过日志验证（`CreateVisuals -> 220x220`，`Aria ↔ Pirouette`） |
| 视觉截屏 / 悬停提示 / 欧洛巴斯事件 | **尚未验证** |

## 目录

```
mod_src/
  ModEntry.cs               # Harmony + RitsuLib content pack 注册
  Characters/Meloetta.cs    # 角色（非 Spine：Texture2D + VisualCues）
  Cards/                    # 打击/防御/古代之歌/永恒之歌/回声/摇晃舞 + 选择用 Token
  Powers/                   # AriaForm / PirouetteForm / 音谐 / 升调降调 / 睡眠
  Relics/ScoreGem.cs        # 乐谱宝石 + 全谱宝石
  Mechanics/                # 追加概率修正接口
  Patching/                 # 角色贴图、睡眠意图、欧洛巴斯升级表
assets/
  localization/{zhs,eng}/   # cards / characters / relics / powers / card_keywords
  images/                   # 两形态角色精灵（220px）、选择头像、卡图（+ .tres）
  icons/                    # 能量、遗物、能力、关键词图标
  materials/                # 卡框 ShaderMaterial（默认 / 歌声 / 舞步三套）
tools/                      # 资源下载/生成/打包/部署/校验
raw_sprites/                # 原始精灵图 + sources.json（来源与授权说明）
```

## 资源来源

精灵图与官方立绘来自 [PokeAPI/sprites](https://github.com/PokeAPI/sprites)（© Nintendo / Creatures Inc. / GAME FREAK inc.）。
两形态战斗精灵使用官方绘画（PokeAPI/sprites official artwork），缩放/裁切来源记录在 `raw_sprites/character-art-sources.json`。
能量球图标为 AI 重绘（Comfly `gpt-image-2.5-flare`，透明背景），源图在 `raw_sprites/ui/energy_meloetta_source.png`。
宝可梦与美洛耶塔为任天堂等权利方的商标；本 Mod 为非商业同人作品，资源仅作同人用途。

## 依赖

- 游戏内安装 [RitsuLib](https://github.com/BAKAOLC/STS2-RitsuLib)（manifest 声明 `STS2-RitsuLib >= 0.6.2`）。
- 编译期引用 `libs/ritsu/`（RitsuLib 0.6.2 compat/0.107.1 + shared）。

