using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MeloettaMod.Cards;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Powers;

/// <summary>怀旧色的黄昏：每打出一张牌，逐点获得「牌消耗能量 × 5」点音谐。</summary>
public sealed class NostalgicSunsetPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerAssetProfile AssetProfile => new()
    {
        IconPath = "res://MeloettaMod/icons/powers/nostalgic_sunset.tres",
        BigIconPath = "res://MeloettaMod/icons/powers/nostalgic_sunset.tres",
    };

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card is NostalgicSunset)
            return;
        if (cardPlay.Card.Owner != base.Owner?.Player)
            return;

        var gain = cardPlay.Resources.EnergyValue * 5;
        if (gain <= 0)
            return;

        for (var i = 0; i < gain; i++)
            await Consonance.Change(choiceContext, base.Owner!, 1, null);
    }
}
