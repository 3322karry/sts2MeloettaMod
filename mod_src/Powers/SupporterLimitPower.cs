using MegaCrit.Sts2.Core.Entities.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Powers;

/// <summary>支援者协会：解除每回合一张支援者的限制。</summary>
public sealed class SupporterLimitPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerAssetProfile AssetProfile => new()
    {
        IconPath = "res://MeloettaMod/icons/powers/supporter_limit.tres",
        BigIconPath = "res://MeloettaMod/icons/powers/supporter_limit.tres",
    };
}
