using System;
using System.Collections.Generic;
using Il2CppAssets.Scripts.Models;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Upgrades;

namespace MoreModes.Market;

internal static class TowerCosts
{
    private static readonly List<(TowerModel tower, float normalCost)> Towers = [];
    private static readonly List<(UpgradeModel upgrade, string tower, int normalCost)> Upgrades = [];

    internal static void Remember(GameModel gameModel)
    {
        Restore();
        Towers.Clear();
        Upgrades.Clear();

        var towerOfUpgrade = new Dictionary<string, string>();

        foreach (var tower in gameModel.towers)
        {
            if (tower.isSubTower || tower.IsHero()) continue;

            if (tower.name == tower.baseId && tower.cost > 0) Towers.Add((tower, tower.cost));
            if (tower.upgrades == null) continue;

            foreach (var path in tower.upgrades)
            {
                if (path != null && !string.IsNullOrEmpty(path.upgrade)) towerOfUpgrade[path.upgrade] = tower.baseId;
            }
        }

        foreach (var upgrade in gameModel.upgrades)
        {
            if (upgrade.cost > 0 && !upgrade.IsParagon && towerOfUpgrade.TryGetValue(upgrade.name, out var tower))
            {
                Upgrades.Add((upgrade, tower, upgrade.cost));
            }
        }
    }

    internal static void Apply()
    {
        foreach (var (tower, normalCost) in Towers) tower.cost = Price(normalCost, tower.baseId);
        foreach (var (upgrade, tower, normalCost) in Upgrades) upgrade.cost = Price(normalCost, tower);
    }

    internal static void Restore()
    {
        foreach (var (tower, normalCost) in Towers) tower.cost = normalCost;
        foreach (var (upgrade, _, normalCost) in Upgrades) upgrade.cost = normalCost;
    }

    private static int Price(float normalCost, string tower) => (int) MathF.Round(normalCost * Prices.Of(tower) / 5) * 5;
}
