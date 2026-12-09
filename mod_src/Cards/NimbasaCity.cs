using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>帆巴市：获得 3 无实体；每次进入舞步形态费用 -1。</summary>
public sealed class NimbasaCity : ModCardTemplate
{
    public NimbasaCity() : base(6, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/nimbasa_city.tres",
    };

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        IsUpgraded ? new[] { CardKeyword.Retain } : new CardKeyword[0];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner?.Creature is not { } owner)
            return;

        await PowerCmd.Apply<IntangiblePower>(choiceContext, owner, 3m, owner, this);
    }

    public static void ReduceHandCosts(Player player)
    {
        foreach (var card in PileType.Hand.GetPile(player).Cards)
        {
            if (card is NimbasaCity)
                card.EnergyCost.UpgradeBy(-1);
        }
    }
}
