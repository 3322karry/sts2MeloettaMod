using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MeloettaMod.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>同步：把目标的负面状态复制给其他敌人。</summary>
public sealed class Synchronize : ModCardTemplate
{
    public Synchronize() : base(1, CardType.Skill, CardRarity.Rare, TargetType.AnyEnemy) { }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/synchronize.tres",
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        if (base.Owner?.Creature is not { } owner || base.CombatState == null)
            return;

        var target = cardPlay.Target;
        foreach (var enemy in base.CombatState.HittableEnemies)
        {
            if (enemy == target)
                continue;

            var weak = target.GetPower<WeakPower>()?.Amount ?? 0m;
            if (weak > 0m)
                await PowerCmd.Apply<WeakPower>(choiceContext, enemy, weak, owner, this);

            var vulnerable = target.GetPower<VulnerablePower>()?.Amount ?? 0m;
            if (vulnerable > 0m)
                await PowerCmd.Apply<VulnerablePower>(choiceContext, enemy, vulnerable, owner, this);

            var poison = target.GetPower<PoisonPower>()?.Amount ?? 0m;
            if (poison > 0m)
                await PowerCmd.Apply<PoisonPower>(choiceContext, enemy, poison, owner, this);

            var sleep = target.GetPower<SleepPower>()?.Amount ?? 0m;
            if (sleep > 0m)
            {
                var maxSleep = target.GetPower<MaxSleepTurnsPower>()?.Amount ?? sleep;
                await PowerCmd.Apply<SleepPower>(choiceContext, enemy, sleep, owner, this);
                await PowerCmd.Apply<MaxSleepTurnsPower>(choiceContext, enemy, maxSleep, owner, this);
            }
        }
    }

    protected override void OnUpgrade()
    {
        base.EnergyCost.UpgradeBy(-1);
    }
}
