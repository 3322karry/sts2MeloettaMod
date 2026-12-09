using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MeloettaMod.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>星空音乐会：切换形态时的效果翻倍；虚无。</summary>
public sealed class StarConcert : ModCardTemplate
{
    public StarConcert() : base(3, CardType.Power, CardRarity.Ancient, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/star_concert.tres",
    };

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        IsUpgraded ? Array.Empty<CardKeyword>() : new[] { CardKeyword.Ethereal };

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        new[] { HoverTipFactory.FromPower<StarConcertPower>() };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner?.Creature is not { } owner)
            return;

        await PowerCmd.Apply<StarConcertPower>(choiceContext, owner, 1m, owner, this);
    }
}
