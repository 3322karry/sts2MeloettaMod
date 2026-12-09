using System.Collections.Generic;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MeloettaMod.Cards;
using MeloettaMod.Relics;

namespace MeloettaMod.Patching;

/// <summary>
/// 让欧洛巴斯（Orobas）识别美洛耶塔的初始内容：
/// - Touch of Orobas：乐谱宝石 → 全谱宝石
/// - Archaic Tooth：古代之歌 → 永恒之歌
/// </summary>
[HarmonyPatch]
public static class StarterRefinementPatch
{
    [HarmonyPatch(typeof(TouchOfOrobas), "get_RefinementUpgrades")]
    [HarmonyPostfix]
    private static void RefinementUpgradesPostfix(ref Dictionary<ModelId, RelicModel> __result)
    {
        __result[ModelDb.Relic<ScoreGem>().Id] = ModelDb.Relic<FullScoreGem>();
    }

    [HarmonyPatch(typeof(ArchaicTooth), "get_TranscendenceUpgrades")]
    [HarmonyPostfix]
    private static void TranscendenceUpgradesPostfix(ref Dictionary<ModelId, CardModel> __result)
    {
        __result[ModelDb.Card<RelicSong>().Id] = ModelDb.Card<EternalSong>();
    }
}
