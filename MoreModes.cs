global using BTD_Mod_Helper.Extensions;
using BTD_Mod_Helper;
using MelonLoader;
using MoreModes;

[assembly: MelonInfo(typeof(MoreModes.MoreModes), ModHelperData.Name, ModHelperData.Version, ModHelperData.RepoOwner)]
[assembly: MelonGame("Ninja Kiwi", "BloonsTD6")]
[assembly: MelonGame("Ninja Kiwi", "BloonsTD6-Epic")]

namespace MoreModes;

public class MoreModes : BloonsTD6Mod
{
    public override void OnMatchEnd() => Market.TowerCosts.Restore();

    public override void OnRestart() => Modes.MoreMode.Current?.OnRestarted();
}
