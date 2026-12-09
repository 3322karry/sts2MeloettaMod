using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MeloettaMod.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>哈欠：若目标意图为攻击，其下回合结束时睡眠。</summary>
public sealed class Yawn : ModCardTemplate
{
    public Yawn() : base(2, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy) { }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/yawn.tres",
    };

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Ethereal, CardKeyword.Exhaust };

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get { yield return new IntVar("Sleep", 1m); }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        if (base.Owner?.Creature is not { } owner)
            return;

        var target = cardPlay.Target;
        var attacking = target.Monster?.NextMove?.Intents.Any(i => i.IntentType == IntentType.Attack) == true;
        if (!attacking)
            return;

        await PowerCmd.Apply<YawnSleepPower>(choiceContext, target, base.DynamicVars["Sleep"].BaseValue, owner, this);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["Sleep"].UpgradeValueBy(1m);
    }
}
