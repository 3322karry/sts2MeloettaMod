using System.Collections.Generic;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MeloettaMod.CardPools;
using MeloettaMod.PotionPools;
using MeloettaMod.RelicPools;
using STS2RitsuLib.Scaffolding.Characters;

namespace MeloettaMod.Characters;

/// <summary>
/// 美洛耶塔：旋律宝可梦。只有歌声 / 舞步两张战斗精灵图，切换形态时替换贴图。
/// 参考 CalyrexMod：475px 原图 × 0.45 ≈ 214px，这里直接把最终贴图烘成 220px，
/// 所以不需要在节点上再缩放，也不会出现“精灵太大”的问题。
/// </summary>
public sealed class Meloetta : ModCharacterTemplate<MeloettaCardPool, MeloettaRelicPool, MeloettaPotionPool>
{
    private const string VisualRoot = "res://MeloettaMod/images/character/";

    public override Color NameColor => new("7ED7C7");

    public override Color MapDrawingColor => new("4FB3A2");

    public override CharacterGender Gender => CharacterGender.Feminine;

    public override int StartingHp => 66;

    public override int StartingGold => 149;

    public override float AttackAnimDelay => 0.2f;

    public override float CastAnimDelay => 0.3f;

    /// <summary>不参与原版 epoch / timeline：角色随 Mod 直接可玩。</summary>
    public override bool RequiresEpochAndTimeline => false;

    public override CharacterAssetProfile AssetProfile => new()
    {
        Scenes = new CharacterSceneAssetSet(
            VisualsPath: MeloettaVisuals.AriaPath),
        Ui = new CharacterUiAssetSet(
            IconTexturePath: VisualRoot + "meloetta_icon.tres",
            IconOutlineTexturePath: VisualRoot + "meloetta_icon_outline.tres",
            CharacterSelectBgPath: "res://MeloettaMod/scenes/meloetta_select_bg.tscn"),
    };

    public override List<string> GetArchitectAttackVfx()
    {
        return
        [
            "vfx/vfx_attack_slash",
            "vfx/vfx_attack_blunt",
            "vfx/vfx_heavy_slash",
        ];
    }
}
