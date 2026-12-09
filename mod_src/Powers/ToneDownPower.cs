using MegaCrit.Sts2.Core.Entities.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Powers;

/// <summary>降调：乐谱宝石战斗开始时选择的走向，每回合 -5 音谐（最低 0）。</summary>
public sealed class ToneDownPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerAssetProfile AssetProfile => new()
    {
        IconPath = "res://MeloettaMod/icons/powers/tone_down.tres",
        BigIconPath = "res://MeloettaMod/icons/powers/tone_down.tres",
    };
}
