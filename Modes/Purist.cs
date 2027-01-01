using Il2CppAssets.Scripts.Models;
using Il2CppAssets.Scripts.Models.Difficulty;

namespace MoreModes.Modes;

public class Purist : MoreMode
{
    public override string Difficulty => DifficultyType.Medium;
    public override string DisplayName => "Purist";
    public override bool NoPowers => true;

    public override void ModifyBaseGameModeModel(ModModel mode) => NoKnowledge(mode);
}
