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
/// 古代之歌：费 2，造成 2 次 5 点伤害，+15 音谐。
/// 追加：10% 概率使目标睡眠 2（升级后 3）。
/// </summary>
public sealed class RelicSong : ModCardTemplate
{
    public RelicSong()
        : base(2, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new DamageVar(5m, ValueProp.Move);
            yield return new IntVar("Hits", 2m);
            yield return new IntVar("Consonance", 15m);
            yield return new IntVar("Chance", 10m);
            yield return new IntVar("Sleep", 2m);
        }
    }

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        new[] { "MELOETTA_MOD_KEYWORD_EXTRA" }.ToHoverTips();

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/relic_song.tres",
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



