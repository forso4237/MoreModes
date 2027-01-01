using BTD_Mod_Helper.Api;
using MoreModes.Modes;

namespace MoreModes.Market;

public class PricesSaveData : ModSaveData
{
    public override string Save() => MoreMode.Current is SupplyAndDemand ? Prices.Save() : "";

    public override void Load(string data)
    {
        if (string.IsNullOrEmpty(data)) return;

        Prices.Load(data);
        TowerCosts.Apply();
    }
}
