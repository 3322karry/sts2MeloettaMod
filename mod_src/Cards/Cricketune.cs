using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MeloettaMod.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>音箱蟀侠：随机增加或减少「当前手牌数 × 5」的音谐。</summary>
public sealed class Cricketune : ModCardTemplate
{
    public Cricketune() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/cricketune.tres",
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner?.Creature is not { } owner)
            return;

        var handCount = PileType.Hand.GetPile(base.Owner).Cards.Count;
        if (handCount <= 0)
            return;

        var amount = 5 * handCount;
        var up = owner.CombatState!.RunState.Rng.CombatCardSelection.NextBool();
        await Consonance.Change(choiceContext, owner, up ? amount : -amount, this);
    }

    protected override void OnUpgrade()
    {
        base.EnergyCost.UpgradeBy(-1);
    }
}
