using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MeloettaMod.CardPools;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>选择界面用 Token：-5 音谐（全谱宝石每回合的额外调音）。</summary>
public sealed class LowerToneToken : ModCardTemplate
{
    public LowerToneToken()
        : base(0, CardType.Skill, CardRarity.Token, TargetType.None)
    {
    }

    public override CardPoolModel Pool => ModelDb.CardPool<MeloettaCardPool>();

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/lower_tone.tres",
    };
}

