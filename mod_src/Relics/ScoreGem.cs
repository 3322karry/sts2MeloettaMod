using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MeloettaMod.Cards;
using MeloettaMod.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Relics;

/// <summary>
/// 乐谱宝石 / 全谱宝石的共用逻辑：
/// 战斗开始时确认歌声形态；第一个玩家回合选择升调或降调，
/// 之后每个玩家回合按方向 ±5 音谐；全谱宝石在每个回合可以再做一次 ±5 选择。
/// </summary>
public abstract class ScoreGemBase : ModRelicTemplate
{
    protected abstract bool FullScore { get; }

    protected abstract string ArtStem { get; }

    public override RelicRarity Rarity => RelicRarity.Starter;

    public override RelicAssetProfile AssetProfile => new()
    {
        IconPath = $"res://MeloettaMod/icons/relics/{ArtStem}.tres",
        IconOutlinePath = $"res://MeloettaMod/icons/relics/{ArtStem}_outline.tres",
        BigIconPath = $"res://MeloettaMod/icons/relics/{ArtStem}.tres",
    };

    public override async Task BeforeCombatStart()
    {
        if (base.Owner == null)
            return;

        var choiceContext = new ThrowingPlayerChoiceContext();
        var creature = base.Owner.Creature;
        await Consonance.Set(choiceContext, creature, 0, null);
        await PowerCmd.Apply<TurnTrackerPower>(choiceContext, creature, 1m, creature, null);
        await MeloettaForms.ApplyForm(choiceContext, creature, pirouette: false, source: null, trigger: false);
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (base.Owner == null || player != base.Owner)
            return;

        var creature = player.Creature;
        if (creature.CombatState == null)
            return;

        var directionKnown = creature.HasPower<ToneUpPower>() || creature.HasPower<ToneDownPower>();
        if (!directionKnown)
        {
            var up = await ToneChoice.AskDirection(choiceContext, player);
            if (up == null)
                return;

            var startValue = up.Value ? 0 : Consonance.PirouetteStartValue;
            await Consonance.Set(choiceContext, creature, startValue, null);
            await MeloettaForms.ApplyForm(choiceContext, creature, !Consonance.IsAriaValue(startValue),
                source: null, trigger: false);
            await ToneChoice.SetDirection(choiceContext, creature, up.Value);
        }

        var delta = creature.HasPower<ToneUpPower>() ? 5 : creature.HasPower<ToneDownPower>() ? -5 : 0;
        if (delta != 0)
            await Consonance.Change(choiceContext, creature, delta, null);

        if (!FullScore)
            return;

        var extra = await ToneChoice.AskPitch(choiceContext, player);
        if (extra != null)
            await Consonance.Change(choiceContext, creature, extra.Value ? 5 : -5, null);
    }
}

/// <summary>乐谱宝石：战斗开始时选择走向，之后每回合 ±5 音谐。</summary>
public sealed class ScoreGem : ScoreGemBase
{
    protected override bool FullScore => false;

    protected override string ArtStem => "score_gem";
}

/// <summary>全谱宝石：欧洛巴斯将乐谱宝石升级后的形态，每回合可以再调音一次。</summary>
public sealed class FullScoreGem : ScoreGemBase
{
    protected override bool FullScore => true;

    protected override string ArtStem => "full_score_gem";
}



