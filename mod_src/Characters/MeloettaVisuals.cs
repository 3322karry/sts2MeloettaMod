using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace MeloettaMod.Characters;

/// <summary>
/// 双形态战斗精灵：只有 Aria / Pirouette 两张图，形态切换时替换视觉节点里的 Sprite2D 贴图。
/// 两张图同为 220×220 且脚底对齐，所以不需要改节点缩放 / 位置 / 碰撞框。
/// </summary>
public static class MeloettaVisuals
{
    public const string AriaPath = "res://MeloettaMod/images/character/meloetta_aria.tres";
    public const string PirouettePath = "res://MeloettaMod/images/character/meloetta_pirouette.tres";

    public static Texture2D? Load(bool pirouette)
    {
        return ResourceLoader.Load<Texture2D>(pirouette ? PirouettePath : AriaPath, null, ResourceLoader.CacheMode.Reuse);
    }

    public static void Apply(Creature creature, bool pirouette)
    {
        var texture = Load(pirouette);
        if (texture == null)
            return;

        var creatureNode = creature.GetCreatureNode();
        if (creatureNode == null)
            return;

        var visuals = Traverse.Create(creatureNode).Property("Visuals").GetValue<NCreatureVisuals>();
        var sprite = FindSprite(visuals);
        if (sprite == null)
            return;

        if (sprite.Texture == texture)
            return;

        sprite.Texture = texture;
        var formName = pirouette ? "Pirouette" : "Aria";
        Log.Info($"[MeloettaMod] visuals -> {formName} {texture.GetWidth()}x{texture.GetHeight()}");
    }

    private static Sprite2D? FindSprite(Node? node)
    {
        if (node == null)
            return null;
        if (node is Sprite2D sprite)
            return sprite;

        foreach (var child in node.GetChildren())
        {
            if (FindSprite(child) is { } found)
                return found;
        }

        return null;
    }
}

