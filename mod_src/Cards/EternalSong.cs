using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>
/// 永恒之歌：欧洛巴斯（Archaic Tooth）转化后的古代之歌。
/// 费 2，造成 2 次 5 点伤害，+15 音谐。追加：20% 概率使目标睡眠 3（升级后 4）。
/// </summary>
public sealed class EternalSong : ModCardTemplate
{
    public EternalSong()
        : base(2, CardType.Attack, CardRarity.Ancient, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new DamageVar(5m, ValueProp.Move);
            yield return new IntVar("Hits", 2m);
            yield return new IntVar("Consonance", 15m);
            yield return new IntVar("Chance", 20m);
            yield return new IntVar("Sleep", 3m);
        }
    }

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        new[] { "MELOETTA_MOD_KEYWORD_EXTRA" }.ToHoverTips();

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/eternal_song.tres",
    };

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        return SongEffect.Play(choiceContext, this, cardPlay);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["Sleep"].UpgradeValueBy(1m);
    }
}

