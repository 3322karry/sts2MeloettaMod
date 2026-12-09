using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MeloettaMod.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Relics;

public sealed class NewHeadset : ModRelicTemplate
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override RelicAssetProfile AssetProfile => new(
        "res://MeloettaMod/icons/relics/new_headset.tres",
        "res://MeloettaMod/icons/relics/new_headset_outline.tres",
        "res://MeloettaMod/icons/relics/new_headset.tres");

    public override async Task BeforeCombatStart()
    {
        if (base.Owner != null)
            await PowerCmd.Apply<NewHeadsetPower>(new ThrowingPlayerChoiceContext(), base.Owner.Creature, 1m, base.Owner.Creature, null);
    }
}
