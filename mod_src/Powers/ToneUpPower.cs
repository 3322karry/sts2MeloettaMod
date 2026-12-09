using MegaCrit.Sts2.Core.Entities.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Powers;

/// <summary>升调：乐谱宝石战斗开始时选择的走向，每回合 +5 音谐。</summary>
public sealed class ToneUpPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerAssetProfile AssetProfile => new()
    {
        IconPath = "res://MeloettaMod/icons/powers/tone_up.tres",
        BigIconPath = "res://MeloettaMod/icons/powers/tone_up.tres",
    };
}
