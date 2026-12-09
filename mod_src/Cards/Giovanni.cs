using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MeloettaMod.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>坂木老大：击晕生命不大于音谐的敌人，减少 20 音谐；支援者；消耗。</summary>
public sealed class Giovanni : SupporterCardTemplate
{
    public Giovanni() : base(2, CardType.Skill, CardRarity.Rare, TargetType.AnyEnemy)
    {
    }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/giovanni.tres",
    };

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Exhaust };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target == null || base.Owner?.Creature is not { } owner)
            return;

        if (cardPlay.Target.CurrentHp > Consonance.Get(owner))
            return;

        await CreatureCmd.Stun(cardPlay.Target, _ => Task.CompletedTask);
        await Consonance.Change(choiceContext, owner, -20, this);
    }

    protected override void OnUpgrade()
    {
        base.EnergyCost.UpgradeBy(-1);
    }
}

