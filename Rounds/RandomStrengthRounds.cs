using System;
using System.Collections.Generic;
using System.Linq;
using Il2CppAssets.Scripts.Models;
using Il2CppAssets.Scripts.Models.Rounds;
using Il2CppAssets.Scripts.Unity;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace MoreModes.Rounds;

public class RandomStrengthRounds : MoreModeRounds
{
    private static readonly Dictionary<string, string[]> Variants = new();

    public override string DisplayName => "Random Strength";
    public override string Icon => "RandomStrength";

    public override void ModifyGameModel(GameModel gameModel)
    {
        var random = new Random();
        var rounds = BaseRounds;
        var set = new RoundSetModel(Id, new Il2CppReferenceArray<RoundModel>(rounds.Count), "");

        for (var i = 0; i < rounds.Count; i++)
        {
            var round = rounds[i].Duplicate();
            round.groups = Shuffle(round, random);
            round.emissions_ = null;
            set.rounds[i] = round;
        }

        gameModel.SetRoundSet(set);
    }

    private static Il2CppReferenceArray<BloonGroupModel> Shuffle(RoundModel round, Random random)
    {
        var singles = new List<BloonGroupModel>();

        foreach (var group in round.groups)
        {
            var variants = VariantsOf(group.bloon);
            var spacing = group.count > 1 ? (group.end - group.start) / (group.count - 1) : 0f;

            for (var i = 0; i < group.count; i++)
            {
                var time = group.start + spacing * i;
                var bloon = variants[random.Next(variants.Length)];
                singles.Add(new BloonGroupModel($"BloonGroupModel_{singles.Count}", bloon, time, time, 1));
            }
        }

        return new Il2CppReferenceArray<BloonGroupModel>(singles.ToArray());
    }

    private static string[] VariantsOf(string id)
    {
        if (Variants.TryGetValue(id, out var known)) return known;

        var bloon = Game.instance.model.GetBloon(id);
        var baseId = bloon.GetBaseID();

        var found = Game.instance.model.bloons
            .Where(other => other.GetBaseID() == baseId &&
                            (other.isCamo || !bloon.isCamo) &&
                            (other.isGrow || !bloon.isGrow) &&
                            (other.isFortified || !bloon.isFortified))
            .Select(other => other.id)
            .Distinct()
            .ToArray();

        return Variants[id] = found.Length > 0 ? found : [id];
    }
}
