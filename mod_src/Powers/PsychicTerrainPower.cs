using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MeloettaMod.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Powers;

/// <summary>精神场地：玩家回合开始 +15 音谐；舞步形态再 +1 能量。</summary>
public sealed class PsychicTerrainPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerAssetProfile AssetProfile => new()
    {
        IconPath = "res://MeloettaMod/icons/powers/psychic_terrain.tres",
        BigIconPath = "res://MeloettaMod/icons/powers/psychic_terrain.tres",
    };

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (base.Owner?.Player == null || player != base.Owner.Player)
            return;

        await Consonance.Change(choiceContext, base.Owner, (int)base.Amount, null);
        if (MeloettaForms.IsPirouette(base.Owner))
            await PlayerCmd.GainEnergy(1m, player);
    }
}
