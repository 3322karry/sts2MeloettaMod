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

public sealed class PumpUp : ModCardTemplate
{
    public PumpUp() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }

    public override CardPoolModel Pool => ModelDb.CardPool<CardPools.MeloettaCardPool>();

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/pump_up.tres",
    };

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        IsUpgraded ? new CardKeyword[0] : new[] { CardKeyword.Ethereal };

    protected override IEnumerable<IHoverTip> AdditionalHoverTips
    {
        get { yield return HoverTipFactory.FromPower<FormSyncPower>(); }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner?.Creature is not { } owner)
            return;

        await PowerCmd.Apply<FormSyncPower>(choiceContext, owner, 1m, owner, this);
    }
}
