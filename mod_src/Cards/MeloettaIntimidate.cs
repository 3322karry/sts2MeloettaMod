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

/// <summary>震慑（衍生）：0 费，5% 击晕目标；升级 8%。不会加入商店卡池。</summary>
public sealed class MeloettaIntimidate : ModCardTemplate
{
    public MeloettaIntimidate() : base(0, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get { yield return new IntVar("Chance", 5m); }
    }

    public override CardPoolModel Pool => ModelDb.CardPool<MegaCrit.Sts2.Core.Models.CardPools.ColorlessCardPool>();

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/intimidate.tres",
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

        await CreatureCmd.Stun(cardPlay.Target, (_) => Task.CompletedTask);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["Chance"].UpgradeValueBy(3m);
    }
}

