using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>双龙市：从流星群、星碎、魂舞烈音爆中选一张加入手牌；升级给升级版。</summary>
public sealed class DoubleDragonCity : ModCardTemplate
{
    public DoubleDragonCity() : base(3, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/double_dragon_city.tres",
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner == null || base.CombatState == null)
            return;

        var choices = new List<CardModel>
        {
            base.CombatState.CreateCard<MeloettaDracoMeteor>(base.Owner),
            base.CombatState.CreateCard<MeloettaAstralBarrage>(base.Owner),
            base.CombatState.CreateCard<MeloettaSoulBlast>(base.Owner),
        };
        var chosen = await CardSelectCmd.FromChooseACardScreen(choiceContext, choices, base.Owner);
        if (chosen == null)
            return;

        if (IsUpgraded)
        {
            chosen.UpgradeInternal();
            chosen.FinalizeUpgradeInternal();
        }

        await CardPileCmd.AddGeneratedCardsToCombat(new[] { chosen }, PileType.Hand, base.Owner);
    }
}

