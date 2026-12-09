using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MeloettaMod.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>唱歌：消耗所有音谐；每消耗 20 点，下一张牌额外打出一次。</summary>
public sealed class Sing : ModCardTemplate
{
    public Sing()
        : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Exhaust };

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/sing.tres",
    };

    protected override IEnumerable<IHoverTip> AdditionalHoverTips
    {
        get
        {
            yield return HoverTipFactory.FromPower<ConsonancePower>();
            yield return HoverTipFactory.FromPower<KaraokePower>();
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner?.Creature is not { } owner)
            return;

        var value = Consonance.Get(owner);
        var extra = value / 20;

        if (value > 0)
        {
            await Consonance.Set(choiceContext, owner, 0, this);
            await MeloettaForms.SyncToConsonance(choiceContext, owner, this);
        }

        if (extra > 0)
            await PowerCmd.Apply<KaraokePower>(choiceContext, owner, extra, owner, this);
    }

    protected override void OnUpgrade()
    {
        base.EnergyCost.UpgradeBy(-1);
    }
}

