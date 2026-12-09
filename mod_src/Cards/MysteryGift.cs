using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>神秘礼物：从 4 张随机技能牌中选一张加入手牌，本回合费用为 0。</summary>
public sealed class MysteryGift : ModCardTemplate
{
    public MysteryGift() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/mystery_gift.tres",
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner is not { } owner || base.CombatState == null)
            return;

        var rng = owner.RunState.Rng.CombatCardSelection;
        var indices = new List<int>();
        while (indices.Count < 4)
        {
            var pick = rng.NextInt(12);
            if (!indices.Contains(pick))
                indices.Add(pick);
        }

        var choices = indices.Select(i => CreateSkill(i, owner)).ToList();
        var chosen = await CardSelectCmd.FromChooseACardScreen(choiceContext, choices, owner);
        if (chosen == null)
            return;

        if (IsUpgraded)
        {
            chosen.UpgradeInternal();
            chosen.FinalizeUpgradeInternal();
        }

        var cost = chosen.EnergyCost.GetWithModifiers(CostModifiers.All);
        if (cost > 0)
            chosen.EnergyCost.UpgradeBy(-cost);

        await CardPileCmd.AddGeneratedCardsToCombat(new[] { chosen }, PileType.Hand, owner);
    }

    private CardModel CreateSkill(int index, Player owner)
    {
        var cs = base.CombatState!;
        return index switch
        {
            0 => cs.CreateCard<WhiteWhistle>(owner),
            1 => cs.CreateCard<Nemona>(owner),
            2 => cs.CreateCard<Youngster>(owner),
            3 => cs.CreateCard<ProfessorsResearch>(owner),
            4 => cs.CreateCard<Library>(owner),
            5 => cs.CreateCard<FeatherDance>(owner),
            6 => cs.CreateCard<VictoryDance>(owner),
            7 => cs.CreateCard<Hypnosis>(owner),
            8 => cs.CreateCard<Gather>(owner),
            9 => cs.CreateCard<QuickSwitch>(owner),
            10 => cs.CreateCard<FlyingCloudCity>(owner),
            _ => cs.CreateCard<NimbasaCity>(owner),
        };
    }
}
