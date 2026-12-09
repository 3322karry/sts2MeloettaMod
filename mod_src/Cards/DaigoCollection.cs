using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>大吾的收藏：获得 2 力量与 2 敏捷；支援者。</summary>
public sealed class DaigoCollection : SupporterCardTemplate
{
    public DaigoCollection() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/daigo_collection.tres",
    };

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new IntVar("Strength", 2m);
            yield return new IntVar("Dexterity", 2m);
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner?.Creature is not { } owner)
            return;

        var amount = base.DynamicVars["Strength"].BaseValue;
        await PowerCmd.Apply<StrengthPower>(choiceContext, owner, amount, owner, this);
        await PowerCmd.Apply<DexterityPower>(choiceContext, owner, amount, owner, this);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["Strength"].UpgradeValueBy(1m);
        base.DynamicVars["Dexterity"].UpgradeValueBy(1m);
    }
}
