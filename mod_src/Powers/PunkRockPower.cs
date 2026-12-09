using System;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MeloettaMod.Mechanics;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Powers;

/// <summary>庞克摇滚：音谐每变化 10 点，对全体敌人造成 Amount 伤害。</summary>
public sealed class PunkRockPower : ModPowerTemplate, IConsonanceChangeListener
{
    private int _accum;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerAssetProfile AssetProfile => new()
    {
        IconPath = "res://MeloettaMod/icons/powers/punk_rock.tres",
        BigIconPath = "res://MeloettaMod/icons/powers/punk_rock.tres",
    };

    public async Task OnConsonanceChanged(PlayerChoiceContext choiceContext, Creature owner, int delta, CardModel? source)
    {
        if (owner != base.Owner || base.Owner?.CombatState == null)
            return;

        _accum += Math.Abs(delta);
        while (_accum >= 10)
        {
            _accum -= 10;
            await DamageCmd.Attack(base.Amount)
                .TargetingAllOpponents(base.Owner.CombatState)
                .Execute(choiceContext);
        }
    }
}

