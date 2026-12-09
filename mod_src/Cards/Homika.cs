using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>霍米加：将最多 3 张手牌变化为毒音爆；支援者。</summary>
public sealed class Homika : SupporterCardTemplate
{
    public Homika() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/homika.tres",
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner == null || base.CombatState == null)
            return;

        var picked = await CardSelectCmd.FromHand(choiceContext, base.Owner,
            new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, 0, 3), null, this);
        foreach (var card in picked)
        {
            var replacement = base.CombatState.CreateCard<PoisonBoomburst>(base.Owner);
            if (IsUpgraded)
            {
                replacement.UpgradeInternal();
                replacement.FinalizeUpgradeInternal();
            }

            await CardCmd.Transform(card, replacement);
        }
    }
}
