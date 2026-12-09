using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;
using MeloettaMod.Mechanics;
using MeloettaMod.Powers;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>
/// 阅览（衍生，无色）：追加——20% 获得 5 音谐；20% 获得 5 格挡；20% 抽 2 张牌。升级后各 30%。
/// </summary>
public sealed class Read : ModCardTemplate
{
    public Read()
        : base(0, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new IntVar("Chance", 20m);
            yield return new IntVar("Consonance", 5m);
            yield return new BlockVar(5m, ValueProp.Unpowered);
            yield return new CardsVar(2);
        }
    }

    public override CardPoolModel Pool => ModelDb.CardPool<ColorlessCardPool>();

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/read.tres",
    };

    protected override IEnumerable<IHoverTip> AdditionalHoverTips
    {
        get
        {
            foreach (var tip in new[] { "MELOETTA_MOD_KEYWORD_EXTRA" }.ToHoverTips())
                yield return tip;
            yield return HoverTipFactory.FromPower<ConsonancePower>();
            yield return HoverTipFactory.Static(StaticHoverTip.Block);
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner?.Creature is not { } owner)
            return;

        var chance = AdditionalEffectChance.Resolve(base.DynamicVars["Chance"].BaseValue, owner);
        var rng = base.Owner.RunState.Rng.CombatCardSelection;

        if (rng.NextDouble() * 100.0 < (double)chance)
            await Consonance.Change(choiceContext, owner, (int)base.DynamicVars["Consonance"].BaseValue, this);

        if (rng.NextDouble() * 100.0 < (double)chance)
            await CreatureCmd.GainBlock(owner, base.DynamicVars.Block.BaseValue, ValueProp.Unpowered, cardPlay);

        if (rng.NextDouble() * 100.0 < (double)chance)
            await CardPileCmd.Draw(choiceContext, base.DynamicVars.Cards.BaseValue, base.Owner);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["Chance"].UpgradeValueBy(10m);
    }
}
