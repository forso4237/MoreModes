using Il2CppAssets.Scripts.Models;
using Il2CppAssets.Scripts.Models.Difficulty;
using Il2CppAssets.Scripts.Models.Gameplay.Mods;
using MoreModes.Rounds;

namespace MoreModes.Modes;

public class DoubleTrouble : MoreMode
{
    public override string Difficulty => DifficultyType.Hard;
    public override string DisplayName => "Double Trouble";

    public override void ModifyBaseGameModeModel(ModModel mode)
    {
        mode.UseRoundSet<DoubleTroubleRounds>();
        mode.AddMutator(new ModifyPopCashModModel($"ModifyPopCashModModel_{mode.name}", 0.5f));
    }
}
