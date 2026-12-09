using MegaCrit.Sts2.Core.Entities.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Powers;

/// <summary>
/// 舞步形态（Pirouette Form）：音谐处于 16~30、46~60… 时的形态。
/// 退出时获得 5 点格挡（效果由 <see cref="MeloettaForms" /> 统一结算）。
/// </summary>
public sealed class PirouetteForm : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerAssetProfile AssetProfile => new()
    {
        IconPath = "res://MeloettaMod/icons/powers/pirouette_form.tres",
        BigIconPath = "res://MeloettaMod/icons/powers/pirouette_form.tres",
    };
}
