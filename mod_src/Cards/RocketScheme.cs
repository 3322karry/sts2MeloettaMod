using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>火箭队的计谋：将土地云、雷电云、龙卷云加入手牌；支援者、消耗。</summary>
public sealed class RocketScheme : SupporterCardTemplate
{
    public RocketScheme() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/rocket_scheme.tres",
    };

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Exhaust };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner == null || base.CombatState == null)
            return;

        var cards = new List<CardModel>
        {
            base.CombatState.CreateCard<Landorus>(base.Owner),
            base.CombatState.CreateCard<Thundurus>(base.Owner),
            base.CombatState.CreateCard<Tornadus>(base.Owner),
        };
        if (IsUpgraded)
        {
            foreach (var card in cards)
            {
                card.UpgradeInternal();
                card.FinalizeUpgradeInternal();
            }
        }

        await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Hand, base.Owner);
    }
}
