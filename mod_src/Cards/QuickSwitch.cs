using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MeloettaMod.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>快速切换：固有、虚无、消耗；+15 音谐。升级去掉虚无并保留。</summary>
public sealed class QuickSwitch : ModCardTemplate
{
    public QuickSwitch() : base(0, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/quick_switch.tres",
    };

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get { yield return new IntVar("Consonance", 15m); }
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        IsUpgraded ? new[] { CardKeyword.Innate, CardKeyword.Retain, CardKeyword.Exhaust }
                   : new[] { CardKeyword.Innate, CardKeyword.Ethereal, CardKeyword.Exhaust };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner?.Creature is not { } owner)
            return;

        await Consonance.Change(choiceContext, owner, (int)base.DynamicVars["Consonance"].BaseValue, this);
    }
}
