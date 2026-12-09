using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>莱姆的选择项：失去 20 音谐。</summary>
public sealed class LoseConsonance20Token : ModCardTemplate
{
    public LoseConsonance20Token() : base(0, CardType.Skill, CardRarity.Token, TargetType.Self)
    {
    }

    public override CardPoolModel Pool => ModelDb.CardPool<ColorlessCardPool>();

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/lose_consonance_20_token.tres",
    };
}
