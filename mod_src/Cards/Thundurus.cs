using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;
using MeloettaMod.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>雷电云：保留、消耗；5 伤害 3 次，本回合每失去 1 点音谐多 1 次。</summary>
public sealed class Thundurus : ModCardTemplate
{
    public Thundurus() : base(2, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    public override CardPoolModel Pool => ModelDb.CardPool<ColorlessCardPool>();

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/thundurus.tres",
    };

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new DamageVar(5m, ValueProp.Move);
            yield return new IntVar("Hits", 3m);
        }
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        new[] { CardKeyword.Retain, CardKeyword.Exhaust };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target is not { } target || base.Owner?.Creature is not { } owner)
            return;

        var hits = (int)base.DynamicVars["Hits"].BaseValue + TurnTrackerPower.ConsonanceLost(owner);
        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue)
            .WithHitCount(hits)
            .FromCard(this).Targeting(target).WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(1m);
    }
}
