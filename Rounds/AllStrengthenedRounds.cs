using System;
using Il2CppAssets.Scripts.Models.Bloons;
using Il2CppAssets.Scripts.Models.Rounds;
using Il2CppAssets.Scripts.Unity;

namespace MoreModes.Rounds;

public class AllStrengthenedRounds : MoreModeRounds
{
    public override string DisplayName => "All Strengthened";
    public override string Icon => "AllStrengthened";

    public override void ModifyRoundModels(RoundModel roundModel, int round)
    {
        foreach (var group in roundModel.groups)
        {
            Strengthen(group, bloon => bloon.isCamo = true);
            Strengthen(group, bloon => bloon.isGrow = true);
            Strengthen(group, bloon => bloon.isFortified = true);
        }
    }

    private static void Strengthen(BloonGroupModel group, Action<BloonModel> change)
    {
        if (Game.instance.model.GetBloon(group.bloon).FindChangedBloonId(change, out var id)) group.bloon = id;
    }
}
