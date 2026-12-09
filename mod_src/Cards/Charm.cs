using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MeloettaMod.Mechanics;
using MeloettaMod.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>魅惑：最多消耗 10 音谐，每点给予 1 层虚弱；追加 20% 再减 1 力量；歌声形态每点再给 1 层虚弱。</summary>
public sealed class Charm : ModCardTemplate
{
    public Charm() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get { yield return new IntVar("Chance", 20m); }
    }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/charm.tres",
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        if (base.Owner?.Creature is not { } owner)
            return;

        var aria = MeloettaForms.IsAria(owner);
        var amount = Math.Min(10, Consonance.Get(owner));
        if (amount > 0)
        {
            await Consonance.Change(choiceContext, owner, -amount, this);
            var weak = amount * (aria ? 2 : 1);
            await PowerCmd.Apply<WeakPower>(choiceContext, cardPlay.Target, weak, owner, this);
        }

        var chance = AdditionalEffectChance.Resolve(base.DynamicVars["Chance"].BaseValue, owner);
        var rng = base.Owner.RunState.Rng.CombatCardSelection;
        if (rng.NextDouble() * 100.0 < (double)chance)
            await PowerCmd.Apply<StrengthPower>(choiceContext, cardPlay.Target, -1m, owner, this);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["Chance"].UpgradeValueBy(10m);
    }
}
