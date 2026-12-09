using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MeloettaMod.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>羽毛舞：目标失去 4 点临时力量；舞步形态下其他敌人再失去 2 点。</summary>
public sealed class FeatherDance : ModCardTemplate
{
    public FeatherDance() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new IntVar("Strength", 4m);
            yield return new IntVar("OtherStrength", 2m);
        }
    }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/feather_dance.tres",
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        if (base.Owner?.Creature is not { } owner)
            return;

        await PowerCmd.Apply<FeatherDanceStrengthPower>(
            choiceContext, cardPlay.Target, base.DynamicVars["Strength"].BaseValue, owner, this);

        if (!MeloettaForms.IsPirouette(owner))
            return;

        var others = base.CombatState.HittableEnemies.Where(enemy => enemy != cardPlay.Target);
        foreach (var enemy in others)
        {
            await PowerCmd.Apply<FeatherDanceStrengthPower>(
                choiceContext, enemy, base.DynamicVars["OtherStrength"].BaseValue, owner, this);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["Strength"].UpgradeValueBy(1m);
        base.DynamicVars["OtherStrength"].UpgradeValueBy(1m);
    }
}
