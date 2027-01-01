using Il2CppAssets.Scripts.Models;
using Il2CppAssets.Scripts.Models.Difficulty;
using MoreModes.Rounds;

namespace MoreModes.Modes;

public class AllStrengthened : MoreMode
{
    public override string Difficulty => DifficultyType.Medium;
    public override string DisplayName => "All Strengthened";

    public override void ModifyBaseGameModeModel(ModModel mode) => mode.UseRoundSet<AllStrengthenedRounds>();
}
