using HarmonyLib;
using OutwardInventoryScrollFix.Scroll;

namespace OutwardInventoryScrollFix.Patches.ItemDetailsDisplay
{
    [HarmonyPatch(typeof(global::ItemDetailsDisplay), nameof(global::ItemDetailsDisplay.OnScrollDownPressed))]
    internal static class Patch_ItemDetailsDisplay_OnScrollDownPressed
    {
        [HarmonyPrefix]
        private static bool Prefix(global::ItemDetailsDisplay __instance)
        {
            ItemDetailsScrollController.TryPageScroll(__instance, ScrollDirection.Down);
            return false; // skip vanilla: it can divide by zero / use stale viewport size
        }
    }
}
