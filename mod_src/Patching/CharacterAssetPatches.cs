using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect;
using MegaCrit.Sts2.Core.Nodes.Screens.Map;
using MeloettaMod.Characters;

namespace MeloettaMod.Patching;

/// <summary>
/// 角色选择按钮与地图标记走的是 <c>CompressedTexture2D</c> 加载路径，
/// Mod PCK 里放不了导入后的 .ctex，因此这里在运行时用 <c>Texture2D</c>（.tres）覆盖节点贴图。
/// </summary>
[HarmonyPatch]
public static class CharacterAssetPatches
{
    private const string SelectPortrait = "res://MeloettaMod/images/character/meloetta_select.tres";
    private const string MapMarker = "res://MeloettaMod/images/character/meloetta_map_marker.tres";
    private const string TopPanelIcon = "res://MeloettaMod/images/character/meloetta_icon.tres";

    private static bool IsMeloetta(CharacterModel character) => character is Meloetta;

    private static Texture2D? LoadTexture(string path)
    {
        return ResourceLoader.Load<Texture2D>(path, null, ResourceLoader.CacheMode.Reuse);
    }

    [HarmonyPatch(typeof(CharacterModel), nameof(CharacterModel.IconTexture), MethodType.Getter)]
    [HarmonyPostfix]
    private static void IconTexturePostfix(CharacterModel __instance, ref Texture2D __result)
    {
        if (!IsMeloetta(__instance))
            return;

        __result = LoadTexture(TopPanelIcon) ?? __result;
    }

    [HarmonyPatch(typeof(CharacterModel), nameof(CharacterModel.IconOutlineTexture), MethodType.Getter)]
    [HarmonyPostfix]
    private static void IconOutlineTexturePostfix(CharacterModel __instance, ref Texture2D __result)
    {
        if (!IsMeloetta(__instance))
            return;

        var outline = LoadTexture("res://MeloettaMod/images/character/meloetta_icon_outline.tres");
        __result = outline ?? __result;
    }

    [HarmonyPatch(typeof(NCharacterSelectButton), nameof(NCharacterSelectButton.Init),
        [typeof(CharacterModel), typeof(ICharacterSelectButtonDelegate)])]
    [HarmonyPostfix]
    private static void SelectButtonInitPostfix(NCharacterSelectButton __instance, CharacterModel character)
    {
        if (!IsMeloetta(character))
            return;

        var icon = Traverse.Create(__instance).Field("_icon").GetValue() as TextureRect;
        var texture = LoadTexture(SelectPortrait);
        if (icon == null || texture == null)
            return;

        icon.Texture = texture;
    }

    [HarmonyPatch(typeof(NMapMarker), nameof(NMapMarker.Initialize))]
    [HarmonyPostfix]
    private static void MapMarkerInitPostfix(NMapMarker __instance, Player player)
    {
        if (!IsMeloetta(player.Character))
            return;

        var texture = LoadTexture(MapMarker);
        if (texture != null)
            __instance.Texture = texture;
    }
}
