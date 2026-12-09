using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MeloettaMod.Mechanics;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Powers;

/// <summary>蝶舞：每次获得音谐时抽 1 张牌。</summary>
public sealed class ButterflyDancePower : ModPowerTemplate, IConsonanceChangeListener
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerAssetProfile AssetProfile => new()
    {
        IconPath = "res://MeloettaMod/icons/powers/butterfly_dance.tres",
        BigIconPath = "res://MeloettaMod/icons/powers/butterfly_dance.tres",
    };

    public async Task OnConsonanceChanged(PlayerChoiceContext choiceContext, Creature owner, int delta, CardModel? source)
    {
        if (owner != base.Owner || delta <= 0 || base.Owner?.Player == null)
            return;

        await CardPileCmd.Draw(choiceContext, 1m, base.Owner.Player);
    }
}
