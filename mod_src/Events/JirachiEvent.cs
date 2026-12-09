using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using MeloettaMod.CardPools;
using MeloettaMod.Characters;
using MeloettaMod.RelicPools;
using MeloettaMod.Relics;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Events;

public sealed class Jirachi : ModEventTemplate
{
    public override bool IsAllowed(IRunState runState) =>
        runState.Players.All(p => p.Character is Meloetta);

    public override EventAssetProfile AssetProfile => new()
    {
        InitialPortraitPath = "res://MeloettaMod/images/events/jirachi.tres",
    };

    protected override IReadOnlyList<EventOption> GenerateInitialOptions() =>
    [
        new EventOption(this, TakeCard, "MELOETTA_MOD_EVENT_JIRACHI.pages.INITIAL.options.TAKE_CARD"),
        new EventOption(this, TakeRelic, "MELOETTA_MOD_EVENT_JIRACHI.pages.INITIAL.options.TAKE_RELIC"),
        new EventOption(this, TakeGold, "MELOETTA_MOD_EVENT_JIRACHI.pages.INITIAL.options.TAKE_GOLD"),
    ];

    private async Task TakeCard()
    {
        if (base.Owner == null)
            return;

        var pool = ModelDb.CardPool<MeloettaCardPool>().AllCards.ToList();
        var rng = base.Rng;
        var choices = new List<CardModel>();
        for (var i = 0; i < 3 && pool.Count > 0; i++)
            choices.Add(pool[rng.NextInt(pool.Count)]);

        var chosen = await CardSelectCmd.FromChooseACardScreen(
            new ThrowingPlayerChoiceContext(), choices, base.Owner, false);
        if (chosen != null)
            base.Owner.Deck.AddInternal(chosen.ToMutable());
    }

    private async Task TakeRelic()
    {
        if (base.Owner == null)
            return;

        var relics = ModelDb.RelicPool<MeloettaRelicPool>().AllRelics.ToList();
        if (relics.Count > 0)
        {
            var relic = relics[base.Rng.NextInt(relics.Count)];
            await RelicCmd.Obtain(relic.ToMutable(), base.Owner);
        }

        base.Owner.Deck.AddInternal(ModelDb.Card<Injury>().ToMutable());
    }

    private async Task TakeGold()
    {
        if (base.Owner == null)
            return;

        await PlayerCmd.GainGold(100m, base.Owner);
        await CreatureCmd.Damage(new ThrowingPlayerChoiceContext(), base.Owner.Creature, 3m,
            ValueProp.Unblockable | ValueProp.Unpowered, null, null);
    }
}
