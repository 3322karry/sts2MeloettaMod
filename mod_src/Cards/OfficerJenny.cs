using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>君莎小姐：移除目标格挡与人工制品，给予 1 层易伤（升级后费 0）。支援者。</summary>
public sealed class OfficerJenny : SupporterCardTemplate
{
    public OfficerJenny()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/officer_jenny.tres",
    };

    protected override IEnumerable<IHoverTip> AdditionalHoverTips
    {
        get
        {
            foreach (var tip in base.AdditionalHoverTips)
                yield return tip;
            yield return HoverTipFactory.FromPower<VulnerablePower>();
            yield return HoverTipFactory.FromPower<ArtifactPower>();
            yield return HoverTipFactory.Static(StaticHoverTip.Block);
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        if (base.Owner?.Creature is not { } owner)
            return;

        var target = cardPlay.Target;
#if GAME_113 || GAME_111
        await CreatureCmd.LoseBlock(choiceContext, target, target.Block, owner);
#else
        await CreatureCmd.LoseBlock(target, target.Block);
#endif

        if (target.HasPower<ArtifactPower>())
            await PowerCmd.Remove<ArtifactPower>(target);

        await PowerCmd.Apply<VulnerablePower>(choiceContext, target, 1m, owner, this);
    }

    protected override void OnUpgrade()
    {
        base.EnergyCost.UpgradeBy(-1);
    }
}
