using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MeloettaMod.Mechanics;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Powers;

/// <summary>黑暗洞：每打出一张牌，有几率使目标睡眠 1 回合。</summary>
public sealed class DarkHolePower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerAssetProfile AssetProfile => new()
    {
        IconPath = "res://MeloettaMod/icons/powers/dark_hole.tres",
        BigIconPath = "res://MeloettaMod/icons/powers/dark_hole.tres",
    };

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner?.Player == null || cardPlay.Target == null || cardPlay.Card.Owner != base.Owner.Player)
            return;

        var chance = AdditionalEffectChance.Resolve(base.Amount, base.Owner);
        if (base.Owner.Player.RunState.Rng.CombatCardSelection.NextDouble() * 100.0 >= (double)chance)
            return;

        await PowerCmd.Apply<SleepPower>(choiceContext, cardPlay.Target, 1m, base.Owner, cardPlay.Card);
        await PowerCmd.Apply<MaxSleepTurnsPower>(choiceContext, cardPlay.Target, 1m, base.Owner, cardPlay.Card);
    }
}
