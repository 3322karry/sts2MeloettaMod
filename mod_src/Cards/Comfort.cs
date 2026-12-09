using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

public sealed class Comfort : ModCardTemplate
{
    public Comfort() : base(2, CardType.Skill, CardRarity.Common, TargetType.AnyAlly) { }

    public override CardPoolModel Pool => ModelDb.CardPool<CardPools.MeloettaCardPool>();

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/comfort.tres",
    };

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Exhaust };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target == null || base.Owner?.Creature is not { } owner)
            return;

        await CopyBuffs(choiceContext, owner, cardPlay.Target);

        if (!IsUpgraded || base.CombatState == null)
            return;

        foreach (var ally in base.CombatState.Players.Where(p => p != base.Owner).Select(p => p.Creature))
        {
            if (ally != cardPlay.Target)
                await CopyBuffs(choiceContext, owner, ally);
        }
    }

    private async Task CopyBuffs(PlayerChoiceContext ctx, Creature owner, Creature target)
    {
        await Copy<StrengthPower>(ctx, owner, target);
        await Copy<DexterityPower>(ctx, owner, target);
        await Copy<ArtifactPower>(ctx, owner, target);
        await Copy<ThornsPower>(ctx, owner, target);
        await Copy<RegenPower>(ctx, owner, target);
        await Copy<BufferPower>(ctx, owner, target);
    }

    private async Task Copy<T>(PlayerChoiceContext ctx, Creature owner, Creature target) where T : PowerModel
    {
        var power = owner.GetPower<T>();
        if (power != null && power.Amount > 0m)
            await PowerCmd.Apply<T>(ctx, target, power.Amount, owner, this);
    }
}
