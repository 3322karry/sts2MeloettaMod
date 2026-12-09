using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Models;

namespace MegaCrit.Sts2.Core.Commands;

/// <summary>0.111 起 AttackCommand.FromCard 需要 CardPlay 参数；0.107.1 保持单参调用。</summary>
public static class MeloettaCommandCompat
{
#if GAME_113 || GAME_111
    public static AttackCommand FromCard(this AttackCommand command, CardModel card)
        => command.FromCard(card, null);
#endif
}
