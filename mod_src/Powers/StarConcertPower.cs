using MegaCrit.Sts2.Core.Entities.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Powers;

/// <summary>星空音乐会：切换形态时的效果翻倍。</summary>
public sealed class StarConcertPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerAssetProfile AssetProfile => new()
    {
        IconPath = "res://MeloettaMod/icons/powers/star_concert.tres",
        BigIconPath = "res://MeloettaMod/icons/powers/star_concert.tres",
    };
}
