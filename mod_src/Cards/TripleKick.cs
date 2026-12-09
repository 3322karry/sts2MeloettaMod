using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MeloettaMod.Mechanics;
using MeloettaMod.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>三连踢：4 伤害；舞步形态追加 5、6 伤害。</summary>
public sealed class TripleKick : ModCardTemplate
{
    public TripleKick() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/triple_kick.tres",
    };

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new DamageVar(4m, ValueProp.Move);
            yield return new IntVar("Kick2", 5m);
            yield return new IntVar("Kick3", 6m);
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target is not { } target)
            return;

        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue)
            .FromCard(this).Targeting(target).WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);

        if (!MeloettaForms.IsPirouette(base.Owner?.Creature!))
            return;

        await DamageCmd.Attack(base.DynamicVars["Kick2"].BaseValue)
            .FromCard(this).Targeting(target).WithHitFx("vfx/vfx_attack_blunt").Execute(choiceContext);
        await DamageCmd.Attack(base.DynamicVars["Kick3"].BaseValue)
            .FromCard(this).Targeting(target).WithHitFx("vfx/vfx_attack_blunt").Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(1m);
        base.DynamicVars["Kick2"].UpgradeValueBy(1m);
        base.DynamicVars["Kick3"].UpgradeValueBy(1m);
    }
}
