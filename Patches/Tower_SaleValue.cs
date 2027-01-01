using HarmonyLib;
using Il2CppAssets.Scripts.Simulation.Towers;
using MoreModes.Modes;

namespace MoreModes.Patches;

[HarmonyPatch(typeof(Tower), nameof(Tower.SaleValue), MethodType.Getter)]
internal static class Tower_SaleValue
{
    [HarmonyPostfix]
    internal static void Postfix(Tower __instance, ref float __result)
    {
        if (__result > 0 && __result < __instance.worth && MoreMode.Current is SellOff) __result = __instance.worth;
    }
}
