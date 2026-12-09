using System.Collections.Generic;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MeloettaMod.CardPools;
using MeloettaMod.Powers;

namespace MeloettaMod.Patching;

/// <summary>
/// 卡框颜色随形态切换：歌声（青绿）/ 舞步（橙红）。
/// FrameMaterial getter 按当前形态返回不同 ShaderMaterial，并在形态切换后刷新手牌。
/// </summary>
[HarmonyPatch]
public static class CardFramePatches
{
    private const string AriaFrame = "res://materials/cards/frames/card_frame_meloetta_aria_mat.tres";
    private const string PirouetteFrame = "res://materials/cards/frames/card_frame_meloetta_pirouette_mat.tres";
    private static readonly HashSet<string> LoggedFrames = new();

    private static Material? LoadFrame(bool pirouette)
    {
        return ResourceLoader.Load<Material>(
            pirouette ? PirouetteFrame : AriaFrame, null, ResourceLoader.CacheMode.Reuse);
    }

    [HarmonyPatch(typeof(CardModel), nameof(CardModel.FrameMaterial), MethodType.Getter)]
    [HarmonyPostfix]
    private static void FrameMaterialPostfix(CardModel __instance, ref Material __result)
    {
        if (!__instance.IsMutable)
            return;

        if (__instance.Pool is not MeloettaCardPool)
            return;

        var pirouette = __instance.Owner?.Creature.HasPower<PirouetteForm>() == true;
        var material = LoadFrame(pirouette);
        if (material != null)
        {
            __result = material;
            var tag = pirouette ? PirouetteFrame : AriaFrame;
            if (LoggedFrames.Add(tag))
                Log.Info($"[MeloettaMod] card frame -> {tag}");
        }
    }

    [HarmonyPatch(typeof(NCard), nameof(NCard.UpdateVisuals))]
    [HarmonyPostfix]
    private static void UpdateVisualsPostfix(NCard __instance)
    {
        var model = __instance.Model;
        if (model?.Pool is not MeloettaCardPool)
            return;

        var frame = Traverse.Create(__instance).Field("_frame").GetValue<TextureRect>();
        if (frame != null)
            frame.Material = model.FrameMaterial;
    }

    /// <summary>形态切换后刷新手牌卡框（手牌外的卡在进入手牌时会走 UpdateVisuals）。</summary>
    public static void RefreshHandFrames()
    {
        var room = NCombatRoom.Instance;
        if (room == null)
            return;

        foreach (var card in EnumerateCards(room.Ui.Hand))
            card.UpdateVisuals(PileType.Hand, CardPreviewMode.Normal);
    }

    private static IEnumerable<NCard> EnumerateCards(Node root)
    {
        foreach (var child in root.GetChildren())
        {
            if (child is NCard card)
                yield return card;

            foreach (var nested in EnumerateCards(child))
                yield return nested;
        }
    }
}

