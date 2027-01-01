using HarmonyLib;
using Il2CppAssets.Scripts.Unity.UI_New.InGame;
using MoreModes.Modes;

namespace MoreModes.Patches;

[HarmonyPatch(typeof(ReadonlyInGameData), nameof(ReadonlyInGameData.ArePowersAllowed))]
internal static class ReadonlyInGameData_ArePowersAllowed
{
    [HarmonyPostfix]
    internal static void Postfix(ReadonlyInGameData __instance, ref bool __result)
    {
        if (__result && MoreMode.Find(__instance.selectedMode)?.NoPowers == true) __result = false;
    }
}
