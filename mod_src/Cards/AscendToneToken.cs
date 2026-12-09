using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MeloettaMod.CardPools;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>选择界面用 Token：升调（每回合 +5 音谐）。</summary>
public sealed class AscendToneToken : ModCardTemplate
{
    public AscendToneToken()
        : base(0, CardType.Skill, CardRarity.Token, TargetType.None)
    {
    }

    public override CardPoolModel Pool => ModelDb.CardPool<MeloettaCardPool>();

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/ascend_tone.tres",
    };
}

