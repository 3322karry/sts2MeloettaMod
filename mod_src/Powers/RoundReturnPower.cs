using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MeloettaMod.Cards;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Powers;

/// <summary>轮唱：玩家回合结束时把弃牌堆的轮唱返回手牌，并给所有轮唱 +3 伤害。</summary>
public sealed class RoundReturnPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override bool IsVisibleInternal => false;

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player || base.Owner?.Player is not { } player)
            return;

        var returned = PileType.Discard.GetPile(player).Cards
            .OfType<Round>()
            .Take((int)base.Amount)
            .ToList();

        foreach (var card in returned)
            await CardPileCmd.Add(card, PileType.Hand, CardPilePosition.Bottom);

        if (returned.Count > 0)
            await PowerCmd.Apply<RoundBonusPower>(choiceContext, new[] { base.Owner! }, 3m * returned.Count, base.Owner, null);

        await PowerCmd.Remove(this);
    }
}

