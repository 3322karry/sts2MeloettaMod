using Godot;
using STS2RitsuLib.Scaffolding.Content;

namespace MeloettaMod.CardPools;

/// <summary>美洛耶塔卡池：专属能量色 "meloetta"。</summary>
public sealed class MeloettaCardPool : TypeListCardPoolModel
{
    public override string Title => "meloetta";

    public override string EnergyColorName => "meloetta";

    public override string CardFrameMaterialPath => "card_frame_meloetta";

    public override Color DeckEntryCardColor => new("7ED7C7");

    public override Color EnergyOutlineColor => new("3E8E7E");

    public override bool IsColorless => false;

    public override string? BigEnergyIconPath => "res://MeloettaMod/icons/energy_meloetta.tres";

    public override string? TextEnergyIconPath => "res://MeloettaMod/icons/energy_icon_24.tres";
}
