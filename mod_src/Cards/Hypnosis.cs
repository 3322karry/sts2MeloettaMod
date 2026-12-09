using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MeloettaMod.Mechanics;
using MeloettaMod.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>催眠术：35% 使目标睡眠 1 回合；舞步形态改为睡眠 3 回合。</summary>
public sealed class Hypnosis : ModCardTemplate
{
    public Hypnosis() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new IntVar("Chance", 35m);
            yield return new IntVar("Sleep", 1m);
            yield return new IntVar("PirouetteSleep", 3m);
        }
    }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/hypnosis.tres",
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        if (base.Owner?.Creature is not { } owner)
            return;

        var chance = AdditionalEffectChance.Resolve(base.DynamicVars["Chance"].BaseValue, owner);
        var rng = base.Owner.RunState.Rng.CombatCardSelection;
        if (rng.NextDouble() * 100.0 >= (double)chance)
            return;

        var turns = MeloettaForms.IsPirouette(owner)
            ? base.DynamicVars["PirouetteSleep"].BaseValue
            : base.DynamicVars["Sleep"].BaseValue;

        await PowerCmd.Apply<SleepPower>(choiceContext, cardPlay.Target, turns, owner, this);
        await PowerCmd.Apply<MaxSleepTurnsPower>(choiceContext, cardPlay.Target, turns, owner, this);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["Chance"].UpgradeValueBy(15m);
    }
}
