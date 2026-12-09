using System;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MeloettaMod.Mechanics;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Powers;

/// <summary>新耳麦：音谐每变化 10 点，额外 +5 音谐。</summary>
public sealed class NewHeadsetPower : ModPowerTemplate, IConsonanceChangeListener
{
    private int _accum;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override bool IsVisibleInternal => false;

    public async Task OnConsonanceChanged(PlayerChoiceContext choiceContext, Creature owner, int delta, CardModel? source)
    {
        if (owner != base.Owner || delta == 0)
            return;

        _accum += Math.Abs(delta);
        while (_accum >= 10)
        {
            _accum -= 10;
            await Consonance.Change(choiceContext, owner, 5, null);
        }
    }
}
