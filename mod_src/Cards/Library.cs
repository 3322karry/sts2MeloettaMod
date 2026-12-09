using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MeloettaMod.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>图书馆：每回合开始时将一张「阅览」加入手牌；升级后是「阅览+」。</summary>
public sealed class Library : ModCardTemplate
{
    public Library()
        : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/library.tres",
    };

    protected override IEnumerable<IHoverTip> AdditionalHoverTips
    {
        get
        {
            yield return HoverTipFactory.FromCard<Read>();
            yield return HoverTipFactory.FromPower<LibraryPower>();
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner?.Creature is not { } owner)
            return;

        await PowerCmd.Apply<LibraryPower>(choiceContext, owner, base.IsUpgraded ? 2m : 1m, owner, this);
    }

    protected override void OnUpgrade()
    {
        // LibraryPower amount 2 makes the generated Read upgraded.
    }
}
