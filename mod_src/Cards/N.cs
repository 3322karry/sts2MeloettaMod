using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>鸣依：从抽牌堆选一张技能和一张能力加入手牌，并给予保留；支援者。</summary>
public sealed class N : SupporterCardTemplate
{
    public N() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/n.tres",
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner?.Creature is not { } owner)
            return;

        var drawPile = PileType.Draw.GetPile(base.Owner);
        var skills = drawPile.Cards.Where(c => c.Type == CardType.Skill).ToList();
        var powers = drawPile.Cards.Where(c => c.Type == CardType.Power).ToList();

        if (skills.Count > 0)
        {
            var picked = await CardSelectCmd.FromCombatPile(choiceContext, drawPile, base.Owner,
                new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, 1), c => c.Type == CardType.Skill);
            foreach (var card in picked)
            {
                await CardPileCmd.Add(card, PileType.Hand, CardPilePosition.Bottom);
                card.AddKeyword(CardKeyword.Retain);
            }
        }

        if (powers.Count > 0)
        {
            var picked = await CardSelectCmd.FromCombatPile(choiceContext, drawPile, base.Owner,
                new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, 1), c => c.Type == CardType.Power);
            foreach (var card in picked)
            {
                await CardPileCmd.Add(card, PileType.Hand, CardPilePosition.Bottom);
                card.AddKeyword(CardKeyword.Retain);
            }
        }
    }

    protected override void OnUpgrade()
    {
        base.EnergyCost.UpgradeBy(-1);
    }
}
