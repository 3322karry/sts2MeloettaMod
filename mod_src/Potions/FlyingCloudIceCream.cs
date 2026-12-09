using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Potions;

public sealed class FlyingCloudIceCream : ModPotionTemplate
{
    public override PotionAssetProfile AssetProfile => new()
    {
        ImagePath = "res://MeloettaMod/icons/potions/flying_cloud_ice_cream.tres",
        OutlinePath = "res://MeloettaMod/icons/potions/flying_cloud_ice_cream_outline.tres",
    };

    public override PotionRarity Rarity => PotionRarity.Common;

    public override PotionUsage Usage => PotionUsage.CombatOnly;

    public override TargetType TargetType => TargetType.Self;

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        PotionModel.AssertValidForTargetedPotion(target);
        await CreatureCmd.Heal(target, 2m, playAnim: false);
        await PlayerCmd.GainEnergy(1m, base.Owner);
    }
}
