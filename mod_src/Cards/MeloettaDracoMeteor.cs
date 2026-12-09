using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>流星群：对全体造成 7 次 4 伤害，自减 2 力量。</summary>
public sealed class MeloettaDracoMeteor : ModCardTemplate
{
    public MeloettaDracoMeteor() : base(2, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies)
    {
    }

    public override CardPoolModel Pool => ModelDb.CardPool<ColorlessCardPool>();

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/draco_meteor.tres",
    };

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new DamageVar(4m, ValueProp.Move);
            yield return new IntVar("Hits", 7m);
            yield return new IntVar("StrengthLoss", 2m);
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner?.Creature is not { } owner)
            return;

        var hits = (int)base.DynamicVars["Hits"].BaseValue;
        for (var i = 0; i < hits; i++)
            await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue)
                .FromCard(this).TargetingAllOpponents(base.CombatState).WithHitFx("vfx/vfx_attack_slash").Execute(choiceContext);

        await PowerCmd.Apply<StrengthPower>(choiceContext, owner, -base.DynamicVars["StrengthLoss"].BaseValue, owner, this);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["Hits"].UpgradeValueBy(2m);
    }
}

