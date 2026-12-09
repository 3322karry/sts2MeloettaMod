using Godot;
using MegaCrit.Sts2.Core.Entities.Creatures;

namespace MeloettaMod.Characters;

/// <summary>形态切换时在角色身上播放能量图标扩散动画（青绿正三角 / 橙色倒三角）。</summary>
public static class MeloettaFormVfx
{
    private const string AriaIcon = "res://MeloettaMod/icons/energy_aria.tres";
    private const string PirouetteIcon = "res://MeloettaMod/icons/energy_pirouette.tres";

    public static void Play(Creature owner, bool pirouette)
    {
        var creatureNode = owner.GetCreatureNode();
        if (creatureNode == null)
            return;

        var texture = ResourceLoader.Load<Texture2D>(pirouette ? PirouetteIcon : AriaIcon, null, ResourceLoader.CacheMode.Reuse);
        if (texture == null)
            return;

        var color = pirouette ? new Color("FF9A4D") : new Color("7ED7C7");
        var root = new Node2D { Position = new Vector2(0, -55), ZIndex = 60 };
        creatureNode.AddChild(root);

        for (var i = 0; i < 8; i++)
        {
            var sprite = new Sprite2D
            {
                Texture = texture,
                Scale = new Vector2(0.16f, 0.16f),
                Modulate = color,
            };
            root.AddChild(sprite);

            var angle = i * Mathf.Pi * 2f / 8f;
            var target = new Vector2(Mathf.Cos(angle) * 70f, Mathf.Sin(angle) * 46f - 8f);
            var tween = root.CreateTween();
            tween.SetParallel();
            tween.TweenProperty(sprite, "position", target, 0.45f).SetEase(Tween.EaseType.Out);
            tween.TweenProperty(sprite, "modulate:a", 0f, 0.45f);
            tween.TweenProperty(sprite, "scale", new Vector2(0.04f, 0.04f), 0.45f);
        }

        var center = new Sprite2D
        {
            Texture = texture,
            Scale = new Vector2(0.22f, 0.22f),
            Modulate = color,
        };
        root.AddChild(center);
        var centerTween = root.CreateTween();
        centerTween.SetParallel();
        centerTween.TweenProperty(center, "scale", new Vector2(1.5f, 1.5f), 0.35f).SetEase(Tween.EaseType.Out);
        centerTween.TweenProperty(center, "modulate:a", 0f, 0.35f);

        var timer = root.GetTree().CreateTimer(0.65);
        timer.Timeout += () =>
        {
            if (GodotObject.IsInstanceValid(root))
                root.QueueFree();
        };
    }
}
