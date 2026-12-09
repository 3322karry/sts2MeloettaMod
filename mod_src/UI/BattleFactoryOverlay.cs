using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes;

namespace MeloettaMod.UI;

/// <summary>对战工厂：调用本地 battle-factory Node 服务的最小战斗界面。</summary>
public static class BattleFactoryOverlay
{
    private const string BaseUrl = "http://127.0.0.1:15530";
    private const string SpriteRoot = "https://play.pokemonshowdown.com/sprites";
    private static readonly System.Net.Http.HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(60) };
    private static readonly Dictionary<string, Texture2D?> SpriteCache = new();
    private static bool _serverStarted;

    public static async Task Run()
    {
        Log.Info("[MeloettaMod] battle-factory overlay open");
        EnsureServer();

        var root = new CanvasLayer { Layer = 100 };
        NGame.Instance?.AddChild(root);

        var rootControl = new Control();
        root.AddChild(rootControl);
        rootControl.SetAnchorsPreset(Control.LayoutPreset.FullRect);

        var background = new ColorRect { Color = new Color(0.03f, 0.04f, 0.06f, 0.96f) };
        rootControl.AddChild(background);
        background.SetAnchorsPreset(Control.LayoutPreset.FullRect);

        var panel = new VBoxContainer();
        rootControl.AddChild(panel);
        panel.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        panel.OffsetLeft = 40;
        panel.OffsetTop = 24;
        panel.OffsetRight = -40;
        panel.OffsetBottom = -24;

        var title = new Label { Text = "对战工厂 · G9 Random Battle" };
        title.AddThemeFontSizeOverride("font_size", 26);
        panel.AddChild(title);

        var status = new Label { Text = "正在初始化对战…", AutowrapMode = TextServer.AutowrapMode.WordSmart };
        status.AddThemeFontSizeOverride("font_size", 18);
        panel.AddChild(status);

        var sprites = new HBoxContainer { SizeFlagsVertical = Control.SizeFlags.ShrinkCenter };
        sprites.AddThemeConstantOverride("separation", 80);
        panel.AddChild(sprites);

        var log = new RichTextLabel { ScrollActive = true, FitContent = false, SizeFlagsVertical = Control.SizeFlags.ExpandFill };
        log.AddThemeFontSizeOverride("normal_font_size", 15);
        panel.AddChild(log);

        var moves = new HFlowContainer();
        panel.AddChild(moves);

        var close = new Button { Text = "离开", Disabled = true };
        close.Pressed += () => root.QueueFree();
        panel.AddChild(close);

        var state = await StartBattle();
        if (state is not { } value)
        {
            status.Text = "无法连接本地对战服务。请在 设置 → 模组设置 → 对战工厂 中安装/修复依赖后重试。";
            close.Disabled = false;
            return;
        }

        Render(value, status, log, moves, close, sprites);
    }

    private static void Render(JsonElement state, Label status, RichTextLabel log, HFlowContainer moves, Button close,
        HBoxContainer sprites)
    {
        foreach (var child in moves.GetChildren())
            child.QueueFree();

        var done = state.TryGetProperty("done", out var doneProp) && doneProp.GetBoolean();
        var winner = state.TryGetProperty("winner", out var winProp) ? winProp.GetString() : null;
        var mine = "—";
        var mineCondition = "";
        if (state.TryGetProperty("myActive", out var activeProp) && activeProp.ValueKind == JsonValueKind.Object)
        {
            mine = activeProp.GetProperty("species").GetString() ?? "—";
            mineCondition = activeProp.GetProperty("condition").GetString() ?? "";
        }

        var foe = state.TryGetProperty("opponent", out var foeProp) && foeProp.ValueKind == JsonValueKind.String
            ? foeProp.GetString() ?? "—"
            : "—";
        var foeCondition = state.TryGetProperty("opponentCondition", out var fcProp) && fcProp.ValueKind == JsonValueKind.String
            ? fcProp.GetString() ?? ""
            : "";
        status.Text = done ? $"对战结束：{winner} 获胜" : $"我方：{mine} {mineCondition}    对手：{foe} {foeCondition}";

        UpdateSprites(sprites, mine, foe);

        if (state.TryGetProperty("log", out var logArray))
        {
            var sb = new StringBuilder();
            foreach (var line in logArray.EnumerateArray())
                sb.AppendLine(line.GetString());
            log.Text = sb.ToString();
            log.ScrollToLine(log.GetLineCount());
        }

        if (!done && state.TryGetProperty("activeMoves", out var moveArray))
        {
            var index = 0;
            foreach (var move in moveArray.EnumerateArray())
            {
                index++;
                var name = move.GetProperty("move").GetString();
                var pp = move.GetProperty("pp").GetInt32();
                var maxpp = move.GetProperty("maxpp").GetInt32();
                var button = new Button { Text = $"{name} ({pp}/{maxpp})" };
                var choice = $"move {index}";
                button.Pressed += async () =>
                {
                    button.Disabled = true;
                    var next = await Choose(choice);
                    if (next != null)
                        Render(next.Value, status, log, moves, close, sprites);
                };
                moves.AddChild(button);
            }
        }

        if (!done && state.TryGetProperty("myTeam", out var teamArray))
        {
            var index = 0;
            foreach (var member in teamArray.EnumerateArray())
            {
                index++;
                var active = member.TryGetProperty("active", out var activeFlag) && activeFlag.GetBoolean();
                var condition = member.TryGetProperty("condition", out var condProp) ? condProp.GetString() : "";
                if (active || string.IsNullOrEmpty(condition) || condition.Contains("fnt"))
                    continue;

                var species = member.GetProperty("species").GetString();
                var button = new Button { Text = $"换 {species}" };
                var choice = $"switch {index}";
                button.Pressed += async () =>
                {
                    button.Disabled = true;
                    var next = await Choose(choice);
                    if (next != null)
                        Render(next.Value, status, log, moves, close, sprites);
                };
                moves.AddChild(button);
            }
        }

        if (!done)
        {
            var forfeit = new Button { Text = "投降" };
            forfeit.Pressed += async () =>
            {
                forfeit.Disabled = true;
                var next = await Choose("forfeit");
                if (next != null)
                    Render(next.Value, status, log, moves, close, sprites);
            };
            moves.AddChild(forfeit);
        }
    }

    private static void UpdateSprites(HBoxContainer sprites, string mine, string foe)
    {
        foreach (var child in sprites.GetChildren())
            child.QueueFree();

        AddSprite(sprites, mine, back: true);
        AddSprite(sprites, foe, back: false);
    }

    private static async void AddSprite(HBoxContainer sprites, string species, bool back)
    {
        var texture = await LoadSprite(species, back);
        if (texture == null || !GodotObject.IsInstanceValid(sprites))
            return;

        var rect = new TextureRect
        {
            Texture = texture,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            CustomMinimumSize = new Vector2(220, 220),
        };
        sprites.AddChild(rect);
    }

    private static async Task<Texture2D?> LoadSprite(string species, bool back)
    {
        var id = new string(species.ToLowerInvariant().Where(char.IsLetterOrDigit).ToArray());
        var key = (back ? "back/" : "front/") + id;
        if (SpriteCache.TryGetValue(key, out var cached))
            return cached;

        try
        {
            var folder = back ? "gen5-back" : "gen5";
            var bytes = await Http.GetByteArrayAsync($"{SpriteRoot}/{folder}/{id}.png");
            var image = new Image();
            if (image.LoadPngFromBuffer(bytes) != Error.Ok)
                return null;

            var texture = ImageTexture.CreateFromImage(image);
            SpriteCache[key] = texture;
            return texture;
        }
        catch
        {
            SpriteCache[key] = null;
            return null;
        }
    }

    private static async Task<JsonElement?> StartBattle()
    {
        try
        {
            var response = await Http.PostAsync($"{BaseUrl}/api/start", new StringContent("{}", Encoding.UTF8, "application/json"));
            return await ReadState(response);
        }
        catch (Exception ex)
        {
            Log.Warn($"[MeloettaMod] battle-factory start failed: {ex.Message}");
            return null;
        }
    }

    private static async Task<JsonElement?> Choose(string choice)
    {
        try
        {
            var json = JsonSerializer.Serialize(new { choice });
            var response = await Http.PostAsync($"{BaseUrl}/api/choose", new StringContent(json, Encoding.UTF8, "application/json"));
            return await ReadState(response);
        }
        catch (Exception ex)
        {
            Log.Warn($"[MeloettaMod] battle-factory choose failed: {ex.Message}");
            return null;
        }
    }

    private static async Task<JsonElement?> ReadState(HttpResponseMessage response)
    {
        var text = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(text);
        if (!doc.RootElement.TryGetProperty("state", out var state))
            return null;
        return state.Clone();
    }

    private static void EnsureServer()
    {
        if (_serverStarted)
            return;

        _serverStarted = true;
        try
        {
            var info = new ProcessStartInfo
            {
                FileName = "node",
                Arguments = "foul-bridge.mjs",
                WorkingDirectory = BattleFactoryInstaller.InstallRoot,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            Process.Start(info);
            Log.Info("[MeloettaMod] battle-factory server start requested");
        }
        catch (Exception ex)
        {
            Log.Warn($"[MeloettaMod] battle-factory server start failed: {ex.Message}");
        }
    }
}
