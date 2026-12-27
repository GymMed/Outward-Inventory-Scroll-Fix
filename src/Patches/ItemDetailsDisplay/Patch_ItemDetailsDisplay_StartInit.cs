using HarmonyLib;
using OutwardInventoryScrollFix.Scroll;

namespace OutwardInventoryScrollFix.Patches.ItemDetailsDisplay
{
    [HarmonyPatch(typeof(global::ItemDetailsDisplay), "StartInit")]
    internal static class Patch_ItemDetailsDisplay_StartInit
    {
        [HarmonyPostfix]
        private static void Postfix(global::ItemDetailsDisplay __instance)
        {
            ItemDetailsScrollController.TryFixViewportSize(__instance);
        }
    }
}
