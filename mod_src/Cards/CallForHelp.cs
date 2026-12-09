using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MeloettaMod.Powers;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>求援：手牌中每张牌 +Replay 和支援者关键词。</summary>
public sealed class CallForHelp : ModCardTemplate
{
    public CallForHelp() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/call_for_help.tres",
    };

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new IntVar("Replay", 2m);
        }
    }

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner == null)
            return Task.CompletedTask;

        var replay = (int)base.DynamicVars["Replay"].BaseValue;
        foreach (var card in PileType.Hand.GetPile(base.Owner).Cards.ToList())
        {
            card.BaseReplayCount += replay;
            card.AddModKeyword(TurnTrackerPower.SupporterKeywordId);
        }

        return Task.CompletedTask;
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["Replay"].UpgradeValueBy(1m);
    }
}

