using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using MeloettaMod.Mechanics;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Powers;

/// <summary>王者之证：每次造成伤害时，视为对目标打出「震慑」（X% 概率击晕，X = 本能力层数）。</summary>
public sealed class KingsRockPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerAssetProfile AssetProfile => new()
    {
        IconPath = "res://MeloettaMod/icons/powers/kings_rock.tres",
        BigIconPath = "res://MeloettaMod/icons/powers/kings_rock.tres",
    };

    public override async Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature? dealer, DamageResult result,
        ValueProp props, Creature target, CardModel? cardSource)
    {
        if (dealer != base.Owner || result.TotalDamage <= 0m)
            return;

        var chance = AdditionalEffectChance.Resolve(base.Amount, base.Owner!);
        var rng = base.Owner!.Player!.RunState.Rng.CombatCardSelection;
        if (rng.NextDouble() * 100.0 >= (double)chance)
            return;

        await CreatureCmd.Stun(target, (_) => Task.CompletedTask);
    }
}
