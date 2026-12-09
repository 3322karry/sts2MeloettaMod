using System;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using MeloettaMod.Mechanics;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Powers;

/// <summary>美声鼓舞：盟友的攻击牌有几率造成 1.5 倍伤害。</summary>
public sealed class BelCantoPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerAssetProfile AssetProfile => new()
    {
        IconPath = "res://MeloettaMod/icons/powers/bel_canto.tres",
        BigIconPath = "res://MeloettaMod/icons/powers/bel_canto.tres",
    };

#if GAME_113 || GAME_111
    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props, Creature? dealer,
        CardModel? cardSource, CardPlay? cardPlay)
#else
    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props, Creature? dealer,
        CardModel? cardSource)
#endif
    {
        if (dealer != base.Owner || cardSource == null || cardSource.Type != CardType.Attack || base.Amount <= 0m)
            return 1m;

        var owner = base.Owner;
        if (owner?.Player == null)
            return 1m;

        var chance = AdditionalEffectChance.Resolve(base.Amount, owner);
        var roll = owner.Player.RunState.Rng.CombatCardSelection.NextDouble() * 100.0;
        return roll < (double)chance ? 1.5m : 1m;
    }
}
