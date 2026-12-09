using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Powers;

/// <summary>蘑菇孢子：施加的睡眠层数翻倍。</summary>
public sealed class MushroomSporePower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerAssetProfile AssetProfile => new()
    {
        IconPath = "res://MeloettaMod/icons/powers/mushroom_spore.tres",
        BigIconPath = "res://MeloettaMod/icons/powers/mushroom_spore.tres",
    };

    public override decimal ModifyPowerAmountGivenMultiplicative(PowerModel power, Creature giver, decimal amount, Creature? target, CardModel? cardSource)
    {
        if (giver == base.Owner && power is SleepPower or MaxSleepTurnsPower)
            return 2m;

        return 1m;
    }
}
