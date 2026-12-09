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

/// <summary>噩梦：回合结束时睡眠中的敌人失去最大生命的一部分。</summary>
public sealed class Nightmare : ModCardTemplate
{
    public Nightmare() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/nightmare.tres",
    };

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get { yield return new IntVar("Divisor", 6m); }
    }

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new[] { HoverTipFactory.FromPower<NightmarePower>() };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner?.Creature is not { } owner)
            return;

        await PowerCmd.Apply<NightmarePower>(choiceContext, owner, base.DynamicVars["Divisor"].BaseValue, owner, this);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["Divisor"].UpgradeValueBy(-2m);
    }
}
