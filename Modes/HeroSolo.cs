using Il2CppAssets.Scripts.Models;
using Il2CppAssets.Scripts.Models.Difficulty;
using Il2CppAssets.Scripts.Models.TowerSets;

namespace MoreModes.Modes;

public class HeroSolo : MoreMode
{
    public override string Difficulty => DifficultyType.Easy;
    public override string DisplayName => "Hero Solo";

    public override void ModifyBaseGameModeModel(ModModel mode)
    {
        Lock(mode, TowerSet.Primary, TowerSet.Military, TowerSet.Magic, TowerSet.Support);
        LockModdedSets(mode);
    }
}
