using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace DrinkDispenserLimit
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "com.dener.travellersrest.drinkdispenserlimit";
        public const string PluginName = "DrinkDispenserLimit";
        public const string PluginVersion = "1.0.0";

        internal static ManualLogSource Log;
        internal static ConfigEntry<int> MaxDispenserCapacity;

        private Harmony _harmony;

        private void Awake()
        {
            Log = Logger;

            MaxDispenserCapacity = Config.Bind(
                "General",
                "MaxDispenserCapacity",
                50,
                "Maximum number of drinks allowed inside a drink dispenser."
            );

            _harmony = new Harmony(PluginGuid);
            _harmony.PatchAll();

            Log.LogInfo($"{PluginName} v{PluginVersion} loaded. Max capacity set to {MaxDispenserCapacity.Value}.");
        }

        private void OnDestroy()
        {
            _harmony?.UnpatchSelf();
        }
    }
}
