using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using MeloettaMod.Mechanics;
using STS2RitsuLib.Scaffolding.Content;

using MeloettaMod.Powers;

namespace MeloettaMod.Cards;

/// <summary>毒音爆：+10 音谐，3 伤害；虚无、消耗；追加 40% 5 中毒。</summary>
public sealed class PoisonBoomburst : ModCardTemplate
{
    public PoisonBoomburst() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    public override CardPoolModel Pool => ModelDb.CardPool<ColorlessCardPool>();

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/poison_boomburst.tres",
    };

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new DamageVar(3m, ValueProp.Move);
            yield return new IntVar("Consonance", 10m);
            yield return new IntVar("Chance", 40m);
            yield return new IntVar("Poison", 5m);
        }
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        new[] { CardKeyword.Ethereal, CardKeyword.Exhaust };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target is not { } target || base.Owner?.Creature is not { } owner)
            return;

        await Consonance.Change(choiceContext, owner, (int)base.DynamicVars["Consonance"].BaseValue, this);
        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue)
            .FromCard(this).Targeting(target).WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);

        var chance = AdditionalEffectChance.Resolve(base.DynamicVars["Chance"].BaseValue, owner);
        var rng = base.Owner.RunState.Rng.CombatCardSelection;
        if (rng.NextDouble() * 100.0 < (double)chance)
            await PowerCmd.Apply<PoisonPower>(choiceContext, target, base.DynamicVars["Poison"].BaseValue, owner, this);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(1m);
        base.DynamicVars["Poison"].UpgradeValueBy(1m);
    }
}
