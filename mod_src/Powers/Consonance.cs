using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MeloettaMod.Mechanics;

namespace MeloettaMod.Powers;

/// <summary>
/// 音谐刻度与形态的联动：
/// 0~15 / 31~45 / 61~75 … 为歌声形态；16~30 / 46~60 / 76~90 … 为舞步形态。
/// 音谐最低为 0；任何变化都会在三段边界处触发形态切换。
/// </summary>
public static class Consonance
{
    public const int CycleLength = 30;
    public const int AriaUpperBound = 15;
    public const int PirouetteStart = 16;
    public const int PirouetteStartValue = CycleLength;

    public static int Get(Creature creature)
    {
        return creature.GetPower<ConsonancePower>()?.Amount ?? 0;
    }

    public static bool IsAriaValue(int value)
    {
        if (value <= 0)
            return true;

        var remainder = value % CycleLength;
        return remainder is >= 1 and <= AriaUpperBound;
    }

    public static async Task Set(PlayerChoiceContext choiceContext, Creature owner, int value, CardModel? source)
    {
        value = Math.Max(0, value);

        var power = owner.GetPower<ConsonancePower>();
        if (power != null)
        {
            power.SetAmount(value);
            return;
        }

        if (value > 0)
            await PowerCmd.Apply<ConsonancePower>(choiceContext, owner, value, owner, source);
    }

    /// <summary>改变音谐并立即结算形态切换（进入/退出效果只由真实变化触发）。</summary>
    public static async Task Change(PlayerChoiceContext choiceContext, Creature owner, int delta, CardModel? source)
    {
        if (delta == 0)
            return;

        var current = Get(owner);
        var next = Math.Max(0, current + delta);
        if (next == current)
            return;

        await Set(choiceContext, owner, next, source);
        await MeloettaForms.SyncToConsonance(choiceContext, owner, source);

        foreach (var listener in owner.Powers.OfType<IConsonanceChangeListener>().ToList())
            await listener.OnConsonanceChanged(choiceContext, owner, next - current, source);
    }
}
