using HarmonyLib;
using Il2CppAssets.Scripts.Simulation.Towers;
using MoreModes.Market;
using MoreModes.Modes;

namespace MoreModes.Patches;

[HarmonyPatch(typeof(TowerManager), nameof(TowerManager.UpgradeTower))]
internal static class TowerManager_UpgradeTower
{
    [HarmonyPostfix]
    internal static void Postfix(Tower tower, float upgradeCost, bool isParagon)
    {
        if (MoreMode.Current is not SupplyAndDemand || tower == null || isParagon || upgradeCost <= 0) return;

        var model = tower.towerModel;
        if (model == null || model.IsHero() || model.isSubTower) return;

        Prices.BoughtUpgrade(model.baseId);
        Shop.Refresh();
    }
}
