using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Runs;
using MeloettaMod.Characters;
using MeloettaMod.UI;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Events;

public sealed class BattleFactory : ModEventTemplate
{
    public override bool IsAllowed(IRunState runState) =>
        runState.Players.All(p => p.Character is Meloetta);

    protected override IReadOnlyList<EventOption> GenerateInitialOptions() =>
    [
        new EventOption(this, EnterFactory, "MELOETTA_MOD_EVENT_BATTLE_FACTORY.pages.INITIAL.options.ENTER"),
        new EventOption(this, Leave, "MELOETTA_MOD_EVENT_BATTLE_FACTORY.pages.INITIAL.options.LEAVE"),
    ];

    private async Task EnterFactory()
    {
        await BattleFactoryOverlay.Run();
    }

    private async Task Leave()
    {
        if (base.Owner != null)
            await PlayerCmd.GainGold(20m, base.Owner);
    }
}
