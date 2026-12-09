using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Scaffolding.Content;

using MeloettaMod.Powers;

namespace MeloettaMod.Cards;

/// <summary>飞云市：固有；获得 16 格挡，再获得当前音谐对 10（升级 15）取余的格挡。</summary>
public sealed class FlyingCloudCity : ModCardTemplate
{
    public FlyingCloudCity() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/flying_cloud_city.tres",
    };

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new BlockVar(16m, ValueProp.Unpowered);
            yield return new IntVar("Remainder", 10m);
        }
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Innate };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner?.Creature is not { } owner)
            return;

        await CreatureCmd.GainBlock(owner, base.DynamicVars.Block.BaseValue, ValueProp.Unpowered, cardPlay);
        var remainder = (int)base.DynamicVars["Remainder"].BaseValue;
        var extra = Consonance.Get(owner) % remainder;
        if (extra > 0)
            await CreatureCmd.GainBlock(owner, extra, ValueProp.Unpowered, cardPlay);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["Remainder"].UpgradeValueBy(5m);
    }
}
