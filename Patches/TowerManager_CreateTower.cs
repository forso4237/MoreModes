using HarmonyLib;
using Il2CppAssets.Scripts.Models.Profile;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Simulation.Towers;
using MoreModes.Market;
using MoreModes.Modes;

namespace MoreModes.Patches;

[HarmonyPatch(typeof(TowerManager), nameof(TowerManager.CreateTower))]
internal static class TowerManager_CreateTower
{
    [HarmonyPostfix]
    internal static void Postfix(TowerModel def, TowerSaveDataModel loadingSaveData, bool isInstaTower, bool deductCash, Tower __result)
    {
        if (MoreMode.Current is not SupplyAndDemand || __result == null) return;
        if (loadingSaveData != null || isInstaTower || !deductCash || __result.worth <= 0 || def.IsHero() || def.isSubTower) return;

        Prices.BoughtTower(def.baseId);
        Shop.Refresh();
    }
}
