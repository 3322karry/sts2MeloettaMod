using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MeloettaMod.Characters;

namespace MeloettaMod.Patching;

/// <summary>把左下角能量球替换成美洛耶塔的形态能量图标（默认按歌声）。</summary>
[HarmonyPatch]
public static class EnergyCounterPatches
{
    [HarmonyPatch(typeof(NEnergyCounter), nameof(NEnergyCounter._Ready))]
    [HarmonyPostfix]
    private static void ReadyPostfix(NEnergyCounter __instance)
    {
        var player = Traverse.Create(__instance).Field("_player").GetValue<Player>();
        if (player?.Character is not Meloetta)
            return;

        MeloettaEnergyOrb.ApplyReady(__instance);
    }

}
