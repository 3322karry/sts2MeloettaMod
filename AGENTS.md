# AGENTS.md — MeloettaMod 项目记忆与接手指南

> 给 AI agent（及人类协作者）的项目记忆。新会话接手先通读本文件。
> 最后更新：2026-12-06（新增 §9 v0.111.1 public 正式版；七批共 84 卡）

---

## 1. 项目概览

- **是什么**：《杀戮尖塔 2》的美洛耶塔（Meloetta）主题 Mod，基于 **RitsuLib** 开发（不是 BaseLib 路线）。
- **核心机制**：音谐刻度驱动的双形态。
  - 音谐 0~15 / 31~45 / 61~75… → 歌声形态（Aria）；16~30 / 46~60 / 76~90… → 舞步形态（Pirouette）。
  - 音谐最低为 0，每次变化后自动结算形态切换。
  - 歌声：进入 +1 能量，退出 +1 力量；舞步：退出 +5 格挡。
  - 初始遗物乐谱宝石：战斗开始选择升调（起始 0，每回合 +5）或降调（起始 30，每回合 -5）。
  - 全谱宝石（欧洛巴斯升级）：每回合自动 ±5 后，可再选择一次 +5/-5。
  - 古代之歌：费 2，2×5 伤害，+15 音谐，追加 10% 睡眠 2（升级 3）；永恒之歌（Archaic Tooth）：20%，睡眠 3（升级 4）。
- **角色数值**：初始生命 66，初始金币 149；初始牌组 5 打击 + 5 防御 + 1 古代之歌（卡面名称就是「打击/防御」，不是「美洛耶塔打击/防御」）。
- **战斗精灵**：只有歌声（Aria）与舞步（Pirouette）两张 220×220 精灵图，切换形态时替换贴图；不再制作 idle/attack/cast/hit/dead 五态。
- **卡池**：84 张（3 张 Basic + 2 张 Ancient 不掉落；可掉落 79 张：25 Common / 34 Uncommon / 20 Rare）。第一批 13 + 第二批 14 + 第四批 15 + 第五批 13 + 第六批 14 + 第七批 9；此前自行补的 6 张占位卡已移到 `wip/placeholders/`，不再注册。
- **作者**：LampyStar_灯星兰。
- **Mod id / 程序集 / pck 名**：`MeloettaMod`；pck 内部路径统一 `res://MeloettaMod/...`。
- **游戏版本**：并行维护 `0.107.1` / `0.111.0` / `0.113.0` / `0.114.0`；本机游戏现已更新到 **0.114.0**（`sts2.dll` 10,700,288 B，buildid 26909018），RitsuLib 走工坊 0.6.16（compat 含 0.114.0）。
- **当前版本（按游戏 API 并行）**：
  - `0.107.1` → 显示 `v0.9.00.107.1dev`，manifest `0.9.0+107.1.dev`
  - `0.111.0` → 显示 `v0.9.00.111.0dev`，manifest `0.9.0+111.0.dev`
  - `0.113.0` → 显示 `v0.9.00.113.0devbeta`，manifest `0.9.0+113.0.devbeta`
  - `0.114.0` → 显示 `v0.9.00.114.0dev`，manifest `0.9.0+114.0.dev`（当前实机版本）
  版本映射在 `versions.json`，构建用 `tools/build_version.py`；详见 `VERSIONS.md`。

### 路径

| 用途 | 路径 |
| --- | --- |
| 主项目 | `D:\vibeprograms\sts2MeloettaMod` |
| 游戏目录 | `D:\SteamLibrary\steamapps\common\Slay the Spire 2` |
| 部署目标 | `...\mods\MeloettaMod\{MeloettaMod.dll, MeloettaMod.pck, MeloettaMod.json}` |
| 游戏日志 | `C:\Users\yy150\AppData\Roaming\SlayTheSpire2\logs\godot.log` |
| 参考项目（老路线，已发布） | `D:\vibeprograms\sts2CalyrexMod`、`D:\vibeprograms\CalyrexMod-exp` |
| 反编译游戏源码（参考） | `D:\vibeprograms\sts2CalyrexMod\decompiled` |
| RitsuLib 源码/文档缓存 | `C:\Users\yy150\.dsh\skills\sts2-ritsulib-mod\cache\ritsulib` |

---

## 2. 目录结构

- `mod_src/` 是唯一参与编译的源码目录（csproj `EnableDefaultCompileItems=false`）。
  - `ModEntry.cs`：Harmony PatchAll + `RitsuLibFramework.CreateContentPack(...)`。
  - `Characters/Meloetta.cs`：`ModCharacterTemplate<卡池, 遗物池, 药水池>`，HP 66 / 金币 149；
    `Characters/MeloettaVisuals.cs`：双形态贴图切换（220px Aria/Pirouette）。
  - `Powers/`：AriaForm、PirouetteForm、ConsonancePower、ToneUp/DownPower、SleepPower、MaxSleepTurnsPower、
    TurnTrackerPower、KaraokePower、SereneGracePower、LibraryPower、FeatherDanceStrengthPower、
    PerformanceFormPower、NostalgicSunsetPower、KingsRockPower、SupporterLimitPower、NextTurnEnergyPower、
    NoCardsThisTurnPower、PunkRockPower、MoistVoicePower、YogaPower、WishPower、RoundReturnPower、RoundBonusPower、PsychicTerrainPower；
    `Consonance.cs`（刻度）、`MeloettaForms.cs`（形态结算 + 换图 + 卡框刷新）。
  - `Relics/ScoreGem.cs`：`ScoreGemBase` + 乐谱宝石 + 全谱宝石。
  - `Cards/`：打击/防御/古代之歌/永恒之歌/回声/摇晃舞；第一批 13 张；第二批 14 张；第四批 15 张；第五批 13 张；第六批 14 张（星空音乐会/琉琪亚/风露/小光/帆巴市/神秘礼物/蝶舞/火之舞/正义之心/超级角击/艾莉丝/吸取之吻/快手还击/喵喵）；
    衍生 Token：`WakingSnorlax`/`Read`/`SpinTwo`/`SpinThree`/`MeloettaIntimidate` + 4 张调音 Token；`SongEffect.cs`、`ToneChoice.cs`、`SupporterCardTemplate.cs`。
  - `Mechanics/AdditionalEffectChance.cs`：追加概率修正接口（`IAdditionalEffectChanceModifier`）。
  - `Patching/`：`CharacterAssetPatches`、`CharacterVisualPatches`、`CardFramePatches`、`EnergyIconPatches、SleepIntentPatch`、`StarterRefinementPatch`。
- `assets/`：localization、images（角色/卡图）、icons（能量/遗物/能力/关键词）、materials（卡框）。
- `tools/`：`fetch_sprites.py`、`prepare_character_sprites.py`、`prepare_energy_icon.py`、`build_assets.py`、`build_batch1_art.py`、`build_batch2_art.py`、`build_batch4_art.py、build_batch5_art.py、uild_batch7_art.py`、`gen_tres.py`、`make_pck.py`、`deploy.py`、`verify_package.py`。
- `raw_sprites/`：PokeAPI 原始精灵图 + `sources.json`；`raw_sprites/character-art-sources.json` 记录两形态官方绘画来源。

---

## 3. 关键实现结论（RitsuLib 0.6.2 + 游戏 0.107.1）

### 3.1 注册与 Entry

```csharp
RitsuLibFramework.CreateContentPack("MeloettaMod")
    .Card<MeloettaCardPool, RelicSong>()
    .Relic<MeloettaRelicPool, ScoreGem>()
    .Power<ConsonancePower>()
    .CardKeywordOwnedByLocNamespace("extra", "res://MeloettaMod/icons/keywords/extra.tres")
    .Character<Meloetta>(c => c.AddStartingRelic<ScoreGem>(1, 0) ...)
    .Apply();
```

- Entry = `<MOD>_<CATEGORY>_<TYPE_NAME>`，**类型名带 `Power` 后缀时 Entry 也带 `_POWER`**：
  - `ConsonancePower` → `MELOETTA_MOD_POWER_CONSONANCE_POWER`
  - `SleepPower` → `MELOETTA_MOD_POWER_SLEEP_POWER`
  - `AriaForm` → `MELOETTA_MOD_POWER_ARIA_FORM`
  本地化 key 必须严格对应，否则显示为 key。
- **未走 content pack 的模型**（4 张选择 Token）由 ModelDb 自动发现，Entry 是 **不带 Mod 前缀**的
  `ASCEND_TONE_TOKEN` / `DESCEND_TONE_TOKEN` / `RAISE_TONE_TOKEN` / `LOWER_TONE_TOKEN`。
- 关键词注册后 ID 为 `MELOETTA_MOD_KEYWORD_EXTRA`，文本写 `card_keywords` 表。
- 0.6.2 的 `ModCardTemplate` **没有** `RegisteredKeywordIds`（0.6.9 才有）；关键词 hover tip 用
  `AdditionalHoverTips => new[] { "MELOETTA_MOD_KEYWORD_EXTRA" }.ToHoverTips()`。

### 3.2 音谐与形态

- `ConsonancePower` 只是可见刻度；所有 +5/-5/重置都走 `Consonance.Set/Change`，再调
  `MeloettaForms.SyncToConsonance`。
- 形态切换效果在 helper 里结算（不在 power 钩子里），避免初始放置时误触发：
  - 切到舞步：若原为歌声 → +1 力量；切到歌声：若原为舞步 → +5 格挡，然后 +1 能量。
  - `trigger: false` 用于战斗开始/选择方向时的静默放置。
- 音谐最低 0。**降调起始值取 30**（否则从 0 开始降调永远不动）——这是实现决策，若用户要求可改。
- 音谐为 0 时不创建 power（`PowerCmd.Apply` 对 0 直接返回），刻度会在第一次 >0 时出现。

### 3.3 选择界面（乐谱宝石 / 全谱宝石）

- 必须在 **`AfterPlayerTurnStart(PlayerChoiceContext, Player)`** 里做玩家选择（官方注释明确：
  需要玩家选择的 turn-start 逻辑放这里，不要放 `AfterSideTurnStart`）。
- 用 `CardSelectCmd.FromChooseACardScreen(ctx, cards, player, canSkip)` + `CombatState.CreateCard<T>(player)`，
  与蕾冠王骑马选择同一套界面。
- 每回合自动 ±5 在 `AfterPlayerTurnStart` 内先于额外选择执行；全谱宝石的额外选择 `canSkip: true`。
- 选择 Token 是 `CardRarity.Token`、费 0、`TargetType.None`，不需要 `OnPlay`。

### 3.4 睡眠

- 睡眠用 **Harmony 后置补丁 `MonsterModel.get_NextMove`**：目标有 `SleepPower` 时返回静态的
  `SleepPower.SleepMove`（`MoveState("MELOETTA_SLEEP_MOVE", no-op, new SleepIntent())`）。
  这样意图 UI、`PerformMove` 执行、`IsStunned` 判定都会走睡眠，且不污染怪物状态机；醒来后自动恢复原意图。
- 醒来判定在 `SleepPower.AfterSideTurnEnd`：仅 `CombatSide.Enemy` 且 owner 在 participants 中；
  先减 `MaxSleepTurnsPower`，归零必醒；否则 `RunState.Rng.MonsterAi.NextInt(1 << Amount) == 0` 时醒。
- 两个标记：`SleepPower`（=X，概率指数）与 `MaxSleepTurnsPower`（剩余回合），可被不同效果分别修改。

### 3.5 欧洛巴斯

- `TouchOfOrobas.get_RefinementUpgrades`：追加 `ScoreGem → FullScoreGem`。
- `ArchaicTooth.get_TranscendenceUpgrades`：追加 `RelicSong → EternalSong`。
- 两个 Ancient 遗物都在 Orobas 事件的同一选项池里；这是原版「升级遗物 / 转化卡牌」的官方入口。

### 3.6 实机测试踩坑（2026-10-24 API 级验证）

- **不要**把 CharacterSelectIconPath / CharacterSelectLockedIconPath / MapMarkerPath 指向 .tres：
  这几个 getter 会 ResourceLoader.Load<CompressedTexture2D>，ImageTexture 会抛
  InvalidCastException: Unable to convert 'Godot.ImageTexture' to 'Godot.CompressedTexture2D'，直接把角色选择界面搞崩。
  正确做法：profile 里留空（回退原版 PNG），靠 CharacterAssetPatches 在运行时覆盖节点贴图。
- **选择 Token 卡必须重写 Pool**：未进任何卡池的 CardModel 会走 CardPoolModel.get_Pool 的兜底 MockCardPool，
  触发 InvalidOperationException: You monster!，选牌界面只显示一张牌。Token 上写
  public override CardPoolModel Pool => ModelDb.CardPool<MeloettaCardPool>(); 即可。
- **卡池可掉落卡太少会炸奖励**：CardFactory.CreateForReward 在「没有可用稀有度/全被 blacklist」时抛
  InvalidOperationException: ... couldn't generate a valid rarity!，战斗结束后卡在 "Waiting for rewards"。
  当前卡池有 20 Common / 24 Uncommon / 13 Rare 可掉落，奖励生成不会再因稀有度不足而崩。
- 选牌界面 FromChooseACardScreen 的 canSkip:false 在 API 里会显示 can_skip: false，符合预期。
- **未注册 Token 的类名不能与已有模型重名**：`Intimidate` 会让 ModelDb 抛
  `DuplicateModelException: ... MeloettaMod.Cards.Intimidate`，启动直接失败；改名 `MeloettaIntimidate` 后正常。
  新 Token 一律用独特前缀，且不要进商店卡池。
- 全谱宝石（FullScore => true 的临时构建）验证过：每回合的第二次 ±5 选择会额外弹一次
  RaiseToneToken/LowerToneToken，can_skip: true，选择后音谐正确累加。

### 3.6.1 随机数：用存档种子流，不要真随机

- 游戏里没有真随机：`RunRngSet` 按种子 + 流名派生 `Rng(uint, string)`，每个流自带 `Counter`，
  `ToSerializable/FromSave` 会保存计数器，所以**读档后继续抽同一序列**。
- 只有 `Rng.Chaotic` 是非确定性的（按时间种子），只用于纯表现。
- 模组统一用 `Owner.RunState.Rng.*` 的命名流（等价原版伪随机）：
  - 追加概率判定、随机构牌/挑手牌 → `CombatCardSelection`（原版 Cinder/TrueGrit 同款）
  - 随机目标 → `CombatTargets`（原版 BouncingFlask 同款）
  - 敌人 AI 相关（睡眠醒来的 1/2^X 判定）→ `MonsterAi`（怪物自己的骰子）
- 早期实现误用 `Rng.Niche`（Niche 是给遗物/事件等一次性决策的流），已全部改正。
- 判定写法保持 `NextDouble() * 100`；不要用库外 `System.Random`/`GD.Rand`。

### 3.7 卡框颜色随形态

- 三个 ShaderMaterial：默认 `card_frame_meloetta_mat.tres`、`card_frame_meloetta_aria_mat.tres`（h=0.46 青绿）、
  `card_frame_meloetta_pirouette_mat.tres`（h=0.07 橙红），全部 stage 到 `res://materials/cards/frames/`。
- `CardFramePatches`：
  - `CardModel.FrameMaterial` getter postfix 按当前形态返回对应材质；
  - `NCard.UpdateVisuals` postfix 把 `_frame.Material` 同步为新材质；
  - `MeloettaForms.ApplyForm` 调 `RefreshHandFrames()` 刷新手牌。
- 日志验证：切换形态时出现 `[MeloettaMod] card frame -> ...aria_mat.tres / ...pirouette_mat.tres`。

### 3.8 其他

- 双形态非 Spine 角色：`VisualsPath` 指向 Aria 220px `.tres`；`Creature.CreateVisuals` 前缀按当前形态选图，
  `MeloettaVisuals.Apply` 在形态切换时替换视觉节点里的 Sprite2D 贴图。**不再使用 VisualCues**，只有两张图。
- 220px 是刻意烘进贴图的尺寸（Calyrex 475×0.45≈214）；节点保持 1:1、位置/碰撞框由 RitsuLib 工厂按图片尺寸计算，
  所以不会出现“精灵太大”。日志可验证：`CreateVisuals -> 220x220`、`visuals -> Aria/Pirouette 220x220`。
- 角色选择头像 / 地图标记是 `CompressedTexture2D` 路径，Mod pck 放不了 `.ctex`，
  用 `CharacterAssetPatches` 在运行时覆盖贴图。
- 卡框材质：`CardFrameMaterialPath = "card_frame_meloetta"`；deploy.py 会把
  `assets/materials/card_frame_meloetta*_mat.tres` 全部 stage 到 `res://materials/cards/frames/`
  （默认 / 歌声 / 舞步三套）。
- `TypeList*PoolModel.GenerateAll*()` 已 sealed，内容靠注册表注入。

---

## 4. 资源管线

- **裸 PNG 无法从 Mod PCK 加载** → 游戏内引用一律 `.tres`。
- `gen_tres.py`：PNG → 内嵌 RGBA 的 ImageTexture；`energy_meloetta` 特判为 64×64 AtlasTexture。
- `prepare_energy_icon.py`（输入 `raw_sprites/ui/energy_meloetta_source.png`，AI 重绘）：
  - 产出 `icons/energy_meloetta.png`（256，gen_tres 打成 64×64 AtlasTexture）与 `icons/energy_icon_24.png`（24px 富文本图标）。
- `prepare_character_sprites.py`（输入 `raw_sprites/aria/official.png`、`raw_sprites/pirouette/official.png`）：
  - 产出两张 220×220 战斗精灵（Aria/Pirouette），脚底对齐、同画布，切换形态只换贴图。
  - 220px 是刻意烘进贴图的尺寸（Calyrex 475×0.45≈214），节点 1:1，不再缩放，解决“精灵太大”。
  - 同时从 Aria 原图裁 bust 生成 256 选择头像/锁定头像/顶部图标+描边。
- `build_assets.py` 生成：
  - 卡图：75 张正式卡 + 21 张 Token，192×192（第一批 `build_batch1_art.py`、第二批 `build_batch2_art.py`、第四批 `build_batch4_art.py`、第五批 `build_batch5_art.py、uild_batch7_art.py`）。
  - 图标：能量、乐谱宝石/全谱宝石（+描边）、音谐/升调/降调/睡眠/最大睡眠、追加关键词徽章。
  - 卡框 ShaderMaterial、64 地图标记（音符徽记）。
- 改样式改脚本后重跑；`--preview` 输出 `build/asset-preview.png` 目视检查。禁止手工编辑生成的 PNG。

---

## 5. 命令

```powershell
cd D:\vibeprograms\sts2MeloettaMod

python -X utf8 tools/fetch_sprites.py            # 下载/更新精灵图（--force 重下）
python -X utf8 tools/prepare_character_sprites.py # 官方绘画 -> 两张 220px 形态精灵 + UI 头像
python -X utf8 tools/prepare_energy_icon.py     # AI 能量球 -> 64/24px 图标
python -X utf8 tools/build_assets.py --preview   # 生成卡图/图标 + 预览拼图
python -X utf8 tools/gen_tres.py                 # png -> tres
dotnet build MeloettaMod.csproj -c Release       # 编译（默认不部署）
python -X utf8 tools/deploy.py --stage-only      # 只打包
python -X utf8 tools/verify_package.py           # 离线一致性检查
python -X utf8 tools/deploy.py                   # 部署 0.107.1 到游戏 mods/MeloettaMod

# 多游戏版本（先按 VERSIONS.md 准备 libs/game/<ver> 与 libs/ritsu-<ver>）
python -X utf8 tools/build_version.py --version 0.111.0
python -X utf8 tools/build_version.py --version 0.113.0
python -X utf8 tools/build_version.py --all      # 已备齐的版本全部构建到 dist/<ver>/
```

部署前先确认游戏已关闭（dll 被占用时会复制失败）。

### 本地测试（没有远程测试机密码时）

1. 备份 `%APPDATA%\SlayTheSpire2\steam\<steamid>`（约 22 MB）。
2. 游戏 `mods\STS2_MCP.conf` 端口改成 **15527**（15526 通常被测机 SSH 隧道占用），并备份原文件。
3. 启动游戏，用 `..\sts2CalyrexMod\tools\testrig\sts2.ps1 <cmd> -BaseUrl http://127.0.0.1:15527` 驱动。
4. 测试结束：关游戏 → 还原 `steam\<steamid>` 与 `STS2_MCP.conf`。
   本次实测还原后大小与备份一致（22,109,618 B）。

---

## 6. 当前状态与测试记录

### 已完成
- 音谐刻度 + 双形态 + 进入/退出效果。
- 乐谱宝石 / 全谱宝石 / 升调降调标记 / 每回合选择界面。
- 古代之歌 / 永恒之歌 / 睡眠 / 追加关键词与概率修正接口。
- 欧洛巴斯遗物升级与卡牌转化补丁。
- 84 张卡（七批；3 Basic + 2 Ancient 不掉落，可掉落 25 Common / 34 Uncommon / 20 Rare）。
- zhs/eng 全量本地化；125 个 `.tres`、135 个打包文件、65.0 MB。

### API 级实机测试（2026-10-24 ~ 10-25，本地游戏 + STS2_MCP）

测试方式：参照 `sts2CalyrexMod/AGENT_TESTING.md`，用 `sts2.ps1`（REST 状态机）驱动本地游戏；
测试前备份 `%APPDATA%\SlayTheSpire2\steam\<id>`，测试后已完整还原（22,109,618 B）。

| 测试项 | 结果 |
| --- | --- |
| 启动 + 注册 | `[ContentPack] Applied 91 deferred registration step(s); 0 failed`（61 卡 + 2 遗物 + 25 能力 + 1 角色 + 2 关键词） |
| 角色选择 | 美洛耶塔可选；HP 66 / 金币 149 / 5 打击 + 5 防御 + 1 古代之歌（11 张）/ 乐谱宝石；`total_cards=61`、`total_relics=2` |
| 战斗精灵尺寸 | 日志 `CreateVisuals -> 220x220`；不再生成 475px 五态图，解决“精灵太大” |
| 形态换图 | 降调后日志 `visuals -> Pirouette 220x220`；音谐 15 切回 `visuals -> Aria 220x220` |
| 卡框换色 | 降调后日志 `card frame -> ...pirouette_mat.tres`；切回歌声时使用 aria 材质 |
| 能量图标 | 新 AI 能量球已接入 64px 卡面图标 + 24px 富文本图标 |
| 卡面名称 | 初始牌组显示「打击 / 防御」，不再是「美洛耶塔打击 / 美洛耶塔防御」 |
| 支援者 | 打出妮莫/短裤小子/乔伊/博士后，其他支援者 `can_play=false`；下回合恢复 |
| 唱歌 + 回响 | 音谐 35→0，回响=1；下一张击掌奇袭打出 2 次（敌人 18→10） |
| 宝可梦之笛 | 音谐 5→30（Aria→Pirouette，+1 力量），加入 1 张醒来的卡比兽 |
| 图书馆 / 阅览 | 回合开始加入阅览；阅览 0 费，天恩下触发格挡/抽牌 |
| 天恩 | 能力层数=2（概率倍率），持续生效 |
| 关都人 | 伤害 8，获得 8 格挡；支援者锁定 |
| 乔伊小姐 | 回复 5 HP（51→56），人工制品=1 |
| 君莎小姐 | 给予易伤=1；block/artifact 移除未面测 |
| 博士的研究 | 消耗手牌、抽牌、支援者锁定；牌堆不足时抽少于 7 |
| 短裤小子 / 妮莫 | 洗回手牌后抽 4 / 抽 3；支援者锁定正确 |
| 击掌奇袭 / 守住 | 击掌奇袭非首张未击晕（正确）；守住获得 990 格挡并结束回合（999 待查） |
| 醒来的卡比兽 | 0 格挡/0 获得能量时 0 伤害；完整公式未验证 |
| 一旋击 / 二旋击 / 三旋击 | 伤害 2 → 2+3 → 2+3+4，逐张加入下一张 Token |
| 羽毛舞 | 目标 力量=-4、羽毛舞=4；敌人回合结束恢复 |
| 胜利之舞 | Pirouette 下 力量+1、敏捷+1，消耗 |
| 白色哨子 / 黑色哨子 | 音谐 ±15，追加概率段触发（受天恩影响） |
| 表演形态 | 能力=1；后续出牌 30% +15 音谐（实测触发） |
| 怀旧色的黄昏 | 能力=1；每张牌 +5×费用 音谐（1 费牌实测 +5） |
| 魅诱之声 | 6+力量伤害；10% 击晕未触发 |
| 王者之证 | 能力=5；后续伤害未观察到击晕（5% 低概率） |
| 转啊转 | X 费消耗全部能量，击杀敌人并正常进入奖励 |
| 爆音波 | 全体 5 伤害；随机消耗「回声」(1 费) 后音谐 0→5=10×费用；升级后自选待测 |
| 召集 | 3 个敌人各吃 3 次随机 5 层 Debuff（虚弱/易伤/中毒命中） |
| 魅惑 | 音谐 25→15（上限 10），敌人虚弱 +10（Aria 翻倍）；追加力量未触发 |
| 催眠术（重测） | 对单个敌人触发：睡眠1/最大睡眠回合1，意图变 Sleep |
| 支援者协会 | 能力生效；后续可连续打出支援者 |
| 卡琳娜博士 | 能量 10→11；下回合能量 10→11，隐藏延迟能量正常结算 |
| 庞克摇滚 | 能力=3；音谐变化 10 点时触发全体 3 伤害（Code-level，待长局统计） |
| 音箱蟀侠 | 音谐 5→0（随机失去 15，手牌 3 张），随机方向正常 |
| 扫尾拍打 | 2 段 2 伤害；追加 3 次 30% 未触发，伤害结算正常 |
| 湿润之声 | 能力=5；负向音谐变化不触发格挡，正向待补测 |
| 第五批构建/注册 | 91 步 0 失败，游戏正常启动；13 张卡机制尚未逐张实机 |
| 形态能量图标 | 青色正三角 / 橙色倒三角 64px AtlasTexture + 24px 文本图标已生成，卡面图标切换补丁已接入 |
| 双龙市 / 精神场地等第五批 | 仅编译与加载验证，效果待测 |
| RNG 流改造 | 全部随机改走 CombatCardSelection / CombatTargets / MonsterAi，编译与实机正常 |
| 战斗开始选择 | 弹出 2 张 Token（升调/降调），`can_skip=false` |
| 升调路径 | 音谐 5→20 时歌声→舞步并 +1 力量；30→35 时舞步→歌声，+5 格挡、+1 能量 |
| 降调路径 | 起始音谐 30（舞步，静默）；25→20→15，15 时切歌声，+5 格挡、+1 能量 |
| 古代之歌 | 2×5 伤害、+15 音谐、`追加` 关键词提示、10% 睡眠触发 |
| 睡眠 | 意图变 Sleep、敌人跳过行动、最大睡眠回合 2→1→0、归零强制醒来并恢复原意图 |
| 卡牌奖励 | 占位卡移除后仍正常弹出；卡池 79 张可掉落（25 Common / 34 Uncommon / 20 Rare） |
| 全谱宝石（临时构建） | 每回合第二个选择窗 +5/-5/跳过，`can_skip=true`，音谐 5+5=10 |
| 资源加载 | 无 `res://MeloettaMod` 加载报错 |

### 本轮修复的阻断 bug
1. 角色选择头像/地图标记指向 `.tres` → `InvalidCastException`，整个角色选择界面崩（已改为运行时覆盖贴图）。
2. Token 卡未进池 → `MockCardPool` 的 `You monster!` 异常，选牌界面只显示 1 张（已为 4 张 Token 重写 `Pool`）。
3. **卡琳娜博士的下回合能量在回合开始钩子里报错并卡住出牌阶段** → 改为「回合开始加能量后清零、玩家回合结束再移除」，不再在钩子内删除 power，实机恢复正常。
4. **湿润之声描述用了 `{Block:diff()}` 但没有 BlockVar** → 本地化格式化报错；补 `BlockVar(5, Unpowered)`，升级 +3。
5. **第五批多个类名与已有模型重名**（原版 `Stomp`、CalyrexMod 的 `Psychic`/`DracoMeteor`/`AstralBarrage`/`SoulBlast`）会触发 `DuplicateModelException` 导致启动失败；统一加 `Meloetta` 前缀后启动正常。
6. 卡池可掉落卡不足 → `couldn't generate a valid rarity!`，战斗后卡在 "Waiting for rewards"（五批新卡补足到 20 Common / 24 Uncommon / 13 Rare；此前的 6 张占位卡已移到 `wip/placeholders/`）。

### 尚未验证
1. **欧洛巴斯事件实际触发**：`TouchOfOrobas` / `ArchaicTooth` 映射只做了代码级确认，没有真的走到事件。
2. **永恒之歌实战**：与古代之歌共用 `SongEffect`，但未实际获得/打出。
3. **各批卡剩余细节**：击掌奇袭首张击晕、君莎小姐移除格挡/人工制品、醒来的卡比兽完整公式、天恩概率实际翻倍（只验证了层数）、博士的研究满牌堆抽 7、守住 990 vs 999；王者之证/震慑 Token 的击晕实际触发、爆音波升级版自选消耗、天恩对概率的实际影响曲线；第四批的应援、求援、莱姆、轮唱、坂木老大、灭亡之歌、急速折返、祈愿、瑜伽之力尚未逐张实机；第五批 13 张、第六批 14 张全部只过编译/加载，未实机。
4. **视觉项**：角色立绘/卡图/能量图标/选择头像/地图标记未目视确认（RDP 截图全黑）；但精灵尺寸 220×220、Aria/Pirouette 换图、卡框材质切换已通过 `godot.log` 验证。
5. **悬停提示**：API 只能看到关键词文本，tooltip 渲染未确认。
6. **商店/篝火**：仍回退铁甲战士视觉。

### 待办
- 实机走一次欧洛巴斯事件，确认两处升级。
- 扩充卡池（目标 40+）与药水、事件、Boss。
- 商店/篝火 `WorldProceduralVisuals`。
- 尚未 `git init` / 首次提交。

---
### 3.8 卡牌结算卡死（一旋击类问题）

- **致命一击后不要再往手牌加牌**：战斗进入结束流程时手牌区已冻结，`AddGeneratedCardsToCombat(..., PileType.Hand, ...)`
  会等不到完成信号，表现为「打出后整局卡住」。生成前判 `CombatManager.Instance.IsEnding` 直接跳过。
- **加到手牌不要 `CardCmd.PreviewCardPileAdd`**：官方只在加入抽牌堆时用预览（CaptureSpirit/Dirge），
  加手牌用 BrightenUp/CrashLanding 的写法（不预览）。预览层在结算期间输入被锁，可能关不掉。
- `cardPlay.Target` 用 `is not { } target` 提前 return，不要用 `ArgumentNullException.ThrowIfNull`
  抛异常——OnPlay 抛异常会让这次出牌任务永远不完成，同样表现为卡死。
- 排查入口：`%APPDATA%\SlayTheSpire2\logs\godot.log` 与轮转的 `godot2026-*.log`；注意别把
  `CouchCoop` 的 `MissingMethodException`（它自身未适配 0.114）误判成本模组问题。

## 7. 绝对不要做

- 不要把 PNG 路径写进游戏内资源引用（必须 `.tres`）。
- 不要把 `energy_meloetta.tres` 生成成普通 ImageTexture（必须是 AtlasTexture 64×64）。
- 不要改 `res://MeloettaMod/...` 前缀。
- 不要在 `AfterSideTurnStart` 里做玩家选择（必须 `AfterPlayerTurnStart`）。
- 不要把形态效果的结算放回 Power 的 `AfterApplied/AfterRemoved`（会与静默初始形态冲突）。
- 不要在 `ModEntry` 静默吞注册异常（当前保留 `Log.Error`）。
- 第三方美术保留 `raw_sprites/sources.json` 授权说明，不当自有版权再分发。





## 8. 卡图 AI 生成与角色选择背景（2026-12-06）

- **角色选择背景**：`raw_sprites/backgrounds/meloetta_select_bg_source.jpg`（官方立绘 2560×1200）
  → `assets/images/character/meloetta_select_bg.png` + `.tres`；
  `assets/scenes/meloetta_select_bg.tscn`（全屏 TextureRect）由 `Meloetta.AssetProfile`
  的 `CharacterSelectBgPath` 引用；`tools/deploy.py` 已把 `assets/scenes/*.tscn` 打进 pck。
- **卡图**：`tools/generate_ai_card_art.py` 通过已配置的 `image-mcp` CLI 生图：
  - 1024×1024 原图存 `raw_sprites/card-ai/1024/<stem>.png`，再裁成 192×192 覆盖 `assets/images/cards/`；
  - 提示词 = 卡名 + 卡效果 + 固定风格块；`raw_sprites/card-ai/sources.json` 记录每张的来源；
  - 官方/人工美术的 13 张人物卡在 `OFFICIAL` 名单里跳过；
  - **OpenRouter 当前 402（无额度）**，脚本默认 `--provider comfly`；给 OpenRouter 充值后
    用 `--provider openrouter --model nano-banana-2.1` 即可。
  - 沙箱下不要用 `capture_output=True` 捕获 CLI 输出（管道会被阻塞），脚本已改成重定向到文件。

---

## 9. v0.111.1 public 正式版（2026-12-06）

- **目标**：Steam public 正式分支 **v0.111.1**（build 26655341，`sts2.dll` SHA256 `3FB1FA1B…F654D5`）。
- **构建目标**：`versions.json` 新增 `0.111.1`（display `v1.0.00.111.1`，semver `1.0.0+111.1`，`api: 0.111.0`，`libs/game/0.111.1`，`libs/ritsu-0.111.1`）。
  `api` 仅用于编译常量与 RitsuLib compat 选择；manifest 的 `min_game_version` 用精确版本 `0.111.1`。
- **关键 API 差异**：0.111.1 已是 0.113 形态（`AttackCommand.FromCard(card, CardPlay?)`、6 参伤害钩子、`CreatureCmd.LoseBlock` 4 参），
  但 `AfterDeath` 仍是旧 4 参——`SleepSpray` 保持 `#if GAME_113` 旧分支，其余兼容扩展到 `#if GAME_113 || GAME_111`。
- **构建坑**：SDK None glob 会把所有 `libs/**` DLL 放进 RAR 候选，RitsuLib 可能误选 `compat/0.107.1`；
  `build_version.py` 已加 `-p:AssemblySearchPath_UseCandidateAssemblyFiles=false`，务必走该脚本构建。
- **产物**（`dist/0.111.1`）：dll `1ACA5199…7CA8A`（324,096 B）、pck `C72B8746…1A272`（399,557,724 B，与 0.114 同哈希）、
  json `3549DC52…0CA4E`（615 B）。
- **实机验证**：0.111.1 客户端加载 `[MeloettaMod] Meloetta Mod v1.0.00.111.1 loaded`；
  `[ContentPack] Applied 147 deferred registration step(s); 0 failed`；角色选择面板显示「美洛耶塔 / HP 66 / 金币 149 / 乐谱宝石」。
  未覆盖：战斗内音谐/形态/卡牌逐张回归（0.111.1 与 0.114 同源，但仅验证到角色选择）。
- **发布**：Steam 工坊新增正式条目 **`3851702298`**「Meloetta Mod - 美洛耶塔模组」（`minBranch/maxBranch=public`）；
  Beta 条目 `3851648904`「Meloetta Mod (Beta)」保持 0.114 不动。
- **注意**：`versions.json` 的 `0.111.0` 条目仍是 `needs-game-libs`（无 `libs/game/0.111.0`），`--all` 会 SKIP，不影响 0.111.1。

---

## 10. 会话交接记录（2026-12-11）

> 给下一个接手的 agent：这一节是 2026-12-06 ~ 2026-12-11 这一轮工作的完整状态，
> 读完 §1~§9 后再看这里，能直接知道「现在在哪、哪些已验证、下一步做什么」。

### 10.1 当前身份与发布物

| 项 | 值 |
| --- | --- |
| Mod id / 程序集 / pck | `MeloettaMod` |
| 显示版本 | `v1.0.00.114.0`（`ModInfo.Version`，名称 `Meloetta Mod (Beta)`） |
| manifest version | `1.0.0+114.0`（SemVer，加载器要求） |
| 目标游戏 | 0.114.0（另有 0.111.1 public 构建） |
| 依赖 | RitsuLib 0.6.2+ |
| 构建工具 | `tools/build_version.py --version 0.114.0` |

Steam 工坊：

| 条目 | 内容 |
| --- | --- |
| `3851648904` | Meloetta Mod (Beta) 0.114.0，依赖已勾 RitsuLib `3747602295` |
| `3851702298` | Meloetta Mod 0.111.1 public，**依赖勾选仍超时未生效** |
| `3851821591` | 东尼算法兼容 Meloetta Auto-Anthonyology 0.1.3，依赖 RitsuLib + 东尼算法 `3786611028` + Meloetta Beta |
| `3851647561` | 首次上传失败留下的空条目，建议手动删除 |

GitHub：

| 项 | 值 |
| --- | --- |
| 仓库 | `https://github.com/3322karry/sts2MeloettaMod` |
| 分支 | `main`（本地 init 默认是 master，已 `git branch -M main`） |
| 最新提交 | `58b6845 docs: wiki source + reflection 2026-12-06` |
| Tag | `v1.0.00.114.0` |
| Release | `https://github.com/3322karry/sts2MeloettaMod/releases/tag/v1.0.00.114.0`（prerelease），资产 dll 324 KB / json 529 B / pck 381 MB |
| Wiki | **未初始化**：`.wiki.git` 不存在，需网页先建首页，之后跑 `tools/push_wiki.ps1` |

### 10.2 本地 git 与 GitHub API 的关键坑

- 本机 git 凭据分**两条**：`host=github.com` 的能 push 但调 REST API 一律 401；
  `url=https://github.com/3322karry/sts2CalyrexMod.git` 那条的 token 才能建 Release / 上传资产。
  取法：`"url=https://github.com/3322karry/sts2CalyrexMod.git`n`n" | git credential fill`。
- Release 脚本：`tools/create_release.ps1 -Token <pat> -Prerelease`，会建 release 并上传
  `dist/0.114.0` 的 dll/json/pck 三个资产。
- 免费仓库单文件 <100 MB 的告警不适用于 Release 资产；pck 381 MB 可正常上传（约几分钟）。

### 10.3 美术现状（本轮大改）

- **卡面：全部改回程序化几何图案**，不再用 AI 图。
  - 生成器 `tools/build_geometric_art.py --preview`：按卡名 hash 生成 192×192，攻击/技能/能力三套配色，
    中央音符徽记；覆盖 98 个非官方卡（含 Token），13 张官方人物卡保持官方美术。
  - 预览 `build/geometric-preview.png`。
- **能量图标几何化**：`energy_meloetta`（青绿正三角）、`energy_aria`（正三角）、
  `energy_pirouette`（橙色倒三角）、`energy_icon_24`（24px 富文本版），均由同一脚本生成。
- **角色选择背景**：用户提供的官方双形态原画 2560×1200 →
  `assets/images/character/meloetta_select_bg.png/.tres` + `assets/scenes/meloetta_select_bg.tscn`，
  由 `Meloetta.AssetProfile.Ui.CharacterSelectBgPath` 引用；`tools/deploy.py` 已 stage `assets/scenes/*.tscn`。
- **封面**：`tools/build_cover.py` 生成 `assets/images/cover/meloetta_cover.png`（1024×576，双形态 + 标题 + Beta）
  与 `mod_image.png`（512×512，已复制进游戏 mod 目录）。
- **被放弃的 AI 图**：`tools/generate_ai_card_art.py` 仍在（走 image-mcp CLI），
  1024² 原图留在 `raw_sprites/card-ai/`，只作留档；`raw_sprites/card-ai/sources.json` 记录 78 张的来源。
  放弃原因：① 提示词没写角色特征，画面不「美洛耶塔」；② OpenRouter 402 无额度、Comfly 额度耗尽（剩 ฿0.138，单张 ฿0.15）。
  若以后重启 AI 图：给 OpenRouter 充值后 `--provider openrouter --model nano-banana-2.1`；
  **沙箱下不要用 `capture_output=True` 抓 CLI 输出**（管道会阻塞），脚本已改为重定向文件。

### 10.4 东尼算法兼容（独立仓库级项目）

- 路径 `D:\vibeprograms\sts2MeloettaAutoAnthony`，id `MeloettaAutoAnthony`，版本 0.1.3。
- 组件包：profile `meloetta:autoanthony`；**110 条 recipe 覆盖全部 110 个 CardModel**，0 个 manual 占位；
  87 条由源码 `DamageVar/BlockVar/IntVar/PowerCmd` 自动结构化，23 条用专用 opcode 人工拆分
  （其中 8 条为近似实现，清单见该仓库 README）。
- 12 个自定义 opcode：`meloetta_strike/block/draw/consonance/sleep/form/supporter/energy/heal/power/power_bridge/token`。
- **专属能力与衍生牌的文本必须写清效果**（用户明确要求）：`MeloettaComponents.PowerTexts/TokenTexts` 里逐条维护，
  例如「获得王者之证：每次造成伤害时，5% 概率击晕目标。」；新增能力时记得同步中英两处。
- 随机卡接管**跟随东尼算法本体设置**：`ComponentRunSettingsApi`（联机用 `TryResolveMultiplayer` 回退 `Local`），
  `Enabled`/`AddGeneratedCards` 关闭则保持原版卡池，`PreserveOriginalCards` 时与原版卡共存；
  卡池替换打在 `Meloetta.get_CardPool` postfix，开局钩子 `RunManager.RunStarted`，种子取 `RunState.Rng.StringSeed`。
- **组件 API 三条硬约束（踩过）**：
  1. 自定义估值必须返回**正数**；≤0 会抛 `Custom valuation ... returned non-positive value`，
     并让其它角色（观者/蕾冠王）整池生成重试 8 次后回退。负向语义用 `NegativeLinearValuePerUnit` 声明。
  2. 组件身份按结构算，`NumericTextSchema.Family` 会抹掉 Template 里的数字 →
     semanticId/Template **不能带数值后缀**，否则报 `Localization references unknown component`。
  3. `atom.ChineseText` 必须是**渲染后的成品文本**，本地化模板带 `[[amount]]`/`[[turns]]` 占位符，
     两者渲染不一致会报 `does not render its component's base Chinese text`。
- 构建：`dotnet build MeloettaAutoAnthony.csproj -c Release` → `python tools/pack.py` → `install.ps1`。
  验证：启动日志出现 `component package registered (profile=meloetta:autoanthony)` 即注册通过。

### 10.5 本轮实机验证到的 / 没验证到的

已实机（0.114.0）：

- `Meloetta Mod (Beta) v1.0.00.114.0 loaded` + `Applied 147 deferred registration step(s); 0 failed`
- 角色选择背景资源随 pck 加载，无 `res://MeloettaMod` 资源报错
- 适配模组注册成功（上面那行日志）

**未验证**（下一个 agent 优先）：

1. 进入一局美洛耶塔，确认东尼算法随机卡池是否生效（日志 `installed generated pool: seed=…, cards=24`）
2. 几何卡面 / 能量图标 / 角色选择背景的目视效果
3. 一旋击链路在 0.114 下的实战（此前 0.113 有「打出后卡住」，已按 §3.8 修复但未复测）
4. 正式工坊条目依赖勾选（需重试上传）
5. Wiki 推送（需先在 GitHub 网页建首页）

### 10.6 常用命令

```powershell
cd D:\vibeprograms\sts2MeloettaMod
python -X utf8 tools/build_geometric_art.py --preview   # 几何卡面 + 能量图标
python -X utf8 tools/build_cover.py                     # 封面 + 缩略图
python -X utf8 tools/gen_tres.py                        # png -> tres（约 100 个）
python -X utf8 tools/build_version.py --version 0.114.0 # 编译 + 打包到 dist
python -X utf8 tools/verify_package.py                  # 离线一致性检查
Copy-Item dist\0.114.0\MeloettaMod.* '<游戏>\mods\MeloettaMod\' -Force   # 部署（游戏须关闭）

# 工坊上传
cd D:\vibeprograms\ModUploader-win-x64
.\ModUploader.exe upload -w .\sts2MeloettaMod            # Beta 条目 3851648904
.\ModUploader.exe upload -w .\sts2MeloettaAutoAnthony    # 兼容包 3851821591

# GitHub Release（需要能调 API 的 token）
$t = ("url=https://github.com/3322karry/sts2CalyrexMod.git`n`n" | git credential fill | Select-String 'password=') -replace 'password=',''
pwsh -File tools\create_release.ps1 -Token $t -Prerelease
```

### 10.7 第三方问题（不是本模组的 bug）

- `DanmakuSpire` 调用了 0.114 已移除的 `MerchantInventory.get_AllEntries()`，打开商店时抛
  `MissingMethodException` → 商店不弹出（软锁）。处置：禁用或等作者更新。
- `CouchCoop` 调 `NHotkeyManager.RemoveHotkeyPressedBinding` 同样在 0.114 上抛 `MissingMethodException`。
- `MeloettaAutoAnthony` 曾被报「缺少手工卡名拆分：MeloettaAlicia」——那是旧版 0.1.2 之前的适配包问题，
  当前 0.1.3 已修复；若复现，检查 `AutoAnthonyWatcher` 一类的第三方适配器是否持有旧引用。

---

## 11. 2026-12-11 交接：0.111.1 public 的 GitHub 分支与 Release

- 本轮完成 `v1.0.00.111.1`（STS2 v0.111.1 public）的 Steam + GitHub 发布；完整工作区级记录见 `D:\vibeprograms\AGENTS.md`。
- GitHub：分支 `public-0.111` @ `184be36`；tag `v1.0.00.111.1`；Release id `475389447`，三资产 digest：
  dll `1ACA5199…7CA8A`（324,096 B）、pck `C72B8746…1A272`（399,557,724 B）、json `3549DC52…0CA4E`（615 B）。
- 本机仓库：`main`（clean，HEAD 见 `git log -1`）；`public-0.111` 未在本地 checkout。切换：`git fetch origin && git switch public-0.111`。
- public 工坊条目 `3851702298` 的 RitsuLib 依赖勾选上传时超时未生效；`3851647561` 是首次上传失败留下的空条目；Beta 条目 `3851648904` 的分支元数据待收尾（详见根 AGENTS §7）。
- 实机验证范围：加载 + 147 项注册 0 失败 + 角色选择；**战斗内音谐/形态/卡牌逐张未测**，优先补。
- §10 是 0.114 Beta / AutoAnthony 的详细交接；本节是其 public 正式版的补充，两者结合读。
