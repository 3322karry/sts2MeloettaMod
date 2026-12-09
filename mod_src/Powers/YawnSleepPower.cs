using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Powers;

/// <summary>哈欠：目标下个回合结束时陷入睡眠。</summary>
public sealed class YawnSleepPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Debuff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override bool IsVisibleInternal => false;

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Enemy || base.Owner == null || !participants.Contains(base.Owner))
            return;

        await PowerCmd.Apply<SleepPower>(choiceContext, base.Owner, base.Amount, base.Owner, null);
        await PowerCmd.Apply<MaxSleepTurnsPower>(choiceContext, base.Owner, base.Amount, base.Owner, null);
        await PowerCmd.Remove(this);
    }
}
