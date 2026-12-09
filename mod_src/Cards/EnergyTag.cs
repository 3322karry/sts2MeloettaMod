using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>能量签：将 2 张随机基本能量加入抽牌堆；虚无、消耗。升级后给升级版。</summary>
public sealed class EnergyTag : ModCardTemplate
{
    public EnergyTag() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/energy_tag.tres",
    };

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        new[] { CardKeyword.Ethereal, CardKeyword.Exhaust };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner == null)
            return;

        var rng = base.Owner.RunState.Rng.CombatCardSelection;
        var cards = new List<CardModel>();
        for (var i = 0; i < 2; i++)
        {
            CardModel card = rng.NextInt(3) switch
            {
                0 => base.CombatState!.CreateCard<BasicColorlessEnergy>(base.Owner),
                1 => base.CombatState!.CreateCard<BasicSuperEnergy>(base.Owner),
                _ => base.CombatState!.CreateCard<BasicFightingEnergy>(base.Owner),
            };
            if (IsUpgraded)
            {
                card.UpgradeInternal();
                card.FinalizeUpgradeInternal();
            }

            cards.Add(card);
        }

        await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Draw, base.Owner);
    }
}
