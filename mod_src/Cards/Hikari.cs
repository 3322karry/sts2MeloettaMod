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

/// <summary>小光：获得 5 音谐；舞步形态下消耗 10 音谐，抽 2 张牌。</summary>
public sealed class Hikari : ModCardTemplate
{
    public Hikari() : base(0, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/hikari.tres",
    };

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new IntVar("Consonance", 5m);
            yield return new CardsVar(2);
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner?.Creature is not { } owner)
            return;

        var pirouette = MeloettaForms.IsPirouette(owner);
        await Consonance.Change(choiceContext, owner, (int)base.DynamicVars["Consonance"].BaseValue, this);

        if (pirouette && Consonance.Get(owner) >= 10)
        {
            await Consonance.Change(choiceContext, owner, -10, this);
            await CardPileCmd.Draw(choiceContext, base.DynamicVars["Cards"].BaseValue, base.Owner);
        }
    }

    protected override void OnUpgrade() => base.DynamicVars["Cards"].UpgradeValueBy(1m);
}
