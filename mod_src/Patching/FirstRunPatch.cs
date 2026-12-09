using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes;
using MeloettaMod.UI;

namespace MeloettaMod.Patching;

/// <summary>首次进入游戏时检查对战工厂依赖并弹窗。</summary>
[HarmonyPatch]
public static class FirstRunPatch
{
    [HarmonyPatch(typeof(NGame), nameof(NGame._Ready))]
    [HarmonyPostfix]
    private static void ReadyPostfix()
    {
        BattleFactoryInstaller.PromptIfNeeded();
    }
}
