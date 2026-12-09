using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.RelicPools;

/// <summary>美洛耶塔遗物池。</summary>
public sealed class MeloettaRelicPool : TypeListRelicPoolModel
{
    public override string EnergyColorName => "meloetta";

    public override string? BigEnergyIconPath => "res://MeloettaMod/icons/energy_meloetta.tres";

    public override string? TextEnergyIconPath => "res://MeloettaMod/icons/energy_icon_24.tres";
}
