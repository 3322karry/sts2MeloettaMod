using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MeloettaMod.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>召集：所有敌人各获得 3 次随机 5 层虚弱/易伤/中毒；歌声形态额外 3 次；消耗。</summary>
public sealed class Gather : ModCardTemplate
{
    public Gather() : base(3, CardType.Skill, CardRarity.Rare, TargetType.AllEnemies)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Exhaust };

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/gather.tres",
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner?.Creature is not { } owner)
            return;

        var times = 3 + (MeloettaForms.IsAria(owner) ? 3 : 0);
        var rng = base.Owner.RunState.Rng.CombatCardSelection;

        foreach (var enemy in base.CombatState.HittableEnemies)
        {
            for (var i = 0; i < times; i++)
            {
                switch (rng.NextInt(3))
                {
                    case 0:
                        await PowerCmd.Apply<WeakPower>(choiceContext, enemy, 5m, owner, this);
                        break;
                    case 1:
                        await PowerCmd.Apply<VulnerablePower>(choiceContext, enemy, 5m, owner, this);
                        break;
                    default:
                        await PowerCmd.Apply<PoisonPower>(choiceContext, enemy, 5m, owner, this);
                        break;
                }
            }
        }
    }

    protected override void OnUpgrade()
    {
        base.EnergyCost.UpgradeBy(-1);
    }
}
