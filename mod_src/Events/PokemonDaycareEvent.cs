using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Runs;
using MeloettaMod.Characters;
using MeloettaMod.RelicPools;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Events;

public sealed class PokemonDaycare : ModEventTemplate
{
    public override bool IsAllowed(IRunState runState) =>
        runState.CurrentActIndex == 1 && runState.Players.All(p => p.Character is Meloetta);

    public override EventAssetProfile AssetProfile => new()
    {
        InitialPortraitPath = "res://MeloettaMod/images/events/daycare.tres",
    };

    protected override IReadOnlyList<EventOption> GenerateInitialOptions() =>
    [
        new EventOption(this, TakeEgg, "MELOETTA_MOD_EVENT_POKEMON_DAYCARE.pages.INITIAL.options.TAKE_EGG"),
        new EventOption(this, TakeStone, "MELOETTA_MOD_EVENT_POKEMON_DAYCARE.pages.INITIAL.options.TAKE_STONE"),
        new EventOption(this, TakeBag, "MELOETTA_MOD_EVENT_POKEMON_DAYCARE.pages.INITIAL.options.TAKE_BAG"),
    ];

    private async Task TakeEgg()
    {
        if (base.Owner == null)
            return;

        var prefs = new CardSelectorPrefs(CardSelectorPrefs.EnchantSelectionPrompt, 1);
        var enchantment = ModelDb.Enchantment<Glam>();
        var card = (await CardSelectCmd.FromDeckForEnchantment(base.Owner, enchantment, 2,
            (CardModel? c) => enchantment.CanEnchant(c), prefs)).FirstOrDefault();
        if (card != null)
            CardCmd.Enchant<Glam>(card, 2);
    }

    private async Task TakeStone()
    {
        if (base.Owner == null)
            return;

        var prefs = new CardSelectorPrefs(CardSelectorPrefs.UpgradeSelectionPrompt, 2);
        var cards = (await CardSelectCmd.FromDeckForUpgrade(base.Owner, prefs)).ToList();
        foreach (var card in cards)
        {
            if (!card.IsUpgradable)
                continue;

            card.UpgradeInternal();
            card.FinalizeUpgradeInternal();
        }
    }

    private async Task TakeBag()
    {
        if (base.Owner == null || base.Owner.Gold < 100)
            return;

        base.Owner.Gold -= 100;
        var relics = ModelDb.RelicPool<MeloettaRelicPool>().AllRelics.ToList();
        for (var i = 0; i < 3 && relics.Count > 0; i++)
        {
            var index = base.Rng.NextInt(relics.Count);
            await RelicCmd.Obtain(relics[index].ToMutable(), base.Owner);
            relics.RemoveAt(index);
        }
    }
}
