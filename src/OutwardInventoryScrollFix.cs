using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace OutwardInventoryScrollFix
{
    [BepInPlugin(GUID, NAME, VERSION)]
    public class OutwardInventoryScrollFixPlugin : BaseUnityPlugin
    {
        public const string GUID = "gymmed.outward_inventory_scroll_fix";
        public const string NAME = "Outward Inventory Scroll Fix";
        public const string VERSION = "1.0.0";

        internal static ManualLogSource Log;

        private void Awake()
        {
            Log = Logger;
            new Harmony(GUID).PatchAll();
            Log.LogInfo($"{NAME} {VERSION} loaded.");
        }
    }
}
