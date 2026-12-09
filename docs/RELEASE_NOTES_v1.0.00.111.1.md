# Meloetta Mod v1.0.00.111.1 — Slay the Spire 2 v0.111.1（Steam public 正式分支）

首个 **public 正式版**构建，对应游戏 **v0.111.1**（Steam public build 26655341）。

## 内容 / Content

- 角色「美洛耶塔」：音谐刻度驱动的歌声（Aria）/ 舞步（Pirouette）双形态
  - 音谐 0–15 歌声，16–30 舞步，每 30 点循环；形态切换时结算力量/格挡/能量
  - 初始遗物乐谱宝石：战斗开始选择升调（+5/回合）或降调（-5/回合）
- 108 张卡牌（含 Token）、7 件遗物、2 瓶药水、3 个事件
- 角色选择背景、卡图、能量图标、卡框材质
- 前置：`STS2-RitsuLib` 0.6.16（`compat/0.111.0`）

## 本版改动 / Changes

- 新增 `0.111.1` 构建目标：`versions.json` / `tools/build_version.py` 支持 `api` 与 manifest 文案覆盖
- 0.111 API 适配：`AttackCommand.FromCard(card, CardPlay?)`、6 参伤害钩子、`CreatureCmd.LoseBlock` 4 参；
  `AfterDeath` 保持旧 4 参签名
- 修复 SDK 候选程序集误选 `compat/0.107.1` 的构建问题
  （`AssemblySearchPath_UseCandidateAssemblyFiles=false`）
- `ModInfo` 正式版显示 `v1.0.00.111.1` / `0.111.1`

## 实机验证 / Verification

- 0.111.1 客户端加载：`Meloetta Mod v1.0.00.111.1 loaded`
- `[ContentPack] Applied 147 deferred registration step(s); 0 failed`
- 角色选择面板：美洛耶塔 / HP 66 / 金币 149 / 乐谱宝石
- **未覆盖**：战斗内音谐 / 形态 / 卡牌逐张回归；长局、事件、Boss、联机、读档未测

## 安装 / Install

将 `MeloettaMod.dll`、`MeloettaMod.pck`、`MeloettaMod.json` 放入
`<游戏目录>/mods/MeloettaMod/`，并安装 RitsuLib。
要求游戏 Steam **public 分支 v0.111.1**。

## SHA256

| 文件 | SHA256 |
|---|---|
| `MeloettaMod.dll` | `1ACA51991D46989A27047AED6C36474968976ECDE46A4C362EC9088F64B7CA8A` |
| `MeloettaMod.pck` | `C72B87466154017E8D2EFA0CB747B87D182B7C1F176B61F28CAF954E8671A272` |
| `MeloettaMod.json` | `3549DC52BEF2CEF98E6999F1666D06F38A441D968152F72791C41B83A130CA4E` |

## 相关链接 / Links

- Steam 工坊正式条目：https://steamcommunity.com/sharedfiles/filedetails/?id=3851702298
- 多版本构建说明：`VERSIONS.md`
- 项目记忆：`AGENTS.md`
