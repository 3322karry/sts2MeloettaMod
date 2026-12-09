using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MeloettaMod.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Relics;

public sealed class SleepSpray : ModRelicTemplate
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override RelicAssetProfile AssetProfile => new(
        "res://MeloettaMod/icons/relics/sleep_spray.tres",
        "res://MeloettaMod/icons/relics/sleep_spray_outline.tres",
        "res://MeloettaMod/icons/relics/sleep_spray.tres");

#if GAME_113
    public override async Task AfterDeath(PlayerChoiceContext choiceContext, Creature creature, CardModel? source,
        bool wasRemovalPrevented, float deathAnimLength)
#else
    public override async Task AfterDeath(PlayerChoiceContext choiceContext, Creature creature,
        bool wasRemovalPrevented, float deathAnimLength)
#endif
    {
        if (wasRemovalPrevented || base.Owner?.Creature?.CombatState is not { } combat)
            return;

        var sleep = creature.GetPower<SleepPower>();
        if (sleep == null || sleep.Amount <= 0m || creature.Player != null)
            return;

        var targets = combat.HittableEnemies.Where(e => e != creature && !e.HasPower<SleepPower>()).ToList();
        if (targets.Count == 0)
            return;

        var target = targets[base.Owner.RunState.Rng.CombatTargets.NextInt(targets.Count)];
        var turns = (int)sleep.Amount;
        await PowerCmd.Apply<SleepPower>(choiceContext, target, turns, base.Owner.Creature, null);
        await PowerCmd.Apply<MaxSleepTurnsPower>(choiceContext, target, turns, base.Owner.Creature, null);
    }
}
