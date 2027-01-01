using Il2CppAssets.Scripts.Models;
using Il2CppAssets.Scripts.Models.Difficulty;
using MoreModes.Rounds;

namespace MoreModes.Modes;

public class RandomStrength : MoreMode
{
    public override string Difficulty => DifficultyType.Easy;
    public override string DisplayName => "Random Strength";

    public override void ModifyBaseGameModeModel(ModModel mode) => mode.UseRoundSet<RandomStrengthRounds>();
}
