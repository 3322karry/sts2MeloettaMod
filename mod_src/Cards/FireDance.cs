using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using MeloettaMod.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>火之舞：造成 16 伤害；舞步形态下 +1 能量、+2 力量。</summary>
public sealed class FireDance : ModCardTemplate
{
    public FireDance() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/fire_dance.tres",
    };

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get { yield return new DamageVar(16m, ValueProp.Move); }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner?.Creature is not { } owner || cardPlay.Target == null)
            return;

        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue)
            .FromCard(this)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        if (MeloettaForms.IsPirouette(owner))
        {
            if (owner.Player != null)
                await PlayerCmd.GainEnergy(1m, owner.Player);

            await PowerCmd.Apply<StrengthPower>(choiceContext, owner, 2m, owner, this);
        }
    }

    protected override void OnUpgrade() => base.EnergyCost.UpgradeBy(-1);
}
