using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.PotionPools;

/// <summary>美洛耶塔药水池（首发版本暂未加入药水，保留池位供后续扩展）。</summary>
public sealed class MeloettaPotionPool : TypeListPotionPoolModel
{
    public override string EnergyColorName => "meloetta";

    public override string? BigEnergyIconPath => "res://MeloettaMod/icons/energy_meloetta.tres";

    public override string? TextEnergyIconPath => "res://MeloettaMod/icons/energy_icon_24.tres";
}
