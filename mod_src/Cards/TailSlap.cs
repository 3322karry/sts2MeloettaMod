using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>扫尾拍打：2 段 2 伤害，追加 3 次 30% 的 2 伤害。</summary>
public sealed class TailSlap : ModCardTemplate
{
    public TailSlap() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/tail_slap.tres",
    };

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new DamageVar(2m, ValueProp.Move);
            yield return new IntVar("ExtraDamage", 2m);
            yield return new IntVar("Chance", 30m);
        }
    }

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        new[] { "MELOETTA_MOD_KEYWORD_EXTRA" }.ToHoverTips();

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target == null || base.Owner?.Creature is not { } owner)
            return;

        for (var i = 0; i < 2; i++)
        {
            await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue)
                .FromCard(this)
                .Targeting(cardPlay.Target)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(choiceContext);
        }

        var rng = owner.CombatState!.RunState.Rng.CombatCardSelection;
        var chance = (double)base.DynamicVars["Chance"].BaseValue;
        var extra = base.DynamicVars["ExtraDamage"].BaseValue;
        for (var i = 0; i < 3; i++)
        {
            if (rng.NextDouble() * 100.0 >= chance)
                continue;

            await DamageCmd.Attack(extra)
                .FromCard(this)
                .Targeting(cardPlay.Target)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(1m);
        base.DynamicVars["ExtraDamage"].UpgradeValueBy(1m);
    }
}

