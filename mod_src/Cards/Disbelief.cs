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

public sealed class Disbelief : ModCardTemplate
{
    public Disbelief() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.AnyAlly) { }

    public override CardPoolModel Pool => ModelDb.CardPool<CardPools.MeloettaCardPool>();

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/disbelief.tres",
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target?.Player is not { } ally || base.Owner?.Creature is not { } owner)
            return;

        var hand = PileType.Hand.GetPile(base.Owner).Cards.ToList();
        if (hand.Count == 0)
            return;

        var selected = await CardSelectCmd.FromHand(
            choiceContext,
            base.Owner,
            new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 1),
            null,
            this);

        if (selected.FirstOrDefault() is not { } card)
            return;

        await CardCmd.Exhaust(choiceContext, card);

        var canonical = ModelDb.GetById<CardModel>(card.Id);
        if (canonical == null)
            return;

        var copy = base.CombatState.CreateCard(canonical, ally);
        copy.EnergyCost.UpgradeBy(-copy.EnergyCost.GetWithModifiers(CostModifiers.All));
        copy.AddKeyword(CardKeyword.Exhaust);
        copy.AddKeyword(CardKeyword.Ethereal);
        await CardPileCmd.AddGeneratedCardsToCombat(new[] { copy }, PileType.Hand, ally);
    }

    protected override void OnUpgrade()
    {
        base.EnergyCost.UpgradeBy(-1);
    }
}
