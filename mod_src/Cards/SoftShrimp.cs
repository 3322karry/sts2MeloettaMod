using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MeloettaMod.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

public sealed class SoftShrimp : ModCardTemplate
{
    public SoftShrimp() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

    public override CardPoolModel Pool => ModelDb.CardPool<CardPools.MeloettaCardPool>();

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/soft_shrimp.tres",
    };

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get { yield return new IntVar("Strength", 6m); }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner?.Creature is not { } owner)
            return;

        await PowerCmd.Apply<SoftShellStrengthPower>(choiceContext, owner, base.DynamicVars["Strength"].BaseValue, owner, this);
        await PlayerCmd.GainEnergy(1m, base.Owner);
        await PowerCmd.Apply<MercifulPower>(choiceContext, owner, 1m, owner, this);
    }

    protected override void OnUpgrade()
    {
        base.EnergyCost.UpgradeBy(-1);
    }
}
