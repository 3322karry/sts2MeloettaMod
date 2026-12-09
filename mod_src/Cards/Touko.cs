using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>斗子：从抽牌堆选一张攻击牌加入手牌，并给予重放 1；支援者。升级选 2 张。</summary>
public sealed class Touko : SupporterCardTemplate
{
    public Touko() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/touko.tres",
    };

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get { yield return new IntVar("Count", IsUpgraded ? 2m : 1m); }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner?.Creature is not { } owner)
            return;

        var drawPile = PileType.Draw.GetPile(base.Owner);
        if (!drawPile.Cards.Any(c => c.Type == CardType.Attack))
            return;

        var count = (int)base.DynamicVars["Count"].BaseValue;
        var picked = await CardSelectCmd.FromCombatPile(choiceContext, drawPile, base.Owner,
            new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, count),
            c => c.Type == CardType.Attack);

        foreach (var card in picked)
        {
            await CardPileCmd.Add(card, PileType.Hand, CardPilePosition.Bottom);
            card.BaseReplayCount += 1;
        }
    }
}
