using HarmonyLib;
using Il2CppAssets.Scripts.Simulation;
using Il2CppAssets.Scripts.Unity.UI_New.InGame;
using MoreModes.Modes;

namespace MoreModes.Patches;

[HarmonyPatch(typeof(Simulation), nameof(Simulation.RoundEnd))]
internal static class Simulation_RoundEnd
{
    [HarmonyPostfix]
    internal static void Postfix(int round)
    {
        if (InGame.instance != null) MoreMode.Current?.OnRoundEnded(round + 1);
    }
}
