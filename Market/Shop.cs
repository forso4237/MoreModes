using Il2CppAssets.Scripts.Unity.UI_New.InGame.RightMenu;
using Il2CppAssets.Scripts.Unity.UI_New.InGame.StoreMenu;
using Il2CppAssets.Scripts.Unity.UI_New.InGame.TowerSelectionMenu;

namespace MoreModes.Market;

internal static class Shop
{
    internal static void Refresh()
    {
        TowerCosts.Apply();
        RefreshTowers();
        RefreshUpgrades();
    }

    private static void RefreshTowers()
    {
        var shop = ShopMenu.instance;
        if (shop == null) return;

        foreach (var button in shop.GetComponentsInChildren<TowerPurchaseButton>(true))
        {
            if (button.towerModel == null) continue;

            button.costChanged = true;
            button.SetDirty();
            button.UpdateCost();
        }
    }

    private static void RefreshUpgrades()
    {
        var menu = TowerSelectionMenu.instance;
        if (menu == null || menu.selectedTower == null) return;

        foreach (var upgrade in menu.GetComponentsInChildren<UpgradeObject>())
        {
            if (upgrade.tts != null && upgrade.currentUpgradeModel != null) upgrade.UpdateCost();
        }
    }
}
