using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MeloettaMod.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Relics;

public sealed class SleepHat : ModRelicTemplate
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override RelicAssetProfile AssetProfile => new(
        "res://MeloettaMod/icons/relics/sleep_hat.tres",
        "res://MeloettaMod/icons/relics/sleep_hat_outline.tres",
        "res://MeloettaMod/icons/relics/sleep_hat.tres");

    public override decimal ModifyPowerAmountGivenAdditive(PowerModel power, Creature giver, decimal amount,
        Creature? target, CardModel? cardSource)
    {
        if (giver == base.Owner?.Creature && power is SleepPower or MaxSleepTurnsPower)
            return 1m;

        return 0m;
    }
}
