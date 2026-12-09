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

/// <summary>梦中歌唱：按场上最大睡眠回合总和获得音谐。</summary>
public sealed class DreamSong : ModCardTemplate
{
    public DreamSong() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/dream_song.tres",
    };

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get { yield return new IntVar("PerPoint", 15m); }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner?.Creature is not { } owner || base.CombatState == null)
            return;

        var total = base.CombatState.HittableEnemies.Sum(enemy => (int)(enemy.GetPower<MaxSleepTurnsPower>()?.Amount ?? 0m));
        if (total <= 0)
            return;

        var gain = (int)base.DynamicVars["PerPoint"].BaseValue * total;
        await Consonance.Change(choiceContext, owner, gain, this);
    }

    protected override void OnUpgrade()
    {
        base.EnergyCost.UpgradeBy(-1);
    }
}
