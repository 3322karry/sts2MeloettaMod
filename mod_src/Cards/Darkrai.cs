using System.Collections.Generic;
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

/// <summary>达克莱伊：对所有敌人造成伤害并使其睡眠。</summary>
public sealed class Darkrai : ModCardTemplate
{
    public Darkrai() : base(4, CardType.Skill, CardRarity.Rare, TargetType.AllEnemies) { }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/darkrai.tres",
    };

    public override IEnumerable<CardKeyword> CanonicalKeywords => IsUpgraded ? new[] { CardKeyword.Retain } : new CardKeyword[0];

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get { yield return new DamageVar(20m, ValueProp.Unpowered); }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner?.Creature is not { } owner || base.CombatState == null)
            return;

        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue)
            .FromCard(this)
            .TargetingAllOpponents(base.CombatState)
            .Execute(choiceContext);

        foreach (var enemy in base.CombatState.HittableEnemies)
        {
            await PowerCmd.Apply<SleepPower>(choiceContext, enemy, 3m, owner, this);
            await PowerCmd.Apply<MaxSleepTurnsPower>(choiceContext, enemy, 3m, owner, this);
        }
    }
}
