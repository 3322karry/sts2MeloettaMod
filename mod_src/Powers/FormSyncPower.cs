using MegaCrit.Sts2.Core.Entities.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.Powers;

/// <summary>调动气氛：形态切换的增益同步给所有盟友。</summary>
public sealed class FormSyncPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerAssetProfile AssetProfile => new()
    {
        IconPath = "res://MeloettaMod/icons/powers/form_sync.tres",
        BigIconPath = "res://MeloettaMod/icons/powers/form_sync.tres",
    };
}
