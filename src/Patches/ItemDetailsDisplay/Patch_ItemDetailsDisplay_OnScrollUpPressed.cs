using HarmonyLib;
using OutwardInventoryScrollFix.Scroll;

namespace OutwardInventoryScrollFix.Patches.ItemDetailsDisplay
{
    [HarmonyPatch(typeof(global::ItemDetailsDisplay), nameof(global::ItemDetailsDisplay.OnScrollUpPressed))]
    internal static class Patch_ItemDetailsDisplay_OnScrollUpPressed
    {
        [HarmonyPrefix]
        private static bool Prefix(global::ItemDetailsDisplay __instance)
        {
            ItemDetailsScrollController.TryPageScroll(__instance, ScrollDirection.Up);
            return false; // skip vanilla: it can divide by zero / use stale viewport size
        }
    }
}
