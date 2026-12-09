using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MeloettaMod.Cards;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Powers;

/// <summary>图书馆：每回合开始时将一张「阅览」加入手牌；升级后加入「阅览+」。</summary>
public sealed class LibraryPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerAssetProfile AssetProfile => new()
    {
        IconPath = "res://MeloettaMod/icons/powers/library.tres",
        BigIconPath = "res://MeloettaMod/icons/powers/library.tres",
    };

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != base.Owner?.Player || base.Owner?.CombatState == null)
            return;

        var card = base.Owner.CombatState.CreateCard<Read>(player);
        if (base.Amount >= 2m)
        {
            card.UpgradeInternal();
            card.FinalizeUpgradeInternal();
        }

        await CardPileCmd.AddGeneratedCardsToCombat(new[] { card }, PileType.Hand, player);
    }
}
