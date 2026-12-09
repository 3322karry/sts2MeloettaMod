using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MeloettaMod.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>
/// 醒来的卡比兽（衍生）：随机对随机敌人造成等同于当前格挡的伤害，
/// 次数等同于本回合获得能量的次数。消耗；升级后费用 1 并获得保留。
/// </summary>
public sealed class WakingSnorlax : ModCardTemplate
{
    public WakingSnorlax()
        : base(2, CardType.Attack, CardRarity.Common, TargetType.RandomEnemy)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Exhaust };

    public override CardPoolModel Pool => ModelDb.CardPool<ColorlessCardPool>();

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/waking_snorlax.tres",
    };

    protected override IEnumerable<IHoverTip> AdditionalHoverTips
    {
        get { yield return HoverTipFactory.Static(StaticHoverTip.Block); }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var combatState = base.CombatState;
        if (combatState == null || base.Owner?.Creature is not { } owner)
            return;

        var hits = TurnTrackerPower.EnergyGained(owner);
        var damage = owner.Block;
        if (hits <= 0 || damage <= 0m)
            return;

        var rng = base.Owner.RunState.Rng.CombatTargets;
        for (var i = 0; i < hits; i++)
        {
            var enemies = combatState.Enemies.Where(enemy => enemy.IsAlive).ToList();
            if (enemies.Count == 0)
                return;

            var target = enemies[rng.NextInt(enemies.Count)];
            await DamageCmd.Attack(damage)
                .FromCard(this)
                .Targeting(target)
                .WithHitFx("vfx/vfx_attack_blunt")
                .Execute(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        base.EnergyCost.UpgradeBy(-1);
        AddKeyword(CardKeyword.Retain);
    }
}

