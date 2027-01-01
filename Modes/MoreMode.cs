using BTD_Mod_Helper;
using BTD_Mod_Helper.Api;
using BTD_Mod_Helper.Api.Enums;
using BTD_Mod_Helper.Api.Scenarios;
using BTD_Mod_Helper.Api.Towers;
using Il2CppAssets.Scripts.Models;
using Il2CppAssets.Scripts.Models.Gameplay.Mods;
using Il2CppAssets.Scripts.Models.TowerSets;
using Il2CppAssets.Scripts.Unity.UI_New.InGame;

namespace MoreModes.Modes;

public abstract class MoreMode : ModGameMode
{
    public override string BaseGameMode => GameModeType.None;

    public virtual bool NoPowers => false;

    public virtual void OnRestarted()
    {
    }

    public virtual void OnRoundEnded(int round)
    {
    }

    public static MoreMode? Find(string? modeId)
    {
        if (string.IsNullOrEmpty(modeId)) return null;

        foreach (var mode in ModContent.GetContent<MoreMode>())
        {
            if (mode.Id == modeId) return mode;
        }

        return null;
    }

    public static MoreMode? Current => Find(InGameData.CurrentGame?.selectedMode);

    protected static void StartWithCash(ModModel mode, int cash) => mode.SetStartingCash(baseCash: cash, multCash: 1);

    protected static void NoKnowledge(ModModel mode)
    {
#pragma warning disable CS0618
        mode.SetMkEnabled(false);
#pragma warning restore CS0618
    }

    protected static void Lock(ModModel mode, params TowerSet[] sets)
    {
        foreach (var set in sets)
        {
            mode.AddMutator(new LockTowerSetModModel($"LockTowerSetModModel_{mode.name}_{set}", set));
        }
    }

    protected static void LockModdedSets(ModModel mode)
    {
        foreach (var set in ModContent.GetContent<ModTowerSet>())
        {
            if (!set.AllowInRestrictedModes) Lock(mode, set.Set);
        }
    }
}
