using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MeloettaMod.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>
/// 宝可梦之笛：获得 25 点音谐，将一张「醒来的卡比兽」加入手牌。
/// 歌声形态：再加入一张。升级后加入的是「醒来的卡比兽+」。
/// </summary>
public sealed class PokeFlute : ModCardTemplate
{
    public PokeFlute()
        : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Exhaust };

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get { yield return new IntVar("Consonance", 25m); }
    }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/poke_flute.tres",
    };

    protected override IEnumerable<IHoverTip> AdditionalHoverTips
    {
        get
        {
            yield return HoverTipFactory.FromPower<ConsonancePower>();
            yield return HoverTipFactory.FromCard<WakingSnorlax>();
            yield return HoverTipFactory.FromPower<AriaForm>();
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner?.Creature is not { } owner)
            return;

        var aria = MeloettaForms.IsAria(owner);
        await Consonance.Change(choiceContext, owner, (int)base.DynamicVars["Consonance"].BaseValue, this);
        await AddSnorlaxToHand();

        if (aria)
            await AddSnorlaxToHand();
    }

    private async Task AddSnorlaxToHand()
    {
        if (base.CombatState == null || base.Owner == null)
            return;

        var card = base.CombatState.CreateCard<WakingSnorlax>(base.Owner);
        if (base.IsUpgraded)
        {
            card.UpgradeInternal();
            card.FinalizeUpgradeInternal();
        }

        await CardPileCmd.AddGeneratedCardsToCombat(new[] { card }, PileType.Hand, base.Owner);
    }

    protected override void OnUpgrade()
    {
        // The added Awakened Snorlax is upgraded based on IsUpgraded at play time.
    }
}

