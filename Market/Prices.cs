using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace MoreModes.Market;

public static class Prices
{
    private const float RaisePerTower = 1.25f;
    private const float RaisePerUpgrade = 1.05f;
    private const float DropPerRound = 0.96f;
    private const float Cheapest = 0.75f;

    private static readonly Dictionary<string, float> Multipliers = new();
    private static readonly HashSet<string> BoughtThisRound = [];
    private static int roundsPassed;

    public static void Reset()
    {
        Multipliers.Clear();
        BoughtThisRound.Clear();
        roundsPassed = 0;
    }

    public static float Of(string tower) => Multipliers.TryGetValue(tower, out var price) ? price : NeverBought;

    public static void BoughtTower(string tower) => Raise(tower, RaisePerTower);

    public static void BoughtUpgrade(string tower) => Raise(tower, RaisePerUpgrade);

    private static void Raise(string tower, float amount)
    {
        Multipliers[tower] = Of(tower) * amount;
        BoughtThisRound.Add(tower);
    }

    public static void NextRound()
    {
        roundsPassed++;

        foreach (var tower in Multipliers.Keys.ToArray())
        {
            if (!BoughtThisRound.Contains(tower)) Multipliers[tower] = Math.Max(Cheapest, Multipliers[tower] * DropPerRound);
        }

        BoughtThisRound.Clear();
    }

    public static string Save() =>
        roundsPassed + string.Concat(Multipliers.Select(pair =>
            $";{pair.Key}={pair.Value.ToString(CultureInfo.InvariantCulture)}"));

    public static void Load(string data)
    {
        Reset();

        var parts = data.Split(';');
        if (!int.TryParse(parts[0], out roundsPassed)) return;

        foreach (var part in parts.Skip(1))
        {
            var split = part.LastIndexOf('=');
            if (split > 0 && float.TryParse(part[(split + 1)..], NumberStyles.Float, CultureInfo.InvariantCulture, out var price))
            {
                Multipliers[part[..split]] = price;
            }
        }
    }

    private static float NeverBought => Math.Max(Cheapest, MathF.Pow(DropPerRound, roundsPassed));
}
