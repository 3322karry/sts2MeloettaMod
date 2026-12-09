using MegaCrit.Sts2.Core.Entities.Relics;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Relics;

public sealed class TrainerPass : ModRelicTemplate
{
    public override RelicRarity Rarity => RelicRarity.Common;

    public override RelicAssetProfile AssetProfile => new(
        "res://MeloettaMod/icons/relics/trainer_pass.tres",
        "res://MeloettaMod/icons/relics/trainer_pass_outline.tres",
        "res://MeloettaMod/icons/relics/trainer_pass.tres");
}
