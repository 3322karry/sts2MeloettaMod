using MegaCrit.Sts2.Core.Entities.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Powers;

/// <summary>最大睡眠回合：每回合结束减 1，归零时必定醒来。</summary>
public sealed class MaxSleepTurnsPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Debuff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerAssetProfile AssetProfile => new()
    {
        IconPath = "res://MeloettaMod/icons/powers/max_sleep_turns.tres",
        BigIconPath = "res://MeloettaMod/icons/powers/max_sleep_turns.tres",
    };
}
