using System.Collections.Generic;
using System.Linq;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using MeloettaMod.Powers;
using MeloettaMod.Relics;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>标记：支援者牌。每回合只能打出一张支援者。</summary>
public interface ISupporterCard;

/// <summary>
/// 支援者牌基类：每回合只能打出一张；卡面关键词「支援者」由悬停提示解释。
/// </summary>
public abstract class SupporterCardTemplate : ModCardTemplate, ISupporterCard
{
    protected SupporterCardTemplate(int cost, CardType type, CardRarity rarity, TargetType targetType)
        : base(cost, type, rarity, targetType)
    {
    }

    protected override bool IsPlayable
    {
        get
        {
            if (base.Owner == null)
                return true;

            if (base.Owner.Creature.HasPower<SupporterLimitPower>())
                return true;

            var limit = 1 + (base.Owner.Relics.Any(r => r is TrainerPass) ? 1 : 0);
            return TurnTrackerPower.SupporterUses(base.Owner.Creature) < limit;
        }
    }

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        new[] { "MELOETTA_MOD_KEYWORD_SUPPORTER" }.ToHoverTips();
}
