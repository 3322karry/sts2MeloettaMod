using MegaCrit.Sts2.Core.Entities.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Powers;

/// <summary>
/// 歌声形态（Aria Form）：音谐处于 0~15、31~45… 时的形态。
/// 进入时获得 1 点能量，退出时获得 1 点力量（效果由 <see cref="MeloettaForms" /> 统一结算）。
/// </summary>
public sealed class AriaForm : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerAssetProfile AssetProfile => new()
    {
        IconPath = "res://MeloettaMod/icons/powers/aria_form.tres",
        BigIconPath = "res://MeloettaMod/icons/powers/aria_form.tres",
    };
}
