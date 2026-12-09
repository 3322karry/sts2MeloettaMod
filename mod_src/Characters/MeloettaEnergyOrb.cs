using System.Linq;
using Godot;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace MeloettaMod.Characters;

/// <summary>左下角能量球：保留原版布局与数字，只把球体贴图换成形态能量图标。</summary>
public static class MeloettaEnergyOrb
{
    private const string AriaIcon = "res://MeloettaMod/icons/energy_aria.tres";
    private const string PirouetteIcon = "res://MeloettaMod/icons/energy_pirouette.tres";

    public static void ApplyReady(NEnergyCounter counter)
    {
        var layers = counter.GetNodeOrNull<Control>("%Layers")
                     ?? counter.FindChild("Layers", true, false) as Control;
        if (layers == null)
        {
            Log.Warn("[MeloettaMod] energy counter: Layers node not found");
            return;
        }

        var target = FindOrb(layers);
        if (target == null)
        {
            Log.Warn("[MeloettaMod] energy counter: orb node not found");
            return;
        }

        var icon = LoadIcon(false);
        if (icon == null)
            return;

        ReplaceTexture(target, icon, adjustScale: true);
        target.Name = "MeloettaEnergyOrb";

        foreach (var child in layers.GetChildren())
        {
            if (child is CanvasItem item && item != target)
                item.Visible = false;
        }

        Log.Info("[MeloettaMod] energy counter orb replaced");
    }

    public static void Apply(Creature owner, bool pirouette)
    {
        var counter = FindCounter();
        if (counter == null)
            return;

        var node = counter.FindChild("MeloettaEnergyOrb", true, false);
        var icon = LoadIcon(pirouette);
        if (node == null || icon == null)
            return;

        ReplaceTexture(node, icon, adjustScale: false);
    }

    private static Node? FindOrb(Node layers)
    {
        Node? best = null;
        var bestArea = 0f;

        foreach (var child in layers.GetChildren())
        {
            var candidate = child is Sprite2D or TextureRect ? child : null;
            if (candidate == null)
                continue;

            var texture = GetTexture(candidate);
            if (texture == null)
                continue;

            var size = texture.GetSize();
            var area = size.X * size.Y;
            if (area > bestArea)
            {
                best = candidate;
                bestArea = area;
            }
        }

        return best ?? FindAnyOrb(layers);
    }

    private static Node? FindAnyOrb(Node root)
    {
        foreach (var child in root.GetChildren())
        {
            if (child is Sprite2D or TextureRect && GetTexture(child) != null)
                return child;

            var nested = FindAnyOrb(child);
            if (nested != null)
                return nested;
        }

        return null;
    }

    private static Texture2D? GetTexture(Node node)
    {
        return node switch
        {
            Sprite2D sprite => sprite.Texture,
            TextureRect rect => rect.Texture,
            _ => null,
        };
    }

    private static void ReplaceTexture(Node node, Texture2D icon, bool adjustScale)
    {
        if (node is Sprite2D sprite)
        {
            var oldSize = sprite.Texture?.GetSize() ?? icon.GetSize();
            sprite.Texture = icon;
            var iconSize = icon.GetSize();
            if (adjustScale && iconSize.X > 0 && iconSize.Y > 0)
                sprite.Scale *= new Vector2(oldSize.X / iconSize.X, oldSize.Y / iconSize.Y);
        }
        else if (node is TextureRect rect)
        {
            rect.Texture = icon;
        }
    }

    private static NEnergyCounter? FindCounter()
    {
        var room = NCombatRoom.Instance;
        if (room == null)
            return null;

        return room.Ui.EnergyCounterContainer.GetChildren().OfType<NEnergyCounter>().FirstOrDefault();
    }

    private static Texture2D? LoadIcon(bool pirouette)
    {
        return ResourceLoader.Load<Texture2D>(pirouette ? PirouetteIcon : AriaIcon, null, ResourceLoader.CacheMode.Reuse);
    }
}
