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

/// <summary>艾莉丝：从 3 张支援者牌中选一张加入手牌并保留；支援者。</summary>
public sealed class Alicia : SupporterCardTemplate
{
    public Alicia() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/alicia.tres",
    };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner is not { } owner || base.CombatState == null)
            return;

        var rng = owner.RunState.Rng.CombatCardSelection;
        var indices = new List<int>();
        while (indices.Count < 3)
        {
            var pick = rng.NextInt(12);
            if (!indices.Contains(pick))
                indices.Add(pick);
        }

        var choices = indices.Select(i => CreateSupporter(i, owner)).ToList();
        var chosen = await CardSelectCmd.FromChooseACardScreen(choiceContext, choices, owner);
        if (chosen == null)
            return;

        if (IsUpgraded)
        {
            chosen.UpgradeInternal();
            chosen.FinalizeUpgradeInternal();
        }

        chosen.AddKeyword(CardKeyword.Retain);
        await CardPileCmd.AddGeneratedCardsToCombat(new[] { chosen }, PileType.Hand, owner);
    }

    private CardModel CreateSupporter(int index, Player owner)
    {
        var cs = base.CombatState!;
        return index switch
        {
            0 => cs.CreateCard<Youngster>(owner),
            1 => cs.CreateCard<Nemona>(owner),
            2 => cs.CreateCard<ProfessorsResearch>(owner),
            3 => cs.CreateCard<KantoNative>(owner),
            4 => cs.CreateCard<OfficerJenny>(owner),
            5 => cs.CreateCard<NurseJoy>(owner),
            6 => cs.CreateCard<Lisya>(owner),
            7 => cs.CreateCard<Fuuro>(owner),
            8 => cs.CreateCard<N>(owner),
            9 => cs.CreateCard<Touko>(owner),
            10 => cs.CreateCard<Homika>(owner),
            _ => cs.CreateCard<DaigoCollection>(owner),
        };
    }
}
