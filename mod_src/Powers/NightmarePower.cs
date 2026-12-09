using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Powers;

/// <summary>噩梦：玩家回合结束时，睡眠中的敌人失去最大生命的 1/Amount。</summary>
public sealed class NightmarePower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerAssetProfile AssetProfile => new()
    {
        IconPath = "res://MeloettaMod/icons/powers/nightmare.tres",
        BigIconPath = "res://MeloettaMod/icons/powers/nightmare.tres",
    };

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player || base.Owner?.CombatState == null)
            return;

        var divisor = base.Amount <= 0m ? 6m : base.Amount;
        foreach (var enemy in base.Owner.CombatState.HittableEnemies.Where(e => e.HasPower<SleepPower>()).ToList())
            await CreatureCmd.Damage(choiceContext, enemy, enemy.MaxHp / divisor, MegaCrit.Sts2.Core.ValueProps.ValueProp.Unblockable | MegaCrit.Sts2.Core.ValueProps.ValueProp.Unpowered, null, null);
    }
}
