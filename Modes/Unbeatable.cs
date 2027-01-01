using BTD_Mod_Helper.Api.Enums;
using Il2CppAssets.Scripts.Models;
using Il2CppAssets.Scripts.Models.Difficulty;

namespace MoreModes.Modes;

public class Unbeatable : MoreMode
{
    public override string Difficulty => DifficultyType.Hard;
    public override string DisplayName => "Unbeatable";
    public override string BaseGameMode => GameModeType.Clicks;
    public override bool NoPowers => true;

    public override void ModifyBaseGameModeModel(ModModel mode)
    {
        NoKnowledge(mode);
        mode.SetImpoppable(true);
        StartWithCash(mode, 500);
        mode.SetAllCashMultiplier(0.5f);
        mode.SetBloonHealth(5f, BloonTag.Moabs);
    }
}
