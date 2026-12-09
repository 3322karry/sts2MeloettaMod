using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MeloettaMod.Powers;

namespace MeloettaMod.Cards;

/// <summary>乐谱宝石 / 全谱宝石的调音选择界面。</summary>
public static class ToneChoice
{
    /// <summary>战斗开始时的走向选择：升调 / 降调（不可跳过）。</summary>
    public static async Task<bool?> AskDirection(PlayerChoiceContext choiceContext, Player player)
    {
        var combatState = player.Creature.CombatState;
        if (combatState == null)
            return null;

        var choices = new List<CardModel>
        {
            combatState.CreateCard<AscendToneToken>(player),
            combatState.CreateCard<DescendToneToken>(player),
        };

        var chosen = await CardSelectCmd.FromChooseACardScreen(choiceContext, choices, player, canSkip: false);
        return chosen switch
        {
            AscendToneToken => true,
            DescendToneToken => false,
            _ => null,
        };
    }

    /// <summary>全谱宝石每回合的额外调音：+5 / -5（可跳过）。</summary>
    public static async Task<bool?> AskPitch(PlayerChoiceContext choiceContext, Player player)
    {
        var combatState = player.Creature.CombatState;
        if (combatState == null)
            return null;

        var choices = new List<CardModel>
        {
            combatState.CreateCard<RaiseToneToken>(player),
            combatState.CreateCard<LowerToneToken>(player),
        };

        var chosen = await CardSelectCmd.FromChooseACardScreen(choiceContext, choices, player, canSkip: true);
        return chosen switch
        {
            RaiseToneToken => true,
            LowerToneToken => false,
            _ => null,
        };
    }

    public static async Task SetDirection(PlayerChoiceContext choiceContext, Creature creature, bool up)
    {
        await PowerCmd.Remove<ToneUpPower>(creature);
        await PowerCmd.Remove<ToneDownPower>(creature);

        if (up)
            await PowerCmd.Apply<ToneUpPower>(choiceContext, creature, 1m, creature, null);
        else
            await PowerCmd.Apply<ToneDownPower>(choiceContext, creature, 1m, creature, null);
    }
}
