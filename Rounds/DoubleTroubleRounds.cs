using Il2CppAssets.Scripts.Models.Rounds;

namespace MoreModes.Rounds;

public class DoubleTroubleRounds : MoreModeRounds
{
    private const float OneSecond = 60;

    public override string DisplayName => "Double Trouble";
    public override string Icon => "DoubleTrouble";

    public override void ModifyRoundModels(RoundModel roundModel, int round)
    {
        foreach (var group in roundModel.groups)
        {
            if (group.count == 1) group.end = group.start + OneSecond;
            group.count *= 2;
        }
    }
}
