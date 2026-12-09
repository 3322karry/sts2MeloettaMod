# 多游戏版本并行构建

同一份源码并行维护多个游戏 API 目标，版本号固定对应：

| 游戏版本 | Mod 显示版本 | manifest `version` | 状态 |
|---|---|---|---|
| `0.107.1`（旧正式） | `v0.9.00.107.1dev` | `0.9.0+107.1.dev` | 本机可构建 |
| `0.111.0`（旧公开版 API） | `v0.9.00.111.0dev` | `0.9.0+111.0.dev` | 需要游戏 DLL + RitsuLib |
| `0.111.1`（公开正式版） | `v1.0.00.111.1` | `1.0.0+111.1` | 已构建（`dist/0.111.1`） |
| `0.113.0`（最新 beta） | `v0.9.00.113.0devbeta` | `0.9.0+113.0.devbeta` | 需要游戏 DLL + RitsuLib |

版本映射写在 `versions.json`；`ModInfo.cs` 通过编译常量 `GAME_111` / `GAME_113` 选择显示版本。

## 目录约定

```
libs/                      # 0.107.1 的 sts2/0Harmony/GodotSharp/SmartFormat + ritsu/
libs/game/0.111.0/         # 0.111.0 的四个 DLL
libs/game/0.111.1/         # 0.111.1（公开正式版）的四个 DLL
libs/game/0.113.0/         # 0.113.0 的四个 DLL
libs/ritsu-0.111.0/        # 对应 0.111.0 游戏 API 的 RitsuLib 发布包
libs/ritsu-0.111.1/        # 对应 0.111.1 的 RitsuLib 发布包（兼容目标 compat/0.111.0）
libs/ritsu-0.113.0/        # 对应 0.113.0 游戏 API 的 RitsuLib 发布包
dist/<游戏版本>/           # 构建产物：MeloettaMod.{dll,pck,json}
```

## 准备新版本

1. 在 Steam 里安装/临时切换到目标版本（正式版 `public`，beta 版对应 branch），把游戏目录里的
   `data_sts2_windows_x86_64/sts2.dll`、`0Harmony.dll`、`GodotSharp.dll`、`SmartFormat.dll`
   复制到 `libs/game/<版本>/`。
2. 下载与目标游戏 API 匹配的 RitsuLib 发布包，解压到 `libs/ritsu-<版本>/`，
   确认里面有 `RitsuLib.References.props` 和 `compat/<版本>/`。
3. 构建：

```powershell
cd D:\vibeprograms\sts2MeloettaMod
python -X utf8 tools/build_version.py --version 0.111.0
python -X utf8 tools/build_version.py --version 0.113.0
# 或一次构建所有已备齐的版本
python -X utf8 tools/build_version.py --all
```

没有备齐 DLL 的目标会打印 `SKIP: missing game DLLs ...`，不会影响其他目标的构建。

## 发布/更新同步规则

- 每次加卡、改机制或发版后，对**所有已备齐的版本**各跑一次 `tools/build_version.py`，
  保证各版本产物的 `pck` 内容一致。
- 发 Steam/网盘时按游戏版本上传对应 `dist/<版本>/` 的三件套；不要混用 DLL。
- `ModInfo.cs` 的 `Version` / `ModName` 与 `versions.json` 的 `display` / `name` 必须成对同步；
  `GAME_111` 分支固定对应 `0.111.1` 正式版（`v1.0.00.111.1`）。
- manifest 的 `version` 使用 SemVer build metadata（`0.9.0+111.0.dev`），`min_game_version` 为精确游戏版本。

## 当前本机状态

- `0.107.1`：已构建成功（`dist/0.107.1`）。
- `0.111.1`（公开正式版）：已构建成功（`dist/0.111.1`）；API 目标 `0.111.0`，
  使用 `libs/game/0.111.1` 与 `libs/ritsu-0.111.1`（RitsuLib 0.6.16，`compat/0.111.0`）。
- `0.111.0` / `0.113.0`：**缺少游戏 DLL 与对应 RitsuLib 包**，构建脚本会跳过；
  需要先按上面步骤准备 `libs/game/<版本>/` 与 `libs/ritsu-<版本>/` 才能产出真实构建。
