using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MeloettaMod.Mechanics;
using MeloettaMod.Powers;

namespace MeloettaMod.Cards;

/// <summary>
/// 古老之歌 / 永恒之歌共用的结算：多段伤害 → 音谐 → 追加睡眠。
/// </summary>
public static class SongEffect
{
    public static async Task Play(PlayerChoiceContext choiceContext, CardModel card, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");

        var vars = card.DynamicVars;
        var hits = (int)vars["Hits"].BaseValue;
        for (var i = 0; i < hits; i++)
        {
            await DamageCmd.Attack(vars.Damage.BaseValue)
                .FromCard(card)
                .Targeting(cardPlay.Target)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(choiceContext);
        }

        if (card.Owner?.Creature is not { } owner)
            return;

        await Consonance.Change(choiceContext, owner, (int)vars["Consonance"].BaseValue, card);

        var chance = AdditionalEffectChance.Resolve(vars["Chance"].BaseValue, owner);
        var rng = card.Owner.RunState.Rng.CombatCardSelection;
        if (rng.NextDouble() * 100.0 >= (double)chance)
            return;

        var sleepTurns = (int)vars["Sleep"].BaseValue;
        await PowerCmd.Apply<SleepPower>(choiceContext, cardPlay.Target, sleepTurns, owner, card);
        await PowerCmd.Apply<MaxSleepTurnsPower>(choiceContext, cardPlay.Target, sleepTurns, owner, card);
    }
}
