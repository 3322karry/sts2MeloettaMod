using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MeloettaMod.Powers;

namespace MeloettaMod.Patching;

/// <summary>
/// 睡眠中的敌人：把 <c>NextMove</c> 替换成不做任何事的睡眠行动，
/// 意图（UI / 执行 / IsStunned 判定）都会显示为睡觉；醒来后自动恢复原本的下一步。
/// </summary>
[HarmonyPatch]
public static class SleepIntentPatch
{
    [HarmonyPatch(typeof(MonsterModel), "get_NextMove")]
    [HarmonyPostfix]
    private static void NextMovePostfix(MonsterModel __instance, ref MoveState __result)
    {
        if (__instance.Creature != null && __instance.Creature.HasPower<SleepPower>())
            __result = SleepPower.SleepMove;
    }
}
