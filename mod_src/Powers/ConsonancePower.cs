using MegaCrit.Sts2.Core.Entities.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Powers;

/// <summary>
/// 音谐：美洛耶塔的形态刻度。0~15 歌声，16~30 舞步，31~45 歌声…… 每 30 点循环一次。
/// 只作为可见刻度存在，形态切换逻辑在 <see cref="Consonance" /> 与 <see cref="MeloettaForms" />。
/// </summary>
public sealed class ConsonancePower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerAssetProfile AssetProfile => new()
    {
        IconPath = "res://MeloettaMod/icons/powers/consonance.tres",
        BigIconPath = "res://MeloettaMod/icons/powers/consonance.tres",
    };
}
