using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MeloettaMod.Cards;

namespace MeloettaMod.Powers;

/// <summary>羽毛舞：临时降低力量，回合结束时恢复（由 TemporaryStrengthPower 负责恢复）。</summary>
public sealed class FeatherDanceStrengthPower : TemporaryStrengthPower
{
    public override AbstractModel OriginModel => ModelDb.Card<FeatherDance>();

    protected override bool IsPositive => false;
}
