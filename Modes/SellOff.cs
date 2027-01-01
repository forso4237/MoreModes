using Il2CppAssets.Scripts.Models;
using Il2CppAssets.Scripts.Models.Difficulty;

namespace MoreModes.Modes;

public class SellOff : MoreMode
{
    public override string Difficulty => DifficultyType.Easy;
    public override string DisplayName => "Sell-Off";

    public override void ModifyBaseGameModeModel(ModModel mode) => mode.SetSellMultiplier(1f);
}
