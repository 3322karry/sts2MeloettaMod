using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models;
using MeloettaMod.Mechanics;
using MeloettaMod.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>基本格斗能量：抽 2；舞步 +1 能量；虚无、消耗。升级去虚无、保留、+2 能量。</summary>
public sealed class BasicFightingEnergy : ModCardTemplate
{
    public BasicFightingEnergy() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override CardPoolModel Pool => ModelDb.CardPool<ColorlessCardPool>();

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/basic_fighting_energy.tres",
    };

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new IntVar("Cards", 2m);
            yield return new IntVar("Energy", 1m);
        }
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        IsUpgraded ? new[] { CardKeyword.Retain, CardKeyword.Exhaust }
                   : new[] { CardKeyword.Ethereal, CardKeyword.Exhaust };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner == null)
            return;

        await CardPileCmd.Draw(choiceContext, base.DynamicVars["Cards"].BaseValue, base.Owner);
        if (MeloettaForms.IsPirouette(base.Owner.Creature))
            await PlayerCmd.GainEnergy(base.DynamicVars["Energy"].BaseValue, base.Owner);
    }
}
