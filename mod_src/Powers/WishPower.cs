using System;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MeloettaMod.Cards;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Powers;

/// <summary>
/// 祈愿：每打出一张牌，按其费用 5 倍逐点扣音谐并回等量能量，再逐点扣 5 音谐并抽 1；
/// 音谐不足时本回合不能再出牌。
/// </summary>
public sealed class WishPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerAssetProfile AssetProfile => new()
    {
        IconPath = "res://MeloettaMod/icons/powers/wish.tres",
        BigIconPath = "res://MeloettaMod/icons/powers/wish.tres",
    };

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner?.Player is not { } player || base.Owner is not { } owner)
            return;
        if (cardPlay.Card is Wish)
            return;

        var cost = Math.Max(0, cardPlay.Resources.EnergyValue);
        var need = 5 * cost;

        if (need > 0 && Consonance.Get(owner) < need)
        {
            if (!owner.HasPower<NoCardsThisTurnPower>())
                await PowerCmd.Apply<NoCardsThisTurnPower>(choiceContext, owner, 1m, owner, null);
            return;
        }

        for (var i = 0; i < need; i++)
        {
            await Consonance.Change(choiceContext, owner, -1, null);
            await PlayerCmd.GainEnergy(1m, player);
        }

        for (var i = 0; i < 5; i++)
            await Consonance.Change(choiceContext, owner, -1, null);

        await CardPileCmd.Draw(choiceContext, 1, player);
    }
}


