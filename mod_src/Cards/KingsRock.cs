using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MeloettaMod.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Cards;

/// <summary>王者之证：每次造成伤害视为打出震慑（5% / 升级 8% 击晕）。</summary>
public sealed class KingsRock : ModCardTemplate
{
    public KingsRock() : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new()
    {
        PortraitPath = "res://MeloettaMod/images/cards/kings_rock.tres",
    };

    protected override IEnumerable<IHoverTip> AdditionalHoverTips
    {
        get
        {
            yield return HoverTipFactory.FromPower<KingsRockPower>();
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner?.Creature is not { } owner)
            return;

        await PowerCmd.Apply<KingsRockPower>(choiceContext, owner, IsUpgraded ? 8m : 5m, owner, this);
    }
}

