using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using MeloettaMod.Mechanics;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Powers;

/// <summary>湿润之声：本回合获得音谐时获得 Amount 格挡；玩家回合结束时移除。</summary>
public sealed class MoistVoicePower : ModPowerTemplate, IConsonanceChangeListener
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerAssetProfile AssetProfile => new()
    {
        IconPath = "res://MeloettaMod/icons/powers/moist_voice.tres",
        BigIconPath = "res://MeloettaMod/icons/powers/moist_voice.tres",
    };

    public async Task OnConsonanceChanged(PlayerChoiceContext choiceContext, Creature owner, int delta, CardModel? source)
    {
        if (owner != base.Owner || delta <= 0)
            return;

        await CreatureCmd.GainBlock(owner, base.Amount, ValueProp.Unpowered, null);
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side == CombatSide.Player && base.Owner != null && participants.Contains(base.Owner))
            await PowerCmd.Remove(this);
    }
}

