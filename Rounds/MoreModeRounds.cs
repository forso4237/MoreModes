using BTD_Mod_Helper.Api.Bloons;
using BTD_Mod_Helper.Api.Enums;

namespace MoreModes.Rounds;

public abstract class MoreModeRounds : ModRoundSet
{
    public override string BaseRoundSet => RoundSetType.Default;
    public override int DefinedRounds => BaseRounds.Count;
}
