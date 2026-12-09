using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using MeloettaMod.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>食梦：目标睡眠时造成伤害并回复一半。</summary>
public sealed class DreamEater : ModCardTemplate
{
    public DreamEater() : base(0, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) { }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/dream_eater.tres",
    };

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get { yield return new DamageVar(20m, ValueProp.Move); }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        if (base.Owner?.Creature is not { } owner || !cardPlay.Target.HasPower<SleepPower>())
            return;

        var result = await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue)
            .FromCard(this)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        var dealt = result.Results.Sum(hit => hit.Sum(r => r.TotalDamage));
        if (dealt > 0m)
            await CreatureCmd.Heal(owner, dealt / 2m);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(10m);
    }
}
