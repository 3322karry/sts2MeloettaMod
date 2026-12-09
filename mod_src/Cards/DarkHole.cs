using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MeloettaMod.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>黑暗洞：每打出一张牌，有几率使目标睡眠。</summary>
public sealed class DarkHole : ModCardTemplate
{
    public DarkHole() : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/dark_hole.tres",
    };

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get { yield return new IntVar("Chance", 8m); }
    }

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new[] { HoverTipFactory.FromPower<DarkHolePower>() };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner?.Creature is not { } owner)
            return;

        await PowerCmd.Apply<DarkHolePower>(choiceContext, owner, base.DynamicVars["Chance"].BaseValue, owner, this);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["Chance"].UpgradeValueBy(2m);
    }
}
