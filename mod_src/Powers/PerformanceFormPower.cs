using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MeloettaMod.Cards;
using MeloettaMod.Mechanics;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Powers;

/// <summary>表演形态：本场战斗每打出一张牌，独立判定 30% +15 音谐 / 30% -15 音谐（天恩可翻倍概率）。</summary>
public sealed class PerformanceFormPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerAssetProfile AssetProfile => new()
    {
        IconPath = "res://MeloettaMod/icons/powers/performance_form.tres",
        BigIconPath = "res://MeloettaMod/icons/powers/performance_form.tres",
    };

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card is PerformanceForm)
            return;
        if (cardPlay.Card.Owner != base.Owner?.Player)
            return;

        var owner = base.Owner!;
        var chance = AdditionalEffectChance.Resolve(30m, owner);
        var rng = owner.Player!.RunState.Rng.CombatCardSelection;

        if (rng.NextDouble() * 100.0 < (double)chance)
            await Consonance.Change(choiceContext, owner, 15, null);

        if (rng.NextDouble() * 100.0 < (double)chance)
            await Consonance.Change(choiceContext, owner, -15, null);
    }
}
