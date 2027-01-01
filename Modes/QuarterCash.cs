using Il2CppAssets.Scripts.Models;
using Il2CppAssets.Scripts.Models.Difficulty;

namespace MoreModes.Modes;

public class QuarterCash : MoreMode
{
    public override string Difficulty => DifficultyType.Hard;
    public override string DisplayName => "Quarter Cash";

    public override void ModifyBaseGameModeModel(ModModel mode)
    {
        StartWithCash(mode, 325);
        mode.SetAllCashMultiplier(0.25f);
    }
}
