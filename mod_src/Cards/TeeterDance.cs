using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MeloettaMod.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>
/// 摇晃舞（Teeter Dance）：给予所有敌人 1 层虚弱；处于舞步形态时再给予 1 层易伤。
/// </summary>
public sealed class TeeterDance : ModCardTemplate
{
    public TeeterDance()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.AllEnemies)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new IntVar("Weak", 1m);
            yield return new IntVar("Vulnerable", 1m);
        }
    }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/teeter_dance.tres",
    };

    protected override IEnumerable<IHoverTip> AdditionalHoverTips
    {
        get
        {
            yield return HoverTipFactory.FromPower<WeakPower>();
            yield return HoverTipFactory.FromPower<VulnerablePower>();
            yield return HoverTipFactory.FromPower<PirouetteForm>();
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var combatState = base.CombatState;
        if (combatState == null)
            return;

        var enemies = combatState.Enemies.Where(enemy => enemy.IsAlive).ToList();
        var weak = base.DynamicVars["Weak"].BaseValue;

        foreach (var enemy in enemies)
            await PowerCmd.Apply<WeakPower>(choiceContext, enemy, weak, base.Owner.Creature, this);

        if (!MeloettaForms.IsPirouette(base.Owner.Creature))
            return;

        var vulnerable = base.DynamicVars["Vulnerable"].BaseValue;
        foreach (var enemy in enemies.Where(enemy => enemy.IsAlive))
            await PowerCmd.Apply<VulnerablePower>(choiceContext, enemy, vulnerable, base.Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["Weak"].UpgradeValueBy(1m);
        base.DynamicVars["Vulnerable"].UpgradeValueBy(1m);
    }
}
