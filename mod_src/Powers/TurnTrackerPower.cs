using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MeloettaMod.Cards;
using MeloettaMod.Mechanics;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Powers;

/// <summary>
/// 内部计数器（不可见）：本回合已打出的牌数、是否已使用支援者、本回合获得能量的次数、本场支援者总数、本回合失去的音谐。
/// 战斗开始时由乐谱宝石施加；若缺失，相关卡牌退化为“无限制/0 次”。
/// </summary>
public sealed class TurnTrackerPower : ModPowerTemplate, IConsonanceChangeListener
{
    public const string SupporterKeywordId = "MELOETTA_MOD_KEYWORD_SUPPORTER";

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override bool IsVisibleInternal => false;

    public int CardsPlayedThisTurn { get; private set; }

    public bool SupporterUsed { get; private set; }

    public int SupporterUsesThisTurn { get; private set; }

    public int SupportersPlayedThisCombat { get; private set; }

    public int EnergyGainedThisTurn { get; private set; }

    public int ConsonanceLostThisTurn { get; private set; }

    public static bool IsSupporterCard(CardModel card) =>
        card is ISupporterCard || card.HasModKeyword(SupporterKeywordId);

    public static bool HasUsedSupporter(Creature creature) =>
        creature.GetPower<TurnTrackerPower>()?.SupporterUsed ?? false;

    public static int SupporterUses(Creature creature) =>
        creature.GetPower<TurnTrackerPower>()?.SupporterUsesThisTurn ?? 0;

    public static int CardsPlayed(Creature creature) =>
        creature.GetPower<TurnTrackerPower>()?.CardsPlayedThisTurn ?? 0;

    public static int SupportersPlayed(Creature creature) =>
        creature.GetPower<TurnTrackerPower>()?.SupportersPlayedThisCombat ?? 0;

    public static int EnergyGained(Creature creature) =>
        creature.GetPower<TurnTrackerPower>()?.EnergyGainedThisTurn ?? 0;

    public static int ConsonanceLost(Creature creature) =>
        creature.GetPower<TurnTrackerPower>()?.ConsonanceLostThisTurn ?? 0;

    public Task OnConsonanceChanged(PlayerChoiceContext choiceContext, Creature owner, int delta, CardModel? source)
    {
        if (owner == base.Owner && delta < 0)
            ConsonanceLostThisTurn += -delta;
        return Task.CompletedTask;
    }

    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        CardsPlayedThisTurn++;
        if (IsSupporterCard(cardPlay.Card))
        {
            SupporterUsed = true;
            SupporterUsesThisTurn++;
            SupportersPlayedThisCombat++;
        }

        return Task.CompletedTask;
    }

    public override Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != base.Owner?.Player)
            return Task.CompletedTask;

        CardsPlayedThisTurn = 0;
        SupporterUsed = false;
        SupporterUsesThisTurn = 0;
        EnergyGainedThisTurn = 0;
        ConsonanceLostThisTurn = 0;
        return Task.CompletedTask;
    }

    public override decimal ModifyEnergyGain(Player player, decimal amount)
    {
        if (amount > 0m && player == base.Owner?.Player)
            EnergyGainedThisTurn++;
        return amount;
    }
}
