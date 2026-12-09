using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MeloettaMod.CardPools;
using MeloettaMod.Powers;

namespace MeloettaMod.Patching;

/// <summary>能量图标随形态切换：歌声青色正三角、舞步橙色倒三角。</summary>
[HarmonyPatch]
public static class EnergyIconPatches
{
    private const string AriaIcon = "res://MeloettaMod/icons/energy_aria.tres";
    private const string PirouetteIcon = "res://MeloettaMod/icons/energy_pirouette.tres";

    [HarmonyPatch(typeof(CardModel), nameof(CardModel.EnergyIcon), MethodType.Getter)]
    [HarmonyPostfix]
    private static void EnergyIconPostfix(CardModel __instance, ref Texture2D __result)
    {
        if (!__instance.IsMutable)
            return;

        if (__instance.Pool is not MeloettaCardPool)
            return;

        var pirouette = __instance.Owner?.Creature.HasPower<PirouetteForm>() == true;
        var texture = ResourceLoader.Load<Texture2D>(pirouette ? PirouetteIcon : AriaIcon, null, ResourceLoader.CacheMode.Reuse);
        if (texture != null)
            __result = texture;
    }
}
