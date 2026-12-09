using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>魂舞烈音爆：失去 10 生命，获得 5 能量，抽满手牌；消耗。</summary>
public sealed class MeloettaSoulBlast : ModCardTemplate
{
    public MeloettaSoulBlast() : base(0, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    public override CardPoolModel Pool => ModelDb.CardPool<ColorlessCardPool>();

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/soul_blast.tres",
    };

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new IntVar("HpCost", 10m);
            yield return new IntVar("Energy", 5m);
        }
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Exhaust };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner?.Creature is not { } owner)
            return;

        await CreatureCmd.Damage(choiceContext, owner, base.DynamicVars["HpCost"].BaseValue,
#if GAME_113 || GAME_111
            ValueProp.Unblockable | ValueProp.Unpowered, null, cardPlay);
#else
            ValueProp.Unblockable | ValueProp.Unpowered, null, this);
#endif
        await PlayerCmd.GainEnergy(base.DynamicVars["Energy"].BaseValue, base.Owner);

        var missing = CardPile.MaxCardsInHand - PileType.Hand.GetPile(base.Owner).Cards.Count;
        if (missing > 0)
            await CardPileCmd.Draw(choiceContext, missing, base.Owner);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["HpCost"].UpgradeValueBy(-2m);
    }
}

