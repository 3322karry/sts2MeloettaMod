using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MeloettaMod.Mechanics;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Powers;

/// <summary>天恩：所有「追加」效果的概率乘以层数（2 = 翻倍，3 = 三倍）。不可叠加。</summary>
public sealed class SereneGracePower : ModPowerTemplate, IAdditionalEffectChanceModifier
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerAssetProfile AssetProfile => new()
    {
        IconPath = "res://MeloettaMod/icons/powers/serene_grace.tres",
        BigIconPath = "res://MeloettaMod/icons/powers/serene_grace.tres",
    };

    public decimal ModifyAdditionalEffectChance(decimal chance, Creature owner)
    {
        if (owner != base.Owner)
            return chance;

        return chance * base.Amount;
    }
}
