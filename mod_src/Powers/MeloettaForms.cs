using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using MeloettaMod.Characters;
using MeloettaMod.Patching;

namespace MeloettaMod.Powers;

/// <summary>
/// 形态结算的统一入口。
/// - 进入歌声：+1 能量（若由真实切换触发）
/// - 退出歌声：+1 力量
/// - 退出舞步：+5 格挡
/// 战斗开始时的初始形态用 <c>trigger: false</c> 静默放置，不结算进入/退出效果。
/// </summary>
public static class MeloettaForms
{
    public const decimal AriaEnterEnergy = 1m;
    public const decimal AriaExitStrength = 1m;
    public const decimal PirouetteExitBlock = 5m;

    public static bool IsAria(Creature creature) => creature.HasPower<AriaForm>();

    public static bool IsPirouette(Creature creature) => creature.HasPower<PirouetteForm>();

    public static async Task ApplyForm(PlayerChoiceContext choiceContext, Creature owner, bool pirouette,
        CardModel? source, bool trigger)
    {
        if (owner.CombatState == null)
            return;

        var multiplier = owner.HasPower<StarConcertPower>() ? 2m : 1m;
        var hasAria = IsAria(owner);
        var hasPirouette = IsPirouette(owner);
        if (pirouette ? hasPirouette : hasAria)
        {
            MeloettaVisuals.Apply(owner, pirouette);
            CardFramePatches.RefreshHandFrames();
            return;
        }

        if (hasAria)
        {
            await PowerCmd.Remove<AriaForm>(owner);
            if (trigger)
            {
                await PowerCmd.Apply<StrengthPower>(choiceContext, owner, AriaExitStrength * multiplier, owner, source);
                await SyncAllies(choiceContext, owner, pirouette: true, multiplier);
            }
        }

        if (hasPirouette)
        {
            await PowerCmd.Remove<PirouetteForm>(owner);
            if (trigger)
            {
                await CreatureCmd.GainBlock(owner, PirouetteExitBlock * multiplier, ValueProp.Unpowered, null);
                await SyncAllies(choiceContext, owner, pirouette: false, multiplier);
            }
        }

        if (pirouette)
        {
            await PowerCmd.Apply<PirouetteForm>(choiceContext, owner, 1m, owner, source);
            MeloettaVisuals.Apply(owner, true);
            CardFramePatches.RefreshHandFrames();
            if (trigger)
                MeloettaFormVfx.Play(owner, true);
            MeloettaEnergyOrb.Apply(owner, true);
            if (trigger && owner.Player != null)
                MeloettaMod.Cards.NimbasaCity.ReduceHandCosts(owner.Player);
            return;
        }

        await PowerCmd.Apply<AriaForm>(choiceContext, owner, 1m, owner, source);
        if (trigger && owner.Player != null)
            await PlayerCmd.GainEnergy(AriaEnterEnergy * multiplier, owner.Player);
        MeloettaVisuals.Apply(owner, false);
        CardFramePatches.RefreshHandFrames();
        if (trigger)
            MeloettaFormVfx.Play(owner, false);
        MeloettaEnergyOrb.Apply(owner, false);
    }

    private static async Task SyncAllies(PlayerChoiceContext choiceContext, Creature owner, bool pirouette, decimal multiplier)
    {
        if (owner.Player == null || owner.CombatState == null || !owner.HasPower<FormSyncPower>())
            return;

        foreach (var ally in owner.CombatState.Players.Where(p => p != owner.Player))
        {
            if (pirouette)
            {
                await PowerCmd.Apply<StrengthPower>(choiceContext, ally.Creature, AriaExitStrength * multiplier, owner, null);
            }
            else
            {
                await CreatureCmd.GainBlock(ally.Creature, PirouetteExitBlock * multiplier, ValueProp.Unpowered, null);
                await PlayerCmd.GainEnergy(AriaEnterEnergy * multiplier, ally);
            }
        }
    }

    /// <summary>按当前音谐值同步形态（会结算进入/退出效果）。</summary>
    public static Task SyncToConsonance(PlayerChoiceContext choiceContext, Creature owner, CardModel? source)
    {
        var pirouette = !Consonance.IsAriaValue(Consonance.Get(owner));
        return ApplyForm(choiceContext, owner, pirouette, source, trigger: true);
    }
}

