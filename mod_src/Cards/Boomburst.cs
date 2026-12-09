using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using MeloettaMod.Mechanics;
using MeloettaMod.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>爆音波：全体 5 伤害，随机消耗一张手牌并获得其费用 10 倍音谐；升级后改为自选。</summary>
public sealed class Boomburst : ModCardTemplate
{
    public Boomburst() : base(1, CardType.Attack, CardRarity.Common, TargetType.AllEnemies)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new DamageVar(5m, ValueProp.Move);
            yield return new IntVar("Chance", 15m);
            yield return new IntVar("Bonus", 8m);
        }
    }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/boomburst.tres",
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner?.Creature is not { } owner)
            return;

        var aria = MeloettaForms.IsAria(owner);

        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue)
            .FromCard(this)
            .TargetingAllOpponents(base.CombatState)
            .WithHitFx("vfx/vfx_attack_blunt")
            .Execute(choiceContext);

        var hand = PileType.Hand.GetPile(base.Owner).Cards.ToList();
        if (hand.Count > 0)
        {
            CardModel? exhausted;
            if (IsUpgraded)
            {
                exhausted = (await CardSelectCmd.FromHand(
                    context: choiceContext,
                    player: base.Owner,
                    prefs: new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 1),
                    filter: null,
                    source: this)).FirstOrDefault();
            }
            else
            {
                exhausted = hand[base.Owner.RunState.Rng.CombatCardSelection.NextInt(hand.Count)];
            }

            if (exhausted != null)
            {
                var cost = System.Math.Max(0, exhausted.EnergyCost.GetWithModifiers(CostModifiers.All));
                await CardCmd.Exhaust(choiceContext, exhausted);
                await Consonance.Change(choiceContext, owner, cost * 10, this);
            }
        }

        if (!aria)
            return;

        var chance = AdditionalEffectChance.Resolve(base.DynamicVars["Chance"].BaseValue, owner);
        var rng = base.Owner.RunState.Rng.CombatCardSelection;
        if (rng.NextDouble() * 100.0 >= (double)chance)
            return;

        await DamageCmd.Attack(base.DynamicVars["Bonus"].BaseValue)
            .FromCard(this)
            .TargetingAllOpponents(base.CombatState)
            .WithHitFx("vfx/vfx_attack_blunt")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(1m);
    }
}
