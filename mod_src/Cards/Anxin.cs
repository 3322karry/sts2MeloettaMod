using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>安馨儿：随机三张能力牌加入手牌。</summary>
public sealed class Anxin : SupporterCardTemplate
{
    public Anxin() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self) { }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/anxin.tres",
    };

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Exhaust };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = base.Owner;
        if (player?.Creature is not { } owner)
            return;

        var indices = new List<int>();
        while (indices.Count < 3)
        {
            var index = player.RunState.Rng.CombatCardSelection.NextInt(9);
            if (!indices.Contains(index))
                indices.Add(index);
        }

        var cards = new List<CardModel>();
        foreach (var index in indices)
        {
            var card = Create(index, base.CombatState!, player);
            if (base.IsUpgraded)
            {
                card.UpgradeInternal();
                card.FinalizeUpgradeInternal();
            }

            cards.Add(card);
        }

        await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Hand, base.Owner);
    }

    private static CardModel Create(int index, MegaCrit.Sts2.Core.Combat.ICombatState state, Player owner)
    {
        return index switch
        {
            0 => state.CreateCard<PerformanceForm>(owner),
            1 => state.CreateCard<NostalgicSunset>(owner),
            2 => state.CreateCard<KingsRock>(owner),
            3 => state.CreateCard<ButterflyDance>(owner),
            4 => state.CreateCard<JusticeHeart>(owner),
            5 => state.CreateCard<PsychicTerrain>(owner),
            6 => state.CreateCard<Library>(owner),
            7 => state.CreateCard<SereneGrace>(owner),
            _ => state.CreateCard<StarConcert>(owner),
        };
    }
}
