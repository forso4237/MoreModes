using Il2CppAssets.Scripts.Models;
using Il2CppAssets.Scripts.Models.Difficulty;
using Il2CppAssets.Scripts.Models.TowerSets;

namespace MoreModes.Modes;

public class SupportOnly : MoreMode
{
    public override string Difficulty => DifficultyType.Medium;
    public override string DisplayName => "Support Only";

    public override void ModifyBaseGameModeModel(ModModel mode)
    {
        Lock(mode, TowerSet.Primary, TowerSet.Military, TowerSet.Magic);
        LockModdedSets(mode);
    }
}
