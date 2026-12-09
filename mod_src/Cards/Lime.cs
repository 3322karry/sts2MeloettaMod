using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MeloettaMod.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>莱姆：选择获得 20 或失去 20 音谐。</summary>
public sealed class Lime : SupporterCardTemplate
{
    public Lime() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/lime.tres",
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner?.Creature is not { } owner)
            return;

        var choices = new List<CardModel>
        {
            base.CombatState.CreateCard<GainConsonance20Token>(base.Owner),
            base.CombatState.CreateCard<LoseConsonance20Token>(base.Owner),
        };

        var chosen = await CardSelectCmd.FromChooseACardScreen(choiceContext, choices, base.Owner, canSkip: false);
        if (chosen == null)
            return;

        await Consonance.Change(choiceContext, owner, chosen is GainConsonance20Token ? 20 : -20, this);
    }

    protected override void OnUpgrade()
    {
        base.EnergyCost.UpgradeBy(-1);
    }
}
