using BTD_Mod_Helper.Api.Enums;
using Il2CppAssets.Scripts.Models;
using Il2CppAssets.Scripts.Models.Difficulty;

namespace MoreModes.Modes;

public class ChimpsPlus : MoreMode
{
    public override string Difficulty => DifficultyType.Hard;
    public override string DisplayName => "Chimps+";
    public override string BaseGameMode => GameModeType.Clicks;
    public override bool NoPowers => true;

    public override void ModifyBaseGameModeModel(ModModel mode)
    {
        NoKnowledge(mode);
        StartWithCash(mode, 500);
        mode.SetAllCashMultiplier(0.85f);
        mode.SetBloonHealth(1.5f, BloonTag.Moabs);
    }
}
