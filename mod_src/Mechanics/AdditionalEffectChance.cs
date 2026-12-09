using System;
using System.Linq;
using MegaCrit.Sts2.Core.Entities.Creatures;

namespace MeloettaMod.Mechanics;

/// <summary>
/// 「追加」效果的概率修正钩子。能力 / 遗物 / 其他模型实现该接口后，
/// 会按 <see cref="AdditionalEffectChance.Resolve" /> 的顺序修正追加概率。
/// </summary>
public interface IAdditionalEffectChanceModifier
{
    decimal ModifyAdditionalEffectChance(decimal chance, Creature owner);
}

/// <summary>追加效果概率的解析入口：基础概率 → 依次应用修正 → 限制在 0~100。</summary>
public static class AdditionalEffectChance
{
    public static decimal Resolve(decimal baseChance, Creature owner)
    {
        var chance = baseChance;
        foreach (var modifier in owner.Powers.OfType<IAdditionalEffectChanceModifier>())
            chance = modifier.ModifyAdditionalEffectChance(chance, owner);

        return Math.Clamp(chance, 0m, 100m);
    }
}
