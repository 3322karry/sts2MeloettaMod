using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MeloettaMod.Cards;

namespace MeloettaMod.Powers;

/// <summary>软脚虾的临时力量。</summary>
public sealed class SoftShellStrengthPower : TemporaryStrengthPower
{
    public override AbstractModel OriginModel => ModelDb.Card<SoftShrimp>();
}
