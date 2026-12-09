using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MeloettaMod.Characters;
using MeloettaMod.Powers;
using STS2RitsuLib.Scaffolding.Godot;

namespace MeloettaMod.Patching;

/// <summary>
/// 战斗视觉创建时按当前形态选择 220px 精灵图；之后由 <see cref="MeloettaForms" /> 在切换形态时换图。
/// </summary>
[HarmonyPatch]
public static class CharacterVisualPatches
{
    [HarmonyPatch(typeof(Creature), "CreateVisuals")]
    [HarmonyPrefix]
    private static bool CreateVisualsPrefix(Creature __instance, ref NCreatureVisuals? __result)
    {
        if (__instance.Player?.Character is not Meloetta)
            return true;

        var texture = MeloettaVisuals.Load(__instance.HasPower<PirouetteForm>());
        if (texture == null)
            return true;

        __result = RitsuGodotNodeFactories.CreateFromResource<NCreatureVisuals>(texture);
        Log.Info($"[MeloettaMod] CreateVisuals -> {texture.GetWidth()}x{texture.GetHeight()}");
        return false;
    }
}

