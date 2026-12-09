using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes;

namespace MeloettaMod.UI;

/// <summary>对战工厂依赖安装向导：首次启动弹窗 + 设置页按钮 + GitHub 镜像下载。</summary>
public static class BattleFactoryInstaller
{
    public static string InstallRoot => Path.Combine(
        System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData),
        "MeloettaMod", "battle-factory");

    public static string SetupScript => Path.Combine(InstallRoot, "setup.ps1");
    public static string MarkerFile => Path.Combine(InstallRoot, "installed.json");

    // 改成实际发布仓库；路径需与仓库内 battle-factory/setup.ps1 一致。
    private const string RepoRawPath = "https://raw.githubusercontent.com/LampyStar/MeloettaMod/main/battle-factory/setup.ps1";
    private static readonly string[] MirrorPrefixes =
    [
        "https://ghfast.top/",
        "https://gh-proxy.com/",
        "https://mirror.ghproxy.com/",
        "",
    ];

    private static readonly System.Net.Http.HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(30) };
    private static bool _prompted;

    public static bool IsInstalled => File.Exists(MarkerFile) && File.Exists(SetupScript);

    public static void PromptIfNeeded()
    {
        if (_prompted || IsInstalled)
            return;

        _prompted = true;
        ShowPrompt();
    }

    public static void ShowPrompt()
    {
        var game = NGame.Instance;
        if (game == null)
            return;

        var dialog = new ConfirmationDialog
        {
            Title = "对战工厂 · 依赖安装",
            DialogText = "对战工厂需要本地 Foul Play 对战环境（Python + Showdown，约 1GB）。\n\n" +
                         "是否现在从 GitHub（自动选择可用镜像）下载安装脚本并运行安装向导？\n" +
                         "安装期间请不要关闭游戏。也可以稍后在 设置 → 模组设置 中重新打开。",
            OkButtonText = "安装依赖",
            CancelButtonText = "稍后",
        };
        game.AddChild(dialog);
        dialog.Confirmed += () =>
        {
            dialog.QueueFree();
            _ = StartInstall();
        };
        dialog.Canceled += () => dialog.QueueFree();
        dialog.PopupCentered(new Vector2I(620, 280));
    }

    private static async Task StartInstall()
    {
        var game = NGame.Instance;
        var progress = new AcceptDialog
        {
            Title = "对战工厂 · 正在安装",
            DialogText = "正在准备安装脚本…",
            OkButtonText = "关闭",
        };
        game?.AddChild(progress);
        progress.PopupCentered(new Vector2I(620, 240));

        try
        {
            if (!File.Exists(SetupScript))
            {
                var ok = await DownloadSetup();
                if (!ok)
                {
                    progress.DialogText = "下载安装脚本失败。请检查网络，或手动运行：\n" + SetupScript;
                    return;
                }
            }

            progress.DialogText = "安装脚本已就绪，正在启动安装向导…\n完成后请重启游戏。";
            var info = new ProcessStartInfo
            {
                FileName = "pwsh",
                Arguments = $"-NoProfile -ExecutionPolicy Bypass -File \"{SetupScript}\"",
                WorkingDirectory = InstallRoot,
                UseShellExecute = true,
            };
            Process.Start(info);
            progress.DialogText = "安装向导已在新窗口启动。\n安装完成后重启游戏即可进入对战工厂。";
            Log.Info("[MeloettaMod] battle-factory installer launched");
        }
        catch (Exception ex)
        {
            progress.DialogText = "安装启动失败：" + ex.Message;
            Log.Warn($"[MeloettaMod] battle-factory installer failed: {ex.Message}");
        }
    }

    private static async Task<bool> DownloadSetup()
    {
        Directory.CreateDirectory(InstallRoot);
        foreach (var prefix in MirrorPrefixes)
        {
            var url = prefix + RepoRawPath;
            try
            {
                var text = await Http.GetStringAsync(url);
                if (string.IsNullOrWhiteSpace(text) || !text.Contains("Battle Factory"))
                    continue;

                await File.WriteAllTextAsync(SetupScript, text);
                Log.Info($"[MeloettaMod] setup.ps1 downloaded from {url}");
                return true;
            }
            catch (Exception ex)
            {
                Log.Warn($"[MeloettaMod] setup.ps1 mirror failed ({url}): {ex.Message}");
            }
        }

        try
        {
            var embedded = Godot.FileAccess.GetFileAsString("res://MeloettaMod/battle-factory/setup.ps1");
            if (!string.IsNullOrWhiteSpace(embedded))
            {
                await File.WriteAllTextAsync(SetupScript, embedded);
                Log.Info("[MeloettaMod] setup.ps1 extracted from mod pck");
                return true;
            }
        }
        catch (Exception ex)
        {
            Log.Warn($"[MeloettaMod] embedded setup.ps1 failed: {ex.Message}");
        }

        return false;
    }

    public static void OpenInstallFolder()
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = InstallRoot,
                UseShellExecute = true,
            });
        }
        catch (Exception ex)
        {
            Log.Warn($"[MeloettaMod] open install folder failed: {ex.Message}");
        }
    }
}
