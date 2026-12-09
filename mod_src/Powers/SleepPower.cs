using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Powers;

/// <summary>
/// 睡眠 X：回合意图变为睡觉；每个敌人回合结束时以 1/2^X 的概率醒来。
/// 与 <see cref="MaxSleepTurnsPower" /> 配合：后者每回合减 1，归零时必定醒来。
/// </summary>
public sealed class SleepPower : ModPowerTemplate
{
    private static MoveState? _sleepMove;

    /// <summary>所有怪物共用的睡眠行动：不做任何事，意图显示为睡觉。</summary>
    public static MoveState SleepMove => _sleepMove ??= new MoveState(
        "MELOETTA_SLEEP_MOVE",
        static _ => Task.CompletedTask,
        new SleepIntent());

    public override PowerType Type => PowerType.Debuff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerAssetProfile AssetProfile => new()
    {
        IconPath = "res://MeloettaMod/icons/powers/sleep.tres",
        BigIconPath = "res://MeloettaMod/icons/powers/sleep.tres",
    };

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        RefreshIntent(base.Owner);
        return Task.CompletedTask;
    }

    public override Task AfterRemoved(Creature oldOwner)
    {
        RefreshIntent(oldOwner);
        return Task.CompletedTask;
    }

    private static void RefreshIntent(Creature? creature)
    {
        if (creature?.CombatState?.IsLiveCombat() != true)
            return;

        var node = creature.GetCreatureNode();
        if (node != null)
            TaskHelper.RunSafely(node.RefreshIntents());
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Enemy || base.Owner == null || !participants.Contains(base.Owner))
            return;

        var maxTurns = base.Owner.GetPower<MaxSleepTurnsPower>();
        if (maxTurns != null)
        {
            await PowerCmd.Decrement(maxTurns);
            if (maxTurns.Amount <= 0)
            {
                await WakeUp();
                return;
            }
        }

        var rng = base.Owner.CombatState?.RunState.Rng.MonsterAi;
        if (rng == null)
            return;

        var exponent = Math.Clamp(base.Amount, 0, 20);
        if (rng.NextInt(1 << exponent) == 0)
            await WakeUp();
    }

    private async Task WakeUp()
    {
        var maxTurns = base.Owner?.GetPower<MaxSleepTurnsPower>();
        if (maxTurns != null && maxTurns.Amount > 0)
            await PowerCmd.Remove(maxTurns);

        await PowerCmd.Remove(this);
    }
}


