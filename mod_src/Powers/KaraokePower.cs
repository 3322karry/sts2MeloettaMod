using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Powers;

/// <summary>
/// 「下一张牌额外打出一次」：ModifyCardPlayCount 在下一张牌结算时追加播放次数，用后移除。
/// </summary>
public sealed class KaraokePower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerAssetProfile AssetProfile => new()
    {
        IconPath = "res://MeloettaMod/icons/powers/karaoke.tres",
        BigIconPath = "res://MeloettaMod/icons/powers/karaoke.tres",
    };

    public override int ModifyCardPlayCount(CardModel card, Creature? target, int playCount)
    {
        if (card.Owner == null || card.Owner != base.Owner?.Player || base.Amount <= 0m)
            return playCount;

        var extra = (int)base.Amount;
        base.SetAmount(0, silent: true);
        return playCount + extra;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Amount <= 0m)
            await PowerCmd.Remove(this);
    }
}


