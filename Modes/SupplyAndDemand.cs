using Il2CppAssets.Scripts.Models;
using Il2CppAssets.Scripts.Models.Difficulty;
using MoreModes.Market;

namespace MoreModes.Modes;

public class SupplyAndDemand : MoreMode
{
    public override string Difficulty => DifficultyType.Medium;
    public override string DisplayName => "Supply And Demand";

    public override void ModifyBaseGameModeModel(ModModel mode)
    {
    }

    public override void ModifyGameModel(GameModel gameModel)
    {
        Prices.Reset();
        TowerCosts.Remember(gameModel);
    }

    public override void OnMatchStart() => Shop.Refresh();

    public override void OnRestarted()
    {
        Prices.Reset();
        Shop.Refresh();
    }

    public override void OnRoundEnded(int round)
    {
        Prices.NextRound();
        Shop.Refresh();
    }
}
