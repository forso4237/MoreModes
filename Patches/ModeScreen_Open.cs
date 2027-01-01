using System;
using System.Linq;
using BTD_Mod_Helper.Api;
using BTD_Mod_Helper.Api.Scenarios;
using HarmonyLib;
using Il2CppAssets.Scripts.Unity.UI_New.Main.ModeSelect;
using UnityEngine;
using UnityEngine.UI;

namespace MoreModes.Patches;

[HarmonyPatch(typeof(ModeScreen), nameof(ModeScreen.Open))]
internal static class ModeScreen_Open
{
    private const float RowHeight = 690;
    private const float FirstRowGap = RowHeight * 0.52f;
    private const float TextHeight = 470;
    private const float AboveCenter = 586;
    private const float BelowRowCenter = 628;
    private const float BottomGap = 20;
    private const int MostRows = 2;

    [HarmonyPostfix]
    internal static void Postfix(ModeScreen __instance)
    {
        var canvas = __instance.transform.parent;
        var scroll = canvas.GetComponent<ScrollRect>();
        if (scroll == null) return;

        var mostModes = ModContent.GetContent<ModGameMode>()
            .GroupBy(mode => mode.Difficulty)
            .Max(group => group.Count());
        var rows = (mostModes + 4) / 5;
        if (rows > MostRows) return;

        scroll.enabled = false;

        var screen = __instance.GetComponent<RectTransform>();
        screen.sizeDelta = Vector2.zero;
        screen.anchoredPosition = Vector2.zero;

        var height = Math.Max(2160, canvas.GetComponent<RectTransform>().rect.height);
        var needed = AboveCenter + FirstRowGap + RowHeight * rows + BelowRowCenter;
        var scale = Math.Min(1, (height - TextHeight - BottomGap) / needed);
        var y = height / 2 - TextHeight - AboveCenter * scale;

        foreach (var modes in new[] {__instance.easyModes, __instance.mediumModes, __instance.hardModes})
        {
            var rect = modes.GetComponent<RectTransform>();
            rect.localScale = new Vector3(scale, scale, 1);
            rect.anchoredPosition = new Vector2(0, y);
        }
    }
}
