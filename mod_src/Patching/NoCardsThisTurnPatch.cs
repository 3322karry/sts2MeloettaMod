using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MeloettaMod.Powers;

namespace MeloettaMod.Patching;

/// <summary>祈愿失败时，本回合所有牌不可打出。</summary>
[HarmonyPatch(typeof(CardModel), "get_IsPlayable")]
public static class NoCardsThisTurnPatch
{
    [HarmonyPostfix]
    private static void Postfix(CardModel __instance, ref bool __result)
    {
        if (!__result)
            return;

        if (__instance.Owner?.Creature.HasPower<NoCardsThisTurnPower>() == true)
            __result = false;
    }
}
