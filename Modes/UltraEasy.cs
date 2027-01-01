using Il2CppAssets.Scripts.Models;
using Il2CppAssets.Scripts.Models.Difficulty;

namespace MoreModes.Modes;

public class UltraEasy : MoreMode
{
    public override string Difficulty => DifficultyType.Easy;
    public override string DisplayName => "Ultra Easy";

    public override void ModifyBaseGameModeModel(ModModel mode)
    {
        StartWithCash(mode, 2000);
        mode.SetStartingHealth(1000);
        mode.SetMaxHealth(9999);
        mode.SetAllCashMultiplier(2f);
    }
}
