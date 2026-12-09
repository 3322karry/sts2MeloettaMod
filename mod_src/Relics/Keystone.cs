using System.Collections.Generic;
using System.Linq;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Runs;
using MeloettaMod.Cards;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Relics;

public sealed class Keystone : ModRelicTemplate
{
    public override RelicRarity Rarity => RelicRarity.Shop;

    public override RelicAssetProfile AssetProfile => new(
        "res://MeloettaMod/icons/relics/keystone.tres",
        "res://MeloettaMod/icons/relics/keystone_outline.tres",
        "res://MeloettaMod/icons/relics/keystone.tres");

    public override Task AfterObtained()
    {
        if (base.Owner == null)
            return Task.CompletedTask;

        var pool = ModelDb.CardPool<CardPools.MeloettaCardPool>();
        var supporters = pool.AllCards.Where(c => c is ISupporterCard).ToList();
        var rng = base.Owner.RunState.Rng.CombatCardSelection;
        for (var i = 0; i < 3 && supporters.Count > 0; i++)
        {
            var canonical = supporters[rng.NextInt(supporters.Count)];
            base.Owner.Deck.AddInternal(canonical.ToMutable());
        }

        return Task.CompletedTask;
    }
}
